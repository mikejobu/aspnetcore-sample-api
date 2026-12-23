using MaintenanceApi.Services;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace MaintenanceApi.Tests;

public class TokenServiceTests
{
    private static TokenService ServiceWithKey(string key)
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = key,
                ["Jwt:Issuer"] = "MaintenanceApi",
                ["Jwt:Audience"] = "MaintenanceApiClients"
            })
            .Build();
        return new TokenService(config);
    }

    [Fact]
    public void CreateToken_ReturnsJwtWithFutureExpiry()
    {
        var (token, expires) = ServiceWithKey(new string('k', 48))
            .CreateToken("manager@example.com", "Manager");
        Assert.Equal(3, token.Split('.').Length);
        Assert.True(expires > DateTime.UtcNow);
    }

    [Fact]
    public void CreateToken_ShortKey_Throws()
    {
        Assert.Throws<InvalidOperationException>(
            () => ServiceWithKey("short").CreateToken("manager@example.com", "Manager"));
    }
}
