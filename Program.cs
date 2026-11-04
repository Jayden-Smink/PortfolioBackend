
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Database verbinden
var connectionString = builder.Configuration
    .GetConnectionString("PortfolioDatabase")
    ?? throw new InvalidOperationException(
        "Connection string ontbreekt.");

builder.Services.AddDbContext<PortfolioDbContext>(options =>
    options.UseSqlServer(connectionString));

// Swagger instellen
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Services toevoegen
builder.Services.AddScoped<ProjectService>();
builder.Services.AddScoped<BlogpostService>();

var app = builder.Build();

// Swagger aanzetten
app.UseSwagger();
app.UseSwaggerUI();

// Routes toevoegen
app.MapProjectEndpoints();
app.MapBlogpostEndpoints();

// Applicatie starten
app.Run();
