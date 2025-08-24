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
using System.Threading.Tasks;
using System.Globalization;
using System.ComponentModel;
using BO;
using System.Transactions;
using System.Windows.Threading;


namespace PL.Manager.calls
{
    /// <summary>
    /// window to add or update a call
    /// </summary>
    public partial class CallWindow : Window
    {
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

        // when the window is opened to add a new call, the ID is 0
        // when the window is opened to update a call, the ID is the ID of the call
        
        public CallWindow(int ID = 0)
        {
            ButtonText = ID == 0 ? "Add" : "Update";
            if (ID != 0)
            {
                MyCall = s_bl.Call.ReadCall(ID);
            }
            else
            {
                MyCall = new BO.Call();
            }
            InitializeComponent();
        }



        private volatile DispatcherOperation? _observerOperation = null; //stage 7
        private void CallObserver1()
        {
            if (_observerOperation is null || _observerOperation.Status == DispatcherOperationStatus.Completed)
                _observerOperation = Dispatcher.BeginInvoke(() =>
                {
                    queryCall();
                });
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            s_bl.Call.AddObserver(MyCall.Id, CallObserver1);
            s_bl.Admin.AddClockObserver(CallObserver1);
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            s_bl.Call.RemoveObserver(MyCall.Id, CallObserver1);
            s_bl.Admin.RemoveClockObserver(CallObserver1);
        }

        private void queryCall()
        {
            if (MyCall.Id != 0)
                MyCall = s_bl.Call.ReadCall(MyCall.Id);
        }

        public string ButtonText
        {
            get { return (string)GetValue(ButtonTextProperty); }
            set { SetValue(ButtonTextProperty, value); }
        }
        // Using a DependencyProperty as the backing store for ButtonText.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ButtonTextProperty =
            DependencyProperty.Register("ButtonText", typeof(string), typeof(CallWindow));

        public BO.Call MyCall
        {
            get { return (BO.Call)GetValue(MyCallProperty); }
            set { SetValue(MyCallProperty, value); }
        }
        // Using a DependencyProperty as the backing store for MyCall.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty MyCallProperty =
            DependencyProperty.Register("MyCall", typeof(BO.Call), typeof(CallWindow));

        // when the user clicks on the button to add or update a call
        private void AddOrUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (ButtonText == "Add")
            {
                try
                {
                    s_bl.Call.CreateCall(MyCall);
                    MessageBox.Show("Call added successfully");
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
                    s_bl.Call.UpdateCall(MyCall);
                    MessageBox.Show("Call updated successfully");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                Window.GetWindow(this).Close();
            }
        }
    }
    









    // FINALEMENT PAS BESOIN DE CES CONVERTEURS


    public class DateTimeToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is DateTime dateTime)
            {
                return dateTime.ToString("dd/MM/yyyy HH:mm");
            }
            return value;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string dateString)
            {
                if (DateTime.TryParseExact(dateString, "dd/MM/yyyy HH:mm", culture, DateTimeStyles.None, out DateTime dateTime))
                {
                    return dateTime;
                }
            }
            return value;
        }
    }
    // converter to calltyoe int to string
    public class CallTypeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value.ToString();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (Enum.TryParse(typeof(BO.CallType), value.ToString(), out var result))
            {
                return result;
            }
            return DependencyProperty.UnsetValue;
        }
    }
    public class StatusToIsEnabledConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {

            if (true)
            {
                // Si l'appel est "Ouvert" ou "Ouvert en risque", tous les champs sont activés
                if ((BO.Status)value == BO.Status.Open || (BO.Status)value == BO.Status.OpenAndInRisk)
                {
                    return true;
                }
                //Si l'appel est "En traitement" ou "En traitement en risque", seul le champ "Max Time" est activé
                else if ((BO.Status)value == BO.Status.InTreatment || (BO.Status)value == BO.Status.InTreatmentAndInRisk)
                {
                    return parameter?.ToString() == "MaxTime";
                }
                // Si l'appel est "Fermé" ou "Expiré", aucun champ n'est activé
                else if ((BO.Status)value == BO.Status.Closed || (BO.Status)value == BO.Status.Expired)
                {
                    return false;
                }
            }
            return false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}




