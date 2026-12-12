using CinemaApp.Models;
using CinemaApp.ViewModels;
using System.Windows.Controls;

namespace CinemaApp.Views
{
    public partial class SessionView : Page
    {
        public SessionView(Session session)
        {
            InitializeComponent();
            var vm = new SessionViewModel(session);
            vm.CheckoutRequested += seat => NavigationService?.Navigate(new CheckoutView(session, seat));
            DataContext = vm;
        }
    }
}