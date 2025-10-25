using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using ShopAPI.Application.DTOs.CategoryDTO;
using ShopAPI.Application.DTOs.ProductDTO;
using ShopAPI.Application.Services.Implementations;
using ShopAPI.Application.Services.Interfaces;
using ShopAPI.Application.Validators.GenericValidator;
using ShopAPI.Application.Validators.ValidatorImplementations;
using ShopAPI.Infrastructure.Data;
using ShopAPI.Infrastructure.Middleware;
using ShopAPI.Infrastructure.Repository.Implementations;
using ShopAPI.Infrastructure.Repository.Interfaces;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddAuthorization();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("MyConnection")));
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProductService, ProductService>();


builder.Services.AddFluentValidationAutoValidation()
       .AddValidatorsFromAssemblyContaining<CategoryCreateValidator>()
       .AddValidatorsFromAssemblyContaining<CategoryUpdateValidator>()
       .AddValidatorsFromAssemblyContaining<ProductCreateValidator>()
       .AddValidatorsFromAssemblyContaining<ProductUpdateValidator>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Shop API",
        Version = "v1",
        Description = "Product & Category Management API with .NET 7 and SQLite"
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ErrorHandlingMiddleware>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
