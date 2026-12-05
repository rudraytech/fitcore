using FitCore.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace FitCore.Infrastructure.Persistence.Context;

public class FitCoreDbContextFactory : IDesignTimeDbContextFactory<FitCoreDbContext>
{
    public class DesignTimeCurrentUserService : ICurrentUserService
    {
        public Guid? UserId => null;
    }
    public FitCoreDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString =
            configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "DefaultConnection connection string not found.");
        }

        var options = new DbContextOptionsBuilder<FitCoreDbContext>();

        options.UseSqlServer(connectionString);

        return new FitCoreDbContext(options.Options, new DesignTimeCurrentUserService());
    }
}