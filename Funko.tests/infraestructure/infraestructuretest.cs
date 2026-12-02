
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MinimalApi.Services.Email;
using Moq;
using NUnit.Framework;

[TestFixture]
public class InfrastructureConfigTests
{
    private ServiceCollection _services = null!;

    [SetUp]
    public void Setup()
    {
        _services = new ServiceCollection();
    }

    // =========================================================
    // REPOSITORIES CONFIG
    // =========================================================

    [Test]
    public void AddRepositories_ValidServices_RepositoriesRegistered()
    {
        // Act
        _services.AddRepositories();

        // Assert
        Assert.That(
            _services.Any(s => s.ServiceType == typeof(IFunkoRepository)),
            Is.True
        );

        Assert.That(
            _services.Any(s => s.ServiceType == typeof(ICategoryRepository)),
            Is.True
        );

        Assert.That(
            _services.Any(s => s.ServiceType == typeof(ISupplierRepository)),
            Is.True
        );
    }

    // =========================================================
    // SERVICES CONFIG
    // =========================================================

    [Test]
    public void AddServices_ValidServices_ServicesRegistered()
    {
        // Act
        _services.AddServices();

        // Assert
        Assert.That(
            _services.Any(s => s.ServiceType == typeof(IFunkoService)),
            Is.True
        );

        Assert.That(
            _services.Any(s => s.ServiceType == typeof(ISupplierService)),
            Is.True
        );

        Assert.That(
            _services.Any(s => s.ServiceType == typeof(ICategoryService)),
            Is.True
        );

        Assert.That(
            _services.Any(s => s.ServiceType == typeof(ICache)),
            Is.True
        );
    }

    // =========================================================
    // STORAGE CONFIG
    // =========================================================

    [Test]
    public void AddStorage_ValidServices_StorageServiceRegistered()
    {
        // Act
        _services.AddStorage();

        // Assert
        var descriptor = _services.FirstOrDefault(
            s => s.ServiceType == typeof(IStorageService)
        );

        Assert.That(descriptor, Is.Not.Null);
        Assert.That(
            descriptor!.ImplementationType,
            Is.EqualTo(typeof(FileSystemStorageService))
        );
        Assert.That(descriptor.Lifetime, Is.EqualTo(ServiceLifetime.Singleton));
    }


    // =========================================================
    // DATABASE CONFIG
    // =========================================================

    [Test]
    public void AddDatabases_ValidConfiguration_DbContextsRegistered()
    {
        // Arrange
        var settings = new Dictionary<string, string?>
        {
            ["DbConnections:Postgre:ConnectionStrings:DefaultConnection"] =
                "Host=localhost;Database=FunkoTest;Username=test;Password=test",

            ["DbConnections:Mongo:ConnectionStrings:DefaultConnection"] =
                "mongodb://localhost:27017/FunkoTest"
        };

        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build();

        // Act
        _services.AddDatabases(configuration);

        // Assert
        Assert.That(
            _services.Any(s => s.ServiceType == typeof(AppDbContext)),
            Is.True
        );

        Assert.That(
            _services.Any(s => s.ServiceType == typeof(AppDbMongoContext)),
            Is.True
        );
    }
}
