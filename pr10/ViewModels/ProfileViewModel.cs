using CinemaApp.Data;
using CinemaApp.Infrastructure;
using CinemaApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace CinemaApp.ViewModels
{
    public class ProfileViewModel : INotifyPropertyChanged
    {
        private readonly SessionManager _sessionMgr = SessionManager.Instance;

        public string FullName { get; } = string.Empty;
        public string Email { get; } = string.Empty;
        public string Login { get; } = string.Empty;

        public ObservableCollection<Ticket> Tickets { get; } = new();

        public ICommand LogoutCommand { get; }

        public event Action? LoggedOut;

        public ProfileViewModel()
        {
            // Проверяем, что пользователь авторизован
            if (_sessionMgr.CurrentUser == null)
            {
                MessageBox.Show("Пользователь не авторизован!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                FullName = "Неизвестно";
                Email = "Неизвестно";
                Login = "Неизвестно";
                LogoutCommand = new RelayCommand(_ => { });
                return;
            }

            var user = _sessionMgr.CurrentUser;
            FullName = user.FullName;
            Email = user.Email;
            Login = user.Login;

            LogoutCommand = new RelayCommand(_ => Logout());

            LoadTickets();
        }

        private void LoadTickets()
        {
            using var db = new CinemaContext();
            var tickets = db.Tickets
                .Include(t => t.Session)              
                    .ThenInclude(s => s.Movie)        
                .Include(t => t.Session)              
                    .ThenInclude(s => s.Hall)        
                .Where(t => t.UserId == _sessionMgr.CurrentUser!.Id)
                .ToList();

            Tickets.Clear();
            foreach (var t in tickets) Tickets.Add(t);
        }

        private void Logout()
        {
            _sessionMgr.Logout();
            LoggedOut?.Invoke();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}