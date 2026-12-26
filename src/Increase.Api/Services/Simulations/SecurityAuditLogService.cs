using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Increase.Api.Core;
using Increase.Api.Models.SecurityAuditLogs;
using Increase.Api.Models.Simulations.SecurityAuditLogs;

namespace Increase.Api.Services.Simulations;

/// <inheritdoc/>
public sealed class SecurityAuditLogService : ISecurityAuditLogService
{
    readonly Lazy<ISecurityAuditLogServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public ISecurityAuditLogServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IIncreaseClient _client;

    /// <inheritdoc/>
    public ISecurityAuditLogService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new SecurityAuditLogService(this._client.WithOptions(modifier));
    }

    public SecurityAuditLogService(IIncreaseClient client)
    {
        _client = client;

        _withRawResponse = new(() =>
            new SecurityAuditLogServiceWithRawResponse(client.WithRawResponse)
        );
    }

    /// <inheritdoc/>
    public async Task<SecurityAuditLog> Create(
        SecurityAuditLogCreateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Create(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }
}

/// <inheritdoc/>
public sealed class SecurityAuditLogServiceWithRawResponse : ISecurityAuditLogServiceWithRawResponse
{
    readonly IIncreaseClientWithRawResponse _client;

    /// <inheritdoc/>
    public ISecurityAuditLogServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new SecurityAuditLogServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public SecurityAuditLogServiceWithRawResponse(IIncreaseClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<SecurityAuditLog>> Create(
        SecurityAuditLogCreateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        HttpRequest<SecurityAuditLogCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var securityAuditLog = await response
                    .Deserialize<SecurityAuditLog>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    securityAuditLog.Validate();
                }
                return securityAuditLog;
            }
        );
    }
}
