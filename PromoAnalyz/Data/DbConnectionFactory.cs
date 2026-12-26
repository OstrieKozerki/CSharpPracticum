using System.Configuration;
using System.Data.SqlClient;

namespace PromoAnalyz.Data
{
    public static class DbConnectionFactory
    {
        private static readonly string ConnectionString =
            ConfigurationManager.ConnectionStrings["PromoAnalyticsDB"].ConnectionString;

        public static SqlConnection Create()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}