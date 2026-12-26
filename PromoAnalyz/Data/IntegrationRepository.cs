using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using PromoAnalyz.Models;

namespace PromoAnalyz.Data
{
    public class IntegrationRepository
    {
        public List<Integration> GetAll()
        {
            const string sql = @"
                SELECT
                    IntegrationId, CompanyId, CompanyName,
                    ChannelId, ChannelName, ChannelTopic, ChannelUrl, MainAudience, Platform,
                    BloggerId, BloggerName,
                    Topic, Format, Status, PromoTag, PublishedAt, Cost,
                    Reach, Views, Likes, Comments, Reposts, Clicks,
                    ER, CTR, CostPerContact
                FROM dbo.vw_IntegrationStats";

            var result = new List<Integration>();

            using (var conn = DbConnectionFactory.Create())
            {
                conn.Open();
                using (var cmd = new SqlCommand(sql, conn))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        result.Add(new Integration
                        {
                            IntegrationId = r.GetInt32(0),
                            CompanyId = r.GetInt32(1),
                            CompanyName = r.IsDBNull(2) ? null : r.GetString(2),
                            ChannelId = r.GetInt32(3),
                            ChannelName = r.IsDBNull(4) ? null : r.GetString(4),
                            ChannelTopic = r.IsDBNull(5) ? null : r.GetString(5),
                            ChannelUrl = r.IsDBNull(6) ? null : r.GetString(6),
                            MainAudience = r.IsDBNull(7) ? null : r.GetString(7),
                            Platform = r.IsDBNull(8) ? null : r.GetString(8),
                            BloggerId = r.IsDBNull(9) ? (int?)null : r.GetInt32(9),
                            BloggerName = r.IsDBNull(10) ? null : r.GetString(10),
                            Topic = r.IsDBNull(11) ? null : r.GetString(11),
                            Format = r.IsDBNull(12) ? null : r.GetString(12),
                            Status = r.IsDBNull(13) ? null : r.GetString(13),
                            PromoTag = r.GetBoolean(14),
                            PublishedAt = r.IsDBNull(15) ? (DateTime?)null : r.GetDateTime(15),
                            Cost = r.IsDBNull(16) ? (decimal?)null : r.GetDecimal(16),
                            Reach = r.GetInt32(17),
                            Views = r.GetInt32(18),
                            Likes = r.GetInt32(19),
                            Comments = r.GetInt32(20),
                            Reposts = r.GetInt32(21),
                            Clicks = r.GetInt32(22),
                            ER = r.IsDBNull(23) ? (decimal?)null : r.GetDecimal(23),
                            CTR = r.IsDBNull(24) ? (decimal?)null : r.GetDecimal(24),
                            CostPerContact = r.IsDBNull(25) ? (decimal?)null : r.GetDecimal(25)
                        });
                    }
                }
            }

            return result;
        }
        public System.Collections.Generic.List<FormatStat> GetFormatComparison()
        {
            const string sql = @"
        SELECT Format, IntegrationCount, AvgER, AvgCTR, AvgCostPerContact, TotalReach
        FROM dbo.vw_FormatComparison";

            var result = new System.Collections.Generic.List<FormatStat>();

            using (var conn = DbConnectionFactory.Create())
            {
                conn.Open();
                using (var cmd = new SqlCommand(sql, conn))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        result.Add(new FormatStat
                        {
                            Format = r.GetString(0),
                            IntegrationCount = r.GetInt32(1),
                            AvgER = r.IsDBNull(2) ? (decimal?)null : r.GetDecimal(2),
                            AvgCTR = r.IsDBNull(3) ? (decimal?)null : r.GetDecimal(3),
                            AvgCostPerContact = r.IsDBNull(4) ? (decimal?)null : r.GetDecimal(4),
                            TotalReach = r.IsDBNull(5) ? 0 : r.GetInt32(5)
                        });
                    }
                }
            }

            return result;
        }
    }
}