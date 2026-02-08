using System.Reflection;
using Command.Service.Extensions;
using Nats.Messages.Extensions;
using Nats.Messages.Messages;
using Nats.Messages.Router;
using Serilog;

var builder = WebApplication.CreateBuilder(args);


Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddControllers();
builder.Services.AddOpenApi();
var services = builder.Services;
var configuration = builder.Configuration;
services.AddNatsClient(configuration);
services.AddApplicationServices();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();
app.UseSerilogRequestLogging();
app.UseHttpsRedirection();

await app.RunAsync();