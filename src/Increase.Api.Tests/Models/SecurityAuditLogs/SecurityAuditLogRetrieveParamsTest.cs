using System;
using Increase.Api.Models.SecurityAuditLogs;

namespace Increase.Api.Tests.Models.SecurityAuditLogs;

public class SecurityAuditLogRetrieveParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new SecurityAuditLogRetrieveParams
        {
            SecurityAuditLogID = "security_audit_log_j8yr0rnv3ohe4mn1jaef",
        };

        string expectedSecurityAuditLogID = "security_audit_log_j8yr0rnv3ohe4mn1jaef";

        Assert.Equal(expectedSecurityAuditLogID, parameters.SecurityAuditLogID);
    }

    [Fact]
    public void Url_Works()
    {
        SecurityAuditLogRetrieveParams parameters = new()
        {
            SecurityAuditLogID = "security_audit_log_j8yr0rnv3ohe4mn1jaef",
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.increase.com/security_audit_logs/security_audit_log_j8yr0rnv3ohe4mn1jaef"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new SecurityAuditLogRetrieveParams
        {
            SecurityAuditLogID = "security_audit_log_j8yr0rnv3ohe4mn1jaef",
        };

        SecurityAuditLogRetrieveParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
