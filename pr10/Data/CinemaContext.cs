using Microsoft.EntityFrameworkCore;
using CinemaApp.Models;

namespace CinemaApp.Data
{
    public class CinemaContext : DbContext
    {
        public DbSet<User> Users { get; set; }           // Пользователи
        public DbSet<Movie> Movies { get; set; }         // Фильмы
        public DbSet<Hall> Halls { get; set; }           // Залы
        public DbSet<Session> Sessions { get; set; }     // Сеансы
        public DbSet<Ticket> Tickets { get; set; }       // Билеты

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\MSSQLLocalDB;Database=CinemaDb;Trusted_Connection=True;TrustServerCertificate=True;",
                sqlServerOptions => sqlServerOptions.EnableRetryOnFailure()  // ← добавьте эту строку
            );
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Session>()
                .HasOne(s => s.Movie)
                .WithMany(m => m.Sessions)
                .HasForeignKey(s => s.MovieId)
                .OnDelete(DeleteBehavior.Restrict); // При удалении фильма сеансы не удаляются

            modelBuilder.Entity<Session>()
                .HasOne(s => s.Hall)
                .WithMany(h => h.Sessions)
                .HasForeignKey(s => s.HallId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.User)
                .WithMany(u => u.Tickets)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade); // При удалении пользователя билеты удаляются

            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Session)
                .WithMany(s => s.Tickets)
                .HasForeignKey(t => t.SessionId)
                .OnDelete(DeleteBehavior.Restrict);

            // Пользователи 
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Login = "admin", Password = "admin123", Email = "admin@cinema.ru", FullName = "Администратор Системы" },
                new User { Id = 2, Login = "user", Password = "user123", Email = "user@cinema.ru", FullName = "Иванов Иван Иванович" }
            );

            // Фильмы
            modelBuilder.Entity<Movie>().HasData(
                new Movie
                {
                    Id = 1,
                    Title = "Голодные игры: Баллада о змеях и певчих птицах",
                    Description = "История молодого Кориолана Сноу, который становится наставником трибьюта из Дистрикта 12 на 10-х Голодных играх. Ему поручено mentoring Люси Грэй Бэйрд, певицы из Дистрикта 12, но вскоре их отношения перерастают в нечто большее, чем просто наставничество.",
                    Rating = 7.0,
                    AgeRating = "12+",
                    ReleaseDate = new DateTime(2023, 11, 17),
                    Genres = "Фантастика, Приключения, Драма",
                    PosterUrl = "pack://application:,,,/Images/hungergames.jpg"
                },
                new Movie
                {
                    Id = 2,
                    Title = "Ёлки 10",
                    Description = "В канун Нового года судьбы людей из разных уголков страны переплетаются, и каждый получает шанс на маленькое чудо. Герои помогают друг другу поверить в волшебство праздника и найти истинное счастье в простых вещах.",
                    Rating = 6.3,
                    AgeRating = "12+",
                    ReleaseDate = new DateTime(2023, 12, 7),
                    Genres = "Комедия, Семейный",
                    PosterUrl = "pack://application:,,,/Images/yolki10.jpg"
                },
                new Movie
                {
                    Id = 3,
                    Title = "1+1: Новые горизонты",
                    Description = "Продолжение истории о дружбе и преодолении: герои сталкиваются с новыми вызовами и учатся видеть возможности там, где другие видят преграды. Вместе они открывают для себя мир заново и находят смысл жизни в помощи другим.",
                    Rating = 7.8,
                    AgeRating = "16+",
                    ReleaseDate = new DateTime(2024, 9, 20),
                    Genres = "Драма, Комедия",
                    PosterUrl = "pack://application:,,,/Images/one_plus_one.jpg"
                },
                new Movie
                {
                    Id = 4,
                    Title = "Три богатыря. Ни дня без подвига",
                    Description = "Алёша Попович, Добрыня Никитич и Илья Муромец снова в деле: каждый день — новое приключение и испытание на прочность дружбы. Богатырям предстоит спасти царство от новых злодеев и доказать, что настоящая дружба сильнее любых преград.",
                    Rating = 7.1,
                    AgeRating = "6+",
                    ReleaseDate = new DateTime(2024, 6, 12),
                    Genres = "Мультфильм, Приключения, Семейный",
                    PosterUrl = "pack://application:,,,/Images/bogatyri_daily.jpg"
                }
            );

            // Залы кинотеатра
            modelBuilder.Entity<Hall>().HasData(
                new Hall { Id = 1, Number = 1, Rating = 4.5, TotalSeats = 100 },
                new Hall { Id = 2, Number = 2, Rating = 4.8, TotalSeats = 150 },
                new Hall { Id = 3, Number = 3, Rating = 4.2, TotalSeats = 80 }
            );

            // Сеансы y
            modelBuilder.Entity<Session>().HasData(
                // Голодные игры — зал 1 
                new Session { Id = 1, MovieId = 1, HallId = 1, DateTime = new DateTime(2026, 12, 14, 18, 0, 0), Price = 450 },
                new Session { Id = 2, MovieId = 1, HallId = 1, DateTime = new DateTime(2026, 12, 14, 21, 0, 0), Price = 500 },
                new Session { Id = 10, MovieId = 1, HallId = 1, DateTime = new DateTime(2026, 12, 15, 18, 0, 0), Price = 450 },
                new Session { Id = 11, MovieId = 1, HallId = 1, DateTime = new DateTime(2026, 12, 15, 21, 0, 0), Price = 500 },
                new Session { Id = 12, MovieId = 1, HallId = 1, DateTime = new DateTime(2026, 12, 16, 18, 0, 0), Price = 450 },
                new Session { Id = 13, MovieId = 1, HallId = 1, DateTime = new DateTime(2026, 12, 16, 21, 0, 0), Price = 500 },
                new Session { Id = 14, MovieId = 1, HallId = 1, DateTime = new DateTime(2026, 12, 17, 19, 0, 0), Price = 500 },
                new Session { Id = 15, MovieId = 1, HallId = 1, DateTime = new DateTime(2026, 12, 18, 20, 0, 0), Price = 550 },

                // Ёлки 10 — зал 2 
                new Session { Id = 3, MovieId = 2, HallId = 2, DateTime = new DateTime(2026, 12, 15, 17, 0, 0), Price = 400 },
                new Session { Id = 4, MovieId = 2, HallId = 2, DateTime = new DateTime(2026, 12, 15, 20, 0, 0), Price = 450 },
                new Session { Id = 5, MovieId = 2, HallId = 2, DateTime = new DateTime(2026, 12, 16, 18, 0, 0), Price = 500 },
                new Session { Id = 16, MovieId = 2, HallId = 2, DateTime = new DateTime(2026, 12, 17, 17, 0, 0), Price = 400 },
                new Session { Id = 17, MovieId = 2, HallId = 2, DateTime = new DateTime(2026, 12, 17, 20, 0, 0), Price = 450 },
                new Session { Id = 18, MovieId = 2, HallId = 2, DateTime = new DateTime(2026, 12, 18, 18, 0, 0), Price = 500 },
                new Session { Id = 19, MovieId = 2, HallId = 2, DateTime = new DateTime(2026, 12, 19, 17, 0, 0), Price = 450 },
                new Session { Id = 20, MovieId = 2, HallId = 2, DateTime = new DateTime(2026, 12, 19, 20, 0, 0), Price = 500 },

                // 1+1: Новые горизонты — зал 3
                new Session { Id = 6, MovieId = 3, HallId = 3, DateTime = new DateTime(2026, 12, 14, 19, 0, 0), Price = 500 },
                new Session { Id = 7, MovieId = 3, HallId = 3, DateTime = new DateTime(2026, 12, 16, 21, 0, 0), Price = 550 },
                new Session { Id = 21, MovieId = 3, HallId = 3, DateTime = new DateTime(2026, 12, 17, 19, 0, 0), Price = 500 },
                new Session { Id = 22, MovieId = 3, HallId = 3, DateTime = new DateTime(2026, 12, 18, 21, 0, 0), Price = 550 },
                new Session { Id = 23, MovieId = 3, HallId = 3, DateTime = new DateTime(2026, 12, 19, 19, 0, 0), Price = 500 },

                // Три богатыря — зал 1 
                new Session { Id = 8, MovieId = 4, HallId = 1, DateTime = new DateTime(2026, 12, 15, 12, 0, 0), Price = 350 },
                new Session { Id = 9, MovieId = 4, HallId = 1, DateTime = new DateTime(2026, 12, 16, 14, 0, 0), Price = 400 },
                new Session { Id = 24, MovieId = 4, HallId = 1, DateTime = new DateTime(2026, 12, 17, 12, 0, 0), Price = 350 },
                new Session { Id = 25, MovieId = 4, HallId = 1, DateTime = new DateTime(2026, 12, 17, 14, 0, 0), Price = 400 },
                new Session { Id = 26, MovieId = 4, HallId = 1, DateTime = new DateTime(2026, 12, 18, 12, 0, 0), Price = 350 },
                new Session { Id = 27, MovieId = 4, HallId = 1, DateTime = new DateTime(2026, 12, 19, 12, 0, 0), Price = 400 },
                new Session { Id = 28, MovieId = 4, HallId = 1, DateTime = new DateTime(2026, 12, 19, 14, 0, 0), Price = 400 }
            );
        }
    }
}