using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using PromoAnalyz.Models;

namespace PromoAnalyz.Data
{
    public class UserRepository
    {
        private User Map(SqlDataReader r)
        {
            return new User
            {
                UserId = r.GetInt32(0),
                Login = r.GetString(1),
                PasswordHash = (byte[])r["PasswordHash"],
                PasswordSalt = (byte[])r["PasswordSalt"],
                Role = (Role)r.GetInt32(4),
                IsBanned = r.GetBoolean(5),
                CreatedAt = r.GetDateTime(6),
                Bio = r["Bio"] == DBNull.Value ? null : r["Bio"].ToString(),
                Status = r["Status"] == DBNull.Value ? null : r["Status"].ToString(),
                IsPublic = r["IsPublic"] != DBNull.Value && Convert.ToBoolean(r["IsPublic"]),
                AvatarColor = r["AvatarColor"] == DBNull.Value ? null : r["AvatarColor"].ToString()
            };
        }

        public User GetByLogin(string login)
        {
            const string sql = @"
                SELECT UserId, Login, PasswordHash, PasswordSalt, RoleId, IsBanned, CreatedAt,
                       Bio, Status, IsPublic, AvatarColor
                FROM dbo.Users
                WHERE Login = @Login";

            using (var conn = DbConnectionFactory.Create())
            {
                conn.Open();
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Login", login);
                    using (var r = cmd.ExecuteReader())
                    {
                        if (!r.Read()) return null;
                        return Map(r);
                    }
                }
            }
        }

        public User GetById(int userId)
        {
            const string sql = @"
                SELECT UserId, Login, PasswordHash, PasswordSalt, RoleId, IsBanned, CreatedAt,
                       Bio, Status, IsPublic, AvatarColor
                FROM dbo.Users
                WHERE UserId = @UserId";

            using (var conn = DbConnectionFactory.Create())
            {
                conn.Open();
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    using (var r = cmd.ExecuteReader())
                    {
                        if (!r.Read()) return null;
                        return Map(r);
                    }
                }
            }
        }

        public void CreateUser(string login, byte[] hash, byte[] salt, Role role)
        {
            const string sql = @"
                INSERT INTO dbo.Users (Login, PasswordHash, PasswordSalt, RoleId)
                VALUES (@Login, @Hash, @Salt, @RoleId)";

            using (var conn = DbConnectionFactory.Create())
            {
                conn.Open();
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Login", login);
                    cmd.Parameters.AddWithValue("@Hash", hash);
                    cmd.Parameters.AddWithValue("@Salt", salt);
                    cmd.Parameters.AddWithValue("@RoleId", (int)role);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<User> GetAll()
        {
            const string sql = @"
                SELECT UserId, Login, PasswordHash, PasswordSalt, RoleId, IsBanned, CreatedAt,
                       Bio, Status, IsPublic, AvatarColor
                FROM dbo.Users
                ORDER BY UserId";

            var result = new List<User>();
            using (var conn = DbConnectionFactory.Create())
            {
                conn.Open();
                using (var cmd = new SqlCommand(sql, conn))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                        result.Add(Map(r));
                }
            }
            return result;
        }

        public void UpdateRole(int userId, Role role)
        {
            const string sql = "UPDATE dbo.Users SET RoleId = @RoleId WHERE UserId = @UserId";
            using (var conn = DbConnectionFactory.Create())
            {
                conn.Open();
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@RoleId", (int)role);
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void SetBanned(int userId, bool isBanned)
        {
            const string sql = "UPDATE dbo.Users SET IsBanned = @IsBanned WHERE UserId = @UserId";
            using (var conn = DbConnectionFactory.Create())
            {
                conn.Open();
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@IsBanned", isBanned);
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateProfile(int userId, string bio, string status, bool isPublic, string avatarColor)
        {
            const string sql = @"
                UPDATE dbo.Users
                SET Bio = @Bio, Status = @Status, IsPublic = @IsPublic, AvatarColor = @AvatarColor
                WHERE UserId = @UserId";

            using (var conn = DbConnectionFactory.Create())
            {
                conn.Open();
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Bio", (object)bio ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Status", (object)status ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@IsPublic", isPublic);
                    cmd.Parameters.AddWithValue("@AvatarColor", (object)avatarColor ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public List<User> GetPublicUsers()
        {
            const string sql = @"
        SELECT UserId, Login, PasswordHash, PasswordSalt, RoleId, IsBanned, CreatedAt,
               Bio, Status, IsPublic, AvatarColor
        FROM dbo.Users
        WHERE IsBanned = 0 AND IsPublic = 1
        ORDER BY Login";

            var result = new List<User>();
            using (var conn = DbConnectionFactory.Create())
            {
                conn.Open();
                using (var cmd = new SqlCommand(sql, conn))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read()) result.Add(Map(r));
                }
            }
            return result;
        }
        public void UpdatePassword(int userId, byte[] hash, byte[] salt)
        {
            const string sql = "UPDATE dbo.Users SET PasswordHash = @Hash, PasswordSalt = @Salt WHERE UserId = @UserId";
            using (var conn = DbConnectionFactory.Create())
            {
                conn.Open();
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Hash", hash);
                    cmd.Parameters.AddWithValue("@Salt", salt);
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}