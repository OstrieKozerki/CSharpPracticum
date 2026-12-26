using System.Collections.Generic;
using System.Data.SqlClient;

namespace PromoAnalyz.Data
{
    public class UserSettingsRepository
    {
        public List<int> GetHiddenCompanyIds(int userId)
        {
            const string sql = "SELECT HiddenCompanyIds FROM dbo.UserSettings WHERE UserId = @UserId";
            using (var conn = DbConnectionFactory.Create())
            {
                conn.Open();
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    var val = cmd.ExecuteScalar()?.ToString();
                    if (string.IsNullOrWhiteSpace(val)) return new List<int>();
                    var list = new List<int>();
                    foreach (var part in val.Split(','))
                        if (int.TryParse(part.Trim(), out var id)) list.Add(id);
                    return list;
                }
            }
        }

        public void SaveHiddenCompanyIds(int userId, List<int> ids)
        {
            const string sql = @"
                IF EXISTS (SELECT 1 FROM dbo.UserSettings WHERE UserId = @UserId)
                    UPDATE dbo.UserSettings SET HiddenCompanyIds = @Ids WHERE UserId = @UserId
                ELSE
                    INSERT INTO dbo.UserSettings (UserId, HiddenCompanyIds) VALUES (@UserId, @Ids)";

            using (var conn = DbConnectionFactory.Create())
            {
                conn.Open();
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@Ids", string.Join(",", ids));
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}