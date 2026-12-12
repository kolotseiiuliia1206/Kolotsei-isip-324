using CinemaApp.Models;
using CinemaApp.ViewModels;
using System.Windows.Controls;

namespace CinemaApp.Views
{
    public partial class CheckoutView : Page
    {
        public CheckoutView(Session session, int seatNumber)
        {
            InitializeComponent();
            var vm = new CheckoutViewModel(session, seatNumber);
            vm.TicketPurchased += () => NavigationService?.Navigate(new MainView());
            vm.Cancelled += () => NavigationService?.Navigate(new SessionView(session));
            DataContext = vm;
        }
    }
}