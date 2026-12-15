
using FluentValidation;
using FunkoPages.Shared.Infrastructures;
using Microsoft.AspNetCore.Mvc.DataAnnotations;
using Microsoft.Extensions.Options;
using MinimalApi.Services.Email;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

Console.WriteLine($"ENTORNO: {builder.Environment.EnvironmentName}");
Console.WriteLine($"CONEXIÓN: {builder.Configuration["DbConnections:Postgre:ConnectionStrings:DefaultConnection"]}");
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

// ======= Razor Pages ==========
builder.Services.AddRazorPages();

// ======= Configuración tipada ==========
builder.Services.Configure<ApiConfig>(
    builder.Configuration.GetSection("Api"));

builder.Services.Configure<SmtpSettings>(
    builder.Configuration.GetSection("Smtp"));

// ======= Infraestructura ==========
builder.Services
    .AddRepositories()
    .AddDatabases(builder.Configuration)
    .AddIdentityConfig()
    .AddRedisConnection(builder.Configuration)
    .AddServices()
    .AddStorage()
    .AddSessionState(".AspNetCore.Session.RazorPages")
    .AddOutputCacheConfig()
    // .AddResponseCompressionConfig()
    .AddAppLocalization();
// Configuración para los dataanotations
builder.Services.Configure<MvcDataAnnotationsLocalizationOptions>(options =>
    options.DataAnnotationLocalizerProvider = (_, factory) => factory.Create(typeof(SharedResources)));

builder.Services.AddValidatorsFromAssemblyContaining<FunkoValidator>();

var app = builder.Build();

var apiConfig = app.Services
    .GetRequiredService<IOptions<ApiConfig>>()
    .Value;

// ======= Inicialización de bases de datos ==========
await app.InitializeDatabasesAsync();

if (apiConfig.shouldRecreateDb)
{
    app.InitializeStorage(true);
    await app.RecreateDatabasesAsync();
}

// Crear roles siempre después de inicializar o recrear la BD
await RoleSeeder.SeedAsync(app.Services);
await AdminSeeder.SeedAsync(app.Services);

// ======= Pipeline HTTP ==========
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

//app.UseResponseCompressionConfig();
// Archivos estáticos
app.UseAppLocalization();
app.UseStaticFiles();

app.UseRouting();

// outpucaché
app.UseOutputCacheConfig();
// Sesión
app.UseSession();

// Autenticación Identity
app.UseAuthentication();

// Autorización por roles
app.UseAuthorization();

// Gestión global de excepciones
app.UseGlobalExceptionHandler();

// ======= Endpoints ==========
app.MapRazorPages();
// app.MapStaticAssets();

// app.MapRazorPages()
//    .WithStaticAssets();

// ======= Información de inicio ==========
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
