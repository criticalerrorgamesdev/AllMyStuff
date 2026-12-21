internal static class Product {
    internal const string Name=Build.Name, Publisher=Name, Accent="#FF83C8";
    internal const string ProcessName="allmystuff-gui";
    internal const string Description="Connect your computers, reach your files and share them across your own devices.";
    internal const string LocationTitle="Default folder for this Windows account";
    internal const string Location=@"%LOCALAPPDATA%\"+Name;
    internal const string Extra="Includes the local connection helper.";
    internal const string Notes="Setup includes the Visual C++ runtime. Windows may ask for administrator approval. Pair your devices in the app.";
    internal const string Hint="Quit "+Name+" from the system tray before installing.";
    internal const string After="Open "+Name+" from Start to pair your devices. Manage Always On in Settings.";
}
