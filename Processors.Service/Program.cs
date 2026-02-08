using System.Reflection;
using Nats.Messages.Extensions;
using Nats.Messages.Messages;
using Nats.Messages.Router;
using Processors.Service.Service;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Настройка Serilog из конфигурации
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddOpenApi();
var services = builder.Services;
var configuration = builder.Configuration;

services.AddNatsClient(configuration);

var router = new NatsRequestRouter<BalykinMessageBase>();
services.AddSingleton(router);

services.AddNatsRequestProcessors(router, typeof(CreateTodoProcessor).Assembly);
builder.Services.AddHostedService<TasksCommandListener>();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseSerilogRequestLogging();
app.UseHttpsRedirection();


await app.RunAsync();
