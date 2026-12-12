using CinemaApp.Models;
using CinemaApp.ViewModels;
using System.Windows.Controls;

namespace CinemaApp.Views
{
    public partial class MovieDetailView : Page
    {
        public MovieDetailView(Movie movie)
        {
            InitializeComponent();
            var vm = new MovieDetailViewModel(movie);
            vm.SessionSelected += session => NavigationService?.Navigate(new SessionView(session));
            DataContext = vm;
        }
    }
}