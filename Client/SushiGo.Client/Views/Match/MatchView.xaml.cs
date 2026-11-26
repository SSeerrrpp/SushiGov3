using System;
using System.Globalization;
using System.ServiceModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using SushiGo.Client.Properties;
using SushiGo.Client.ServiceAccess;
using SushiGo.Client.SushiGoServer;
using SushiGo.Client.Views.MainMenu;
using SushiGo.Client.Views.Shared;

namespace SushiGo.Client.Views.Match
{
    public partial class MatchView : UserControl
    {
        private const int CountdownStepSeconds = 1;

        private readonly MatchBoard board;

        private readonly DispatcherTimer countdownTimer;

        private int secondsLeft;

        public MatchView(MatchSetup setup)
        {
            InitializeComponent();
            board = new MatchBoard(setup);
            countdownTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(CountdownStepSeconds) };
            countdownTimer.Tick += OnCountdownTimerTick;
            RoundText.Text = board.CreateSettingsText();
            MatchNoticeMessage.Text = Strings.WaitingForPlayersText;
            ShowSeats();
            SubscribeToMatchEvents();
        }

        private async void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            await SendToMatchAsync(client => client.ReportMatchScreenReadyAsync());
        }

        private async void HandCardButton_Click(object sender, RoutedEventArgs e)
        {
            if (!(sender is Button button) || !(button.Tag is string cardRoot))
            {
                return;
            }

            if (board.IsSelected(cardRoot))
            {
                board.ClearSelection();
                ShowHand();
                await SendToMatchAsync(client => client.ClearSelectionAsync());
            }
            else
            {
                board.Select(cardRoot);
                ShowHand();
                await SendToMatchAsync(client => client.SelectCardAsync(cardRoot));
            }
        }

        private void BackToMenuButton_Click(object sender, RoutedEventArgs e)
        {
            LeaveMatch();
        }

        private void SubscribeToMatchEvents()
        {
            RoomServiceCallback callback = RoomConnectionStore.Callback;

            if (callback != null)
            {
                callback.TurnStarted += OnTurnStarted;
                callback.PlayerReadyChanged += OnPlayerReadyChanged;
                callback.CardsRevealed += OnCardsRevealed;
                callback.RoundScored += OnRoundScored;
                callback.MatchEnded += OnMatchEnded;
                callback.PlayerAway += OnPlayerAway;
                callback.MatchCancelled += OnMatchCancelled;
            }

            RoomConnectionStore.ConnectionLost += OnConnectionLost;
        }

        private void UnsubscribeFromMatchEvents()
        {
            RoomServiceCallback callback = RoomConnectionStore.Callback;

            if (callback != null)
            {
                callback.TurnStarted -= OnTurnStarted;
                callback.PlayerReadyChanged -= OnPlayerReadyChanged;
                callback.CardsRevealed -= OnCardsRevealed;
                callback.RoundScored -= OnRoundScored;
                callback.MatchEnded -= OnMatchEnded;
                callback.PlayerAway -= OnPlayerAway;
                callback.MatchCancelled -= OnMatchCancelled;
            }

            RoomConnectionStore.ConnectionLost -= OnConnectionLost;
        }

        private void OnTurnStarted(TurnState turn)
        {
            board.StartTurn(turn);
            RoundText.Text = board.CreateRoundText();
            MatchNoticeMessage.Text = turn.IsLastCard ? Strings.LastCardText : string.Empty;
            HandItemsControl.IsEnabled = !turn.IsLastCard;
            StartCountdown(turn.SecondsLeft);
            ShowHand();
            ShowSeats();
        }

        private void OnPlayerReadyChanged(string username, bool isReady)
        {
            board.SetReady(username, isReady);
            ShowSeats();
        }

        private void OnCardsRevealed(RevealedCard[] cards)
        {
            board.RevealCards(cards);
            ShowSeats();
        }

        private void OnRoundScored(RoundResult result)
        {
            board.ApplyRoundScores(result);
            RoundScoresItemsControl.ItemsSource = MatchBoard.CreateRoundScoreLines(result);
            ShowSeats();
        }

        private void OnMatchEnded(MatchResult result)
        {
            countdownTimer.Stop();
            UnsubscribeFromMatchEvents();
            HandItemsControl.ItemsSource = null;
            ResultsItemsControl.ItemsSource = MatchBoard.CreateResultLines(result);
            ResultsOverlay.Visibility = Visibility.Visible;
        }

        private void OnPlayerAway(string username)
        {
            board.MarkAway(username);
            ShowSeats();
        }

        private void OnMatchCancelled()
        {
            MessageBox.Show(Strings.MatchCancelledMessage);
            LeaveMatch();
        }

        private void OnConnectionLost(object sender, EventArgs e)
        {
            Application.Current.Dispatcher.Invoke(ShowConnectionLost);
        }

        private void ShowConnectionLost()
        {
            countdownTimer.Stop();
            UnsubscribeFromMatchEvents();
            RoomConnectionStore.Close();
            MessageBox.Show(Strings.ServerConnectionErrorMessage);
            ViewNavigator.Show(new MainMenuView());
        }

        private void OnCountdownTimerTick(object sender, EventArgs e)
        {
            secondsLeft = Math.Max(0, secondsLeft - CountdownStepSeconds);
            ShowCountdown();

            if (secondsLeft == 0)
            {
                countdownTimer.Stop();
            }
        }

        private void StartCountdown(int seconds)
        {
            countdownTimer.Stop();
            secondsLeft = seconds;
            ShowCountdown();
            countdownTimer.Start();
        }

        private void ShowCountdown()
        {
            CountdownText.Text = secondsLeft.ToString(CultureInfo.CurrentCulture);
        }

        private void ShowSeats()
        {
            SeatsItemsControl.ItemsSource = null;
            SeatsItemsControl.ItemsSource = board.Seats;
        }

        private void ShowHand()
        {
            HandItemsControl.ItemsSource = board.CreateHandCards();
        }

        private void LeaveMatch()
        {
            countdownTimer.Stop();
            UnsubscribeFromMatchEvents();
            RoomConnectionStore.Leave();
            ViewNavigator.Show(new MainMenuView());
        }

        private static async Task SendToMatchAsync(Func<RoomServiceClient, Task> send)
        {
            RoomServiceClient client = RoomConnectionStore.Client;

            if (client == null)
            {
                return;
            }

            try
            {
                await send(client);
            }
            catch (Exception ex) when (ex is CommunicationException || ex is TimeoutException)
            {
                // TODO: Log that the match action could not reach the server (Phase A4).
            }
        }
    }
}
