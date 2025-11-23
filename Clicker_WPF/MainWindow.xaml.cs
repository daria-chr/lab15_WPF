using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace Clicker_WPF_
{
    public partial class MainWindow : Window
    {
        private int counter = 0;
       
        public MainWindow()
        {
            InitializeComponent();
            UpdateCounterText();
            
        }
        private void UpdateCounterText()
        {
            CounterText.Text = $"Счетчик: {counter}";
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            counter++;
            UpdateCounterText();
        }
        private void Button_Reset(object sender, RoutedEventArgs e)
        {
            counter = 0;
            UpdateCounterText();
        }
        
    }
}