using DDD_DomainModel_Restaurant.Application;
using DDD_DomainModel_Restaurant.Domain.Services;
using DDD_EventSourcingOutbox.Infrastructure.Presistence;
using DDD_EventSourcingOutbox.Infrastructure.Processing;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddSingleton<UnitOfWork>();
builder.Services.AddHostedService<OutboxProcessor>();
builder.Services.AddTransient<ReservationAppService>();
builder.Services.AddTransient<ReservationDomainService>();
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
