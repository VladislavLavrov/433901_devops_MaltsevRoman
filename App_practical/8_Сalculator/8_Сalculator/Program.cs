
using OpenTelemetry.Metrics;

var builder = WebApplication.CreateBuilder(args);

// Регистрация MVC
builder.Services.AddControllersWithViews();

// Настройка OpenTelemetry и Prometheus
builder.Services.AddOpenTelemetry()
    .WithMetrics(metrics =>
    {
        metrics.AddAspNetCoreInstrumentation();
        metrics.AddPrometheusExporter();
    });

var app = builder.Build();

// Настройка HTTP-конвейера
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Маршрут для получения метрик Prometheus
app.MapPrometheusScrapingEndpoint();

// Основной маршрут калькулятора
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Calculator}/{action=Index}/{id?}");

app.Run();
