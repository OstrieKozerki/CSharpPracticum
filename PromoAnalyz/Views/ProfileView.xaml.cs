using System.Windows;
using System.Windows.Controls;
using PromoAnalyz.Data;
using PromoAnalyz.Services;
using PromoAnalyz.ViewModels;

namespace PromoAnalyz.Views
{
    public partial class ProfileView : UserControl
    {
        public ProfileView()
        {
            InitializeComponent();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is ProfileViewModel vm && SessionContext.CurrentUser != null)
            {
                var repo = new UserRepository();
                repo.UpdateProfile(SessionContext.CurrentUser.UserId, vm.Bio, vm.Status, vm.IsPublic, vm.CurrentUser.AvatarColor);

                SessionContext.CurrentUser.Bio = vm.Bio;
                SessionContext.CurrentUser.Status = vm.Status;
                SessionContext.CurrentUser.IsPublic = vm.IsPublic;

                AppEvents.RaiseProfileUpdated();

                MessageBox.Show("Профиль сохранён");
            }
        }
    }
}