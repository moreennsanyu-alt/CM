using System.Windows;
using System.Windows.Controls;

namespace ClinicManager.Win.Views
{
    public partial class LoginView : UserControl
    {
        public LoginView() => InitializeComponent();

        private void OnPasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is LoginViewModel vm)
                vm.Password = ((PasswordBox)sender).Password;
        }
    }
}
