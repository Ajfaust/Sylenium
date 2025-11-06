using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Sylenium.Api.Data;

var builder = WebApplication.CreateBuilder(args);

var cs = builder.Configuration.GetConnectionString("Default");

builder.Services.AddDbContext<SyleniumDbContext>(options =>
{
    options.UseNpgsql(cs);
});

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    app.MapHealthChecks("/health");
}

app.UseHttpsRedirection();

app.Run();