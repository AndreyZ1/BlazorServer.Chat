namespace BlazorServer.Chat;

public abstract record ChatMessage(string Content, DateTime Timestamp);
public record UserMessage(string Sender, string Content, DateTime Timestamp) : ChatMessage(Content, Timestamp);
public record SystemMessage(string Content, DateTime Timestamp) : ChatMessage(Content, Timestamp);