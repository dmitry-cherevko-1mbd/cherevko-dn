using System;
using System.Windows;
using System.Windows.Threading;

namespace SimpleWpfAppCherevko
{
    public partial class MainWindowCherevko : Window
    {
        private readonly DispatcherTimer progressTimerCherevko = new DispatcherTimer();

        public MainWindowCherevko()
        {
            InitializeComponent();
            progressTimerCherevko.Interval = TimeSpan.FromMilliseconds(120);
            progressTimerCherevko.Tick += AdvanceCheckCherevko;
            Closed += (sender, args) => progressTimerCherevko.Stop();
        }

        private void StartCheckCherevko(object sender, RoutedEventArgs args)
        {
            progressBarCherevko.Value = 0;
            buttonACherevko.IsEnabled = false;
            readyCherevko.IsChecked = false;
            readyCherevko.IsEnabled = false;
            statusCherevko.Text = "Сбор метрик узла…";
            progressTimerCherevko.Start();
        }

        private void AdvanceCheckCherevko(object sender, EventArgs args)
        {
            progressBarCherevko.Value += 200;
            if (progressBarCherevko.Value < progressBarCherevko.Maximum) return;
            progressTimerCherevko.Stop();
            statusCherevko.Text = "Снимок готов к анализу";
            readyCherevko.IsEnabled = true;
            buttonACherevko.IsEnabled = true;
        }
    }
}
