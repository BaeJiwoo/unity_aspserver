using CasualRpgServer.Data;
using Microsoft.EntityFrameworkCore;
using CasualRpgServer.Models;
using Microsoft.AspNetCore.Identity;
using CasualRpgServer.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("GameDatabase");

builder.Services.AddDbContext<GameDbContext>(options=> 
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString)
        ));

builder.Services.AddControllers();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

var app = builder.Build();

app.MapControllers();

app.Run();
