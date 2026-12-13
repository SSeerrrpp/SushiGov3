using System;
using System.ComponentModel;
using System.ServiceModel;
using System.Windows;
using log4net;
using SushiGo.Client.ServiceAccess;
using SushiGo.Client.SushiGoServer;
using SushiGo.Client.Views.Authentication;
using SushiGo.Client.Views.Shared;

namespace SushiGo.Client.Views
{
    public partial class MainWindow : Window
    {
        private static readonly ILog logger = LogManager.GetLogger(typeof(MainWindow));

        public MainWindow()
        {
            InitializeComponent();
            ViewNavigator.Show(new StartMenuView());
        }

        private void MainWindow_Closing(object sender, CancelEventArgs e)
        {
            RoomConnectionStore.Leave();
            LogOut();
        }

        private static void LogOut()
        {
            if (SessionStore.SessionToken != Guid.Empty)
            {
                AccountServiceClient client = new AccountServiceClient();

                try
                {
                    client.LogOut(SessionStore.SessionToken);
                }
                catch (Exception ex) when (ex is CommunicationException || ex is TimeoutException)
                {
                    logger.Error("Could not log out while closing the window", ex);
                }
                finally
                {
                    ServiceClientCloser.Close(client);
                }
            }
        }
    }
}
