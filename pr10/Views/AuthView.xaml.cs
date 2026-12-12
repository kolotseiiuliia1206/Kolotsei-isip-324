using CinemaApp.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace CinemaApp.Views
{
    public partial class AuthView : Page
    {
        private AuthViewModel _vm;

        public AuthView()
        {
            InitializeComponent();
            _vm = new AuthViewModel();
            _vm.LoginSuccessful += () => NavigationService?.Navigate(new MainView());
            DataContext = _vm;
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (sender is PasswordBox pb)
                _vm.Password = pb.Password;
        }
    }
}