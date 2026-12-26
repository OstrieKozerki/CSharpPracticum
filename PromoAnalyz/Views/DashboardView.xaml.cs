using System.Windows;
using System.Windows.Controls;
using PromoAnalyz.ViewModels;

namespace PromoAnalyz.Views
{
    public partial class DashboardView : UserControl
    {
        public DashboardView()
        {
            InitializeComponent();
        }

        private void ApplyColumns_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is DashboardViewModel vm)
            {
                ColChannel.Visibility = vm.ShowChannel ? Visibility.Visible : Visibility.Collapsed;
                ColTopic.Visibility = vm.ShowTopic ? Visibility.Visible : Visibility.Collapsed;
                ColUrl.Visibility = vm.ShowUrl ? Visibility.Visible : Visibility.Collapsed;
                ColAudience.Visibility = vm.ShowAudience ? Visibility.Visible : Visibility.Collapsed;
                ColPlatform.Visibility = vm.ShowPlatform ? Visibility.Visible : Visibility.Collapsed;
                ColBlogger.Visibility = vm.ShowBlogger ? Visibility.Visible : Visibility.Collapsed;
                ColFormat.Visibility = vm.ShowFormat ? Visibility.Visible : Visibility.Collapsed;
                ColStatus.Visibility = vm.ShowStatus ? Visibility.Visible : Visibility.Collapsed;
                ColPromo.Visibility = vm.ShowPromo ? Visibility.Visible : Visibility.Collapsed;
                ColReach.Visibility = vm.ShowReach ? Visibility.Visible : Visibility.Collapsed;
                ColViews.Visibility = vm.ShowViews ? Visibility.Visible : Visibility.Collapsed;
                ColLikes.Visibility = vm.ShowLikes ? Visibility.Visible : Visibility.Collapsed;
                ColComments.Visibility = vm.ShowComments ? Visibility.Visible : Visibility.Collapsed;
                ColReposts.Visibility = vm.ShowReposts ? Visibility.Visible : Visibility.Collapsed;
                ColClicks.Visibility = vm.ShowClicks ? Visibility.Visible : Visibility.Collapsed;
                ColER.Visibility = vm.ShowER ? Visibility.Visible : Visibility.Collapsed;
                ColCTR.Visibility = vm.ShowCTR ? Visibility.Visible : Visibility.Collapsed;
                ColCost.Visibility = vm.ShowCostPerContact ? Visibility.Visible : Visibility.Collapsed;
            }
        }
    }
}