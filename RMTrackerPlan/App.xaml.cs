using System.Configuration;
using System.Data;
using System.Windows;
using AnyCAD.Foundation;
namespace RMTrackerPlan
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            GlobalInstance.Initialize();
        }

        private void Application_Exit(object sender, ExitEventArgs e)
        {
            GlobalInstance.Destroy();
        }
    }

}
