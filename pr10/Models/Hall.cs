using System.Collections.ObjectModel; 
namespace CinemaApp.Models
{
    
    public class Hall
    {
        public int Id { get; set; }                    // Уникальный идентификатор
        public int Number { get; set; }                // Номер зала 
        public double Rating { get; set; }             // Рейтинг зала 
        public int TotalSeats { get; set; }            // Общее количество мест

        
        public ObservableCollection<Session> Sessions { get; set; } = new();
    }
}