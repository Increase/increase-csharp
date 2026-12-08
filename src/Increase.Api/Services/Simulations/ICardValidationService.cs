using System;
using System.Threading;
using System.Threading.Tasks;
using Increase.Api.Core;
using Increase.Api.Models.CardPayments;
using Increase.Api.Models.Simulations.CardValidations;

namespace Increase.Api.Services.Simulations;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface ICardValidationService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    ICardValidationServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    ICardValidationService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Simulates a zero-dollar Card Validation (also known as an account verification)
    /// on a [Card](#cards). The resulting [Card Payment](#card-payments) will contain
    /// either a `card_validation` or a `card_decline` element.
    /// </summary>
    Task<CardPayment> Create(
        CardValidationCreateParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="ICardValidationService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface ICardValidationServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    ICardValidationServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>post /simulations/card_validations</c>, but is otherwise the
    /// same as <see cref="ICardValidationService.Create(CardValidationCreateParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<CardPayment>> Create(
        CardValidationCreateParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
