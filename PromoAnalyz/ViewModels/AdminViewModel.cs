using System.Collections.ObjectModel;
using System.Windows.Input;
using PromoAnalyz.Data;
using PromoAnalyz.Models;

namespace PromoAnalyz.ViewModels
{
    public class AdminViewModel : ViewModelBase
    {
        private readonly UserRepository _repo = new UserRepository();

        public ObservableCollection<User> Users { get; } = new ObservableCollection<User>();

        public ICommand MakeUserCommand { get; }
        public ICommand MakeManagerCommand { get; }
        public ICommand MakeAdminCommand { get; }
        public ICommand ToggleBanCommand { get; }

        public AdminViewModel()
        {
            MakeManagerCommand = new RelayCommand(u => ChangeRole(u as User, Role.Manager));
            MakeAdminCommand = new RelayCommand(u => ChangeRole(u as User, Role.Admin));
            ToggleBanCommand = new RelayCommand(u => ToggleBan(u as User));

            Load();
        }

        private void Load()
        {
            Users.Clear();
            foreach (var u in _repo.GetAll())
                Users.Add(u);
        }

        private void ChangeRole(User user, Role role)
        {
            if (user == null) return;
            _repo.UpdateRole(user.UserId, role);
            Load();
        }

        private void ToggleBan(User user)
        {
            if (user == null) return;
            _repo.SetBanned(user.UserId, !user.IsBanned);
            Load();
        }
    }
}