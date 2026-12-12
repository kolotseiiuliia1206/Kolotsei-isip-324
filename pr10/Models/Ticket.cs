namespace CinemaApp.Models
{
    
    public class Ticket
    {
        public int Id { get; set; }              // Уникальный идентификатор
        public int UserId { get; set; }          // ID пользователя 
        public int SessionId { get; set; }       // ID сеанса
        public int SeatNumber { get; set; }      // Номер места
        public DateTime PurchaseDate { get; set; } // Дата покупки билета

        
        public User User { get; set; } = null!;      // Пользователь, купивший билет
        public Session Session { get; set; } = null!; // Сеанс, на который куплен билет
    }
}