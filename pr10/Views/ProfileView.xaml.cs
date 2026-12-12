using CinemaApp.ViewModels;
using System.Windows.Controls;

namespace CinemaApp.Views
{
    public partial class ProfileView : Page
    {
        public ProfileView()
        {
            InitializeComponent();
            var vm = new ProfileViewModel();
            vm.LoggedOut += () => NavigationService?.Navigate(new MainView());
            DataContext = vm;
        }
    }
}