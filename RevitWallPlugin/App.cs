using Autodesk.Revit.UI;
using System.IO;

namespace RevitWallPlugin
{
    public class App : IExternalApplication
    {
        public static ExternalEvent ExEvent;
        public static WallEventHandler Handler;

        private FileSystemWatcher watcher;

        public Result OnStartup(UIControlledApplication app)
        {
            Handler = new WallEventHandler();

            ExEvent = ExternalEvent.Create(Handler);

            watcher = new FileSystemWatcher();

            watcher.Path = @"C:\MCP";
            watcher.Filter = "wall.json";

            watcher.Changed += OnJsonChanged;

            watcher.EnableRaisingEvents = true;

            return Result.Succeeded;
        }

        private void OnJsonChanged(object sender, FileSystemEventArgs e)
        {
            ExEvent.Raise();
        }

        public Result OnShutdown(UIControlledApplication app)
        {
            watcher.Dispose();

            return Result.Succeeded;
        }
    }
}