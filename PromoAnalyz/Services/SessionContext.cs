using PromoAnalyz.Models;

namespace PromoAnalyz.Services
{
    public static class SessionContext
    {
        public static User CurrentUser { get; private set; }

        public static bool IsAuthenticated => CurrentUser != null;
        public static bool IsManager => CurrentUser != null && CurrentUser.Role >= Role.Manager;
        public static bool IsAdmin => CurrentUser != null && CurrentUser.Role == Role.Admin;

        public static void SetUser(User user)
        {
            CurrentUser = user;
        }

        public static void Clear()
        {
            CurrentUser = null;
        }
    }
}