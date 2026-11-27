using System;

namespace SDRSharp.AudioRecorderPlus
{
    public unsafe interface IAudioFileWriter : IDisposable
    {
        bool IsOpen { get; }

        string FileName { get; }

        int BlockAlign { get; }

        long Frames { get; }

        long DataBytes { get; }

        long FileBytes { get; }

        void Open(string fileName, int sampleRate, int channels, int bitsPerSample);

        // stereo: interleaved L, R floats, full scale +/-1, at least frames * 2 elements
        void Write(float* stereo, int frames);

        void UpdateHeader();

        void Close();
    }
}
