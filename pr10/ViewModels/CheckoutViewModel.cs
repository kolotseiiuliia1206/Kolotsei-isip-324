using CinemaApp.Data;
using CinemaApp.Infrastructure;
using CinemaApp.Models;
using System.Windows;
using System.Windows.Input;

namespace CinemaApp.ViewModels
{
    // страница оформления билета
    public class CheckoutViewModel
    {
        private readonly Session _session;
        private readonly int _seatNumber;
        private readonly SessionManager _sessionMgr = SessionManager.Instance;

        // Данные для отображения
        public string MovieTitle { get; }
        public int HallNumber { get; }
        public string SessionDateTime { get; }
        public int SeatNumber { get; }
        public decimal Price { get; }

        public ICommand ConfirmCommand { get; }
        public ICommand CancelCommand { get; }

        // События
        public event Action? TicketPurchased;
        public event Action? Cancelled;

        public CheckoutViewModel(Session session, int seatNumber)
        {
            _session = session;
            _seatNumber = seatNumber;

            // Загружаем данные для отображения
            using var db = new CinemaContext();
            var movie = db.Movies.Find(session.MovieId);
            var hall = db.Halls.Find(session.HallId);

            MovieTitle = movie?.Title ?? "Неизвестно";
            HallNumber = hall?.Number ?? 0;
            SessionDateTime = session.DateTime.ToString("dd.MM.yyyy HH:mm");
            SeatNumber = seatNumber;
            Price = session.Price;

            ConfirmCommand = new RelayCommand(Confirm);
            CancelCommand = new RelayCommand(_ => Cancelled?.Invoke());
        }

        // Подтверждение покупки
        private void Confirm(object? parameter)
        {
            using var db = new CinemaContext();

            // Создаём билет
            var ticket = new Ticket
            {
                UserId = _sessionMgr.CurrentUser!.Id,
                SessionId = _session.Id,
                SeatNumber = _seatNumber,
                PurchaseDate = DateTime.Now
            };

            db.Tickets.Add(ticket);
            db.SaveChanges();

            MessageBox.Show($"Билет успешно куплен!\nМесто: {_seatNumber}\nФильм: {MovieTitle}",
                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

            TicketPurchased?.Invoke();
        }

        // Отмена
        private void Cancel(object? parameter) => Cancelled?.Invoke();
    }
}