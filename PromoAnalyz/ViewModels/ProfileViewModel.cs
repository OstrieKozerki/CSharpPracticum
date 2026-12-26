using System.Windows.Media;
using PromoAnalyz.Models;
using PromoAnalyz.Services;

namespace PromoAnalyz.ViewModels
{
    public class ProfileViewModel : ViewModelBase
    {
        public User CurrentUser => SessionContext.CurrentUser;

        private string _bio;
        public string Bio
        {
            get => _bio;
            set { _bio = value; OnPropertyChanged(); }
        }

        private string _status;
        public string Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(); }
        }

        private bool _isPublic;
        public bool IsPublic
        {
            get => _isPublic;
            set { _isPublic = value; OnPropertyChanged(); }
        }

        public string Login => CurrentUser?.Login ?? "";
        public string RegisteredAt => CurrentUser?.CreatedAt.ToString("dd.MM.yyyy HH:mm") ?? "";

        public string RoleText
        {
            get
            {
                if (CurrentUser == null) return "";
                switch (CurrentUser.Role)
                {
                    case Role.Admin: return "Админ";
                    case Role.Manager: return "Менеджер";
                    default: return "Пользователь";
                }
            }
        }

        public Brush RoleColor
        {
            get
            {
                if (CurrentUser == null) return Brushes.Black;
                switch (CurrentUser.Role)
                {
                    case Role.Admin: return Brushes.Red;
                    case Role.Manager: return Brushes.DodgerBlue;
                    default: return Brushes.Goldenrod;
                }
            }
        }

        public ProfileViewModel()
        {
            if (CurrentUser != null)
            {
                Bio = CurrentUser.Bio;
                Status = CurrentUser.Status;
                IsPublic = CurrentUser.IsPublic;
            }
        }
    }
}