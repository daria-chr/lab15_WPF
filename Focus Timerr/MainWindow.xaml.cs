using System.DirectoryServices.ActiveDirectory;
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
using System.Windows.Threading;

namespace Focus_Timerr
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer = new DispatcherTimer();
        private TimeSpan remain;
        public MainWindow()
        {
            InitializeComponent();
            remain = TimeSpan.FromMinutes(25);
            Timer.Text = remain.ToString(@"mm\:ss");
            InitializeTimer();
        }
        private void InitializeTimer()
        {
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            if (remain > TimeSpan.Zero)
            {
                remain = remain.Subtract(TimeSpan.FromSeconds(1));
                Timer.Text = remain.ToString(@"mm\:ss");
            }
            else
            {
                timer.Stop();
                MessageBox.Show("Время вышло.");
            }
        }
        private int Combob()
        {
            var item = Combo.SelectedItem as ComboBoxItem;
            if (item.Content is string i)
            {
                return int.Parse(i.Replace(" мин", ""));
            }
            return 25;

        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            int n = Combob();
            remain = TimeSpan.FromMinutes(n);
            Timer.Text = remain.ToString(@"mm\:ss");
            timer.Start();
        }
        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            timer.Stop();
            int n = Combob();
            remain = TimeSpan.FromMinutes(n);
            Timer.Text = remain.ToString(@"mm\:ss");
        }
    }
}