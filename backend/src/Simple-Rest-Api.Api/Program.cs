

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Simple_Rest_Api.Application.Common;
using Simple_Rest_Api.Application.Ioc;
using Simple_Rest_Api.Infrastructure.Ioc;
using Simple_Rest_Api.Infrastructure.Repositories;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddApplication();
builder.Services.AddInfrastructure();
builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("ApiSettings"));

builder.Services.AddDbContext<AppDbContext>((serviceProvider, options) =>
{
    var settings = serviceProvider
        .GetRequiredService<IOptions<AppSettings>>();

    options.UseSqlServer(settings.Value.DatabaseConnectionString);
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();


public partial class Program
{
}