using PL.Volunteer;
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

// IMPORTANT
// 1. il faut changer le bindind de twoway a onewaytoSource

namespace PL.Login
{
    public partial class MainWindow : Window
    {
        public static bool isAdminConnected { get; set; } // to check if an admin is already connected

        public MainWindow()
        {
            InitializeComponent();
        }

        // Open the login window
        private void OpenLoginWindow_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.LoginSuccessful += OnLoginSuccessful;
            loginWindow.Show();
        }

        // When the login is successful
        private void OnLoginSuccessful(object sender, LoginEventArgs e)
        {
            if (e.Role == BO.Role.manager)
            {
                if (isAdminConnected)
                {
                    MessageBox.Show("An administrator is already logged in.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    RoleSelectionWindow roleSelectionWindow = new RoleSelectionWindow();
                    if (roleSelectionWindow.ShowDialog() == true)
                    {   
                        isAdminConnected = true;
                        // the user chose to log in as a manager
                        new ManagerWindow(e.UserId).Show();
                    }
                    // probleme : dans le cas ou on apuie sur la croix de la fenetre de selection de role, la fenetre  MainVolunteerWindow(e.UserId).ShowDialog() s ouvre comme meme
                    else
                    {
                        // the user chose to log in as a volunteer
                        new MainVolunteerWindow(e.UserId).Show();
                    }
                }
            }
            else if (e.Role == BO.Role.volunteer)
            {
                // the user is a volunteer
                new MainVolunteerWindow(e.UserId).Show();
            }
        }
    }
    
}
