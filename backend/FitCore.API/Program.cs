using FitCore.Application;
using FitCore.Infrastructure;
using FitCore.Infrastructure.Identity;
using FitCore.Infrastructure.Persistence.Context;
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
builder.Services.AddCors(options =>
{
    options.AddPolicy("FitCoreAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Seed Identity roles and SuperAdmin
await IdentitySeeder.SeedRolesAsync(app.Services);

await IdentitySeeder.SeedSuperAdminAsync(
    app.Services,
    app.Configuration);

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<FitCoreDbContext>();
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
