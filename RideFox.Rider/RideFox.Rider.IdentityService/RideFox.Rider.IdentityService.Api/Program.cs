using RideFox.Rider.IdentityService.Api;
using RideFox.Rider.IdentityService.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddGrpcServices();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapGrpcServices();
app.MapGet("/", () => "Сервис работает по gRPC.");

app.Run();
