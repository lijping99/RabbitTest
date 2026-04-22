using MassTransit;
using MyMessages;
using RabbitMQ.Client;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var rabbitConfig = builder.Configuration.GetSection("RabbitMQ");
var host = rabbitConfig["Host"];
var username = rabbitConfig["UserName"];
var password = rabbitConfig["Password"];
var virtualHost = rabbitConfig["VirtualHost"];
var exchangeName = rabbitConfig["ExchangeName"];
var queueName = rabbitConfig["QueueName"];
var routingKey = rabbitConfig["RoutingKey"];

// 0. 在启动 MassTransit 前，先用原生客户端创建队列并绑定
var factory = new ConnectionFactory { HostName = host };
using var connection = await factory.CreateConnectionAsync();
using var channel = await connection.CreateChannelAsync();
//using var channel1 = await connection.CreateChannelAsync();
// 声明队列 1001（持久化、非自动删除）
await channel.QueueDeclareAsync(queueName, durable: true, exclusive: false, autoDelete: false);
// 绑定到交换机 hxxd.direct，路由键 hxxd.routing
await channel.QueueBindAsync(queueName, exchangeName, routingKey);


builder.Services.AddMassTransit(x =>
{
    x.UsingRabbitMq((context, cfg) =>
    {
        // 配置连接
        cfg.Host(host, h =>
        {
            h.Username(username);
            h.Password(password);
        });

        cfg.Message<Message>(x =>
        {
            x.SetEntityName(exchangeName);
        });

        cfg.Publish<Message>(x =>
        {
            x.ExchangeType = "direct";
        });

        cfg.Send<Message>(x =>
        {
            x.UseRoutingKeyFormatter(context => routingKey);
        });
    });
});


builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseAuthorization();

app.MapControllers();

app.Run();
