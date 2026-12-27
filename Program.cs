using Krikbuzz.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Krikbuzz.API.Hubs;
using Krikbuzz.API.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Add controller support
builder.Services.AddControllers();
builder.Services.AddSignalR();
builder.Services.AddHostedService<LiveMatchSimulator>();

// 2. Add Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 3. Configure SQL Server
var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// 4. Configure ASP.NET Core Identity
builder.Services
    .AddIdentityCore<AppUser>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddSignInManager();

// 5. Configure CORS for Angular
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularPolicy", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// 6. Build application
var app = builder.Build();

// 7. Configure Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 8. Configure middleware
app.UseHttpsRedirection();
app.UseCors("AngularPolicy");
app.UseAuthentication();
app.UseAuthorization();

// 9. Map controllers
app.MapControllers();
app.MapHub<CricketHub>("/cricketHub");

// 10. Start application
app.Run();
