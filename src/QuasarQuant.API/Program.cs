using QuasarQuant.Application.Signals;
using QuasarQuant.Core.Repositories;
using QuasarQuant.Repository.Signals;
using QuasarQuant.Repository.Users;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using QuasarQuant.Repository.Data;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();  
builder.Services.AddScoped<ISignalService, SignalService>();
builder.Services.AddScoped<ISignalRepository, SignalRepository>();
builder.Services.AddScoped<IApplicationUserRepository, ApplicationUserRepository>();
builder.Services.AddScoped<IUserProfileRepository, UserProfileRepository>();
builder.Services.AddDbContext<AppDbContext>(options =>  
    options
    .UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
    .UseSnakeCaseNamingConvention()
    );
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    await using var scope = app.Services.CreateAsyncScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
