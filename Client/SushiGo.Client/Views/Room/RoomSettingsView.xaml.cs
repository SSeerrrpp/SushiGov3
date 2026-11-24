using System;
using System.Windows;
using System.Windows.Controls;
using SushiGo.Client.Properties;

namespace SushiGo.Client.Views.Room
{
    public partial class RoomSettingsView : UserControl
    {
        private const int MinimumRounds = 1;

        private const int MaximumRounds = 3;

        private const int RoundsStep = 1;

        private const int MinimumTurnTimeSeconds = 5;

        private const int MaximumTurnTimeSeconds = 60;

        private const int TurnTimeStepSeconds = 5;

        public RoomSettingsView()
        {
            InitializeComponent();
            ConfigureSlider(RoundsSlider, MinimumRounds, MaximumRounds, RoundsStep);
            ConfigureSlider(TurnTimeSlider, MinimumTurnTimeSeconds, MaximumTurnTimeSeconds, TurnTimeStepSeconds);
        }

        public event EventHandler Saved;

        public event EventHandler Cancelled;

        public int SelectedRounds => (int)RoundsSlider.Value;

        public int SelectedTurnTimeSeconds => (int)TurnTimeSlider.Value;

        public void Activate(int rounds, int turnTimeSeconds)
        {
            RoundsSlider.Value = Clamp(rounds, MinimumRounds, MaximumRounds);
            TurnTimeSlider.Value = Clamp(turnTimeSeconds, MinimumTurnTimeSeconds, MaximumTurnTimeSeconds);
            ShowRoundsValue();
            ShowTurnTimeValue();
            SaveSettingsButton.IsDefault = true;
            CancelSettingsButton.IsCancel = true;
            RoundsSlider.Focus();
        }

        public void Deactivate()
        {
            SaveSettingsButton.IsDefault = false;
            CancelSettingsButton.IsCancel = false;
        }

        private void RoundsSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            ShowRoundsValue();
        }

        private void TurnTimeSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            ShowTurnTimeValue();
        }

        private void SaveSettingsButton_Click(object sender, RoutedEventArgs e)
        {
            Saved?.Invoke(this, EventArgs.Empty);
        }

        private void CancelSettingsButton_Click(object sender, RoutedEventArgs e)
        {
            Cancelled?.Invoke(this, EventArgs.Empty);
        }

        private void ShowRoundsValue()
        {
            if (RoundsValueText != null)
            {
                RoundsValueText.Text = SelectedRounds.ToString();
            }
        }

        private void ShowTurnTimeValue()
        {
            if (TurnTimeValueText != null)
            {
                TurnTimeValueText.Text = string.Format(Strings.SecondsValueText, SelectedTurnTimeSeconds);
            }
        }

        private static void ConfigureSlider(Slider slider, int minimum, int maximum, int step)
        {
            slider.Minimum = minimum;
            slider.Maximum = maximum;
            slider.TickFrequency = step;
            slider.SmallChange = step;
            slider.LargeChange = step;
        }

        private static int Clamp(int value, int minimum, int maximum)
        {
            return Math.Max(minimum, Math.Min(maximum, value));
        }
    }
}
