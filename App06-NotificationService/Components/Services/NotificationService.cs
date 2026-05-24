namespace App06_NotificationService.Services
{
    public class NotificationService
    {
        private readonly NotificationConfig _config;

        // NotificationConfig injected into NotificationService
        public NotificationService(NotificationConfig config)
        {
            _config = config;
        }

        public async Task<List<NotificationItem>> GetNotificationsAsync(
            int? numberOfNotifications = null)
        {
            // Use config default if not overridden
            int count = numberOfNotifications ?? _config.DefaultNumberOfNotifications;

            // Simulate async fetch delay
            await Task.Delay(500);

            var notifications = new List<NotificationItem>
            {
                new NotificationItem
                {
                    Id = 1,
                    Title = "New Message",
                    Description = "You have a new message from Mahjabeen",
                    Time = "2 mins ago",
                    Icon = "💬",
                    Type = "message"
                },
                new NotificationItem
                {
                    Id = 2,
                    Title = "System Update",
                    Description = "A new system update is available for download",
                    Time = "10 mins ago",
                    Icon = "🔄",
                    Type = "update"
                },
                new NotificationItem
                {
                    Id = 3,
                    Title = "Payment Received",
                    Description = "Your payment of $150 has been received",
                    Time = "1 hour ago",
                    Icon = "💰",
                    Type = "payment"
                },
                new NotificationItem
                {
                    Id = 4,
                    Title = "New Friend Request",
                    Description = "Ahmed sent you a friend request",
                    Time = "2 hours ago",
                    Icon = "👥",
                    Type = "social"
                },
                new NotificationItem
                {
                    Id = 5,
                    Title = "Task Completed",
                    Description = "Your scheduled task has been completed",
                    Time = "3 hours ago",
                    Icon = "✅",
                    Type = "task"
                },
                new NotificationItem
                {
                    Id = 6,
                    Title = "Security Alert",
                    Description = "New login detected from unknown device",
                    Time = "5 hours ago",
                    Icon = "🔒",
                    Type = "security"
                },
                new NotificationItem
                {
                    Id = 7,
                    Title = "New Comment",
                    Description = "Someone commented on your post",
                    Time = "6 hours ago",
                    Icon = "💭",
                    Type = "social"
                },
                new NotificationItem
                {
                    Id = 8,
                    Title = "Reminder",
                    Description = "You have a meeting in 30 minutes",
                    Time = "7 hours ago",
                    Icon = "⏰",
                    Type = "reminder"
                },
                new NotificationItem
                {
                    Id = 9,
                    Title = "File Shared",
                    Description = "Sara shared a file with you",
                    Time = "8 hours ago",
                    Icon = "📁",
                    Type = "file"
                },
                new NotificationItem
                {
                    Id = 10,
                    Title = "Subscription Expiring",
                    Description = "Your subscription expires in 3 days",
                    Time = "1 day ago",
                    Icon = "📅",
                    Type = "alert"
                }
            };

            // Return only requested count
            return notifications.Take(count).ToList();
        }
    }

    public class NotificationItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Time { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
    }
}