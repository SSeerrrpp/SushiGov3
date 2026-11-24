using System;
using System.IO;
using System.Windows;
using System.Windows.Threading;
using log4net;
using log4net.Config;
using SushiGo.Client.Properties;

namespace SushiGo.Client
{
    public partial class App : Application
    {
        private static readonly ILog logger = LogManager.GetLogger(typeof(App));

        protected override void OnStartup(StartupEventArgs e)
        {
            string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "log4net.config");
            XmlConfigurator.Configure(new FileInfo(configPath));
            DispatcherUnhandledException += App_DispatcherUnhandledException;
            base.OnStartup(e);
            logger.Info("Client started");
        }

        protected override void OnExit(ExitEventArgs e)
        {
            logger.Info("Client stopped");
            LogManager.Shutdown();
            base.OnExit(e);
        }

        private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            logger.Error("Unhandled exception in the client", e.Exception);
            MessageBox.Show(Strings.UnexpectedErrorMessage);
            e.Handled = true;
        }
    }
}
