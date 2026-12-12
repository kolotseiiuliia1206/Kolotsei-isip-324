using CinemaApp.Infrastructure;
using CinemaApp.Views;
using System.Windows;

namespace CinemaApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new MainView());
        }

        private void GoToMain(object sender, RoutedEventArgs e)
            => MainFrame.Navigate(new MainView());

        private void GoToProfile(object sender, RoutedEventArgs e)
        {
            // Проверяем, авторизован ли пользователь
            if (!SessionManager.Instance.IsLoggedIn)
            {
                MessageBox.Show("Сначала войдите в аккаунт!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                MainFrame.Navigate(new AuthView()); // Перенаправляем на вход
                return;
            }
            MainFrame.Navigate(new ProfileView());
        }

        private void GoToAuth(object sender, RoutedEventArgs e)
            => MainFrame.Navigate(new AuthView());
    }
}