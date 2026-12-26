namespace PromoAnalyz.Models
{
    public class FormatStat
    {
        public string Format { get; set; }
        public int IntegrationCount { get; set; }
        public decimal? AvgER { get; set; }
        public decimal? AvgCTR { get; set; }
        public decimal? AvgCostPerContact { get; set; }
        public int TotalReach { get; set; }
    }
}