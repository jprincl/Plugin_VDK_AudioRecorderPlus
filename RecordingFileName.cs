using System;
using System.IO;

namespace SDRSharp.AudioRecorderPlus
{
    public static class RecordingFileName
    {
        // Same name as the built-in recorder (SimpleAudioRecorder, RecordingPanel.MakeFileName, AF):
        // SDRSharp_{yyyyMMdd}_{HHmmssZ}_{max(Frequency, 0)}Hz_AF.wav, time in UTC, formatted with the current culture.
        public static string Make(string folder, DateTime utcTime, long frequency)
        {
            var date = utcTime.ToString("yyyyMMdd");
            var time = utcTime.ToString("HHmmssZ");
            return Path.Combine(folder, "SDRSharp_" + date + "_" + time + "_" + Math.Max(frequency, 0L).ToString() + "Hz_AF.wav");
        }
    }
}
