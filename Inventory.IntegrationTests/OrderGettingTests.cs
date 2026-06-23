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

public class OrderGettingTests : IClassFixture<InventoryApiFactory>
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

    public OrderGettingTests(InventoryApiFactory factory)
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
    public async Task GetOrderById_ExistingOrder_ReturnsOrder()
    {
        var createRequest = new { customerId = _usaCustomerId, products = new[] {
            new { productId = _laptopId, quantity = 1 }
        }};
        var createResponse = await _client.PostAsJsonAsync("/api/orders", createRequest);
        var created = await createResponse.Content.ReadFromJsonAsync<OrderDto>(JsonOptions);

        var getResponse = await _client.GetAsync($"/api/orders/{created!.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var order = await getResponse.Content.ReadFromJsonAsync<OrderDto>(JsonOptions);
        Assert.Equal(created.Id, order!.Id);
        Assert.Equal(created.BaseValue, order.BaseValue);
        Assert.Equal(created.Value, order.Value);
        Assert.Equal(created.ExtraCosts, order.ExtraCosts);
        Assert.Equal(created.DiscountValue, order.DiscountValue);
        Assert.Equal(created.DiscountType, order.DiscountType);
        Assert.Equal(created.Positions.Count, order.Positions.Count);
    }

    [Fact]
    public async Task GetOrderById_UsaCustomer_ReturnsCorrectValues()
    {
        var createRequest = new { customerId = _usaCustomerId, products = new[] {
            new { productId = _laptopId, quantity = 5 }
        }};
        var createResponse = await _client.PostAsJsonAsync("/api/orders", createRequest);
        var created = await createResponse.Content.ReadFromJsonAsync<OrderDto>(JsonOptions);

        var getResponse = await _client.GetAsync($"/api/orders/{created!.Id}");
        var order = await getResponse.Content.ReadFromJsonAsync<OrderDto>(JsonOptions);

        Assert.Equal(6499.95m, order!.BaseValue);
        Assert.Equal(5849.955m, order.Value);
        Assert.Equal(DiscountType.VolumeBasedDiscount, order.DiscountType);
        Assert.Single(order.Positions);
    }

    [Fact]
    public async Task GetOrderById_EuCustomer_ReturnsCorrectValues()
    {
        var createRequest = new { customerId = _euCustomerId, products = new[] {
            new { productId = _laptopId, quantity = 5 }
        }};
        var createResponse = await _client.PostAsJsonAsync("/api/orders", createRequest);
        var created = await createResponse.Content.ReadFromJsonAsync<OrderDto>(JsonOptions);

        var getResponse = await _client.GetAsync($"/api/orders/{created!.Id}");
        var order = await getResponse.Content.ReadFromJsonAsync<OrderDto>(JsonOptions);

        Assert.Equal(6499.95m, order!.BaseValue);
        Assert.Equal(6727.44825m, order.Value);
        Assert.Equal(877.49325m, order.ExtraCosts);
        Assert.Equal(649.995m, order.DiscountValue);
        Assert.Equal(DiscountType.VolumeBasedDiscount, order.DiscountType);
        Assert.Single(order.Positions);
    }

    [Fact]
    public async Task GetOrderById_NotFound_Returns404()
    {
        var response = await _client.GetAsync($"/api/orders/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetOrderById_MultiplePositions_ReturnsAllPositions()
    {
        var createRequest = new { customerId = _usaCustomerId, products = new[] {
            new { productId = _laptopId, quantity = 1 },
            new { productId = _mouseId, quantity = 2 },
            new { productId = _monitorId, quantity = 1 }
        }};
        var createResponse = await _client.PostAsJsonAsync("/api/orders", createRequest);
        var created = await createResponse.Content.ReadFromJsonAsync<OrderDto>(JsonOptions);

        var getResponse = await _client.GetAsync($"/api/orders/{created!.Id}");
        var order = await getResponse.Content.ReadFromJsonAsync<OrderDto>(JsonOptions);

        Assert.Equal(3, order!.Positions.Count);
        Assert.Contains(order.Positions, p => p.Product.Name == "Laptop Pro" && p.Quantity == 1);
        Assert.Contains(order.Positions, p => p.Product.Name == "Wireless Mouse" && p.Quantity == 2);
        Assert.Contains(order.Positions, p => p.Product.Name == "Monitor 4K" && p.Quantity == 1);
    }
}
