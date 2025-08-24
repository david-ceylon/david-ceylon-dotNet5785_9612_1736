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
    /// window to add or update a volunteer
    /// </summary>
    public partial class VolunteerWindow : Window
    {
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

        // when the window is opened to add a new volunteer, the ID is 0 
        // when the window is opened to update a volunteer, the ID is the ID of the volunteer
        public VolunteerWindow(int ID = 0)
        {
            ButtonText = (ID == 0) ? "Add" : "Update";
            ADD = (ID == 0) ? true : false ;
            if (ID != 0)
            {
                try
                {
                    MyVolunteer = s_bl.Volunteer.ReadVolunteerAndHisCall(ID);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                MyVolunteer = new BO.Volunteer();
            }
            InitializeComponent(); 
        }


        private volatile DispatcherOperation? _observerOperation = null; //stage 7
        private void VolunteerObserver1()
        {
            if (_observerOperation is null || _observerOperation.Status == DispatcherOperationStatus.Completed)
                _observerOperation = Dispatcher.BeginInvoke(() =>
                {
                    queryVolunteer();
                });
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            s_bl.Volunteer.AddObserver(MyVolunteer.Id, VolunteerObserver1);
            s_bl.Admin.AddClockObserver(VolunteerObserver1);
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            s_bl.Volunteer.RemoveObserver(MyVolunteer.Id, VolunteerObserver1);
            s_bl.Admin.RemoveClockObserver(VolunteerObserver1);
        }

        private void queryVolunteer()
        {
            if (MyVolunteer.Id != 0)
                try
                {
                    MyVolunteer = s_bl.Volunteer.ReadVolunteerAndHisCall(MyVolunteer.Id);
                }
                catch (Exception ex)//if the volunteer was deleted
                {
                    MessageBox.Show(ex.Message);
                }
        }


        public bool ADD
        {
            get { return (bool)GetValue(ADDProperty); }
            set { SetValue(ADDProperty, value); }
        }

        // Using a DependencyProperty as the backing store for ADD.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ADDProperty =
            DependencyProperty.Register("ADD", typeof(bool), typeof(VolunteerWindow));



        // dependency property to bind the button text
        public string ButtonText
        {
            get { return (string)GetValue(ButtonTextProperty); }
            set { SetValue(ButtonTextProperty, value); }
        }
        // Using a DependencyProperty as the backing store for ButtonText.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ButtonTextProperty =
            DependencyProperty.Register("ButtonText", typeof(string), typeof(VolunteerWindow));


        // dependency property to bind the volunteer
        public BO.Volunteer MyVolunteer
        {
            get { return (BO.Volunteer)GetValue(MyVolunteerProperty); }
            set { SetValue(MyVolunteerProperty, value); }
        }
        // Using a DependencyProperty as the backing store for MyVolunteer.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty MyVolunteerProperty =
            DependencyProperty.Register("MyVolunteer", typeof(BO.Volunteer), typeof(VolunteerWindow)/*, new PropertyMetadata(0)*/);

        // converter to convert int to visibility
        public class IntToVisibilityConverter : IValueConverter
        {
            public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
            {
                int intValue = (int)value;
                if (intValue != 0)//if the value != 0 , it's hidden
                    return false;
                else
                    return true;
            }
            public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
            {
                throw new NotImplementedException();
            }
        }

        

        // button to add or update the volunteer 
        private void AddOrUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (ButtonText == "Add")
            {
                try
                {
                    s_bl.Volunteer.CreateVolunteer(MyVolunteer);
                    MessageBox.Show("Volunteer added successfully");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                Window.GetWindow(this).Close();

            }
            else
            {
                try
                {
                    s_bl.Volunteer.UpdateVolunteer(MyVolunteer, MyVolunteer.Id);
                    MessageBox.Show("Volunteer updated successfully");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                Window.GetWindow(this).Close();
            }
        }
    }
}
