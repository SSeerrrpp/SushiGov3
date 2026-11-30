using System;
using System.Collections.Specialized;
using System.ServiceModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using log4net;
using SushiGo.Client.ServiceAccess;
using SushiGo.Client.SushiGoServer;

namespace SushiGo.Client.Views.Shared
{
    public partial class ChatView : UserControl
    {
        private static readonly ILog logger = LogManager.GetLogger(typeof(ChatView));

        private const int MaxMessageLength = 150;

        private RoomServiceCallback callback;

        public ChatView()
        {
            InitializeComponent();
            MessageInput.MaxLength = MaxMessageLength;
        }

        private void ChatView_Loaded(object sender, RoutedEventArgs e)
        {
            callback = RoomConnectionStore.Callback;

            if (callback != null)
            {
                MessagesItemsControl.ItemsSource = callback.ChatEntries;
                callback.ChatEntries.CollectionChanged += ChatEntries_CollectionChanged;
            }
        }

        private void ChatView_Unloaded(object sender, RoutedEventArgs e)
        {
            if (callback != null)
            {
                callback.ChatEntries.CollectionChanged -= ChatEntries_CollectionChanged;
            }
        }

        private void ChatToggleButton_Click(object sender, RoutedEventArgs e)
        {
            bool isOpening = ChatPanel.Visibility != Visibility.Visible;
            ChatPanel.Visibility = isOpening ? Visibility.Visible : Visibility.Collapsed;
            UnreadIndicator.Visibility = Visibility.Collapsed;

            if (isOpening)
            {
                MessagesScrollViewer.ScrollToEnd();
                MessageInput.Focus();
            }
        }

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            SendMessage();
        }

        private void MessageInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                SendMessage();
            }
        }

        private void ChatEntries_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            MessagesScrollViewer.ScrollToEnd();

            if (ChatPanel.Visibility != Visibility.Visible)
            {
                UnreadIndicator.Visibility = Visibility.Visible;
            }
        }

        private void SendMessage()
        {
            RoomServiceClient client = RoomConnectionStore.Client;
            string message = MessageInput.Text.Trim();

            if (client != null && message.Length > 0)
            {
                try
                {
                    client.SendChatMessage(message);
                    MessageInput.Clear();
                }
                catch (Exception ex) when (ex is CommunicationException || ex is TimeoutException)
                {
                    logger.Error("Could not send a chat message", ex);
                }
            }
        }
    }
}