namespace App05_AuthState.Services
{
    public class AuthenticationStateService
    {
        public bool IsAuthenticated { get; private set; } = false;
        public string Username { get; private set; } = string.Empty;
        public event Action? OnStateChanged;

        public void LogIn(string username)
        {
            IsAuthenticated = true;
            Username = username;
            NotifyStateChanged();
        }

        public void LogOut()
        {
            IsAuthenticated = false;
            Username = string.Empty;
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnStateChanged?.Invoke();
    }
}
