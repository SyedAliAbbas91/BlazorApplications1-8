using System;

namespace BlazorApp5
{
    public class AuthenticationStateService
    {
        public bool IsAuthenticated { get; private set; } = false;

       
        public event Action? OnStateChange;

        public void LogIn()
        {
            if (!IsAuthenticated)
            {
                IsAuthenticated = true;
                NotifyStateChanged();
            }
        }

        public void LogOut()
        {
            if (IsAuthenticated)
            {
                IsAuthenticated = false;
                NotifyStateChanged();
            }
        }

        private void NotifyStateChanged() => OnStateChange?.Invoke();
    }
}