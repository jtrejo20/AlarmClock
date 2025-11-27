using AlarmClock.ViewModels;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AlarmClock
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private DateTime _startTime;
        private TimeSpan _timeElapsed;
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new TimerViewModel();
        }

        private void CurrentTimeButton_Click(object sender, RoutedEventArgs e)
        {
            var currentTime = DateTime.Now;

            var hour = currentTime.Hour;
            var minute = currentTime.Minute;
            var second = currentTime.Second;

            currentTimeText.Text = $"Current Time is: {hour:D2}:{minute:D2}:{second:D2}";
        }

        private void StartTimerButton_Click(object sender, RoutedEventArgs e)
        {
            _startTime = DateTime.Now;
        }
        private void StopTimerButton_Click(object sender, RoutedEventArgs e)
        {
            var stopTime = DateTime.Now;

            _timeElapsed = _startTime - stopTime;
            timerText.Text = $"Time Elapsed: {_timeElapsed}";
        }
    }
}