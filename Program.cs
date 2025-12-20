using fs_2025_assessment_1_77681.Services;
using Microsoft.AspNetCore.Mvc;
using System.Linq; // Necesario para ResolveConflictingActions

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Swagger con resolución de conflictos
builder.Services.AddSwaggerGen(c =>
{
    // Esto arregla el error 500 de Swagger con rutas duplicadas entre V1 y V2
    c.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
});

// Versionado de la API
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
});

// Caché en memoria
builder.Services.AddMemoryCache();

// V1: servicio en memoria desde JSON
builder.Services.AddSingleton<IStationService, StationService>();

// V2: servicio "Cosmos" simulado
builder.Services.AddScoped<ICosmosStationService, MockCosmosStationService>();

// Background: actualizaciones aleatorias
builder.Services.AddHostedService<StationUpdateBackgroundService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();