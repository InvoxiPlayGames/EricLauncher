using System.Diagnostics;

namespace EricLauncher
{
    public interface ICompatibilityLayer
    {
        public void SetupStartInfo(ProcessStartInfo info);
    }

    public class WineCompatibilityLayer : ICompatibilityLayer
    {
        internal string WineExec;
        internal string? WinePrefix;

        public WineCompatibilityLayer(string winePath, string? prefixPath = null)
        {
            WineExec = winePath;
            WinePrefix = prefixPath;
        }

        public void SetupStartInfo(ProcessStartInfo info)
        {
            if (WinePrefix != null)
                info.EnvironmentVariables.Add("WINEPREFIX", WinePrefix);
            info.ArgumentList.Add(info.FileName);
            info.FileName = WineExec;
        }
    }

    public class ProtonCompatibilityLayer : ICompatibilityLayer
    {
        internal string ToolPath;
        internal string GamePath;
        internal string DataPath;
        internal string WinePrefix;

        public ProtonCompatibilityLayer(string toolPath, string dataPath, string installPath)
        {
            ToolPath = toolPath;
            DataPath = dataPath;
            GamePath = installPath;
            WinePrefix = DataPath + "/pfx";
        }

        public void SetupStartInfo(ProcessStartInfo info)
        {
            // set up the environment variables proton needs
            info.EnvironmentVariables.Add("STEAM_COMPAT_CLIENT_INSTALL_PATH", ToolPath);
            info.EnvironmentVariables.Add("STEAM_COMPAT_DATA_PATH", DataPath);
            info.EnvironmentVariables.Add("STEAM_COMPAT_INSTALL_PATH", GamePath);
            info.EnvironmentVariables.Add("WINEESYNC", "1"); // eglv2 always adds regardless of config
            info.EnvironmentVariables.Add("WINEFSYNC", "1"); // ^
            info.EnvironmentVariables.Add("WINEPREFIX", WinePrefix);
            // set up the executable context
            info.ArgumentList.Add("waitforexitandrun");
            info.ArgumentList.Add(info.FileName);
            info.FileName = ToolPath + "/proton";
        }
    }
}
