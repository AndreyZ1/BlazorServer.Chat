namespace BlazorServer.Chat.NotificationEvents;

public record UserOfflineNotificationEvent(string Username) : INotificationEvent;
