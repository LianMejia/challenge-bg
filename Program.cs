using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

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

using ChallengeBG.Modules.Inventario.IngresoProductos.Domain.Repository;
using ChallengeBG.Modules.Inventario.IngresoProductos.Infrastructure.Persistence.Repositories;
using ChallengeBG.Modules.Inventario.IngresoProductos.Infrastructure.Persistence;

using ChallengeBG.Modules.Users.Domain.Repository;
using ChallengeBG.Modules.Users.Infrastructure.Persistence.Repositories;
using ChallengeBG.Modules.Users.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using ChallengeBG.Modules.Inventario.CategoriaProductos.Validators;
using ChallengeBG.Modules.Inventario.Bodegas.Validators;
using ChallengeBG.Modules.Inventario.MotivoIngresos.Validators;
using ChallengeBG.Modules.Inventario.Proveedores.Validators;
using ChallengeBG.Modules.Inventario.UbicacionProductos.Validators;
using ChallengeBG.Modules.Inventario.Productos.Validators;
using ChallengeBG.Modules.Inventario.LoteProductos.Validators;
using ChallengeBG.Modules.Inventario.IngresoProductos.Validators;
using ChallengeBG.Modules.Users.Validators;
using ChallengeBG.Modules.Users.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200") // URL de tu frontend Angular
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials(); // Si usas cookies/auth
        });
});

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// Configurar JWT
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = Encoding.UTF8.GetBytes(jwtSettings["Secret"] ?? "7x!pL$9mQz@2rTv#5wYcN*8kHfJ&3dGbV$1aXzC^4");

builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(secretKey),
        ValidateIssuer = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidateAudience = true,
        ValidAudience = jwtSettings["Audience"],
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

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

builder.Services.AddDbContext<IngresoProductoDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Connection")));

builder.Services.AddDbContext<UserDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Connection")));

// Dependency Injection
builder.Services.AddScoped<ICategoriaProductoRepository, CategoriaProductoRepository>();
builder.Services.AddScoped<IBodegaRepository, BodegaRepository>();
builder.Services.AddScoped<IProveedorRepository, ProveedorRepository>();
builder.Services.AddScoped<IUbicacionProductoRepository, UbicacionProductoRepository>();
builder.Services.AddScoped<IProductoRepository, ProductoRepository>();
builder.Services.AddScoped<ILoteProductoRepository, LoteProductoRepository>();
builder.Services.AddScoped<IIngresoProductoRepository, IngresoProductoRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IJwtService, JwtService>();

// Validators
builder.Services.AddScoped<CreateCategoriaProductoValidator>();
builder.Services.AddScoped<CreateBodegaValidator>();
builder.Services.AddScoped<CreateMotivoIngresoValidator>();
builder.Services.AddScoped<CreateProveedorValidator>();
builder.Services.AddScoped<CreateUbicacionProductoValidator>();
builder.Services.AddScoped<CreateProductoValidator>();
builder.Services.AddScoped<CreateLoteProductoValidator>();
builder.Services.AddScoped<CreateIngresoProductoValidator>();
builder.Services.AddScoped<LoginValidator>();

var app = builder.Build();

app.UseAuthentication();  // 👈 Agregar esta línea
app.UseAuthorization();  

app.UseCors("AllowFrontend");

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