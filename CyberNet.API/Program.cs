using CyberNet.Application.Interfaces;
using CyberNet.Application.Services;
using CyberNet.Infrastructure.Data;
using CyberNet.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Configurar CORS para o Blazor Client
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazorClient", policy =>
    {
        policy.WithOrigins("http://localhost:5180", "http://localhost:5181", "http://localhost:5170")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

// Configurar DbContext
builder.Services.AddDbContext<CyberNetDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Registrar repositórios
builder.Services.AddScoped<IIdentityRepository, IdentityRepository>();
builder.Services.AddScoped<INeuralLinkRepository, NeuralLinkRepository>();

// Registrar serviços
builder.Services.AddScoped<IIdentityService, IdentityService>();
builder.Services.AddScoped<INeuralLinkService, NeuralLinkService>();

// Adicionar Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { 
        Title = "CyberNet API", 
        Version = "v1",
        Description = "API para rede social cyberpunk"
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowBlazorClient");

app.UseAuthorization();

app.MapControllers();

// Database initialization
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<CyberNetDbContext>();
    context.Database.EnsureCreated();
}

app.Run();
