using RideFox.Rider.IdentityService.Api;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddGrpcServices();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapGrpcServices();
app.MapGet("/", () => "Сервис работает по gRPC.");

app.Run();
