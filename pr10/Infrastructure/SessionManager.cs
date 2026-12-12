using CinemaApp.Models; 

namespace CinemaApp.Infrastructure
{
    
    public class SessionManager
    {
        private static SessionManager? _instance; 
        public static SessionManager Instance => _instance ??= new SessionManager(); 

        // Текущий авторизованный пользователь 
        public User? CurrentUser { get; private set; }

        
        public event Action? UserChanged;

        
        public void Login(User user)
        {
            CurrentUser = user;
            UserChanged?.Invoke(); // Сообщаем что пользователь вошёл
        }

        // очищаем текущего пользователя
        public void Logout()
        {
            CurrentUser = null;
            UserChanged?.Invoke(); // Сообщаем  что пользователь вышел
        }

        // Проверка авторизован ли пользователь
        public bool IsLoggedIn => CurrentUser != null;
    }
}