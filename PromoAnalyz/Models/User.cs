using System;

namespace PromoAnalyz.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Login { get; set; }
        public byte[] PasswordHash { get; set; }
        public byte[] PasswordSalt { get; set; }
        public Role Role { get; set; }
        public bool IsBanned { get; set; }
        public DateTime CreatedAt { get; set; }

        public string Bio { get; set; }
        public string Status { get; set; }
        public bool IsPublic { get; set; }
        public string AvatarColor { get; set; }
    }
}