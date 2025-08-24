using System.Windows;

namespace PL
{
    public partial class RoleSelectionWindow : Window
    {
        public RoleSelectionWindow()
        {
            InitializeComponent();
        }

        private void ManagerButton_Click(object sender, RoutedEventArgs e) // When the manager button is clicked
        {
            DialogResult = true;
            Close();
        }

        private void VolunteerButton_Click(object sender, RoutedEventArgs e) // When the volunteer button is clicked
        {
            DialogResult = false;
            Close();
        }
    }
}








































































