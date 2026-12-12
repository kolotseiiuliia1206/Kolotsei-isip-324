using CinemaApp.Infrastructure;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace CinemaApp.ViewModels
{
    
    public class AuthViewModel : INotifyPropertyChanged
    {
        private string _login = string.Empty;
        private string _password = string.Empty;
        private string _email = string.Empty;
        private string _fullName = string.Empty;
        private bool _isLoginMode = true; // true — вход, false — регистрация
        private readonly AuthService _auth = new();
        private readonly SessionManager _session = SessionManager.Instance;

        public string Login
        {
            get => _login;
            set { _login = value; OnPropertyChanged(); }
        }
        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(); }
        }
        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(); }
        }
        public string FullName
        {
            get => _fullName;
            set { _fullName = value; OnPropertyChanged(); }
        }
        public bool IsLoginMode
        {
            get => _isLoginMode;
            set { _isLoginMode = value; OnPropertyChanged(); }
        }

        public ICommand SubmitCommand { get; }
        public ICommand ToggleModeCommand { get; }

        // успешный вход
        public event Action? LoginSuccessful;

        public AuthViewModel()
        {
            SubmitCommand = new RelayCommand(Submit, _ => !string.IsNullOrWhiteSpace(Login) && !string.IsNullOrWhiteSpace(Password));
            ToggleModeCommand = new RelayCommand(_ => IsLoginMode = !IsLoginMode);
        }

        // Обработка кнопки войти или зарегистрироваться
        private void Submit(object? parameter)
        {
            if (IsLoginMode)
            {
                // Режим входа
                var user = _auth.Login(Login, Password);
                if (user != null)
                {
                    _session.Login(user);
                    MessageBox.Show($"Добро пожаловать, {user.FullName}!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoginSuccessful?.Invoke();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                // Режим регистрации
                if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(FullName))
                {
                    MessageBox.Show("Заполните все поля", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (_auth.Register(Login, Password, Email, FullName))
                {
                    MessageBox.Show("Регистрация успешна! Теперь войдите.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    IsLoginMode = true; // Переключаем на режим входа
                }
                else
                {
                    MessageBox.Show("Логин уже занят", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}