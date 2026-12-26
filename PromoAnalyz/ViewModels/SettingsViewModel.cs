using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Input;
using PromoAnalyz.Data;
using PromoAnalyz.Security;
using PromoAnalyz.Services;

namespace PromoAnalyz.ViewModels
{
    public class CompanyItem : ViewModelBase
    {
        private bool _isHidden;
        public int CompanyId { get; set; }
        public string Name { get; set; }
        public bool IsHidden { get => _isHidden; set { _isHidden = value; OnPropertyChanged(); } }
    }

    public class SettingsViewModel : ViewModelBase
    {
        private readonly UserRepository _users = new UserRepository();
        private readonly UserSettingsRepository _settings = new UserSettingsRepository();

        private string _status;
        public string Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(); }
        }

        public ObservableCollection<CompanyItem> Companies { get; } = new ObservableCollection<CompanyItem>();

        public ICommand CheckDbCommand { get; }
        public ICommand SaveCompaniesCommand { get; }
        public ICommand ChangePasswordCommand { get; }

        private string _oldPwd, _newPwd, _repeatPwd;
        public string OldPassword { get => _oldPwd; set { _oldPwd = value; OnPropertyChanged(); } }
        public string NewPassword { get => _newPwd; set { _newPwd = value; OnPropertyChanged(); } }
        public string RepeatPassword { get => _repeatPwd; set { _repeatPwd = value; OnPropertyChanged(); } }

        public SettingsViewModel()
        {
            CheckDbCommand = new RelayCommand(_ => CheckDb());
            SaveCompaniesCommand = new RelayCommand(_ => SaveCompanies());
            ChangePasswordCommand = new RelayCommand(_ => ChangePassword());

            LoadCompanies();
        }

        private void CheckDb()
        {
            try
            {
                using (var conn = DbConnectionFactory.Create())
                {
                    conn.Open();
                    using (var cmd = new System.Data.SqlClient.SqlCommand("SELECT 1", conn))
                        cmd.ExecuteScalar();
                }
                Status = "Подключение к БД: OK";
            }
            catch (System.Exception ex)
            {
                Status = "Ошибка БД: " + ex.Message;
            }
        }

        private void LoadCompanies()
        {
            Companies.Clear();
            var hidden = SessionContext.CurrentUser != null
                ? _settings.GetHiddenCompanyIds(SessionContext.CurrentUser.UserId)
                : new List<int>();

            using (var conn = DbConnectionFactory.Create())
            {
                conn.Open();
                using (var cmd = new System.Data.SqlClient.SqlCommand("SELECT CompanyId, Name FROM dbo.Companies ORDER BY Name", conn))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        var id = r.GetInt32(0);
                        Companies.Add(new CompanyItem
                        {
                            CompanyId = id,
                            Name = r.GetString(1),
                            IsHidden = hidden.Contains(id)
                        });
                    }
                }
            }
        }

        private void SaveCompanies()
        {
            if (SessionContext.CurrentUser == null) return;

            var hidden = new List<int>();
            foreach (var c in Companies)
                if (c.IsHidden) hidden.Add(c.CompanyId);

            _settings.SaveHiddenCompanyIds(SessionContext.CurrentUser.UserId, hidden);
            Status = "Скрытые компании сохранены";

            var main = System.Windows.Application.Current.MainWindow as MainWindow;
            main?.RefreshDashboard();
        }

        private void ChangePassword()
        {
            if (SessionContext.CurrentUser == null) return;

            if (string.IsNullOrWhiteSpace(OldPassword) || string.IsNullOrWhiteSpace(NewPassword))
            {
                Status = "Заполните все поля";
                return;
            }

            if (NewPassword.Length < 6)
            {
                Status = "Пароль слишком короткий";
                return;
            }

            if (NewPassword != RepeatPassword)
            {
                Status = "Пароли не совпадают";
                return;
            }

            var user = _users.GetById(SessionContext.CurrentUser.UserId);
            if (user == null || !PasswordHasher.Verify(OldPassword, user.PasswordHash, user.PasswordSalt))
            {
                Status = "Старый пароль неверен";
                return;
            }

            var (hash, salt) = PasswordHasher.HashPassword(NewPassword);
            _users.UpdatePassword(user.UserId, hash, salt);
            Status = "Пароль изменён";
        }
    }
}