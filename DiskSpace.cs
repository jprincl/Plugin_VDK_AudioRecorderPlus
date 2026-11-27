using System.Runtime.InteropServices;

namespace SDRSharp.AudioRecorderPlus
{
    public static partial class DiskSpace
    {
        // Bytes available to this user on the volume that holds the folder (local or UNC), -1 when unknown.
        public static long GetAvailableBytes(string folder)
        {
            ulong available;
            ulong total;
            ulong totalFree;
            if (GetDiskFreeSpaceExW(folder, out available, out total, out totalFree))
            {
                return (long)available;
            }
            return -1;
        }

        #region Native Methods

        /// <summary>
        /// kernel32 GetDiskFreeSpaceExW: free space of the volume holding the directory.
        /// </summary>
        [LibraryImport("kernel32.dll", StringMarshalling = StringMarshalling.Utf16)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static partial bool GetDiskFreeSpaceExW(string directoryName, out ulong freeBytesAvailable, out ulong totalNumberOfBytes, out ulong totalNumberOfFreeBytes);

        #endregion
    }
}
