using PL.Volunteer;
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

namespace PL
{
    public partial class LoginWindow : Window
    {
        
        public event EventHandler<LoginEventArgs> LoginSuccessful; // Event to notify the main window that the login was successful
        public LoginWindow()
        {
            InitializeComponent();
            MyVolunteer = new BO.Volunteer(); // Initialiser MyVolunteer
        }

        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();
        public BO.Volunteer MyVolunteer
        {
            get { return (BO.Volunteer)GetValue(MyVolunteerProperty); }
            set { SetValue(MyVolunteerProperty, value); }
        }

        // Using a DependencyProperty as the backing store for MyVolunteer.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty MyVolunteerProperty =
            DependencyProperty.Register("MyVolunteer", typeof(BO.Volunteer), typeof(LoginWindow)/*, new PropertyMetadata(0)*/);

        // Open the role selection window
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (IsAdmin(MyVolunteer.Id, MyVolunteer.passWord))
                {
                    LoginSuccessful?.Invoke(this, new LoginEventArgs { Role = BO.Role.manager, UserId = MyVolunteer.Id });
                }
                else if (IsVolunteer(MyVolunteer.Id, MyVolunteer.passWord))
                {
                    LoginSuccessful?.Invoke(this, new LoginEventArgs { Role = BO.Role.volunteer, UserId = MyVolunteer.Id });
                }
                else
                {
                    MessageBox.Show("Invalid credentials. Please try again.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Check if the user is an admin
        private bool IsAdmin(int userId, string? password)
        {
            if (s_bl.Volunteer.ReadVolunteerAndHisCall(userId).role == BO.Role.manager)
            {
                if (s_bl.Volunteer.ReadVolunteerAndHisCall(userId).passWord == password)
                    return true;
                else
                    throw new Exception("Invalid password");
            }
            else
                return false;
        }

        // Check if the user is a volunteer
        private bool IsVolunteer(int userId, string? password)
        {
            if (s_bl.Volunteer.ReadVolunteerAndHisCall(userId).role == BO.Role.volunteer)
            {
                if (s_bl.Volunteer.ReadVolunteerAndHisCall(userId).passWord == password)
                    return true;
                else
                    throw new Exception("Invalid password");
            }
            else
                return false;
        }

    }

    public class LoginEventArgs : EventArgs
    {
        public BO.Role Role { get; set; }
        public int UserId { get; set; }
    }






































    // cread by AI
    public static class PasswordBoxHelper
    {
        public static readonly DependencyProperty BoundPassword =
            DependencyProperty.RegisterAttached("BoundPassword", typeof(string), typeof(PasswordBoxHelper), new PropertyMetadata(string.Empty, OnBoundPasswordChanged));

        public static readonly DependencyProperty BindPassword =
            DependencyProperty.RegisterAttached("BindPassword", typeof(bool), typeof(PasswordBoxHelper), new PropertyMetadata(false, OnBindPasswordChanged));

        private static readonly DependencyProperty UpdatingPassword =
            DependencyProperty.RegisterAttached("UpdatingPassword", typeof(bool), typeof(PasswordBoxHelper), new PropertyMetadata(false));

        public static string GetBoundPassword(DependencyObject dp)
        {
            return (string)dp.GetValue(BoundPassword);
        }

        public static void SetBoundPassword(DependencyObject dp, string value)
        {
            dp.SetValue(BoundPassword, value);
        }

        public static bool GetBindPassword(DependencyObject dp)
        {
            return (bool)dp.GetValue(BindPassword);
        }

        public static void SetBindPassword(DependencyObject dp, bool value)
        {
            dp.SetValue(BindPassword, value);
        }

        private static bool GetUpdatingPassword(DependencyObject dp)
        {
            return (bool)dp.GetValue(UpdatingPassword);
        }

        private static void SetUpdatingPassword(DependencyObject dp, bool value)
        {
            dp.SetValue(UpdatingPassword, value);
        }

        private static void OnBoundPasswordChanged(DependencyObject dp, DependencyPropertyChangedEventArgs e)
        {
            if (dp is PasswordBox passwordBox && !GetUpdatingPassword(dp))
            {
                passwordBox.PasswordChanged -= HandlePasswordChanged;
                passwordBox.Password = (string)e.NewValue;
                passwordBox.PasswordChanged += HandlePasswordChanged;
            }
        }

        private static void OnBindPasswordChanged(DependencyObject dp, DependencyPropertyChangedEventArgs e)
        {
            if (dp is PasswordBox passwordBox)
            {
                bool wasBound = (bool)e.OldValue;
                bool needToBind = (bool)e.NewValue;

                if (wasBound)
                {
                    passwordBox.PasswordChanged -= HandlePasswordChanged;
                }

                if (needToBind)
                {
                    passwordBox.PasswordChanged += HandlePasswordChanged;
                }
            }
        }

        private static void HandlePasswordChanged(object sender, RoutedEventArgs e)
        {
            if (sender is PasswordBox passwordBox)
            {
                SetUpdatingPassword(passwordBox, true);
                SetBoundPassword(passwordBox, passwordBox.Password);
                SetUpdatingPassword(passwordBox, false);
            }
        }
    }
    public class StringToIntConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value.ToString();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (int.TryParse(value as string, out int result))
            {
                return result;
            }
            return 0; // ou une autre valeur par défaut
        }
    }
}













































