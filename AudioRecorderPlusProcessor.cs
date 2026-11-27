using SDRSharp.Common;
using SDRSharp.Radio;
using System;
using System.IO;
using System.Threading;

namespace SDRSharp.AudioRecorderPlus
{
    public unsafe class AudioRecorderPlusProcessor : IRealProcessor, IDisposable
    {
        public const double MaxHangTime = 60.0; // s
        public const double MaxMinimumLength = 3600.0; // s
        public const long MinimumFreeSpace = 50L * 1024 * 1024; // bytes: recording stops below this

        private const int HeaderLength = 4; // floats per queued buffer: frames, flags, sample rate (Hz), session
        private const int FlagSquelchOpen = 1;
        private const int FlagSquelchActive = 2;
        private const int SessionCount = 4096; // session tags wrap below this (exact as float)
        private const double BacklogLimit = 20.0; // s of queued audio before whole buffers are dropped
        private const long HeaderUpdatePeriod = 2000; // ms between WAV header updates and flushes
        private const int MaxNameAttempts = 60; // a taken file name moves the time in the name by 1 s, at most this often
        private const long MaxDroppedFrames = long.MaxValue / 2; // saturating count

        private readonly ISharpControl _control;
        private readonly SharpEvent _wakeEvent = new SharpEvent(false);
        private readonly IAudioFileWriter _writer = new WavFileWriter();
        private UnsafeBuffer _headerBuffer; // Process only
        private UnsafeBuffer _workerHeaderBuffer; // worker only
        private UnsafeBuffer _workBuffer; // worker only: floats, grow-only
        private FloatFifoStream _fifo;
        private Thread _workerThread;
        private double _sampleRate;
        private volatile bool _enabled;
        private volatile bool _running;
        private volatile string _failure;

        // Session control: written on the UI thread
        private volatile bool _sessionActive;
        private volatile int _session;
        private volatile bool _manualPause;
        private volatile bool _squelchActive;
        private long _frequency;

        // Settings: written on the UI thread, read by the worker
        private volatile string _folder = string.Empty;
        private volatile int _bitsPerSample = 16;
        private volatile int _channels = 2;
        private volatile bool _autoPause;
        private double _hangTime = 3.0;
        private volatile bool _newFilePerTransmission;
        private volatile bool _newFileOnFrequencyChange;
        private double _minimumLength;

        // Read-outs: written by the worker, read by the UI
        private volatile int _status;
        private volatile int _failedSession = -1;
        private volatile string _error;
        private volatile string _fileName;
        private volatile bool _fileDiscarded;
        private volatile int _audioRate;
        private long _fileFrames;
        private long _fileBytes;
        private long _hangRemaining;
        private long _droppedFrames;
        private long _availableBytes = -1;

        // Worker state: worker thread only
        private int _workerSession = -1;
        private bool _workerSessionOpen;
        private long _workerHang;
        private long _lastHeaderUpdate;
        private int _fileRate;
        private long _fileFrequency;

        public AudioRecorderPlusProcessor(ISharpControl control)
        {
            _control = control;
            _headerBuffer = UnsafeBuffer.Create(HeaderLength, sizeof(float));
            _workerHeaderBuffer = UnsafeBuffer.Create(HeaderLength, sizeof(float));
        }

        public double SampleRate
        {
            get { return _sampleRate; }
            set
            {
                Interlocked.Exchange(ref _sampleRate, value);
            }
        }

        public bool Enabled
        {
            get { return _enabled; }
            set
            {
                if (value)
                {
                    if (!_enabled)
                    {
                        Start();
                        _enabled = true;
                    }
                }
                else
                {
                    _enabled = false;
                    if (_workerThread != null)
                    {
                        Stop();
                    }
                }
            }
        }

        public string Failure => _failure;

        public string Folder
        {
            get { return _folder; }
            set
            {
                _folder = value;
            }
        }

        public int BitsPerSample
        {
            get { return _bitsPerSample; }
            set
            {
                _bitsPerSample = value == 8 ? 8 : 16;
            }
        }

        public int Channels
        {
            get { return _channels; }
            set
            {
                _channels = value == 1 ? 1 : 2;
            }
        }

        public bool AutoPause
        {
            get { return _autoPause; }
            set
            {
                _autoPause = value;
            }
        }

        public double HangTime
        {
            get { return _hangTime; }
            set
            {
                Interlocked.Exchange(ref _hangTime, Math.Min(Math.Max(value, 0.0), MaxHangTime));
            }
        }

        public bool NewFilePerTransmission
        {
            get { return _newFilePerTransmission; }
            set
            {
                _newFilePerTransmission = value;
            }
        }

        public bool NewFileOnFrequencyChange
        {
            get { return _newFileOnFrequencyChange; }
            set
            {
                _newFileOnFrequencyChange = value;
            }
        }

        public double MinimumLength
        {
            get { return _minimumLength; }
            set
            {
                Interlocked.Exchange(ref _minimumLength, Math.Min(Math.Max(value, 0.0), MaxMinimumLength));
            }
        }

        public bool ManualPause
        {
            get { return _manualPause; }
            set
            {
                _manualPause = value;
                _wakeEvent.Set();
            }
        }

        public long Frequency
        {
            get { return Interlocked.Read(ref _frequency); }
            set
            {
                Interlocked.Exchange(ref _frequency, value);
            }
        }

        public bool SquelchActive => _squelchActive;

        public bool SessionActive => _sessionActive;

        public bool Failed => _sessionActive && _failedSession == _session;

        public RecorderStatus Status => (RecorderStatus)_status;

        public string Error => _error;

        public string FileName => _fileName;

        public bool FileDiscarded => _fileDiscarded;

        public int AudioRate => _audioRate;

        public long FileFrames => Interlocked.Read(ref _fileFrames);

        public long FileBytes => Interlocked.Read(ref _fileBytes);

        public long HangRemaining => Interlocked.Read(ref _hangRemaining);

        public long DroppedFrames => Interlocked.Read(ref _droppedFrames);

        public long AvailableBytes => Interlocked.Read(ref _availableBytes);

        // UI thread: SquelchEnabled reads a host control.
        public void ReadHostState()
        {
            var detectorType = _control.DetectorType;
            _squelchActive = _control.SquelchEnabled && (detectorType == DetectorType.NFM || detectorType == DetectorType.AM);
            Interlocked.Exchange(ref _frequency, _control.Frequency);
        }

        public void StartRecording()
        {
            if (!_enabled || _sessionActive)
            {
                return;
            }
            if (_session < SessionCount - 1)
            {
                _session++;
            }
            else
            {
                _session = 0;
            }
            _error = null;
            _manualPause = false;
            _sessionActive = true;
            _wakeEvent.Set();
        }

        public void StopRecording()
        {
            if (_sessionActive)
            {
                _sessionActive = false;
                _wakeEvent.Set();
            }
        }

        public void Process(float* buffer, int length)
        {
            if (!_sessionActive)
            {
                return;
            }

            var frames = length / 2;
            if (frames == 0)
            {
                return;
            }

            var flags = 0;
            if (_control.IsSquelchOpen)
            {
                flags |= FlagSquelchOpen;
            }
            if (_squelchActive)
            {
                flags |= FlagSquelchActive;
            }

            var headerPtr = (float*)_headerBuffer;
            headerPtr[0] = frames;
            headerPtr[1] = flags;
            headerPtr[2] = (float)Math.Round(_sampleRate);
            headerPtr[3] = _session;

            var fifo = _fifo;
            fifo.Write(headerPtr, HeaderLength);
            fifo.Write(buffer, frames * 2);
            _wakeEvent.Set();
        }

        private void Start()
        {
            if (_workerThread != null)
            {
                Stop();
            }
            _failure = null;
            _sessionActive = false;
            _fifo = new FloatFifoStream(BlockMode.None);
            _running = true;
            _workerThread = new Thread(WorkerProc);
            _workerThread.Name = "Audio Recorder+ Writer";
            _workerThread.Start();
        }

        private void Stop()
        {
            _sessionActive = false;
            _running = false;
            _wakeEvent.Set();
            _workerThread.Join();
            _workerThread = null;
            _fifo.Close();
        }

        private void WorkerProc()
        {
            var fifo = _fifo;

            try
            {
                while (true)
                {
                    _wakeEvent.WaitOne();
                    var running = _running;

                    DrainFifo(fifo);

                    if (_workerSessionOpen && (!_sessionActive || _session != _workerSession))
                    {
                        EndSession();
                    }

                    if (!running)
                    {
                        EndSession();
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                _failure = ex.Message;
                _sessionActive = false;
                _enabled = false;
                if (_writer.IsOpen)
                {
                    try
                    {
                        _writer.Close();
                    }
                    catch (Exception closeEx)
                    {
                        _failure = ex.Message + " / " + closeEx.Message;
                    }
                }
            }
        }

        // Takes every complete buffer (header + audio) from the FIFO, in order.
        private void DrainFifo(FloatFifoStream fifo)
        {
            var headerPtr = (float*)_workerHeaderBuffer;

            while (true)
            {
                var available = fifo.Length;
                if (available < HeaderLength)
                {
                    return;
                }
                fifo.Peek(headerPtr, 0, HeaderLength);
                var frames = (int)headerPtr[0];
                var count = frames * 2;
                if (available < HeaderLength + count)
                {
                    return;
                }
                var flags = (int)headerPtr[1];
                var rate = (int)headerPtr[2];
                var session = (int)headerPtr[3];
                fifo.Advance(HeaderLength);

                if (rate <= 0 || available > BacklogLimit * rate * 2)
                {
                    fifo.Advance(count);
                    if (_droppedFrames < MaxDroppedFrames)
                    {
                        Interlocked.Exchange(ref _droppedFrames, _droppedFrames + frames);
                    }
                    continue;
                }

                if (_workBuffer == null || _workBuffer.Length < count)
                {
                    if (_workBuffer != null)
                    {
                        _workBuffer.Dispose();
                    }
                    _workBuffer = UnsafeBuffer.Create(count, sizeof(float));
                }
                var workPtr = (float*)_workBuffer;
                fifo.Read(workPtr, count);

                HandleBuffer(workPtr, frames, flags, rate, session);
            }
        }

        private void HandleBuffer(float* audio, int frames, int flags, int rate, int session)
        {
            if (session != _workerSession)
            {
                if (session != _session || !_sessionActive)
                {
                    return;
                }
                EndSession();
                BeginSession(session);
            }
            else if (!_workerSessionOpen)
            {
                return;
            }

            _audioRate = rate;

            var squelchOpen = (flags & FlagSquelchOpen) != 0;
            var squelchApplies = _autoPause && (flags & FlagSquelchActive) != 0;
            var hangFrames = (long)(_hangTime * rate);

            if (_manualPause)
            {
                _workerHang = 0;
                _status = (int)RecorderStatus.Paused;
            }
            else if (!squelchApplies || squelchOpen)
            {
                _workerHang = hangFrames;
                _status = (int)RecorderStatus.Recording;
                WriteAudio(audio, frames, rate);
            }
            else if (_workerHang > 0)
            {
                var count = _workerHang < frames ? (int)_workerHang : frames;
                WriteAudio(audio, count, rate);
                if (_workerHang > frames)
                {
                    _workerHang -= frames;
                    _status = (int)RecorderStatus.HangTime;
                }
                else
                {
                    _workerHang = 0;
                    _status = (int)RecorderStatus.Waiting;
                    if (_newFilePerTransmission)
                    {
                        CloseFile();
                    }
                }
            }
            else
            {
                _status = (int)RecorderStatus.Waiting;
            }

            Interlocked.Exchange(ref _hangRemaining, _workerHang);
        }

        private void WriteAudio(float* audio, int frames, int rate)
        {
            if (!_workerSessionOpen)
            {
                return;
            }

            try
            {
                if (_writer.IsOpen && (rate != _fileRate || (_newFileOnFrequencyChange && Interlocked.Read(ref _frequency) != _fileFrequency)))
                {
                    CloseFile();
                }
                if (_writer.IsOpen && _writer.DataBytes + (long)frames * _writer.BlockAlign > WavFileWriter.MaxDataBytes)
                {
                    CloseFile();
                }
                if (!_writer.IsOpen && !OpenFile(rate))
                {
                    return;
                }

                _writer.Write(audio, frames);
                Interlocked.Exchange(ref _fileFrames, _writer.Frames);
                Interlocked.Exchange(ref _fileBytes, _writer.FileBytes);

                var now = Environment.TickCount64;
                if (now - _lastHeaderUpdate >= HeaderUpdatePeriod)
                {
                    _lastHeaderUpdate = now;
                    _writer.UpdateHeader();
                    var available = DiskSpace.GetAvailableBytes(_folder);
                    Interlocked.Exchange(ref _availableBytes, available);
                    if (available >= 0 && available < MinimumFreeSpace)
                    {
                        FailSession("Disk almost full (" + (available / 1048576).ToString() + " MB free)");
                    }
                }
            }
            catch (IOException ex)
            {
                FailSession(ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                FailSession(ex.Message);
            }
            catch (ArgumentException ex)
            {
                FailSession(ex.Message);
            }
            catch (NotSupportedException ex)
            {
                FailSession(ex.Message);
            }
        }

        private bool OpenFile(int rate)
        {
            if (!_workerSessionOpen)
            {
                return false;
            }

            var folder = _folder;
            Directory.CreateDirectory(folder);

            var available = DiskSpace.GetAvailableBytes(folder);
            Interlocked.Exchange(ref _availableBytes, available);
            if (available >= 0 && available < MinimumFreeSpace)
            {
                FailSession("Disk almost full (" + (available / 1048576).ToString() + " MB free)");
                return false;
            }

            var frequency = Interlocked.Read(ref _frequency);
            var time = DateTime.UtcNow;
            for (var attempt = 0; attempt < MaxNameAttempts; attempt++)
            {
                var fileName = RecordingFileName.Make(folder, time, frequency);
                if (!File.Exists(fileName))
                {
                    _writer.Open(fileName, rate, _channels, _bitsPerSample);
                    _fileRate = rate;
                    _fileFrequency = frequency;
                    _lastHeaderUpdate = Environment.TickCount64;
                    _fileDiscarded = false;
                    _fileName = fileName;
                    Interlocked.Exchange(ref _fileFrames, 0);
                    Interlocked.Exchange(ref _fileBytes, _writer.FileBytes);
                    return true;
                }
                time = time.AddSeconds(1);
            }

            FailSession("No free file name in " + folder);
            return false;
        }

        // Finalizes the open file; a file whose audio is shorter than MinimumLength is deleted.
        private void CloseFile()
        {
            if (!_writer.IsOpen)
            {
                return;
            }

            var fileName = _writer.FileName;
            var frames = _writer.Frames;
            try
            {
                _writer.Close();
                if (frames < _minimumLength * _fileRate)
                {
                    File.Delete(fileName);
                    _fileDiscarded = true;
                }
            }
            catch (IOException ex)
            {
                FailSession(ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                FailSession(ex.Message);
            }
        }

        // Ends the session after an I/O failure: the file is finalized and kept, the UI stops the session.
        private void FailSession(string message)
        {
            _error = message;
            _failedSession = _workerSession;
            _workerSessionOpen = false;
            _status = (int)RecorderStatus.Idle;
            if (_writer.IsOpen)
            {
                try
                {
                    _writer.Close();
                }
                catch (IOException ex)
                {
                    _error = message + " / " + ex.Message;
                }
                catch (UnauthorizedAccessException ex)
                {
                    _error = message + " / " + ex.Message;
                }
            }
        }

        private void BeginSession(int session)
        {
            _workerSession = session;
            _workerSessionOpen = true;
            _workerHang = 0;
            _status = (int)RecorderStatus.Idle;
            _fileName = null;
            _fileDiscarded = false;
            Interlocked.Exchange(ref _fileFrames, 0);
            Interlocked.Exchange(ref _fileBytes, 0);
            Interlocked.Exchange(ref _hangRemaining, 0);
            Interlocked.Exchange(ref _droppedFrames, 0);
        }

        private void EndSession()
        {
            if (_workerSessionOpen)
            {
                CloseFile();
                _workerSessionOpen = false;
            }
            _status = (int)RecorderStatus.Idle;
        }

        public void Dispose()
        {
            Enabled = false;
            _writer.Dispose();
            if (_workBuffer != null)
            {
                _workBuffer.Dispose();
                _workBuffer = null;
            }
            if (_headerBuffer != null)
            {
                _headerBuffer.Dispose();
                _headerBuffer = null;
            }
            if (_workerHeaderBuffer != null)
            {
                _workerHeaderBuffer.Dispose();
                _workerHeaderBuffer = null;
            }
            _wakeEvent.Dispose();
        }
    }
}
