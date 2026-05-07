using Backend_PuntoVenta.Infrastructure.Data;
using Backend_PuntoVenta.Infrastructure.Repositories;
using Backend_PuntoVenta.Aplication.UseCases;
using Backend_PuntoVenta.Aplication.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<PuntoVentaContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 🔥 CORS (AQUÍ VA)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

// REPOS
builder.Services.AddScoped<ProductoRepository>();
builder.Services.AddScoped<ClienteRepository>();
builder.Services.AddScoped<FacturaRepository>();

// INTERFACES
builder.Services.AddScoped<IProductoRepository, ProductoRepository>();

// USE CASES
builder.Services.AddScoped<CrearFacturaUseCase>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 🔥 ACTIVAR CORS (AQUÍ VA)
app.UseCors("AllowAll");

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();