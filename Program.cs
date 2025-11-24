using ContabilidadBackend.Core.Interfaces;
using ContabilidadBackend.Core.Services;
using ContabilidadBackend.Consumos;
using ContabilidadBackend.Infrastructure.Data;
using ContabilidadBackend.Infrastructure.Repositories;
using ContabilidadBackend.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://0.0.0.0:8080");

// ==============================================================================
// 1. CONFIGURACIÓN DE BASE DE DATOS (COMENTADO TEMPORALMENTE)
// DESCOMENTAR CUANDO TENGAS LA BASE DE DATOS EN RAILWAY
// ==============================================================================
/*
var databaseUrl = Environment.GetEnvironmentVariable("DATABASE_PUBLIC_URL")
    ?? builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ContabilidadContext>(options =>
    options.UseNpgsql(databaseUrl)
);
*/
// ==============================================================================


// ==============================================================================
// 2. INYECCIÓN DE REPOSITORIOS Y SERVICIOS DE BD (COMENTADO TEMPORALMENTE)
// DESCOMENTAR CUANDO TENGAS LA BASE DE DATOS
// ==============================================================================
/*
builder.Services.AddScoped<GenericRepository<Ingreso>>();
builder.Services.AddScoped<GenericRepository<Egreso>>();
builder.Services.AddScoped<GenericRepository<Presupuesto>>();
builder.Services.AddScoped<GenericRepository<CuentaPorCobrar>>();
builder.Services.AddScoped<GenericRepository<CuentaPorPagar>>();

builder.Services.AddScoped<IIngresoService, IngresoService>();
builder.Services.AddScoped<IPresupuestoService, PresupuestoService>();
*/
// ==============================================================================


// Servicios externos (Estos no usan tu BD local, pueden quedarse activos)
builder.Services.AddHttpClient<SucursalService>();
builder.Services.AddHttpClient<RRHHService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Contabilidad API", Version = "v1" });
});

var app = builder.Build();

app.UseCors("AllowAll");

// ==============================================================================
// 3. MIGRACIONES (COMENTADO TEMPORALMENTE)
// DESCOMENTAR CUANDO LA BD ESTÉ LISTA PARA CREAR LAS TABLAS
// ==============================================================================
/*
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ContabilidadContext>();
    db.Database.Migrate();
}
*/
// ==============================================================================


// He sacado el Swagger del "IsDevelopment" para que lo veas en Railway
// Cuando todo esté listo, puedes volver a poner el 'if' si quieres ocultarlo.
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();