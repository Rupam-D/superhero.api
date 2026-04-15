global using Microsoft.EntityFrameworkCore;
global using HeroModel = SuperHero.API.Models.SuperHero;
using Scalar.AspNetCore;
using SuperHero.API.Db;
using SuperHero.API.Services;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
//builder.Services.AddScoped<SuperHeroService>();
builder.Services.AddScoped<SuperHeroEfService>();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//db Context Injection
builder.Services.AddDbContext<AppDbContext>(option =>
option.UseSqlServer(builder.Configuration.GetConnectionString("DB_URI")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
