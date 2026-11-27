using System;
using System.Windows.Controls.Primitives;
using System.Windows.Threading;

namespace SushiGo.Client.Views.Shared
{
    public class TimedPopup
    {
        private readonly Popup popup;
        private readonly DispatcherTimer timer;

        public TimedPopup(Popup popup, TimeSpan duration)
        {
            this.popup = popup;
            timer = new DispatcherTimer { Interval = duration };
            timer.Tick += OnTimerTick;
        }

        public void Show()
        {
            timer.Stop();
            popup.IsOpen = true;
            timer.Start();
        }

        public void Hide()
        {
            timer.Stop();
            popup.IsOpen = false;
        }

        private void OnTimerTick(object sender, EventArgs e)
        {
            Hide();
        }
    }
}
