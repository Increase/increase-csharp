using System.Threading.Tasks;

namespace Increase.Api.Tests.Services;

public class SecurityAuditLogServiceTest : TestBase
{
    [Fact]
    public async Task Retrieve_Works()
    {
        var securityAuditLog = await this.client.SecurityAuditLogs.Retrieve(
            "security_audit_log_j8yr0rnv3ohe4mn1jaef",
            new(),
            TestContext.Current.CancellationToken
        );
        securityAuditLog.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await this.client.SecurityAuditLogs.List(
            new(),
            TestContext.Current.CancellationToken
        );
        page.Validate();
    }
}
