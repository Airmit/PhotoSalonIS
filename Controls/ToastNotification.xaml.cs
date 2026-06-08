using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace PhotoSalonIS.Controls
{
    public enum ToastType
    {
        Success,
        Error,
        Warning,
        Info
    }

    public partial class ToastNotification : UserControl
    {
        public ToastNotification(string title, string message, ToastType type)
        {
            InitializeComponent();

            TitleText.Text = title;
            MessageText.Text = message;

            ApplyStyle(type);
        }

        private void ApplyStyle(ToastType type)
        {
            switch (type)
            {
                case ToastType.Success:
                    MainBorder.Background = new SolidColorBrush(Color.FromRgb(46, 125, 50)); // #2E7D32
                    IconText.Text = "✓";
                    IconText.Foreground = Brushes.White;
                    break;

                case ToastType.Error:
                    MainBorder.Background = new SolidColorBrush(Color.FromRgb(198, 40, 40)); // #C62828
                    IconText.Text = "✕";
                    IconText.Foreground = Brushes.White;
                    break;

                case ToastType.Warning:
                    MainBorder.Background = new SolidColorBrush(Color.FromRgb(255, 152, 0)); // #FF9800
                    IconText.Text = "⚠";
                    IconText.Foreground = Brushes.White;
                    break;

                case ToastType.Info:
                    MainBorder.Background = new SolidColorBrush(Color.FromRgb(25, 118, 210)); // #1976D2
                    IconText.Text = "ℹ";
                    IconText.Foreground = Brushes.White;
                    break;
            }
        }

        public void Show()
        {
            // Анимация появления
            var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(300));
            this.BeginAnimation(OpacityProperty, fadeIn);

            // Автоматическое скрытие через 4 секунды
            var timer = new System.Windows.Threading.DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(4)
            };
            timer.Tick += (s, e) =>
            {
                timer.Stop();
                Hide();
            };
            timer.Start();
        }

        public void Hide()
        {
            var fadeOut = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(400));
            fadeOut.Completed += (s, e) =>
            {
                var parent = this.Parent as Panel;
                parent?.Children.Remove(this);
            };
            this.BeginAnimation(OpacityProperty, fadeOut);
        }
    }
}