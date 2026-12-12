using CinemaApp.ViewModels;
using System.Windows.Controls;

namespace CinemaApp.Views
{
    public partial class MainView : Page
    {
        public MainView()
        {
            InitializeComponent();
            var vm = new MainViewModel();
            vm.MovieSelected += movie => NavigationService?.Navigate(new MovieDetailView(movie));
            vm.AuthRequested += () => NavigationService?.Navigate(new AuthView());
            vm.ProfileRequested += () => NavigationService?.Navigate(new ProfileView());
            DataContext = vm;
        }
    }
}