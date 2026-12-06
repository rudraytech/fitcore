using FitCore.Application;
using FitCore.Infrastructure;
using FitCore.Infrastructure.Identity;
using FitCore.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Logging;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Application layer: MediatR and validators
builder.Services.AddApplication();
IdentityModelEventSource.ShowPII = builder.Environment.IsDevelopment();

// Infrastructure: DbContext, Identity, JWT and repositories
builder.Services.AddInfrastructure(builder.Configuration);

// TimeProvider
builder.Services.AddSingleton<TimeProvider>(TimeProvider.System);

// Controllers
builder.Services.AddControllers();

// Swagger with JWT authorization
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "FitCore API",
        Version = "v1"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT access token."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// CORS
//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("FitCoreAngular", policy =>
//    {
//        policy.WithOrigins("http://localhost:4200")
//              .AllowAnyHeader()
//              .AllowAnyMethod();
//    });
//});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularProduction", policy =>
    {
        policy
            .WithOrigins("https://fitcore.page.gd")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// Seed Identity roles and SuperAdmin
await IdentitySeeder.SeedRolesAsync(app.Services);

using var scope = app.Services.CreateScope();

var db = scope.ServiceProvider
    .GetRequiredService<FitCoreDbContext>();

var connection = db.Database.GetDbConnection();

Console.WriteLine($"FITCORE SERVER: {connection.DataSource}");
Console.WriteLine($"FITCORE DATABASE: {connection.Database}");

await db.Database.OpenConnectionAsync();

using var command = connection.CreateCommand();
command.CommandText = @"
    SELECT
        DB_NAME() AS DatabaseName,
        OBJECT_ID('dbo.FitCoreRoles', 'U') AS RolesTableId";

using var reader = await command.ExecuteReaderAsync();

if (await reader.ReadAsync())
{
    Console.WriteLine($"CONNECTED DATABASE: {reader["DatabaseName"]}");
    Console.WriteLine($"ROLES TABLE ID: {reader["RolesTableId"]}");
}

await db.Database.CloseConnectionAsync();

await IdentitySeeder.SeedRolesAsync(scope.ServiceProvider);

await IdentitySeeder.SeedSuperAdminAsync(
    app.Services,
    app.Configuration);

using (var scopee = app.Services.CreateScope())
{
    var dbb = scopee.ServiceProvider.GetRequiredService<FitCoreDbContext>();
    await PermissionSeeder.SeedAsync(db);
}

// Development Swagger
//if (app.Environment.IsDevelopment())
//{
    app.UseSwagger();
    app.UseSwaggerUI();
//}

app.UseHttpsRedirection();

app.UseCors("FitCoreAngular");

// IMPORTANT: Authentication must come before Authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
