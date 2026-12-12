using System.Collections.ObjectModel; 

namespace CinemaApp.Models
{
    // Пользователь кинотеатра — тот, кто покупает билеты
    public class User
    {
        public int Id { get; set; }                    // Уникальный идентификатор
        public string Login { get; set; } = string.Empty;   // Логин для входа
        public string Password { get; set; } = string.Empty; // Пароль 
        public string Email { get; set; } = string.Empty;    // Email
        public string FullName { get; set; } = string.Empty; // ФИО

        
        public ObservableCollection<Ticket> Tickets { get; set; } = new();
    }
}