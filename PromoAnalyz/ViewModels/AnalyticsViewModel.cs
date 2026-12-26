using System.Collections.ObjectModel;
using PromoAnalyz.Data;
using PromoAnalyz.Models;

namespace PromoAnalyz.ViewModels
{
    public class AnalyticsViewModel : ViewModelBase
    {
        private readonly IntegrationRepository _repo = new IntegrationRepository();

        public ObservableCollection<FormatStat> Formats { get; } = new ObservableCollection<FormatStat>();

        public AnalyticsViewModel()
        {
            foreach (var f in _repo.GetFormatComparison())
                Formats.Add(f);
        }
    }
}