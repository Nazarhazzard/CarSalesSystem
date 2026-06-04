using System.Configuration;
using System.Data;
using System.Windows;
using CarSalesSystem.Services;

namespace CarSalesSystem
{
    public partial class App : Application
    {
        protected override void OnStartup(
            StartupEventArgs e)
        {
            base.OnStartup(e);

            ThemeService.LoadSavedTheme();
        }
    }
}