using BlazorServer.Chat.NotificationEvents;

namespace BlazorServer.Chat;

public delegate void NotificationEventHandler(object? sender, INotificationEvent e);