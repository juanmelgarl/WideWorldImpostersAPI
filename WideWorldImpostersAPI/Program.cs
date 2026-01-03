using Microsoft.EntityFrameworkCore;
using WideWorldImpostersAPI.Models;
using WideWorldImpostersAPI.Repository;
using WideWorldImpostersAPI.Service;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<WideWorldImportersContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("WideWorldImporters")));
builder.Services.AddScoped<IwideworldRepository, WideworldRepository>();
builder.Services.AddScoped<IwidService, Wideservice>();
// Add services to the container.
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
    
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
