using FluentAssertions;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using System.Text.RegularExpressions;
using System.IO;
using System.Threading.Tasks;

[TestFixture]
[NonParallelizable]
public class PagesPlaywrigtTests : PageTest
{
    private const string URL = "http://localhost:5135";
    private string CarpetaEvidencias =>
    Path.Combine(TestContext.CurrentContext.WorkDirectory, "Evidencias");

    public override BrowserNewContextOptions ContextOptions()
    {
        var opciones = base.ContextOptions();

        var carpetaVideos = Path.Combine(CarpetaEvidencias, "Videos");
        Directory.CreateDirectory(carpetaVideos);

        opciones.RecordVideoDir = carpetaVideos;
        opciones.RecordVideoSize = new RecordVideoSize
        {
            Width = 1280,
            Height = 720
        };

        return opciones;
    }

    private async Task GuardarFoto(string nombre)
    {
        var carpetaFotos = Path.Combine(CarpetaEvidencias, "Fotos");
        Directory.CreateDirectory(carpetaFotos);

        await Page.ScreenshotAsync(new PageScreenshotOptions
        {
            Path = Path.Combine(carpetaFotos, $"{nombre}.png"),
            FullPage = true
        });
    }

    [TearDown]
    public async Task GuardarEvidencias()
    {
        if (!Page.IsClosed)
        {
            var nombreTest = TestContext.CurrentContext.Test.Name;
            await GuardarFoto(nombreTest);
        }
    }
    private string nombre = $"Funko{Guid.NewGuid().ToString("N")[..15]}";

    [Test]
    public async Task Catalogo_listaFunkos()
    {
        // Arrange
        await Page.GotoAsync(URL);
        // Assert
        await Expect(Page.Locator("[data-testid='catalogo-titulo']")).ToBeVisibleAsync();

        var filas = await Page.Locator(".card").CountAsync();
        filas.Should().BeGreaterThanOrEqualTo(1, "El catalogo contiene elemenos");

    }
    [Test]
    public async Task Catalogo_modeloculto()
    {
        // Arrange
        await Page.GotoAsync(URL);
        // Assert
        await Expect(Page.GetByTestId("no-funkos-modal")).ToHaveCountAsync(0);
    }
    [Test]
    public async Task Login_CuentaDeAdministrador()
    {
        // Arrange
        await Page.GotoAsync(URL + "/Account/Login");

        var email = "sergiogtf7@gmail.com";
        var password = "Kevinelmejor3@";

        // Act
        await Page.GetByTestId("campo-email").FillAsync(email);
        await Page.GetByTestId("campo-password").FillAsync(password);

        await Page.GetByTestId("input-buttom").ClickAsync();

        // Assert
        await Expect(Page).ToHaveURLAsync(new Regex(".*/*"));
        await Expect(Page.GetByTestId("eliminar-button").First).ToBeVisibleAsync();
    }
    [Test]
    public async Task Login_crearfunko()
    {
        // Arrange
        await Page.GotoAsync(URL + "/Account/Login");

        var email = "sergiogtf7@gmail.com";
        var password = "Kevinelmejor3@";

        // Act
        await Page.GetByTestId("campo-email").FillAsync(email);
        await Page.GetByTestId("campo-password").FillAsync(password);
        await Page.GetByTestId("input-buttom").ClickAsync();
        // Inicio de segión ^
        await Page.GetByTestId("crear-enlace").ClickAsync();
        // crear
        await Page.GetByTestId("crear-nombre").FillAsync(nombre);
        await Page.GetByTestId("crear-franquicia").FillAsync("Prueba");
        await Page.GetByTestId("crear-numero").FillAsync("1");
        await Page.GetByTestId("crear-precio").FillAsync("8");
        await Page.GetByTestId("crear-categoria").SelectOptionAsync(new SelectOptionValue{Index = 1});
        await Page.GetByTestId("crear-proveedor").SelectOptionAsync(new SelectOptionValue{Index = 1});
        
        await Page.GetByTestId("crear-botton").ClickAsync();
        await Expect(Page.GetByTestId("campo-exito")).ToBeVisibleAsync();

    }
    [Test]
    public async Task Login_eliminarfunko()
    {
        // Arrange
        var email = "sergiogtf7@gmail.com";
        var password = "Kevinelmejor3@";
        await Page.GotoAsync(URL + "/Account/Login");
        await Page.GetByTestId("campo-email").FillAsync(email);
        await Page.GetByTestId("campo-password").FillAsync(password);
        await Page.GetByTestId("input-buttom").ClickAsync();
        // Ir al catálogo
        await Page.GotoAsync(URL);

        // Act
        var funko = Page.GetByTestId($"funko-{nombre}");

        await Expect(funko).ToBeVisibleAsync();
        await funko.GetByTestId("eliminar-button").ClickAsync();
        await Page.GetByTestId("eliminar").ClickAsync();
        // Confirmar
        await Page.GetByTestId("confirmar").ClickAsync();

        // Assert
        await Expect(Page.GetByTestId("campo-exito")).ToBeVisibleAsync();
    }

    [Test]
    public async Task Register_crearnuevousuario()
    {
        // Arrange
        var email = $"{Guid.NewGuid().ToString("N")[..15]}@gmail.com";
        var password = "Contraseñasegura123";

        await Page.GotoAsync(URL+"/Account/Registro");
        // Act
        await Page.GetByTestId("email").FillAsync(email);
        await Page.GetByTestId("contrasena").FillAsync(password);
        await Page.GetByTestId("contrasena-confirmar").FillAsync(password);

        await Page.GetByTestId("submit").ClickAsync();

        // Assert
        await Expect(Page.GetByTestId("campo-exito")).ToBeVisibleAsync();
    }
}