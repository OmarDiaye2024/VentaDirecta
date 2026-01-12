using VentaDirecta.Infrastructure;
using VentaDirecta.Worker;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);

// No registrar IConnection/IModel aquí para no bloquear el host.
// Worker creará la conexión de forma perezosa y resiliente.
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
await host.RunAsync();