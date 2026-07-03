namespace Lampose_Rider.Pages
{
    public class RiderEvents
    {
        public static event Action? OnStatusChanged;

        public static void NotifyStatusChanged()
        {
            OnStatusChanged?.Invoke();
        }
    }
}
