using ChallengeBG.Modules.Inventario.CategoriaProductos.Repository;
using ChallengeBG.Modules.Inventario.CategoriaProductos.Infrastructure.Persistence.Repositories;

using ChallengeBG.Modules.Inventario.CategoriaProductos.Infrastructure.Persistence;

using ChallengeBG.Modules.Inventario.Bodegas.Domain.Repository;
using ChallengeBG.Modules.Inventario.Bodega.Infrastructure.Persistence.Repositories;
using ChallengeBG.Modules.Inventario.Bodega.Infrastructure.Persistence;

using ChallengeBG.Modules.Inventario.MotivoIngresos.Domain.Repository;
using ChallengeBG.Modules.Inventario.MotivoIngresos.Infrastructure.Persistence.Repositories;
using ChallengeBG.Modules.Inventario.MotivoIngresos.Infrastructure.Persistence;

using ChallengeBG.Modules.Inventario.Proveedores.Domain.Repository;
using ChallengeBG.Modules.Inventario.Proveedores.Infrastructure.Persistence.Repositories;
using ChallengeBG.Modules.Inventario.Proveedores.Infrastructure.Persistence;

using ChallengeBG.Modules.Inventario.UbicacionProductos.Domain.Repository;
using ChallengeBG.Modules.Inventario.UbicacionProductos.Infrastructure.Persistence.Repositories;
using ChallengeBG.Modules.Inventario.UbicacionProductos.Infrastructure.Persistence;

using ChallengeBG.Modules.Inventario.Productos.Domain.Repository;
using ChallengeBG.Modules.Inventario.Productos.Infrastructure.Persistence.Repositories;
using ChallengeBG.Modules.Inventario.Productos.Infrastructure.Persistence;

using ChallengeBG.Modules.Inventario.LoteProductos.Domain.Repository;
using ChallengeBG.Modules.Inventario.LoteProductos.Infrastructure.Persistence.Repositories;
using ChallengeBG.Modules.Inventario.LoteProductos.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using ChallengeBG.Modules.Inventario.CategoriaProductos.Validators;
using ChallengeBG.Modules.Inventario.Bodegas.Validators;
using ChallengeBG.Modules.Inventario.MotivoIngresos.Validators;
using ChallengeBG.Modules.Inventario.Proveedores.Validators;
using ChallengeBG.Modules.Inventario.UbicacionProductos.Validators;
using ChallengeBG.Modules.Inventario.Productos.Validators;
using ChallengeBG.Modules.Inventario.LoteProductos.Validators;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DbContext
builder.Services.AddDbContext<CategoriaProductoDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Connection")));

builder.Services.AddDbContext<BodegaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Connection")));

builder.Services.AddDbContext<MotivoIngresoDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Connection")));

builder.Services.AddDbContext<ProveedorDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Connection")));

builder.Services.AddDbContext<UbicacionProductoDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Connection")));

builder.Services.AddDbContext<ProductoDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Connection")));

builder.Services.AddDbContext<LoteProductoDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Connection")));

// Dependency Injection
builder.Services.AddScoped<ICategoriaProductoRepository, CategoriaProductoRepository>();
builder.Services.AddScoped<IBodegaRepository, BodegaRepository>();
builder.Services.AddScoped<IProveedorRepository, ProveedorRepository>();
builder.Services.AddScoped<IUbicacionProductoRepository, UbicacionProductoRepository>();
builder.Services.AddScoped<IProductoRepository, ProductoRepository>();
builder.Services.AddScoped<ILoteProductoRepository, LoteProductoRepository>();

// Validators
builder.Services.AddScoped<CreateCategoriaProductoValidator>();
builder.Services.AddScoped<CreateBodegaValidator>();
builder.Services.AddScoped<CreateMotivoIngresoValidator>();
builder.Services.AddScoped<CreateProveedorValidator>();
builder.Services.AddScoped<CreateUbicacionProductoValidator>();
builder.Services.AddScoped<CreateProductoValidator>();
builder.Services.AddScoped<CreateLoteProductoValidator>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRouting();
app.MapControllers();

app.Run();