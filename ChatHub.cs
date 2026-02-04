using BlazorServer.Chat.NotificationEvents;
using System.Collections.Concurrent;

namespace BlazorServer.Chat;

public class ChatHub
{
    /// <summary>
    /// Key: Username
    /// Value: List of event handlers subscribed to notifications for that user
    /// </summary>
    private readonly ConcurrentDictionary<string, List<NotificationEventHandler>> _subscriptions = [];

    public async Task Subscribe(string username, NotificationEventHandler action)
    {
        if (!_subscriptions.TryGetValue(username, out var value))
        {
            value = [];
            _subscriptions[username] = value;
        }

        value.Add(action);

        await NotifyAll(username, new UserOnlineNotificationEvent(username));
    }

    public async Task Unsubscribe(string username, NotificationEventHandler action)
    {
        if (_subscriptions.TryGetValue(username, out var actions))
        {
            actions.Remove(action);

            if (actions.Count == 0)
            {
                _subscriptions.TryRemove(username, out _);
            }
        }

        await NotifyAll(username, new UserOfflineNotificationEvent(username));
    }

    /// <summary>
    /// Asynchronously notifies all registered event handlers of the specified notification event.
    /// </summary>
    public async Task NotifyAll(string sender, INotificationEvent notificationEvent)
    {
        var subscriptions = _subscriptions
            .Where(s => s.Key != sender)
            .Select(s =>
            {
                try
                {
                    var actionsToInvoke = s.Value.Select(eh => Task.Run(() => eh.Invoke(null, notificationEvent)));
                    return Task.WhenAll(actionsToInvoke);
                }
                catch
                {
                    // log or handle exceptions as needed
                }

                return Task.CompletedTask;
            });

        await Task.WhenAll(subscriptions);
    }

    /// <summary>
    /// Notifies all subscribers of the specified user about a particular event asynchronously.
    /// </summary>
    public async Task Notify(string username, INotificationEvent notificationEvent)
    {
        var subscriptions = _subscriptions
            .Where(s => s.Key == username)
            .Select(s =>
            {
                try
                {
                    if (_subscriptions.TryGetValue(s.Key, out var actions))
                    {
                        var actionsToInvoke = actions.Select(eh => Task.Run(() => eh.Invoke(null, notificationEvent)));
                        return Task.WhenAll(actionsToInvoke);
                    }
                }
                catch
                {
                    // log or handle exceptions as needed
                }

                return Task.CompletedTask;
            });

        await Task.WhenAll(subscriptions);
    }
}
