using PromoAnalyz.Data;
using PromoAnalyz.Models;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using PromoAnalyz.Services;

namespace PromoAnalyz.ViewModels
{
    public class DashboardViewModel : ViewModelBase
    {
        private readonly IntegrationRepository _repo = new IntegrationRepository();
        private readonly UserSettingsRepository _settings = new UserSettingsRepository();
        private List<Integration> _all = new List<Integration>();

        public ObservableCollection<Integration> Integrations { get; } = new ObservableCollection<Integration>();

        public List<string> Companies { get; private set; }
        public List<string> Topics { get; private set; }
        public List<string> Formats { get; private set; }
        public List<string> Statuses { get; private set; }
        public List<string> PromoOptions { get; } = new List<string> { "Все", "Только промо", "Без промо" };

        private string _selectedCompany;
        public string SelectedCompany { get => _selectedCompany; set { _selectedCompany = value; OnPropertyChanged(); ApplyFilters(); } }

        private string _selectedTopic;
        public string SelectedTopic { get => _selectedTopic; set { _selectedTopic = value; OnPropertyChanged(); ApplyFilters(); } }

        private string _selectedFormat;
        public string SelectedFormat { get => _selectedFormat; set { _selectedFormat = value; OnPropertyChanged(); ApplyFilters(); } }

        private string _selectedStatus;
        public string SelectedStatus { get => _selectedStatus; set { _selectedStatus = value; OnPropertyChanged(); ApplyFilters(); } }

        private string _selectedPromoText = "Все";
        public string SelectedPromoText { get => _selectedPromoText; set { _selectedPromoText = value; OnPropertyChanged(); ApplyFilters(); } }

        private bool _showChannel = true;
        public bool ShowChannel { get => _showChannel; set { _showChannel = value; OnPropertyChanged(); } }

        private bool _showTopic = true;
        public bool ShowTopic { get => _showTopic; set { _showTopic = value; OnPropertyChanged(); } }

        private bool _showUrl = true;
        public bool ShowUrl { get => _showUrl; set { _showUrl = value; OnPropertyChanged(); } }

        private bool _showAudience = true;
        public bool ShowAudience { get => _showAudience; set { _showAudience = value; OnPropertyChanged(); } }

        private bool _showPlatform = true;
        public bool ShowPlatform { get => _showPlatform; set { _showPlatform = value; OnPropertyChanged(); } }

        private bool _showBlogger = true;
        public bool ShowBlogger { get => _showBlogger; set { _showBlogger = value; OnPropertyChanged(); } }

        private bool _showFormat = true;
        public bool ShowFormat { get => _showFormat; set { _showFormat = value; OnPropertyChanged(); } }

        private bool _showStatus = true;
        public bool ShowStatus { get => _showStatus; set { _showStatus = value; OnPropertyChanged(); } }

        private bool _showPromo = true;
        public bool ShowPromo { get => _showPromo; set { _showPromo = value; OnPropertyChanged(); } }

        private bool _showReach = true;
        public bool ShowReach { get => _showReach; set { _showReach = value; OnPropertyChanged(); } }

        private bool _showViews = true;
        public bool ShowViews { get => _showViews; set { _showViews = value; OnPropertyChanged(); } }

        private bool _showLikes = true;
        public bool ShowLikes { get => _showLikes; set { _showLikes = value; OnPropertyChanged(); } }

        private bool _showComments = true;
        public bool ShowComments { get => _showComments; set { _showComments = value; OnPropertyChanged(); } }

        private bool _showReposts = true;
        public bool ShowReposts { get => _showReposts; set { _showReposts = value; OnPropertyChanged(); } }

        private bool _showClicks = true;
        public bool ShowClicks { get => _showClicks; set { _showClicks = value; OnPropertyChanged(); } }

        private bool _showER = true;
        public bool ShowER { get => _showER; set { _showER = value; OnPropertyChanged(); } }

        private bool _showCTR = true;
        public bool ShowCTR { get => _showCTR; set { _showCTR = value; OnPropertyChanged(); } }

        private bool _showCostPerContact = true;
        public bool ShowCostPerContact { get => _showCostPerContact; set { _showCostPerContact = value; OnPropertyChanged(); } }

        public DashboardViewModel()
        {
            _all = _repo.GetAll();

            Companies = new List<string> { "Все" }.Concat(_all.Select(x => x.CompanyName).Where(x => !string.IsNullOrEmpty(x)).Distinct().OrderBy(x => x)).ToList();
            Topics = new List<string> { "Все" }.Concat(_all.Select(x => x.Topic).Where(x => !string.IsNullOrEmpty(x)).Distinct().OrderBy(x => x)).ToList();
            Formats = new List<string> { "Все" }.Concat(_all.Select(x => x.Format).Where(x => !string.IsNullOrEmpty(x)).Distinct().OrderBy(x => x)).ToList();
            Statuses = new List<string> { "Все" }.Concat(_all.Select(x => x.Status).Where(x => !string.IsNullOrEmpty(x)).Distinct().OrderBy(x => x)).ToList();

            SelectedCompany = "Все";
            SelectedTopic = "Все";
            SelectedFormat = "Все";
            SelectedStatus = "Все";
            SelectedPromoText = "Все";
        }

        public void Refresh()
        {
            _all = _repo.GetAll();
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            IEnumerable<Integration> q = _all;

            var hidden = _settings.GetHiddenCompanyIds(SessionContext.CurrentUser.UserId);
            if (hidden != null && hidden.Count > 0)
                q = q.Where(x => !hidden.Contains(x.CompanyId));

            if (!string.IsNullOrEmpty(SelectedCompany) && SelectedCompany != "Все")
                q = q.Where(x => x.CompanyName == SelectedCompany);

            if (!string.IsNullOrEmpty(SelectedTopic) && SelectedTopic != "Все")
                q = q.Where(x => x.Topic == SelectedTopic);

            if (!string.IsNullOrEmpty(SelectedFormat) && SelectedFormat != "Все")
                q = q.Where(x => x.Format == SelectedFormat);

            if (!string.IsNullOrEmpty(SelectedStatus) && SelectedStatus != "Все")
                q = q.Where(x => x.Status == SelectedStatus);

            if (SelectedPromoText == "Только промо")
                q = q.Where(x => x.PromoTag);
            else if (SelectedPromoText == "Без промо")
                q = q.Where(x => !x.PromoTag);

            Integrations.Clear();
            foreach (var item in q)
                Integrations.Add(item);
        }
    }
}