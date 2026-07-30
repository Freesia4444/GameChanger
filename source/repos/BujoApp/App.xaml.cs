using System.Windows;
using BujoApp.Services;

namespace BujoApp
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            DataService.Load();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            base.OnExit(e);
            DataService.Save();
        }
    }
}