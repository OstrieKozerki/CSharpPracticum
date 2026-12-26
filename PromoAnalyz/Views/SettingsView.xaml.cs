using System.Windows;
using System.Windows.Controls;
using PromoAnalyz.ViewModels;

namespace PromoAnalyz.Views
{
    public partial class SettingsView : UserControl
    {
        public SettingsView()
        {
            InitializeComponent();
        }

        private void ChangePassword_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is SettingsViewModel vm)
            {
                vm.OldPassword = OldPwdBox.Password;
                vm.NewPassword = NewPwdBox.Password;
                vm.RepeatPassword = RepeatPwdBox.Password;
                vm.ChangePasswordCommand.Execute(null);
            }
        }
    }
}