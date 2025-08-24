using PL.VolunteerConnected;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace PL.Volunteer
{
    /// <summary>
    /// Interaction logic for MainVolunteerWindow.xaml
    /// </summary>
    /// 

    // Converter to invert CallId visibility based on whether it's 0
    public class InverseCallIdToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int callId && callId == 0)
            {
                return Visibility.Visible;
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    // Converter to set visibility based on whether CallId is non-zero
    public class CallIdToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int callId && callId == 0)
            {
                return Visibility.Hidden;
            }
            return Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    // Converter to enable controls if CallId is 0
    public class InverseCallIdToIsEnabledConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int callId && callId == 0)
            {
                return true;
            }
            return false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    // Converter to disable controls if CallId is 0
    public class CallIdToIsEnabledConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int callId && callId == 0)
            {
                return false;
            }
            return true;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    // Main window for managing volunteers and their cases
    public partial class MainVolunteerWindow : Window
    {
        // Static reference to the business logic layer
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();
        int volunteerId;

        // Constructor to initialize the main volunteer window
        public MainVolunteerWindow(int ID)
        {
        //    CurrentVolunteer = s_bl.Volunteer.ReadVolunteerAndHisCall(ID);
        //    // If no call is in progress, all data is default and CallId is 0
        //    CurrentCall = CurrentVolunteer.callInProgress;
            volunteerId = ID;
            InitializeComponent();
        }

        private volatile DispatcherOperation? _observerVolunteerOperation = null; //stage 7
        private void VolunteerObserver2()
        {
            if (_observerVolunteerOperation is null || _observerVolunteerOperation.Status == DispatcherOperationStatus.Completed)
                _observerVolunteerOperation = Dispatcher.BeginInvoke(() =>
                {
                    queryCall();
                });
        }

        private volatile DispatcherOperation? _observerCallOperation = null; //stage 7
        private void CallObserver4()
        {
            if (_observerCallOperation is null || _observerCallOperation.Status == DispatcherOperationStatus.Completed)
                _observerCallOperation = Dispatcher.BeginInvoke(() =>
                {
                    queryCall();
                });
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            CurrentVolunteer = s_bl.Volunteer.ReadVolunteerAndHisCall(volunteerId);
            // If no call is in progress, all data is default and CallId is 0
            CurrentCall = CurrentVolunteer.callInProgress;
            s_bl.Call.AddObserver(CurrentCall.CallId, CallObserver4);
            s_bl.Volunteer.AddObserver(volunteerId, VolunteerObserver2);
            s_bl.Admin.AddClockObserver(VolunteerObserver2);
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            s_bl.Call.RemoveObserver(CurrentVolunteer.callInProgress.Id, CallObserver4);
            s_bl.Volunteer.RemoveObserver(volunteerId, VolunteerObserver2);
            s_bl.Admin.RemoveClockObserver(VolunteerObserver2);
        }

        private void queryCall()
        {
            if (CurrentVolunteer.Id != 0)
            {
                CurrentVolunteer = s_bl.Volunteer.ReadVolunteerAndHisCall(CurrentVolunteer.Id);
                // If no call is in progress, all data is default and CallId is 0
                CurrentCall = CurrentVolunteer.callInProgress;
            }

        }


        // DependencyProperty for the current volunteer
        public BO.Volunteer CurrentVolunteer
        {
            get { return (BO.Volunteer)GetValue(CurrentVolunteerProperty); }
            set { SetValue(CurrentVolunteerProperty, value); }
        }

        // Registering the CurrentVolunteer DependencyProperty
        public static readonly DependencyProperty CurrentVolunteerProperty =
            DependencyProperty.Register("CurrentVolunteer", typeof(BO.Volunteer), typeof(MainVolunteerWindow));

        // DependencyProperty for the current call in progress
        public BO.CallInProgress? CurrentCall
        {
            get { return (BO.CallInProgress?)GetValue(CurrentCallProperty); }
            set { SetValue(CurrentCallProperty, value); }
        }

        // Registering the CurrentCall DependencyProperty
        public static readonly DependencyProperty CurrentCallProperty =
            DependencyProperty.Register("CurrentCall", typeof(BO.CallInProgress), typeof(MainVolunteerWindow));

        // Event handler for editing volunteer details
        private void EditVolunteer_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                new VolunteerWindow(CurrentVolunteer.Id).ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Event handler for marking a call as completed
        private void MarkAsCompletedCommand(object sender, RoutedEventArgs e)
        {
            try
            {
                s_bl.Call.CompleteCall(CurrentVolunteer.Id, CurrentCall.Id);
                MessageBox.Show("Call marked as completed successfully");
                //CurrentVolunteer = s_bl.Volunteer.ReadVolunteerAndHisCall(volunteerId);
                //CurrentCall = CurrentVolunteer.callInProgress; // Refresh with updated data
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Event handler for canceling a call
        private void CancelCallCommand(object sender, RoutedEventArgs e)
        {
            try
            {
                s_bl.Call.CancelCall(CurrentVolunteer.Id, CurrentCall.Id);
                MessageBox.Show("Call marked as canceled successfully");
                //CurrentVolunteer = s_bl.Volunteer.ReadVolunteerAndHisCall(volunteerId);
                //CurrentCall = CurrentVolunteer.callInProgress; // Refresh with updated data
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Event handler for viewing the volunteer's case history
        private void ViewCasesHistoryCommand(object sender, RoutedEventArgs e)
        {
            new VolunteersHistoryCasesWindow(CurrentVolunteer.Id).Show();
        }

        // Event handler for choosing a new case
        private void ChooseNewCaseCommand(object sender, RoutedEventArgs e)
        {
            try
            {
                new ChooseCaseWindow(CurrentVolunteer.Id).ShowDialog();
                CurrentVolunteer = s_bl.Volunteer.ReadVolunteerAndHisCall(volunteerId);
                // If no call is in progress, all data is default and CallId is 0
                //CurrentVolunteer = s_bl.Volunteer.ReadVolunteerAndHisCall(volunteerId);
                //CurrentCall = CurrentVolunteer.callInProgress; // Refresh with updated data
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
