using PL.Login;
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

namespace PL
{
    /// <summary>
    /// Window for the Manager
    /// </summary>
    public partial class ManagerWindow : Window
    {
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();
        int managerId;
        public ManagerWindow(int userdId)
        {
            managerId = userdId;
            InitializeComponent();
        }
        // Using a DependencyProperty as the backing store for CurrentTime. 
        public DateTime CurrentTime
        {
            get { return (DateTime)GetValue(CurrentTimeProperty); }
            set { SetValue(CurrentTimeProperty, value); }
        }
        public static readonly DependencyProperty CurrentTimeProperty =
        DependencyProperty.Register("CurrentTime", typeof(DateTime), typeof(ManagerWindow));

        // Using a DependencyProperty as the backing store for RiskRange.
        public TimeSpan RiskRange
        {
            get { return (TimeSpan)GetValue(RiskRangeProperty); }
            set { SetValue(RiskRangeProperty, value); }
        }
        public static readonly DependencyProperty RiskRangeProperty =
            DependencyProperty.Register("RiskRange", typeof(TimeSpan), typeof(ManagerWindow));


        private void btnAddOneMinute_Click(object sender, RoutedEventArgs e) // to add one minute to the clock
        {
            s_bl.Admin.ForwardClock(BO.TimeUnit.Minute);
        }

        private void btnAddOneHour_Click(object sender, RoutedEventArgs e) // to add one hour to the clock
        {
            s_bl.Admin.ForwardClock(BO.TimeUnit.Hour);
        }

        private void btnAddOneDay_Click(object sender, RoutedEventArgs e) // to add one day to the clock
        {
            s_bl.Admin.ForwardClock(BO.TimeUnit.Day);
        }

        private void btnAddOneMonth_Click(object sender, RoutedEventArgs e) // to add one month to the clock
        {
            s_bl.Admin.ForwardClock(BO.TimeUnit.Month);
        }

        private void btnAddOneYear_Click(object sender, RoutedEventArgs e) // to add one year to the clock
        {
            s_bl.Admin.ForwardClock(BO.TimeUnit.Year);
        }


        private void UpdateRiskRange_Click(object sender, RoutedEventArgs e) // to update the risk range
        {
            s_bl.Admin.SetRiskRange(RiskRange);                         //si le mec ecrit n'importe quoi ?????
        }

        // Observer functions
        private volatile DispatcherOperation? _observerCurrentTimeOperation = null; //stage 7
        private void ClockObserver()
        {
            if (_observerCurrentTimeOperation is null || _observerCurrentTimeOperation.Status == DispatcherOperationStatus.Completed)
                _observerCurrentTimeOperation = Dispatcher.BeginInvoke(() =>
                {
                    CurrentTime = s_bl.Admin.GetClock();
                });
        }

        private volatile DispatcherOperation? _observerRiskRangeOperation = null; //stage 7
        private void ConfigObserver()
        {
            if (_observerRiskRangeOperation is null || _observerRiskRangeOperation.Status == DispatcherOperationStatus.Completed)
                _observerRiskRangeOperation = Dispatcher.BeginInvoke(() =>
                {
                    RiskRange = s_bl.Admin.GetRiskRange();
                });
        }

        private void Grid_Loaded(object sender, RoutedEventArgs e) { }

        private void Window_Loaded(object sender, RoutedEventArgs e) // thinks to do when the window is loaded
        {
            CurrentTime = s_bl.Admin.GetClock();
            RiskRange = s_bl.Admin.GetRiskRange();
            s_bl.Admin.AddClockObserver(ClockObserver);
            s_bl.Admin.AddConfigObserver(ConfigObserver);
        }

        private void Window_Closed(object sender, EventArgs e) // thinks to do when the window is closed
        {
            s_bl.Admin.RemoveClockObserver(ClockObserver);
            s_bl.Admin.RemoveConfigObserver(ConfigObserver);
            MainWindow.isAdminConnected = false;    
        }

        private void btnVolunteers_Click(object sender, RoutedEventArgs e) // to open the volunteers list window
        {
            new Volunteer.VolunteerListWindow().Show(); 
        }

        // Reset and Initialize DB
        private void ResetDB_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Are you sure you want to reset the database?", "Reset Database", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                s_bl.Admin.ResetDB();
                CloseAllWindows();
            }
        }
        private void Initialize_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Are you sure you want to initialize the database?", "Initialize Database", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                s_bl.Admin.InitializeDB();
                CloseAllWindows();
            }
        }
        private void CloseAllWindows()
        {
            foreach (Window window in Application.Current.Windows)
            {
                if (window != this && window.GetType() != typeof(ManagerWindow))
                {
                    window.Close();
                }
            }
        }

        private void BtnCalls_Click(object sender, RoutedEventArgs e) // to open the calls list window
        {
            new calls.CallsListWindow(managerId).Show();
        }




        public int Interval
        {
            get { return (int)GetValue(IntervalProperty); }
            set { SetValue(IntervalProperty, value); }
        }
        public static readonly DependencyProperty IntervalProperty =
            DependencyProperty.Register("Interval", typeof(int), typeof(ManagerWindow), new PropertyMetadata(0));
       
        public bool IsSimulatorRunning
        {
            get { return (bool)GetValue(IsSimulatorRunningProperty); }
            set { SetValue(IsSimulatorRunningProperty, value); }
        }
        public static readonly DependencyProperty IsSimulatorRunningProperty =
            DependencyProperty.Register("IsSimulatorRunning", typeof(bool), typeof(ManagerWindow), new PropertyMetadata(false));

        public ICommand ToggleSimulatorCommand => new RelayCommand(ToggleSimulator);

        private void ToggleSimulator()
        {
            if (IsSimulatorRunning)
            {
                s_bl.Admin.StopSimulator();
                IsSimulatorRunning = false;
            }
            else
            {
                s_bl.Admin.StartSimulator(Interval);
                IsSimulatorRunning = true;
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            if (IsSimulatorRunning)
            {
                s_bl.Admin.StopSimulator();
                IsSimulatorRunning = false;
            }
            base.OnClosed(e);
        }

        //private void Button_Click(object sender, RoutedEventArgs e)
        //{
        //    if (IsSimulatorRunning)
        //    {
        //        s_bl.Admin.StopSimulator();
        //        IsSimulatorRunning = false;
        //    }
        //    else
        //    {
        //        s_bl.Admin.StartSimulator(Interval);
        //        IsSimulatorRunning = true;
        //    }
        //}
    }
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool> _canExecute;

        public RelayCommand(Action execute, Func<bool> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter) => _canExecute?.Invoke() ?? true;

        public void Execute(object parameter) => _execute();
        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }

    // Converter for "isEnabled" property
    public class InverseBooleanConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return !(bool)value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return !(bool)value;
        }
    }

    // Converter for the simulator button content
    public class SimulatorButtonContentConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return (bool)value ? "Stop the simulator" : "Start the simulator";
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    //public class StringToIntConverter : IValueConverter
    //{
    //    public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
    //    {
    //        return value.ToString();
    //    }

    //    public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
    //    {
    //        if (int.TryParse(value.ToString(), out int result))
    //        {
    //            return result;
    //        }
    //        return 0; // Valeur par défaut en cas d'échec de conversion
    //    }
    //}


}