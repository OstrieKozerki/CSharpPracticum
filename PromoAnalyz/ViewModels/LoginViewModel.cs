using PromoAnalyz;
using PromoAnalyz.Services;
using System;
using System.Windows;
using PromoAnalyz.Helpers;
using System.Windows.Input;

namespace PromoAnalyz.ViewModels
{
    public class LoginViewModel : ViewModelBase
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

        public ICommand LoginCommand { get; }
        public ICommand GoToRegisterCommand { get; }

        public LoginViewModel()
        {
            LoginCommand = new RelayCommand(_ => DoLogin());
            GoToRegisterCommand = new RelayCommand(_ =>
            {
                var main = Application.Current.MainWindow as MainWindow;
                main?.ShowRegister();
            });
        }

        private void DoLogin()
        {
            Error = null;
            try
            {
                if (!_auth.Login(Login, PasswordBoxHelper.Password))
                {
                    Error = "Неверный логин или пароль";
                    return;
                }

                var main = Application.Current.MainWindow as MainWindow;
                if (main == null) { Error = "MainWindow == null"; return; }

                main.ShowDashboard();
            }
            catch (Exception ex)
            {
                Error = ex.Message + "\n" + ex.StackTrace;
            }
        }
    }
}