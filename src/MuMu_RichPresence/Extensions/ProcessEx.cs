using System.Diagnostics;
using System.Management;

namespace Dawn.MuMu.RichPresence.Extensions;

public static class ProcessEx
{
    extension(Process proc)
    {
        // I absolutely despise WMI with a passion
        // But differentiating between x86 and x64 processes is TODO
        public string? GetCommandLine()
        {
            string? cmdLine = null;
            using var searcher = new ManagementObjectSearcher($"SELECT CommandLine FROM Win32_Process WHERE ProcessId = {proc.Id}");

            foreach (var mProc in searcher.Get())
                cmdLine = mProc["CommandLine"]?.ToString();

            return cmdLine;
        }
    }
}
