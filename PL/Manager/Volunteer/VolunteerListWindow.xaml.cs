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

namespace PL.Volunteer
{
    /// <summary>
    /// window to list the volunteers
    /// </summary>
    public partial class VolunteerListWindow : Window
    {
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();
        public VolunteerListWindow()
        {
            InitializeComponent();
        }

        public BO.VolunteerInList? SelectedVolunteer { get; set; }
        public IEnumerable<BO.VolunteerInList> VolunteerList
        {
            get { return (IEnumerable<BO.VolunteerInList>)GetValue(VolunteerListProperty); }
            set { SetValue(VolunteerListProperty, value); }
        }

        // Using a DependencyProperty as the backing store for MyProperty.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty VolunteerListProperty =
            DependencyProperty.Register("VolunteerList", typeof(IEnumerable<BO.VolunteerInList>), typeof(VolunteerListWindow));

        //BO.VolunteerInListData VolunteerInListDataChoice { get; set; } = BO.VolunteerInListData.Id;
        //on a pas reussi a faire sans depenctproperty comme demander (chlav 5.8.beith)
        //peut etre ne enlevant le two way ?
        public BO.VolunteerInListData VolunteerInListDataChoice
        {
            get { return (BO.VolunteerInListData)GetValue(VolunteerInListDataChoiceProperty); }
            set { SetValue(VolunteerInListDataChoiceProperty, value); }
        }
        // Using a DependencyProperty as the backing store for VolunteerInListDataChoice.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty VolunteerInListDataChoiceProperty =
            DependencyProperty.Register("VolunteerInListDataChoice", typeof(BO.VolunteerInListData), typeof(VolunteerListWindow));


        // if the user changes the data choice, we need to update the list
        private void ComboBox_VolunteerInListDataChanged(object sender, SelectionChangedEventArgs e) 
        {
            if (VolunteerInListDataChoice==null)
                VolunteerInListDataChoice = BO.VolunteerInListData.Id;
            VolunteerList = s_bl.Volunteer.ReadVolunteers(null, VolunteerInListDataChoice);
        }
        private void queryVolunteerList()
        {
            if (VolunteerInListDataChoice == null)
                VolunteerInListDataChoice = BO.VolunteerInListData.Id;
            VolunteerList = s_bl.Volunteer.ReadVolunteers(null, VolunteerInListDataChoice);
        }

        private volatile DispatcherOperation? _observerOperation = null; //stage 7
        private void VolunteerListObserver4()
        {
            if (_observerOperation is null || _observerOperation.Status == DispatcherOperationStatus.Completed)
                _observerOperation = Dispatcher.BeginInvoke(() =>
                {
                    queryVolunteerList();
                });
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            s_bl.Volunteer.AddObserver(VolunteerListObserver4);
            s_bl.Admin.AddClockObserver(VolunteerListObserver4);
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            s_bl.Volunteer.RemoveObserver(VolunteerListObserver4);
            s_bl.Admin.RemoveClockObserver(VolunteerListObserver4);
        }

        private void UpdateVolunteer_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (SelectedVolunteer != null)
                new VolunteerWindow(SelectedVolunteer.Id).ShowDialog();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            new VolunteerWindow().ShowDialog();
        }

        private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SelectedVolunteer != null)
                new VolunteerWindow(SelectedVolunteer.Id).ShowDialog();
        }

        // Delete button
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is BO.VolunteerInList volunteer)
            {
                MessageBoxResult result = MessageBox.Show($"Are you sure you want to delete volunteer {volunteer.Name}?", "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        s_bl.Volunteer.DeleteVolunteer(volunteer.Id);
                        MessageBox.Show("Volunteer deleted successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Failed to delete volunteer: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }



        ///
        private void DeleteButton_MouseEnter(object sender, MouseEventArgs e)
        {
            var button = sender as Button;
            var dataGrid = FindParent<DataGrid>(button);
            if (dataGrid != null)
            {
                dataGrid.SelectionChanged -= DataGrid_SelectionChanged;
            }
        }

        private void DeleteButton_MouseLeave(object sender, MouseEventArgs e)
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


    }
}