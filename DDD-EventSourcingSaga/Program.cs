using DDD_DomainModel_Restaurant.Domain.Services;
using DDD_DomainModelEventSourcing.Domain.Repositories;
using DDD_DomainModelEventSourcing.Infrastructure;
using DDD_EventSourcingSaga.Application.Services;
using DDD_EventSourcingSaga.Domain.Repositories;
using DDD_EventSourcingSaga.Infrastructure;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddSingleton<IChefRepository, InMemoryChefRepository>();
builder.Services.AddSingleton<IReservationRepository, InMemoryReservationRepository>();
builder.Services.AddTransient<ReservationDomainService>();
builder.Services.AddTransient<ReservationAppService>();
builder.Services.AddTransient<ChefAppService>();
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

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
