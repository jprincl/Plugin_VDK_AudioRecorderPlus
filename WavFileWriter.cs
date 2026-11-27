using System.IO;

namespace SDRSharp.AudioRecorderPlus
{
    public sealed unsafe class WavFileWriter : IAudioFileWriter
    {
        public const long MaxDataBytes = 4294967256; // bytes: RIFF size (uint32) = 36 + data, rounded down to a 4-byte block

        private const int HeaderLength = 44; // bytes: RIFF, fmt (16 bytes, PCM) and data chunk headers
        private const int RiffSizeOffset = 4;
        private const int DataSizeOffset = 40;
        private const int StreamBufferSize = 65536; // bytes

        private readonly byte[] _header = new byte[HeaderLength];
        private byte[] _bytes;
        private FileStream _stream;
        private string _fileName;
        private int _channels;
        private int _bitsPerSample;
        private int _blockAlign;
        private long _frames;
        private long _dataBytes;

        public bool IsOpen => _stream != null;

        public string FileName => _fileName;

        public int BlockAlign => _blockAlign;

        public long Frames => _frames;

        public long DataBytes => _dataBytes;

        public long FileBytes => HeaderLength + _dataBytes;

        public void Open(string fileName, int sampleRate, int channels, int bitsPerSample)
        {
            if (_stream != null)
            {
                Close();
            }

            _channels = channels;
            _bitsPerSample = bitsPerSample;
            _blockAlign = channels * bitsPerSample / 8;
            _frames = 0;
            _dataBytes = 0;
            _fileName = fileName;

            PutTag(0, "RIFF");
            PutUInt32(RiffSizeOffset, HeaderLength - 8);
            PutTag(8, "WAVE");
            PutTag(12, "fmt ");
            PutUInt32(16, 16);
            PutUInt16(20, 1); // WAVE_FORMAT_PCM
            PutUInt16(22, channels);
            PutUInt32(24, (uint)sampleRate);
            PutUInt32(28, (uint)(sampleRate * _blockAlign));
            PutUInt16(32, _blockAlign);
            PutUInt16(34, bitsPerSample);
            PutTag(36, "data");
            PutUInt32(DataSizeOffset, 0);

            _stream = new FileStream(fileName, FileMode.CreateNew, FileAccess.Write, FileShare.Read, StreamBufferSize);
            _stream.Write(_header, 0, HeaderLength);
            _stream.Flush();
        }

        public void Write(float* stereo, int frames)
        {
            var byteCount = frames * _blockAlign;
            if (_bytes == null || _bytes.Length < byteCount)
            {
                _bytes = new byte[byteCount];
            }

            fixed (byte* bytesPtr = _bytes)
            {
                if (_bitsPerSample == 16)
                {
                    var output = (short*)bytesPtr;
                    if (_channels == 2)
                    {
                        var count = frames * 2;
                        for (var i = 0; i < count; i++)
                        {
                            output[i] = (short)(Clamp(stereo[i]) * 32767.5f);
                        }
                    }
                    else
                    {
                        for (var i = 0; i < frames; i++)
                        {
                            output[i] = (short)(Clamp((stereo[2 * i] + stereo[2 * i + 1]) * 0.5f) * 32767.5f);
                        }
                    }
                }
                else
                {
                    if (_channels == 2)
                    {
                        var count = frames * 2;
                        for (var i = 0; i < count; i++)
                        {
                            bytesPtr[i] = (byte)((Clamp(stereo[i]) + 1.0f) * 127.5f);
                        }
                    }
                    else
                    {
                        for (var i = 0; i < frames; i++)
                        {
                            bytesPtr[i] = (byte)((Clamp((stereo[2 * i] + stereo[2 * i + 1]) * 0.5f) + 1.0f) * 127.5f);
                        }
                    }
                }
            }

            _stream.Write(_bytes, 0, byteCount);
            _frames += frames;
            _dataBytes += byteCount;
        }

        public void UpdateHeader()
        {
            WriteSizes(0);
            _stream.Flush();
        }

        public void Close()
        {
            if (_stream == null)
            {
                return;
            }
            try
            {
                var pad = (int)(_dataBytes & 1);
                if (pad != 0)
                {
                    _stream.WriteByte(0); // RIFF chunks are word aligned
                }
                WriteSizes(pad);
                _stream.Flush();
            }
            finally
            {
                var stream = _stream;
                _stream = null;
                stream.Dispose();
            }
        }

        public void Dispose()
        {
            if (_stream != null)
            {
                Close();
            }
        }

        private void WriteSizes(int pad)
        {
            PutUInt32(RiffSizeOffset, (uint)(HeaderLength - 8 + _dataBytes + pad));
            PutUInt32(DataSizeOffset, (uint)_dataBytes);
            _stream.Seek(RiffSizeOffset, SeekOrigin.Begin);
            _stream.Write(_header, RiffSizeOffset, 4);
            _stream.Seek(DataSizeOffset, SeekOrigin.Begin);
            _stream.Write(_header, DataSizeOffset, 4);
            _stream.Seek(0, SeekOrigin.End);
        }

        private static float Clamp(float x)
        {
            if (x > 1.0f)
            {
                return 1.0f;
            }
            if (x < -1.0f)
            {
                return -1.0f;
            }
            return x;
        }

        private void PutTag(int offset, string tag)
        {
            for (var i = 0; i < 4; i++)
            {
                _header[offset + i] = (byte)tag[i];
            }
        }

        private void PutUInt16(int offset, int value)
        {
            _header[offset] = (byte)value;
            _header[offset + 1] = (byte)(value >> 8);
        }

        private void PutUInt32(int offset, uint value)
        {
            _header[offset] = (byte)value;
            _header[offset + 1] = (byte)(value >> 8);
            _header[offset + 2] = (byte)(value >> 16);
            _header[offset + 3] = (byte)(value >> 24);
        }
    }
}
