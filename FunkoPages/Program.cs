using FluentValidation;
using Microsoft.Extensions.Options;
using MinimalApi.Services.Email;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// ======= Logger de Serilog =============
Console.OutputEncoding = System.Text.Encoding.UTF8;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.AspNetCore", Serilog.Events.LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.AspNetCore.Mvc.RazorPages", Serilog.Events.LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.AspNetCore.Routing", Serilog.Events.LogEventLevel.Warning)
    .MinimumLevel.Override("System", Serilog.Events.LogEventLevel.Warning)
    .WriteTo.Console(
        outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
    .WriteTo.File(
        path: "logs/productos-.log",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 7,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

// Sustituir los proveedores predeterminados por Serilog
builder.Logging.ClearProviders();
builder.Host.UseSerilog();
// Add services to the container.
builder.Services.AddRazorPages();
Log.Information("Iniciando aplicación...");

// ======= Configuración tipada ==========
builder.Services.Configure<ApiConfig>(
    builder.Configuration.GetSection("Api"));
builder.Services.Configure<SmtpSettings>(
    builder.Configuration.GetSection("Smtp"));

// ======= Infraestructura ==========
builder.Services
    .AddRepositories()
    .AddDatabases(builder.Configuration)
    .AddRedisConnection(builder.Configuration)
    .AddServices()
    .AddStorage()
    .AddSessionState(".AspNetCore.Session.RazorPages")
    .AddSignalR();


builder.Services.AddValidatorsFromAssemblyContaining<FunkoValidator>();
var app = builder.Build();

var apiConfig = app.Services
    .GetRequiredService<IOptions<ApiConfig>>()
    .Value;


// Inicializar bases de datos
await app.InitializeDatabasesAsync();

if (apiConfig.shouldRecreateDb)
{
    // Inicialización del servicio storage
    app.InitializeStorage(true);

    // Inicialización de Mongo y PostgreSQL
    await app.RecreateDatabasesAsync();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseSession();
app.UseHttpsRedirection();

// Permite lectura de archivos estáticos
app.UseStaticFiles();
app.UseGlobalExceptionHandler();

app.UseRouting();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

Console.ForegroundColor = ConsoleColor.Blue;
Console.WriteLine("==============================================");
Console.WriteLine("              FUNKO API                      ");
Console.WriteLine("==============================================");
Console.ResetColor();

Console.WriteLine($"  Entorno:          {app.Environment.EnvironmentName}");
Console.WriteLine($"  Swagger:          http://localhost:5135");
Console.WriteLine($"  Reconstruir Db:   {(apiConfig.shouldRecreateDb ? "Sí" : "No")}");

Console.ForegroundColor = ConsoleColor.Blue;
Console.WriteLine("==============================================");
Console.ResetColor();
Console.WriteLine();

app.Run();
