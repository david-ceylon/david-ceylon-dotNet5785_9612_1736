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
using System;
using System.Collections.Generic;
using System.Linq;
using BO;
using System.Collections.ObjectModel;
using DalApi;
using PL.Volunteer;
using PL.Manager.calls;
using System.Reflection.Metadata.Ecma335;
using System.Windows.Threading;

namespace PL.calls
{
    /// <summary>
    /// window to list the calls
    /// </summary>
    public partial class CallsListWindow : Window
    {
        private readonly BlApi.IBl s_bl = BlApi.Factory.Get();
        int managerId;
        public CallsListWindow(int IdManager)
        {
            managerId=IdManager;
            InitializeComponent();
        }

        private volatile DispatcherOperation? _observerOperation = null; //stage 7
        private void CallListObserver1()
        {
            if (_observerOperation is null || _observerOperation.Status == DispatcherOperationStatus.Completed)
                _observerOperation = Dispatcher.BeginInvoke(() =>
                {
                    queryCallList();
                });
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            CallsList = s_bl.Call.listOfCall(null, null, null);
            s_bl.Call.AddObserver(CallListObserver1);
            s_bl.Admin.AddClockObserver(CallListObserver1);
        }
        private void Window_Closed(object sender, EventArgs e) {
            s_bl.Call.RemoveObserver(CallListObserver1);
            s_bl.Admin.RemoveClockObserver(CallListObserver1);
        } 
        

        private void queryCallList()
        {
            CallsList = s_bl.Call.listOfCall(CallFilterChoice, CallFilterChoiceData, CallSortChoice);
        }
        public IEnumerable<BO.CallInList> CallsList 
        {
            get { return (IEnumerable<BO.CallInList>)GetValue(CallsListProperty); }
            set { SetValue(CallsListProperty, value); }
        }
        // Using a DependencyProperty as the backing store for CallsList.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty CallsListProperty =
            DependencyProperty.Register("CallsList", typeof(IEnumerable<BO.CallInList>), typeof(CallsListWindow)/*, new PropertyMetadata(0)*/);

        public BO.CallInListData? CallSortChoice
        {
            get { return (BO.CallInListData? )GetValue(CallSortChoiceProperty); }
            set { SetValue(CallSortChoiceProperty, value); }
        }
        // Using a DependencyProperty as the backing store for CallSortChoice.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty CallSortChoiceProperty =
            DependencyProperty.Register("CallSortChoice", typeof(BO.CallInListData? ), typeof(CallsListWindow), new PropertyMetadata(null));

        public BO.CallInListData? CallFilterChoice
        {
            get { return (BO.CallInListData? )GetValue(CallFilterChoiceProperty); }
            set { SetValue(CallFilterChoiceProperty, value); }
        }
        // Using a DependencyProperty as the backing store for CallSortChoice.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty CallFilterChoiceProperty =
            DependencyProperty.Register("CallFilterChoice", typeof(BO.CallInListData?), typeof(CallsListWindow), new PropertyMetadata(null));

        public BO.CallInList? SelectedCall { get; set; }

        public object CallFilterChoiceData
        {
            get { return (object)GetValue(CallFilterChoiceDataProperty); }
            set { SetValue(CallFilterChoiceDataProperty, value); }
        }
        // Using a DependencyProperty as the backing store for CallFilterChoiceData.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty CallFilterChoiceDataProperty =
            DependencyProperty.Register("CallFilterChoiceData", typeof(object), typeof(CallsListWindow), new PropertyMetadata(null));

        private void AddCall_Click(object sender, RoutedEventArgs e)
        {
            new CallWindow(0).ShowDialog();
           // LoadCalls(); // refresh the list
        }

        //(BONUS)
        //public bool buttonIsEnabled = call.Status == BO.Status.Open && call.SumAssignment == 0;
        private void del_lead(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is BO.CallInList call)
            {
                if (call.Status == BO.Status.Open && call.SumAssignment == 0)
                    button.IsEnabled = true;
                else
                    button.IsEnabled = false;
            }
        }      
        
        private void DeleteCall_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is BO.CallInList call)
            {
                if (call.Status == BO.Status.Open && call.SumAssignment == 0)
                {
                    try 
                    { 
                    s_bl.Call.DeleteCall(call.CallId);
                       
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"An error has occurred: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Unable to delete this call.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }



        // desassign the call
        private void CancelAssignment_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is BO.CallInList call)
            {
                if (call.Status == BO.Status.InTreatment || call.Status == BO.Status.InTreatmentAndInRisk)
                {
                    // !!!! les donnes de la liste ne son pas correcte puisque il peut y avoir intreatment sans lastvolunteer
                    try
                    {
                        s_bl.Call.CancelCall(managerId, call.Id);
                    }
                    catch (Exception ex) { MessageBox.Show("Unable to unassign this call.", ex.Message, MessageBoxButton.OK, MessageBoxImage.Error); }
                    // Envoyer un email au volontaire
                    //LoadCalls();
                }
                else
                {
                    MessageBox.Show("Unable to unassign this call.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        // Function to sort AND to filter the list of calls
        private void CbSortAndFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                CallsList = s_bl.Call.listOfCall(CallFilterChoice, CallFilterChoiceData, CallSortChoice);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error has occurred : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Function to filter the list of calls
        private void TextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            try
            {
                CallsList = s_bl.Call.listOfCall(CallFilterChoice, CallFilterChoiceData, CallSortChoice);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error has occurred: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Function to filter the list of calls
        private void ApplyFilter_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.CommandParameter is TextBox textBox)
            {
                BindingExpression binding = textBox.GetBindingExpression(TextBox.TextProperty);
                binding.UpdateSource();
                try
                {
                    CallsList = s_bl.Call.listOfCall(CallFilterChoice, CallFilterChoiceData, CallSortChoice);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error has occurred: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // go to the call window
        private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SelectedCall != null)
            {
                new CallWindow(SelectedCall.CallId).ShowDialog();
                //LoadCalls(); // refresh the list
            }
        }

        // ces trois fontion sont la pour assurer que lorsque la souris est sur le bouton delete ou cancel assignment,
        // le programme n ouvre pas la fenetre du call
        private void ActionButton_MouseEnter(object sender, MouseEventArgs e)
        {
            var button = sender as Button;
            var dataGrid = FindParent<DataGrid>(button);
            if (dataGrid != null)
            {
                dataGrid.SelectionChanged -= DataGrid_SelectionChanged;
            }
        }
        private void ActionButton_MouseLeave(object sender, MouseEventArgs e)
        {
            var button = sender as Button;
            var dataGrid = FindParent<DataGrid>(button);
            if (dataGrid != null)
            {
                dataGrid.SelectionChanged += DataGrid_SelectionChanged;
            }
        }
        // Méthode utilitaire pour trouver dynamiquement un parent dans l'arbre visuel
        private T FindParent<T>(DependencyObject child) where T : DependencyObject
        {
            DependencyObject parent = VisualTreeHelper.GetParent(child);
            while (parent != null && !(parent is T))
            {
                parent = VisualTreeHelper.GetParent(parent);
            }
            return parent as T;
        }
        private void CallsDataGrid_MouseDoubleClick(object sender, MouseEventArgs e)
        { }

    }
}
