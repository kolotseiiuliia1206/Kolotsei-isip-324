using CinemaApp.Data;
using CinemaApp.Infrastructure;
using CinemaApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace CinemaApp.ViewModels
{
    // показывает информацию и список сеансов
    public class MovieDetailViewModel : INotifyPropertyChanged
    {
        private Movie _movie = null!;
        public Movie Movie
        {
            get => _movie;
            set { _movie = value; OnPropertyChanged(); }
        }

        // Список сеансов этого фильма
        public ObservableCollection<Session> Sessions { get; } = new();

        
        public ICommand SelectSessionCommand { get; }

        // переход на страницу сеанса
        public event Action<Session?>? SessionSelected;

        public MovieDetailViewModel(Movie movie)
        {
            Movie = movie;
            SelectSessionCommand = new RelayCommand(SelectSession);
            LoadSessions();
        }

        // Загрузка сеансов фильма из БД
        private void LoadSessions()
        {
            using var db = new CinemaContext();
            var sessions = db.Sessions
                .Include(s => s.Hall)  // ← добавьте эту строку
                .Where(s => s.MovieId == Movie.Id)
                .OrderBy(s => s.DateTime)
                .ToList();

            Sessions.Clear();
            foreach (var s in sessions) Sessions.Add(s);
        }

        // Выбор сеанса
        private void SelectSession(object? parameter)
        {
            if (parameter is Session session)
                SessionSelected?.Invoke(session);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}