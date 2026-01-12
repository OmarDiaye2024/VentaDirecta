using MudBlazor.Services;
using VentaDirecta.Blazor.Components;
using Microsoft.AspNetCore.DataProtection;
using System.IO;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddMudServices();


var keysFolder = builder.Configuration["DataProtection:KeysFolder"] ?? "/keys";
Directory.CreateDirectory(keysFolder);
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(keysFolder))
    .SetApplicationName("VentaDirecta");


var apiBase = builder.Configuration["Api:BaseUrl"]
    ?? builder.Configuration["Api__BaseUrl"]
    ?? Environment.GetEnvironmentVariable("Api__BaseUrl")
    ?? "http://api:8080/"; 

builder.Services.AddHttpClient("Api", client =>
{
    client.BaseAddress = new Uri(apiBase);
});

var app = builder.Build();

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
