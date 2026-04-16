using Microsoft.AspNetCore.SignalR;
using StackExchange.Redis;

public class ChatHub : Hub
{
    private readonly IConnectionMultiplexer _redis;

    public ChatHub(IConnectionMultiplexer redis)
    {
        _redis = redis;
    }

    public async Task SendMessage(string user, string message)
    {
        var sub = _redis.GetSubscriber();
        var fullMessage = $"{user}: {message}";

        await sub.PublishAsync("chat-channel", fullMessage);
    }
}