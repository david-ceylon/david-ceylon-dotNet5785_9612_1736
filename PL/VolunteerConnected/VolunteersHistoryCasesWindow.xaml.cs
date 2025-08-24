using BO;
using System;
using System.Collections.Generic;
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

namespace PL.VolunteerConnected
{
    /// <summary>
    /// Interaction logic for VolunteersHistoryCases.xaml
    /// </summary>
    public partial class VolunteersHistoryCasesWindow : Window
    {
        // Reference to the business logic interface
        private readonly BlApi.IBl s_bl = BlApi.Factory.Get();

        // Stores the ID of the current volunteer
        int volunteerId;

        public VolunteersHistoryCasesWindow(int ID)
        {
            // Initialize filter and sorting properties with null values
            //dataToFilter = null;
            //dataToSort = null;

            // Fetch the history of closed calls for the given volunteer ID
            //HistoryCall = s_bl.Call.ClosedCallInListsByVolunteer(ID, dataToFilter, dataToSort);

            // Store the volunteer ID
            volunteerId = ID;
            CallListObserver3();
            // Initialize the WPF components
            InitializeComponent();
        }

        private volatile DispatcherOperation? _observerOperation = null; //stage 7
        private void CallListObserver3()
        {
            if (_observerOperation is null || _observerOperation.Status == DispatcherOperationStatus.Completed)
                _observerOperation = Dispatcher.BeginInvoke(() =>
                {
                    queryCallList();
                });
        }

        private void Window_Loaded(object sender, RoutedEventArgs e) => s_bl.Call.AddObserver(CallListObserver3);

        private void Window_Closed(object sender, EventArgs e) => s_bl.Call.RemoveObserver(CallListObserver3);

        private void queryCallList()
        {
            if (HistoryCall == null)
                HistoryCall = s_bl.Call.ClosedCallInListsByVolunteer(volunteerId, null, null);
            HistoryCall = s_bl.Call.ClosedCallInListsByVolunteer(volunteerId, dataToFilter, dataToSort);
        }

        // Property to hold the history of closed calls
        public IEnumerable<BO.ClosedCallInList> HistoryCall
        {
            get { return (IEnumerable<BO.ClosedCallInList>)GetValue(HistoryCallProperty); }
            set { SetValue(HistoryCallProperty, value); }
        }

        // Dependency property for the HistoryCall property, used for data binding in WPF
        public static readonly DependencyProperty HistoryCallProperty =
            DependencyProperty.Register("HistoryCall", typeof(IEnumerable<BO.ClosedCallInList>), typeof(VolunteersHistoryCasesWindow));
        // Enables animation, styling, binding, etc...

        // Property to hold the filter criteria for call types
        public BO.CallType? dataToFilter
        {
            get { return (BO.CallType?)GetValue(dataToFilterProperty); }
            set { SetValue(dataToFilterProperty, value); }
        }

        // Dependency property for the dataToFilter property, used for data binding in WPF
        public static readonly DependencyProperty dataToFilterProperty =
            DependencyProperty.Register("dataToFilter", typeof(BO.CallType?), typeof(VolunteersHistoryCasesWindow));

        // Property to hold the sorting criteria for closed calls
        public BO.ClosedCallInListData? dataToSort
        {
            get { return (BO.ClosedCallInListData?)GetValue(dataToSortProperty); }
            set { SetValue(dataToSortProperty, value); }
        }

        // Dependency property for the dataToSort property, used for data binding in WPF
        public static readonly DependencyProperty dataToSortProperty =
            DependencyProperty.Register("dataToSort", typeof(BO.ClosedCallInListData?), typeof(VolunteersHistoryCasesWindow));

        // Event handler for the Apply Filter button click event
        private void ApplyFilter_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Fetch the filtered and sorted history of closed calls
                HistoryCall = s_bl.Call.ClosedCallInListsByVolunteer(volunteerId, dataToFilter, dataToSort);
            }
            catch (Exception ex)
            {
                // Display an error message if an exception occurs
                MessageBox.Show(ex.Message);
            }
        }
    }
}
