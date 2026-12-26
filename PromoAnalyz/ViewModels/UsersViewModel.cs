using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Media;
using PromoAnalyz.Data;
using PromoAnalyz.Models;
using PromoAnalyz.Services;

namespace PromoAnalyz.ViewModels
{
    public class UsersViewModel : ViewModelBase
    {
        private readonly UserRepository _repo = new UserRepository();

        public ObservableCollection<User> Users { get; } = new ObservableCollection<User>();

        private User _selectedUser;
        public User SelectedUser
        {
            get => _selectedUser;
            set
            {
                _selectedUser = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(SelectedRoleText));
                OnPropertyChanged(nameof(SelectedRoleColor));
            }
        }

        public string SelectedRoleText
        {
            get
            {
                if (SelectedUser == null) return "";
                switch (SelectedUser.Role)
                {
                    case Role.Admin: return "Админ";
                    case Role.Manager: return "Менеджер";
                    default: return "Пользователь";
                }
            }
        }

        public Brush SelectedRoleColor
        {
            get
            {
                if (SelectedUser == null) return Brushes.Black;
                switch (SelectedUser.Role)
                {
                    case Role.Admin: return Brushes.Red;
                    case Role.Manager: return Brushes.DodgerBlue;
                    default: return Brushes.Goldenrod;
                }
            }
        }

        public UsersViewModel()
        {
            Load();
            AppEvents.ProfileUpdated += Reload;
        }

        private void Load()
        {
            Users.Clear();

            var list = (SessionContext.IsManager || SessionContext.IsAdmin)
                ? _repo.GetAll()
                : _repo.GetPublicUsers();

            foreach (var u in list)
                Users.Add(u);
        }

        private void Reload()
        {
            var selectedId = SelectedUser?.UserId;

            Load();

            if (selectedId.HasValue)
                SelectedUser = Users.FirstOrDefault(u => u.UserId == selectedId.Value);
        }
    }
}