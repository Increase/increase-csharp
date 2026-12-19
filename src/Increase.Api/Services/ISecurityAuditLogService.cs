using System;
using System.Threading;
using System.Threading.Tasks;
using Increase.Api.Core;
using Increase.Api.Models.SecurityAuditLogs;

namespace Increase.Api.Services;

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
    /// Retrieve a Security Audit Log
    /// </summary>
    Task<SecurityAuditLog> Retrieve(
        SecurityAuditLogRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(SecurityAuditLogRetrieveParams, CancellationToken)"/>
    Task<SecurityAuditLog> Retrieve(
        string securityAuditLogID,
        SecurityAuditLogRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// List Security Audit Logs
    /// </summary>
    Task<SecurityAuditLogListPage> List(
        SecurityAuditLogListParams? parameters = null,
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
    /// Returns a raw HTTP response for <c>get /security_audit_logs/{security_audit_log_id}</c>, but is otherwise the
    /// same as <see cref="ISecurityAuditLogService.Retrieve(SecurityAuditLogRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<SecurityAuditLog>> Retrieve(
        SecurityAuditLogRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(SecurityAuditLogRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<SecurityAuditLog>> Retrieve(
        string securityAuditLogID,
        SecurityAuditLogRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /security_audit_logs</c>, but is otherwise the
    /// same as <see cref="ISecurityAuditLogService.List(SecurityAuditLogListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<SecurityAuditLogListPage>> List(
        SecurityAuditLogListParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
