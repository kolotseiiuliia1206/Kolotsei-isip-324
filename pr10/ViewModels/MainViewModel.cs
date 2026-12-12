using CinemaApp.Data;              
using CinemaApp.Models;            
using CinemaApp.Infrastructure;    
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace CinemaApp.ViewModels
{
    //  загружает фильмы, поиск, сортировка
    public class MainViewModel : INotifyPropertyChanged
    {
        private string _searchText = string.Empty;
        private string _sortBy = "Название";
        private readonly SessionManager _session = SessionManager.Instance;

        // Список фильмов для отображения
        public ObservableCollection<Movie> Movies { get; } = new();

        // Поле поиска
        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); ApplyFilters(); }
        }

        
        public string SortBy
        {
            get => _sortBy;
            set { _sortBy = value; OnPropertyChanged(); ApplyFilters(); }
        }

        
        public ICommand SearchCommand { get; }
        public ICommand OpenMovieCommand { get; }
        public ICommand OpenProfileCommand { get; }
        public ICommand OpenAuthCommand { get; }

        //  переход на другую страницу
        public event Action<Movie?>? MovieSelected;
        public event Action? ProfileRequested;
        public event Action? AuthRequested;

        public MainViewModel()
        {
            SearchCommand = new RelayCommand(_ => ApplyFilters());
            OpenMovieCommand = new RelayCommand(OpenMovie);
            OpenProfileCommand = new RelayCommand(_ => ProfileRequested?.Invoke(), _ => _session.IsLoggedIn);
            OpenAuthCommand = new RelayCommand(_ => AuthRequested?.Invoke());

            LoadMovies();
        }

        // Загрузка фильмов из БД
        private void LoadMovies()
        {
            using var db = new CinemaContext();
            var movies = db.Movies.ToList();
            Movies.Clear();
            foreach (var m in movies) Movies.Add(m);
        }

        // Применение поиска и сортировки
        private void ApplyFilters()
        {
            using var db = new CinemaContext();
            var query = db.Movies.AsQueryable();

            // Поиск по названию
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                query = query.Where(m => m.Title.ToLower().Contains(SearchText.ToLower()));
            }

            // Сортировка
            var movies = _sortBy == "Рейтинг"
                ? query.OrderByDescending(m => m.Rating).ToList()
                : query.OrderBy(m => m.Title).ToList();

            Movies.Clear();
            foreach (var m in movies) Movies.Add(m);
        }

        // Открыть страницу фильма
        private void OpenMovie(object? parameter)
        {
            if (parameter is Movie movie)
                MovieSelected?.Invoke(movie);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}