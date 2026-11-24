using System;
using System.IO;
using System.ServiceModel;
using log4net;
using log4net.Config;
using SushiGo.Services;

namespace SushiGo.Host
{
    public static class Program
    {
        private static readonly ILog logger = LogManager.GetLogger(typeof(Program));

        public static void Main()
        {
            string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "log4net.config");
            XmlConfigurator.Configure(new FileInfo(configPath));
            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;

            using (ServiceHost host = new ServiceHost(typeof(SushiGoService)))
            {
                host.Open();
                logger.Info("Server started");
                Console.WriteLine("SushiGo server running. Press Enter to stop.");
                Console.ReadLine();
            }

            logger.Info("Server stopped");
            LogManager.Shutdown();
        }

        private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            logger.Fatal("Unhandled exception in the server", e.ExceptionObject as Exception);
        }
    }
}