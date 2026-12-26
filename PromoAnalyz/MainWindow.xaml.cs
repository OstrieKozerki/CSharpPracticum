using System.Windows;
using System.Windows.Controls;
using PromoAnalyz.Services;
using PromoAnalyz.ViewModels;
using PromoAnalyz.Views;

namespace PromoAnalyz
{
    public partial class MainWindow : Window
    {
        private bool _analyticsLoaded;
        private bool _usersLoaded;
        private bool _profileLoaded;
        private bool _adminLoaded;
        private bool _settingsLoaded;

        public MainWindow()
        {
            InitializeComponent();
            ShowLogin();
        }

        public void Navigate(UserControl view)
        {
            MainContent.Content = view;
        }

        public void ShowLogin()
        {
            MainPanel.Visibility = Visibility.Collapsed;
            MainContent.Content = null;

            var view = new LoginView();
            view.DataContext = new LoginViewModel();
            Navigate(view);
        }

        public void ShowRegister()
        {
            MainPanel.Visibility = Visibility.Collapsed;
            MainContent.Content = null;

            var view = new RegisterView();
            view.DataContext = new RegisterViewModel();
            Navigate(view);
        }

        public void ShowDashboard()
        {
            if (!SessionContext.IsAuthenticated || SessionContext.CurrentUser.IsBanned)
            {
                ShowLogin();
                return;
            }

            MainContent.Content = null;
            MainPanel.Visibility = Visibility.Visible;

            _analyticsLoaded = false;
            _usersLoaded = false;
            _profileLoaded = false;
            _adminLoaded = false;
            _settingsLoaded = false;

            AdminTab.Visibility = SessionContext.IsAdmin ? Visibility.Visible : Visibility.Collapsed;

            var dash = new DashboardView();
            dash.DataContext = new DashboardViewModel();
            DashboardTab.Content = dash;
        }

        public void RefreshDashboard()
        {
            if (DashboardTab.Content is DashboardView view && view.DataContext is DashboardViewModel vm)
            {
                vm.Refresh();
            }
        }

        private void LoadAnalytics()
        {
            if (_analyticsLoaded) return;
            var view = new AnalyticsView();
            view.DataContext = new AnalyticsViewModel();
            AnalyticsTab.Content = view;
            _analyticsLoaded = true;
        }

        private void LoadUsers()
        {
            if (_usersLoaded) return;
            var view = new UsersView();
            view.DataContext = new UsersViewModel();
            UsersTab.Content = view;
            _usersLoaded = true;
        }

        private void LoadProfile()
        {
            if (_profileLoaded) return;
            var view = new ProfileView();
            view.DataContext = new ProfileViewModel();
            ProfileTab.Content = view;
            _profileLoaded = true;
        }

        private void LoadAdmin()
        {
            if (_adminLoaded) return;
            var view = new AdminView();
            view.DataContext = new AdminViewModel();
            AdminTab.Content = view;
            _adminLoaded = true;
        }

        private void LoadSettings()
        {
            if (_settingsLoaded) return;
            var view = new SettingsView();
            view.DataContext = new SettingsViewModel();
            SettingsTab.Content = view;
            _settingsLoaded = true;
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            SessionContext.Clear();
            ShowLogin();
        }

        private void Tabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Tabs == null || SessionContext.CurrentUser == null) return;

            if (Tabs.SelectedItem == AnalyticsTab) LoadAnalytics();
            else if (Tabs.SelectedItem == UsersTab) LoadUsers();
            else if (Tabs.SelectedItem == ProfileTab) LoadProfile();
            else if (Tabs.SelectedItem == AdminTab) LoadAdmin();
            else if (Tabs.SelectedItem == SettingsTab) LoadSettings();
        }
    }
}