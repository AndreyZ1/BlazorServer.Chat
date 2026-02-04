namespace BlazorServer.Chat.NotificationEvents;

public record UserOnlineNotificationEvent(string Username) : INotificationEvent;
