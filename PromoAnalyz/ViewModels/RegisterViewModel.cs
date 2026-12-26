using System.Windows;
using System.Windows.Input;
using PromoAnalyz.Helpers;
using PromoAnalyz.Services;

namespace PromoAnalyz.ViewModels
{
    public class RegisterViewModel : ViewModelBase
    {
        private readonly AuthService _auth = new AuthService();

        private string _login;
        public string Login
        {
            get => _login;
            set { _login = value; OnPropertyChanged(); }
        }

        private string _error;
        public string Error
        {
            get => _error;
            set { _error = value; OnPropertyChanged(); }
        }

        public ICommand RegisterCommand { get; }
        public ICommand BackToLoginCommand { get; }

        public RegisterViewModel()
        {
            RegisterCommand = new RelayCommand(_ => DoRegister());
            BackToLoginCommand = new RelayCommand(_ => GoBack());
        }

        private void DoRegister()
        {
            Error = null;

            if (string.IsNullOrWhiteSpace(Login))
            {
                Error = "Введите логин";
                return;
            }

            if (string.IsNullOrWhiteSpace(PasswordBoxHelper.Password) || PasswordBoxHelper.Password.Length < 6)
            {
                Error = "Пароль должен быть не короче 6 символов";
                return;
            }

            if (_auth.Register(Login, PasswordBoxHelper.Password))
            {
                MessageBox.Show("Пользователь зарегистрирован. Теперь войдите.");
                GoBack();
            }
            else
            {
                Error = "Пользователь с таким логином уже существует";
            }
        }

        private void GoBack()
        {
            var main = Application.Current.MainWindow as MainWindow;
            main?.ShowLogin();
        }
    }
}