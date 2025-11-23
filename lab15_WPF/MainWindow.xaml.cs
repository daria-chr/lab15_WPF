using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;


namespace lab15_WPF
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer=new();
        int tentPfSeconds;
        int matchesFound;


        private Random random = new Random();
        private TextBlock LastTextBlockClicked;
        private bool findingMatch=false;


        public MainWindow()
        {
            InitializeComponent();
            timer.Interval = TimeSpan.FromSeconds(.1);
            timer.Tick += Timer_Tick;
            SetUpGame();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            tentPfSeconds++;
            timerText.Text = $"{tentPfSeconds/10F:0.0s}";
            if (matchesFound == 10)
            {
                timer.Stop();
                timerText.Text += " Play again";
            }
        }

        private void SetUpGame()
        {
            List<string> animalEmoji = new
                List<string>()
            {
                "🦊","🦊",
                "🐶","🐶",
                "🐮","🐮",
                "🐻","🐻",
                "🐐","🐐",
                "🐭","🐭",
                "🐌","🐌",
                "🐬","🐬",
                "🐠","🐠",
                "🐸","🐸",
            };
            foreach(var textBlock in mainGrid.Children.OfType<TextBlock>())
            {
                if (textBlock.Name != "timerText")
                {
                    textBlock.Visibility = Visibility.Visible;
                    int index = random.Next(
                    animalEmoji.Count);
                    string nextEmoji = animalEmoji[index];
                    textBlock.Text = nextEmoji;
                    animalEmoji.RemoveAt(index);
                }

                }
            timer.Start();
            tentPfSeconds = 0;
            matchesFound = 0;

        }
        



        private void TextBlock(object sender, MouseButtonEventArgs e)
        {
            TextBlock textBlock = sender as TextBlock;
            if (findingMatch == false)
            {
                textBlock.Visibility = Visibility.Hidden;
                LastTextBlockClicked = textBlock;
                findingMatch = true;
            }
            else if (textBlock.Text == LastTextBlockClicked.Text)
            {
                matchesFound++;
                textBlock.Visibility = Visibility.Hidden;
                findingMatch = false;
            }
            else
            {
                LastTextBlockClicked.Visibility = Visibility.Visible;
                findingMatch = false;
            }
        }

        private void Timer_Click(object sender, MouseButtonEventArgs e)
        {
            if (matchesFound == 10)
            {
                SetUpGame();
            }
        }
    }
}