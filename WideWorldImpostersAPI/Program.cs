using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using WideWorldImpostersAPI.Models;
using WideWorldImpostersAPI.Repository;
using WideWorldImpostersAPI.Service;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<WideWorldImportersContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("WideWorldImporters")));
builder.Services.AddScoped<IwideworldRepository, WideworldRepository>();
builder.Services.AddScoped<IwidService, Wideservice>();
builder.Services.AddScoped<IpersonService, PersonService>();
builder.Services.AddScoped<IPersonRepository, PersonRepository>();

// Add services to the container.
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
var jwtSettings = builder.Configuration.GetSection("Jwt");

builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings["Issuer"],
            ValidAudience = jwtSettings["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings["Key"]))
        };
    });

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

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