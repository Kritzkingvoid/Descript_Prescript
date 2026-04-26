using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace Prescript
{
    public partial class MainWindow : Window
    {

        //Main Function Entrance
        //I remove the function that calls the file deletion system,
        //Just for safety reasons, but feel free to add it back in if you want to use it, just be sure to test it on a non important machine first,
        //⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⡿⠿⠛⣛⣛⣛⣛⡛⠛⠻⠿⢿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿
        //⣿⣿⣿⣿⣿⣿⣿⣿⠿⠋⢀⣴⣿⠿⠛⠛⠛⠿⣿⠶⠀⠀⠠⣈⡉⠙⠛⠿⣿⣿⣿⣿⣿⣿⣿⣿
        //⣿⣿⣿⣿⣿⠟⠋⣁⠐⠚⠛⢛⠁⠀⠲⣶⠤⠀⠠⠀⠲⣦⠀⠀⠙⠛⠂⠀⠀⠙⢿⣿⣿⣿⣿⣿
        //⣿⣿⠟⠛⠁⠠⠚⠛⠀⠿⠖⠈⠉⢉⣀⣤⣤⣶⣶⣦⣄⡈⠁⠘⠦⡈⠃⡀⢨⣷⣄⠈⠻⣿⣿⣿
        //⣿⡇⢠⣷⡀⠀⠀⢉⣀⣴⣶⣾⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣶⣦⣄⣀⠀⠀⠉⠉⠳⡄⠉⠉⢻
        //⣿⡇⠘⠟⠁⣰⣾⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣷⣄⠀⠀⠀⢀⡠⣧⠀
        //⣿⡿⠀⠀⠘⢻⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣦⡀⠀⠉⠻⡿⠀
        //⣿⠃⠠⠀⠆⠀⠿⣿⡇⠉⠻⣿⣿⣿⣿⣿⣿⠛⠛⠿⢿⣿⣿⣿⡟⠉⠛⠿⠿⣟⠁⠀⠒⠀⠀⣴
        //⣿⠀⠀⠀⣀⡀⢠⣀⢁⣷⣤⡀⠉⠻⠿⣿⡿⠀⢲⣤⣀⠀⠙⠛⠷⠀⢳⣦⣄⡀⠀⠀⠀⠀⠀⢸
        //⣿⠀⢀⣿⣿⡇⠚⠛⠛⠛⠛⠛⠓⠂⢠⣈⣀⣀⠀⠛⣿⣿⡟⠒⠒⠒⠚⠛⠿⢿⡇⣤⣷⡄⢻⣿
        //⣿⠀⣿⣿⣿⡇⣿⡇⠘⠋⢀⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣇⣘⣁⣠⣶⣾⡇⣿⣿⣧⠘⣿
        //⡏⠀⣿⣿⣿⡇⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⠁⣿⣿⣿⠀⣿
        //⣷⠀⠀⣿⣿⣇⠈⠻⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⠏⢠⡿⢿⣿⠀⣿
        //⣿⣷⣦⠀⠉⠀⠀⠄⠈⠛⠿⣿⣿⣿⣿⣿⠿⢿⣿⣿⣿⣿⣿⣿⣿⣿⡿⠟⠁⠀⠙⠇⠀⠙⢀⣿
        //⣿⣿⣿⠀⠳⣶⣶⣶⣶⣶⣦⣄⡉⠉⠙⠛⠀⠒⠀⠘⠛⠛⠛⠋⢉⣁⣤⣶⡶⠂⢀⣴⣶⣶⣿⣿
        //⣿⣿⣿⣷⣤⡄⢹⣿⣿⡿⠛⠁⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠙⢿⣿⣿⣿⡇⠰⠿⠛⢿⣿⣿⣿
        //⣿⣿⣿⡟⠛⣷⠀⢿⣿⠀⠐⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣿⣿⣿⡿⠦⠀⠀⢸⣿⣿⣿
        //⣿⣿⣿⣧⣀⠈⠀⠼⠿⠷⠶⠂⠀⠀⠀⣀⣀⣀⣀⠀⠀⠀⠠⠤⢴⣿⡟⠛⢛⠀⣶⣾⣿⣿⣿⣿
        //⣿⣿⣿⣿⣿⣿⣀⣴⣶⣶⣤⣀⣀⣤⣤⣤⣤⣤⣤⣄⡀⠀⠀⣤⣤⣈⣁⣀⣤⣿⣿⣿⣿⣿⣿⣿

        private string audioPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sound", "scramble.wav");
        private string presciptPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"prescripts" ,"prescripts.txt");

        private bool _isCollapsed = false;
        private double _expandedHeight = 450;

        private int _successCount = 0;
        private int _failCount = 0;
        private int _prescriptCount = 0;
        private bool _prescriptActive = false;

        private Scrambler _scrambler;
        private PrescriptManager _prescriptManager;
        private Prescripts _currentPrescript;

        private Random _rng = new Random();
        public MainWindow()
        {
            InitializeComponent();

            _prescriptManager = new PrescriptManager(presciptPath);

            _scrambler = new Scrambler(ScrambleText, audioPath);
            _scrambler.Start("AS THE PRESCRIPT WILL COMMANDS");
        }

        private void PrescriptBtn_Click(object sender, RoutedEventArgs e)
        {
            if(_prescriptManager.returnTotalNumberList() <= 0)
            {
                _scrambler.Start("NO PRESCRIPTS AVAILABLE \n Code by: Kritzkingvoid");   
                return;
            }

            _prescriptCount++;
            PrescriptCounter.Text = _prescriptCount.ToString();

            _currentPrescript = _prescriptManager.GetNext(_prescriptCount);

            PrescriptBtn.Visibility = Visibility.Collapsed;
            DecisionPanel.Visibility = Visibility.Visible;

            _scrambler.Start(_currentPrescript.Message);
        }
        private void PassBtn_Click(object sender, RoutedEventArgs e)
        {
            _successCount++;
            SuccessCounter.Text = _successCount.ToString();

            _scrambler.Start("CLEAR");

            ResetDecisionUI();
        }
        private void FailBtn_Click(object sender, RoutedEventArgs e)
        {
            _failCount++;
            FailCounter.Text = _failCount.ToString();

            _scrambler.Start("FAILED: " + "DELETING: " /*_desktopFiles.MoveNextFileToRecycleBin()*/);

            ResetDecisionUI();
        }
        private void ResetDecisionUI()
        {
            DecisionPanel.Visibility = Visibility.Collapsed;
            PrescriptBtn.Visibility = Visibility.Visible;
        }
        private void TopBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.BeginAnimation(Window.HeightProperty, null);

            if (this.ActualHeight <= 82)
            {
                AnimateHeight(this.ActualHeight, _expandedHeight);
                _isCollapsed = false;
            }
            else
            {
                AnimateHeight(_expandedHeight, 80);
                _isCollapsed = true;
            }
        }

        private void AnimateHeight(double from, double to)
        {
            this.Height = from;
            DoubleAnimation animation = new DoubleAnimation();
            animation.From = from;
            animation.To = to;
            animation.Duration = new Duration(TimeSpan.FromMilliseconds(300));
            animation.EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseInOut };
            animation.FillBehavior = FillBehavior.HoldEnd;
            this.BeginAnimation(Window.HeightProperty, animation);
        }

        private void DeclineBtn_Click(object sender, RoutedEventArgs e)
        {
            _scrambler.Start("DECLINING WILL RENDER ALL FILES DELETED PROCEED?");
        }

        private void PassAcceptBtn_Click(object sender, RoutedEventArgs e)
        {
            _scrambler.Start("FAILURE WILL NOT BE TOLERATED");
            DecisionPanel2.Visibility = Visibility.Collapsed;   
            PrescriptBtn.Visibility = Visibility.Visible;   
        }
        private void Force_Close()
        {
            return;
        }
    }
}
