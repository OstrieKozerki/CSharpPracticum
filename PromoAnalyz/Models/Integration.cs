using System;

namespace PromoAnalyz.Models
{
    public class Integration
    {
        public int IntegrationId { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }

        public int ChannelId { get; set; }
        public string ChannelName { get; set; }
        public string ChannelTopic { get; set; }
        public string ChannelUrl { get; set; }
        public string MainAudience { get; set; }
        public string Platform { get; set; }

        public int? BloggerId { get; set; }
        public string BloggerName { get; set; }

        public string Topic { get; set; }
        public string Format { get; set; }
        public string Status { get; set; }
        public bool PromoTag { get; set; }
        public DateTime? PublishedAt { get; set; }
        public decimal? Cost { get; set; }

        public int Reach { get; set; }
        public int Views { get; set; }
        public int Likes { get; set; }
        public int Comments { get; set; }
        public int Reposts { get; set; }
        public int Clicks { get; set; }

        public decimal? ER { get; set; }
        public decimal? CTR { get; set; }
        public decimal? CostPerContact { get; set; }
    }
}