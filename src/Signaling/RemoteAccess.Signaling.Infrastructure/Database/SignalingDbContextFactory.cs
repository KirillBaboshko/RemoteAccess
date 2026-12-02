using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace RemoteAccess.Signaling.Infrastructure.Database;

public sealed class SignalingDbContextFactory : IDesignTimeDbContextFactory<SignalingDbContext>
{
    public SignalingDbContext CreateDbContext(string[] args)
    {
        var config = new ConfigurationBuilder().AddUserSecrets("RemoteAccess.Signaling.Api").AddEnvironmentVariables().Build();
        var connection = config.GetConnectionString("Database")
            ?? "Host=localhost;Database=remoteaccess_signaling;Username=remoteaccess";
        return new SignalingDbContext(new DbContextOptionsBuilder<SignalingDbContext>().UseNpgsql(connection).Options);
    }
}
