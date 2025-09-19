using Application.Application;
using Application.Interface.Application;
using Application.Interface.Repository;
using Infra.Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddHttpClient();
// In your Startup.cs or Program.cs (for .NET 6+ Minimal APIs)
builder.Services.AddHttpClient("MyApiClient", client =>
{
    client.BaseAddress = new Uri("https://onionarchapi.free.beeceptor.com/");
    // You can add other configurations here, like default headers or timeouts
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

builder.Services.AddScoped<IExchangeApplication, CoinApplication>();
builder.Services.AddScoped<ICoinRepository, CoinRepository>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
