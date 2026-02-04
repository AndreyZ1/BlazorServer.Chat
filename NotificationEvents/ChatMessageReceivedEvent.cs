namespace BlazorServer.Chat.NotificationEvents;

public record ChatMessageReceivedEvent(ChatMessage Message) : INotificationEvent;