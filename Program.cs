
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

// Redis baðlantýsý
builder.Services.AddSingleton<IConnectionMultiplexer>(
    ConnectionMultiplexer.Connect("localhost:6379")
);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddHostedService<RedisSubscriberService>();
// SignalR ekle
builder.Services.AddSignalR();

var app = builder.Build();



app.UseDefaultFiles();
app.UseStaticFiles();
app.UseSwagger();
app.UseSwaggerUI();


app.UseRouting();

// SignalR endpoint
app.MapHub<ChatHub>("/chat");

app.Run();
