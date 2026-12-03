using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Increase.Api.Core;
using Increase.Api.Models.CardPayments;
using Increase.Api.Models.Simulations.CardFinancials;

namespace Increase.Api.Services.Simulations;

/// <inheritdoc/>
public sealed class CardFinancialService : ICardFinancialService
{
    readonly Lazy<ICardFinancialServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public ICardFinancialServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IIncreaseClient _client;

    /// <inheritdoc/>
    public ICardFinancialService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new CardFinancialService(this._client.WithOptions(modifier));
    }

    public CardFinancialService(IIncreaseClient client)
    {
        _client = client;

        _withRawResponse = new(() =>
            new CardFinancialServiceWithRawResponse(client.WithRawResponse)
        );
    }

    /// <inheritdoc/>
    public async Task<CardPayment> Create(
        CardFinancialCreateParams parameters,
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
public sealed class CardFinancialServiceWithRawResponse : ICardFinancialServiceWithRawResponse
{
    readonly IIncreaseClientWithRawResponse _client;

    /// <inheritdoc/>
    public ICardFinancialServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new CardFinancialServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public CardFinancialServiceWithRawResponse(IIncreaseClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<CardPayment>> Create(
        CardFinancialCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        HttpRequest<CardFinancialCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var cardPayment = await response
                    .Deserialize<CardPayment>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    cardPayment.Validate();
                }
                return cardPayment;
            }
        );
    }
}
