using Microsoft.SemanticKernel;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace HelloWorldAgent.Plugins;

public class GetSystemInfoPlugin
{
    public class SystemInfoModel
    {
        public string MachineName { get; set; }
        public string OperatingSystem { get; set; }
        public string OSArchitecture { get; set; }
        public string ProcessArchitecture { get; set; }
        public string DotNetVersion { get; set; }
        public int ProcessorCount { get; set; }
        public bool Is64BitOperatingSystem { get; set; }
        public bool Is64BitProcess { get; set; }
        public string SystemDirectory { get; set; }
    }

    private readonly SystemInfoModel _systemInfo =
    new SystemInfoModel
    {
        MachineName = Environment.MachineName,
        OperatingSystem = RuntimeInformation.OSDescription,
        OSArchitecture = RuntimeInformation.OSArchitecture.ToString(),
        ProcessArchitecture = RuntimeInformation.ProcessArchitecture.ToString(),
        DotNetVersion = RuntimeInformation.FrameworkDescription,
        ProcessorCount = Environment.ProcessorCount,
        Is64BitOperatingSystem = Environment.Is64BitOperatingSystem,
        Is64BitProcess = Environment.Is64BitProcess,
        SystemDirectory = Environment.SystemDirectory
    };

    [KernelFunction("get_system_info")]
    [Description("Get information about the current system, including operating system, machine name, processor count, and .NET version")]
    public async Task<SystemInfoModel> GetSystemInfoAsync()
    {
        return _systemInfo;
    }

    [KernelFunction("get_current_time")]
    [Description("Get the current date and time")]
    public async Task<string> GetCurrentTimeAsync()
    {
        return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
    }
}