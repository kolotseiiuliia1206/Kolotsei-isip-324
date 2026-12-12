using System.Collections.ObjectModel; 
namespace CinemaApp.Models
{
    // 
    public class Session
    {
        public int Id { get; set; }              // Уникальный идентификатор
        public int MovieId { get; set; }         // ID фильма 
        public int HallId { get; set; }          // ID зала 
        public DateTime DateTime { get; set; }   // Дата и время начала сеанса
        public decimal Price { get; set; }       // Цена билета

        
        public Movie Movie { get; set; } = null!;    // Фильм, который показывают
        public Hall Hall { get; set; } = null!;      // Зал, где показывают

        
        public ObservableCollection<Ticket> Tickets { get; set; } = new();
    }
}