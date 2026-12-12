using System.Collections.ObjectModel; 

namespace CinemaApp.Models
{
    
    public class Movie
    {
        public int Id { get; set; }                              // Уникальный идентификатор
        public string Title { get; set; } = string.Empty;        // Название фильма
        public string Description { get; set; } = string.Empty;  // Краткое описание
        public double Rating { get; set; }                       // Рейтинг 
        public string AgeRating { get; set; } = string.Empty;    // Возрастной рейтинг 
        public DateTime ReleaseDate { get; set; }                // Дата начала показа
        public string Genres { get; set; } = string.Empty;       // Жанры 
        public string PosterUrl { get; set; } = string.Empty;    

        
        public ObservableCollection<Session> Sessions { get; set; } = new();
    }
}