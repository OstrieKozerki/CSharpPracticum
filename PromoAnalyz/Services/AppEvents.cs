namespace PromoAnalyz.Services
{
    public static class AppEvents
    {
        public static event System.Action ProfileUpdated;

        public static void RaiseProfileUpdated()
        {
            ProfileUpdated?.Invoke();
        }
    }
}