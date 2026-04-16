using Microsoft.AspNetCore.SignalR;
using StackExchange.Redis;

public class RedisSubscriberService : BackgroundService
{
    private readonly IConnectionMultiplexer _redis;
    private readonly IHubContext<ChatHub> _hubContext;

    public RedisSubscriberService(IConnectionMultiplexer redis, IHubContext<ChatHub> hubContext)
    {
        _redis = redis;
        _hubContext = hubContext;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var sub = _redis.GetSubscriber();

        await sub.SubscribeAsync("chat-channel", async (channel, message) =>
        {
            await _hubContext.Clients.All.SendAsync("ReceiveMessage", message.ToString());
        });
    }
}
