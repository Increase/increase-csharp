using System.Threading.Tasks;

namespace Increase.Api.Tests.Services.Simulations;

public class SecurityAuditLogServiceTest : TestBase
{
    [Fact]
    public async Task Create_Works()
    {
        var securityAuditLog = await this.client.Simulations.SecurityAuditLogs.Create(
            new(),
            TestContext.Current.CancellationToken
        );
        securityAuditLog.Validate();
    }
}
