using CinemaApp.Data;        
using CinemaApp.Models;      
using System.Linq;           
namespace CinemaApp.Infrastructure
{
    
    public class AuthService
    {
        // проверяет логин и пароль, возвращает пользователя или null
        public User? Login(string login, string password)
        {
            using var db = new CinemaContext(); 

            // Ищем пользователя с таким логином и паролем
            var user = db.Users.FirstOrDefault(u => u.Login == login && u.Password == password);

            return user; // Если нашёл — вернёт пользователя, иначе null
        }

        //  создаёт нового пользователя
        public bool Register(string login, string password, string email, string fullName)
        {
            using var db = new CinemaContext(); // Создаём подключение к БД

            // Проверяем, не занят ли логин
            if (db.Users.Any(u => u.Login == login))
            {
                return false; // Логин уже занят — регистрация не удалась
            }

            // Создаём нового пользователя
            var newUser = new User
            {
                Login = login,
                Password = password, 
                FullName = fullName
            };

            db.Users.Add(newUser); // Добавляем в базу
            db.SaveChanges();      // Сохраняем изменения

            return true; // Регистрация успешна
        }
    }
}