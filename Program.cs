using CoreWCF;
using CoreWCF.Configuration;
using Microsoft.EntityFrameworkCore;
using CoreWCF.Description;

var builder = WebApplication.CreateBuilder(args);

// Entity Framework + PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        "Host=localhost;Port=5432;Database=productos;Username=postgres;Password=postgres"
    ));
// CoreWCF
builder.Services.AddServiceModelServices();
builder.Services.AddServiceModelMetadata();
builder.Services.AddScoped<ProductoService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        p => p.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

// IMPORTANTE: CORS debe ir ANTES de UseServiceModel
app.UseCors("AllowAngular");

// Middleware para manejar OPTIONS requests (CORS preflight)
app.Use(async (context, next) =>
{
    if (context.Request.Method == "OPTIONS")
    {
        context.Response.Headers.Add("Access-Control-Allow-Origin", "*");
        context.Response.Headers.Add("Access-Control-Allow-Methods", "GET, POST, OPTIONS");
        context.Response.Headers.Add("Access-Control-Allow-Headers", "Content-Type, SOAPAction");
        context.Response.StatusCode = 200;
        await context.Response.CompleteAsync();
        return;
    }
    await next();
});

((Microsoft.AspNetCore.Builder.IApplicationBuilder)app).UseServiceModel(serviceBuilder =>
{
    serviceBuilder.AddService<ProductoService>(serviceOptions =>
    {
        serviceOptions.DebugBehavior.IncludeExceptionDetailInFaults = true;
    });
    
    serviceBuilder.AddServiceEndpoint<ProductoService, IProductoService>(
        new BasicHttpBinding(), "/ProductoService.svc");
    
    // Habilitar metadata/WSDL
    var behavior = app.Services.GetRequiredService<CoreWCF.Description.ServiceMetadataBehavior>();
    var serviceMetadata = app.Services.GetRequiredService<ServiceMetadataBehavior>();
    serviceMetadata.HttpGetEnabled = true;
    behavior.HttpGetEnabled = true;
});

app.Run();
