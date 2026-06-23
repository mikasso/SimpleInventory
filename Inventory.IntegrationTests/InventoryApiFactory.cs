using Inventory.Domain.Customers;
using Inventory.Domain.Products;
using Inventory.Infrastructure.Database;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;

namespace Inventory.IntegrationTests;

public class InventoryApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder()
        .WithImage("postgres:16-alpine")
        .Build();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:WriteDb", _container.GetConnectionString());
        builder.UseSetting("ConnectionStrings:ReadDb", _container.GetConnectionString());
    }

    public async Task InitializeAsync()
    {
        await _container.StartAsync();
        await SeedDatabaseAsync();
    }

    private async Task SeedDatabaseAsync()
    {
        using var scope = Services.CreateScope();
        var writeContext = scope.ServiceProvider.GetRequiredService<InventoryWriteContext>();
        await writeContext.Database.MigrateAsync();

        if (!await writeContext.Products.AnyAsync())
        {
            writeContext.Products.AddRange(
                new Product("Laptop Pro", "High-performance laptop with 16GB RAM", 1299.99m, 15),
                new Product("Wireless Mouse", "Ergonomic wireless mouse with 2.4GHz connectivity", 29.99m, 150),
                new Product("USB-C Hub", "Multi-port USB-C hub with HDMI and SD card reader", 79.99m, 45),
                new Product("Mechanical Keyboard", "RGB mechanical keyboard with cherry MX switches", 149.99m, 30),
                new Product("Monitor 4K", "27-inch 4K Ultra HD monitor with 60Hz refresh rate", 449.99m, 8)
            );

            writeContext.Customers.AddRange(
                new Customer("John Smith", Location.USA),
                new Customer("Maria Garcia", Location.EU)
            );

            await writeContext.SaveChangesAsync();
        }
    }

    public new async Task DisposeAsync()
    {
        await _container.DisposeAsync();
    }
}
