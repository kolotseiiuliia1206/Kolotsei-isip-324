using CinemaApp.Data;
using CinemaApp.Infrastructure;
using CinemaApp.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace CinemaApp.ViewModels
{
    // Вспомогательный класс для ряда мест
    public class SeatRow
    {
        public int RowNumber { get; set; }
        public ObservableCollection<SeatInfo> Seats { get; set; } = new();
    }

    // Вспомогательный класс для информации о месте
    public class SeatInfo
    {
        public int SeatNumber { get; set; }
    }

    public class SessionViewModel : INotifyPropertyChanged
    {
        private Session _session = null!;
        private int _selectedSeat;
        private readonly SessionManager _sessionMgr = SessionManager.Instance;

        public Session Session
        {
            get => _session;
            set { _session = value; OnPropertyChanged(); }
        }

        public int SelectedSeat
        {
            get => _selectedSeat;
            set { _selectedSeat = value; OnPropertyChanged(); }
        }

        public ObservableCollection<int> OccupiedSeats { get; } = new();
        public ObservableCollection<int> AllSeats { get; } = new();

        // Новое свойство — список рядов
        public ObservableCollection<SeatRow> Rows { get; } = new();

        public ICommand SelectSeatCommand { get; }
        public ICommand CheckoutCommand { get; }

        public event Action<int>? CheckoutRequested;

        public SessionViewModel(Session session)
        {
            Session = session;
            SelectSeatCommand = new RelayCommand(SelectSeat);
            CheckoutCommand = new RelayCommand(_ => Checkout(), _ => SelectedSeat > 0 && !OccupiedSeats.Contains(SelectedSeat));

            LoadSeats();
        }

        private void LoadSeats()
        {
            using var db = new CinemaContext();
            var hall = db.Halls.Find(Session.HallId);
            if (hall == null) return;

            // Заполняем список всех мест
            AllSeats.Clear();
            for (int i = 1; i <= hall.TotalSeats; i++)
            {
                AllSeats.Add(i);
            }

            // Получаем занятые места
            var occupied = db.Tickets
                .Where(t => t.SessionId == Session.Id)
                .Select(t => t.SeatNumber)
                .ToList();

            OccupiedSeats.Clear();
            foreach (var seat in occupied) OccupiedSeats.Add(seat);

            // Создаём ряды по 20 мест
            Rows.Clear();
            int seatsPerRow = 20;
            int totalRows = (hall.TotalSeats + seatsPerRow - 1) / seatsPerRow;

            for (int row = 1; row <= totalRows; row++)
            {
                var seatRow = new SeatRow { RowNumber = row };
                int startSeat = (row - 1) * seatsPerRow + 1;
                int endSeat = Math.Min(row * seatsPerRow, hall.TotalSeats);

                for (int seat = startSeat; seat <= endSeat; seat++)
                {
                    seatRow.Seats.Add(new SeatInfo { SeatNumber = seat });
                }

                Rows.Add(seatRow);
            }
        }

        private void SelectSeat(object? parameter)
        {
            if (parameter is int seat)
            {
                if (OccupiedSeats.Contains(seat))
                {
                    MessageBox.Show("Это место уже занято", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                SelectedSeat = seat;
            }
        }

        private void Checkout()
        {
            if (!_sessionMgr.IsLoggedIn)
            {
                MessageBox.Show("Для покупки билета нужно войти в аккаунт", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            CheckoutRequested?.Invoke(SelectedSeat);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}