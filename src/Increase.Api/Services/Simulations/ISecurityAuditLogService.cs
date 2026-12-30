using System;
using System.Threading;
using System.Threading.Tasks;
using Increase.Api.Core;
using Increase.Api.Models.SecurityAuditLogs;
using Increase.Api.Models.Simulations.SecurityAuditLogs;

namespace Increase.Api.Services.Simulations;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface ISecurityAuditLogService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    ISecurityAuditLogServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    ISecurityAuditLogService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Simulate a [Security Audit Log](#security-audit-logs) in Sandbox, which are
    /// otherwise not created in that environment. This creates a `changed_password`
    /// audit log. It does not actually change any user's password.
    /// </summary>
    Task<SecurityAuditLog> Create(
        SecurityAuditLogCreateParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="ISecurityAuditLogService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface ISecurityAuditLogServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    ISecurityAuditLogServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /simulations/security_audit_logs</c>, but is otherwise the
    /// same as <see cref="ISecurityAuditLogService.Create(SecurityAuditLogCreateParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<SecurityAuditLog>> Create(
        SecurityAuditLogCreateParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
