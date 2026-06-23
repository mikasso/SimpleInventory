using FluentValidation;
using Inventory.API.Application.Orders;
using Inventory.API.Configs;
using Inventory.API.Mediator;
using Inventory.API.Mediator.Events;
using Inventory.API.Middleware;
using Inventory.Domain;
using Inventory.Domain.Customers;
using Inventory.Domain.Customers.Orders;
using Inventory.Domain.Discounts;
using Inventory.Domain.Products;
using Inventory.Domain.SeedWork;
using Inventory.Infrastructure.Database;
using Inventory.Infrastructure.ReadDatabase;
using Inventory.Infrastructure.Repositories;
using Mediator.Net;
using Mediator.Net.MicrosoftDependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddLogging();

// Add DbContext
builder.Services.AddDbContext<InventoryWriteContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("WriteDb")));
builder.Services.AddDbContext<InventoryReadContext>(
           options => options.UseNpgsql(builder.Configuration.GetConnectionString("ReadDb"))
               .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking));

// Add repositories
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IUnitOfWork>((ctx) => ctx.GetRequiredService<InventoryWriteContext>());

builder.Services.AddSingleton<IDiscountService, DiscountService>();
builder.Services.Configure<DatesDiscountConfig>(
    builder.Configuration.GetSection("DatesDiscountConfig"));
builder.Services.AddSingleton<Discount>((_) => new VolumeBasedDiscount(5, 10));
builder.Services.AddSingleton<Discount>((_) => new VolumeBasedDiscount(10, 20));
builder.Services.AddSingleton<Discount>((_) => new VolumeBasedDiscount(50, 30));
builder.Services.AddSingleton<Discount>((ctx) => new HolidaysDiscount(ctx.GetRequiredService<IOptions<DatesDiscountConfig>>().Value.HolidaysDates, 15));
builder.Services.AddSingleton<Discount>((ctx) => new BlackFridayDiscount(ctx.GetRequiredService<IOptions<DatesDiscountConfig>>().Value.BlackFridayDate, 25));

// Mediator
var mediatorBuilder = new MediatorBuilder()
    .RegisterHandlers(typeof(Program).Assembly)
    .ConfigureGlobalReceivePipe(x => x.UseLogging())
    .ConfigureCommandReceivePipe(x => x.UseValidation())
    .ConfigureRequestPipe(x => x.UseValidation());
builder.Services.RegisterMediator(mediatorBuilder);
builder.Services.AddScoped<IDomainEventPublisher, DomainEventPublisher>();

// FluentValidation
builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);


builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });


// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
