using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BlazorApp6
{
    public class NotificationService
    {
        private readonly NotificationConfig _config;

        public NotificationService(NotificationConfig config)
        {
            _config = config;
        }

        public async Task<List<string>> GetNotificationsAsync(int? numberOfNotifications = null)
        {
            await Task.Delay(50);
            int count = numberOfNotifications ?? _config.DefaultNumberOfNotifications;

            var list = new List<string>
            {
                "Security patch successfully applied to root server modules.",
                "Database synchronization completed with 0 latency overhead.",
                "New user authorization alert detected from terminal node 4.",
                "Memory leak warnings resolved in standard garbage blocks.",
                "API background deployment cycle finalized under port 5001."
            };

            var result = new List<string>();
            for (int i = 0; i < count; i++)
            {
                result.Add(list[i % list.Count]);
            }
            return result;
        }

        public string GetCurrentStyle() => _config.NotificationStyle;
    }
}