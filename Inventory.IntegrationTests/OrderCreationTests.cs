using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Inventory.API.Application.Orders;
using Inventory.Domain.Discounts;
using Inventory.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Inventory.IntegrationTests;

public class OrderCreationTests : IClassFixture<InventoryApiFactory>
{
    private readonly InventoryApiFactory _factory;
    private readonly HttpClient _client;
    private readonly Guid _usaCustomerId;
    private readonly Guid _euCustomerId;
    private readonly Guid _laptopId;
    private readonly Guid _mouseId;
    private readonly Guid _monitorId;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public OrderCreationTests(InventoryApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();

        using var scope = _factory.Services.CreateScope();
        var ctx = scope.ServiceProvider.GetRequiredService<InventoryWriteContext>();
        _usaCustomerId = ctx.Customers.First(c => c.FullName == "John Smith").Id;
        _euCustomerId = ctx.Customers.First(c => c.FullName == "Maria Garcia").Id;
        _laptopId = ctx.Products.First(p => p.Name == "Laptop Pro").Id;
        _mouseId = ctx.Products.First(p => p.Name == "Wireless Mouse").Id;
        _monitorId = ctx.Products.First(p => p.Name == "Monitor 4K").Id;
    }

    [Fact]
    public async Task CreateOrder_UsaCustomerWithVolumeDiscount_ReturnsCorrectValues()
    {
        var request = new { customerId = _usaCustomerId, products = new[] {
            new { productId = _laptopId, quantity = 5 }
        }};

        var response = await _client.PostAsJsonAsync("/api/orders", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var order = await response.Content.ReadFromJsonAsync<OrderDto>(JsonOptions);

        Assert.Equal(6499.95m, order!.BaseValue);
        Assert.Equal(5849.955m, order.Value);
        Assert.Equal(DiscountType.VolumeBasedDiscount, order.DiscountType);
        Assert.Single(order.Positions);
    }

    [Fact]
    public async Task CreateOrder_EuCustomerWithVolumeDiscount_ReturnsCorrectValues()
    {
        var request = new { customerId = _euCustomerId, products = new[] {
            new { productId = _laptopId, quantity = 5 }
        }};

        var response = await _client.PostAsJsonAsync("/api/orders", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var order = await response.Content.ReadFromJsonAsync<OrderDto>(JsonOptions);

        Assert.Equal(6499.95m, order!.BaseValue);
        Assert.Equal(6727.44825m, order.Value);
        Assert.Equal(DiscountType.VolumeBasedDiscount, order.DiscountType);
    }

    [Fact]
    public async Task CreateOrder_MultipleProducts_DoesNotThrowsConcurrencyError()
    {
        var request = new { customerId = _usaCustomerId, products = new[] {
            new { productId = _laptopId, quantity = 1 },
            new { productId = _mouseId, quantity = 1 },
            new { productId = _monitorId, quantity = 1 }
        }};

        var response = await _client.PostAsJsonAsync("/api/orders", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task CreateOrder_ExceedsStock_ReturnsConflict()
    {
        var request = new { customerId = _usaCustomerId, products = new[] {
            new { productId = _monitorId, quantity = 9 }
        }};

        var response = await _client.PostAsJsonAsync("/api/orders", request);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task CreateOrder_NonexistentCustomer_ReturnsNotFound()
    {
        var request = new { customerId = Guid.NewGuid(), products = new[] {
            new { productId = _laptopId, quantity = 1 }
        }};

        var response = await _client.PostAsJsonAsync("/api/orders", request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateOrder_EmptyProductList_ReturnsConflict()
    {
        var request = new { customerId = _usaCustomerId, products = Array.Empty<object>() };

        var response = await _client.PostAsJsonAsync("/api/orders", request);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }
}
