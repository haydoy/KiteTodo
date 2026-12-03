using KiteTodo.Components;
using KiteTodo.Models;
using KiteTodo.Services;

var builder = WebApplication.CreateBuilder(args);

// Blazor (interactive server-side components)
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Settings from appsettings.json -> "AppSettings" section
builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));

// App services
builder.Services.AddSingleton<TodoService>();   // one shared to-do list, saved to disk
builder.Services.AddHttpClient();                  // used by location search
builder.Services.AddSingleton<LocationService>();  // weather location, saved to Data/location.json
builder.Services.AddSingleton<KiteAdvisor>();   // kitesurf rules
builder.Services.AddHttpClient<WeatherService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(10);
});

var app = builder.Build();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
