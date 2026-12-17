using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Increase.Api.Core;
using Increase.Api.Exceptions;
using Increase.Api.Models.SecurityAuditLogs;

namespace Increase.Api.Services;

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
    public async Task<SecurityAuditLog> Retrieve(
        SecurityAuditLogRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Retrieve(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<SecurityAuditLog> Retrieve(
        string securityAuditLogID,
        SecurityAuditLogRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(
            parameters with
            {
                SecurityAuditLogID = securityAuditLogID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<SecurityAuditLogListPage> List(
        SecurityAuditLogListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.List(parameters, cancellationToken)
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
    public async Task<HttpResponse<SecurityAuditLog>> Retrieve(
        SecurityAuditLogRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.SecurityAuditLogID == null)
        {
            throw new IncreaseInvalidDataException(
                "'parameters.SecurityAuditLogID' cannot be null"
            );
        }

        HttpRequest<SecurityAuditLogRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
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

    /// <inheritdoc/>
    public Task<HttpResponse<SecurityAuditLog>> Retrieve(
        string securityAuditLogID,
        SecurityAuditLogRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(
            parameters with
            {
                SecurityAuditLogID = securityAuditLogID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<SecurityAuditLogListPage>> List(
        SecurityAuditLogListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        HttpRequest<SecurityAuditLogListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var page = await response
                    .Deserialize<SecurityAuditLogListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new SecurityAuditLogListPage(this, parameters, page);
            }
        );
    }
}
