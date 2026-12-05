using System;
using System.Threading;
using System.Threading.Tasks;
using Increase.Api.Core;
using Increase.Api.Models.CardPayments;
using Increase.Api.Models.Simulations.CardFinancials;

namespace Increase.Api.Services.Simulations;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface ICardFinancialService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    ICardFinancialServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    ICardFinancialService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Simulates a single-message financial transaction on a [Card](#cards), where the
    /// authorization and settlement happen in one step, such as an ATM withdrawal or a
    /// PIN debit purchase. Depending on the balance available to the card and the
    /// `amount` submitted, the financial will result in a [Transaction](#transactions)
    /// with a `card_financial` source or a [Declined
    /// Transaction](#declined-transactions) with a `card_decline` source. The resulting
    /// [Card Payment](#card-payments) is returned.
    /// </summary>
    Task<CardPayment> Create(
        CardFinancialCreateParams parameters,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="ICardFinancialService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface ICardFinancialServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    ICardFinancialServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>post /simulations/card_financials</c>, but is otherwise the
    /// same as <see cref="ICardFinancialService.Create(CardFinancialCreateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<CardPayment>> Create(
        CardFinancialCreateParams parameters,
        CancellationToken cancellationToken = default
    );
}
