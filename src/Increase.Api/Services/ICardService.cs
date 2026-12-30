using System;
using System.Threading;
using System.Threading.Tasks;
using Increase.Api.Core;
using Increase.Api.Models.Cards;

namespace Increase.Api.Services;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface ICardService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    ICardServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    ICardService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Create a Card
    /// </summary>
    Task<Card> Create(CardCreateParams parameters, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieve a Card
    /// </summary>
    Task<Card> Retrieve(
        CardRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(CardRetrieveParams, CancellationToken)"/>
    Task<Card> Retrieve(
        string cardID,
        CardRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Update a Card
    /// </summary>
    Task<Card> Update(CardUpdateParams parameters, CancellationToken cancellationToken = default);

    /// <inheritdoc cref="Update(CardUpdateParams, CancellationToken)"/>
    Task<Card> Update(
        string cardID,
        CardUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// List Cards
    /// </summary>
    Task<CardListPage> List(
        CardListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Create an iframe URL for a Card to display the card details. More details about
    /// styling and usage can be found in the
    /// [documentation](/documentation/embedded-card-component).
    /// </summary>
    Task<CardIframeUrl> CreateDetailsIframe(
        CardCreateDetailsIframeParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="CreateDetailsIframe(CardCreateDetailsIframeParams, CancellationToken)"/>
    Task<CardIframeUrl> CreateDetailsIframe(
        string cardID,
        CardCreateDetailsIframeParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Create a short-lived token that authorizes [Card
    /// Elements](/documentation/card-elements) to render the details of a Card in your
    /// frontend. Mint the token on your server and pass it to the browser; the token is
    /// valid for one hour and is scoped to a single Card.
    /// </summary>
    Task<CardDetailsToken> CreateDetailsToken(
        CardCreateDetailsTokenParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="CreateDetailsToken(CardCreateDetailsTokenParams, CancellationToken)"/>
    Task<CardDetailsToken> CreateDetailsToken(
        string cardID,
        CardCreateDetailsTokenParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Sensitive details for a Card include the primary account number, expiration,
    /// card verification code, and PIN.
    /// </summary>
    Task<CardDetails> Details(
        CardDetailsParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Details(CardDetailsParams, CancellationToken)"/>
    Task<CardDetails> Details(
        string cardID,
        CardDetailsParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Renew a Card in place. The Card keeps its identifier, card number, PIN, and
    /// Physical Cards, and receives a new expiration date in the current month four
    /// years from now along with a new verification code, which the Card's details will
    /// return afterwards. Physical Cards that have already shipped keep working until
    /// they are canceled.
    /// </summary>
    Task<Card> Renew(CardRenewParams parameters, CancellationToken cancellationToken = default);

    /// <inheritdoc cref="Renew(CardRenewParams, CancellationToken)"/>
    Task<Card> Renew(
        string cardID,
        CardRenewParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Set a Card's PIN from a PIN that was encrypted in your end user's browser, so
    /// that the plaintext PIN never passes through your systems. Use the [Card PIN
    /// encryption library](/documentation/card-pin-encryption) to produce the
    /// `encrypted_pin`, passing it the identifier of this Card. Each `encrypted_pin`
    /// can only be submitted once, can only be used with the Card it was encrypted for,
    /// and expires 15 minutes after it is created. This returns the Card rather than
    /// its details, so that the PIN is not sent back to you.
    /// </summary>
    Task<Card> UpdateEncryptedPin(
        CardUpdateEncryptedPinParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="UpdateEncryptedPin(CardUpdateEncryptedPinParams, CancellationToken)"/>
    Task<Card> UpdateEncryptedPin(
        string cardID,
        CardUpdateEncryptedPinParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint is deprecated. Use [Update a Card's PIN from an encrypted
    /// PIN](/documentation/api/cards#update-a-card-s-pin-from-an-encrypted-pin)
    /// instead, which accepts a PIN encrypted in your end user's browser with the [Card
    /// PIN encryption library](/documentation/card-pin-encryption), so the plaintext
    /// PIN never passes through your systems.
    /// </summary>
    Task<CardDetails> UpdatePin(
        CardUpdatePinParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="UpdatePin(CardUpdatePinParams, CancellationToken)"/>
    Task<CardDetails> UpdatePin(
        string cardID,
        CardUpdatePinParams parameters,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="ICardService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface ICardServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    ICardServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>post /cards</c>, but is otherwise the
    /// same as <see cref="ICardService.Create(CardCreateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Card>> Create(
        CardCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /cards/{card_id}</c>, but is otherwise the
    /// same as <see cref="ICardService.Retrieve(CardRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Card>> Retrieve(
        CardRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(CardRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<Card>> Retrieve(
        string cardID,
        CardRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>patch /cards/{card_id}</c>, but is otherwise the
    /// same as <see cref="ICardService.Update(CardUpdateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Card>> Update(
        CardUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(CardUpdateParams, CancellationToken)"/>
    Task<HttpResponse<Card>> Update(
        string cardID,
        CardUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /cards</c>, but is otherwise the
    /// same as <see cref="ICardService.List(CardListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<CardListPage>> List(
        CardListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /cards/{card_id}/create_details_iframe</c>, but is otherwise the
    /// same as <see cref="ICardService.CreateDetailsIframe(CardCreateDetailsIframeParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<CardIframeUrl>> CreateDetailsIframe(
        CardCreateDetailsIframeParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="CreateDetailsIframe(CardCreateDetailsIframeParams, CancellationToken)"/>
    Task<HttpResponse<CardIframeUrl>> CreateDetailsIframe(
        string cardID,
        CardCreateDetailsIframeParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /cards/{card_id}/create_details_token</c>, but is otherwise the
    /// same as <see cref="ICardService.CreateDetailsToken(CardCreateDetailsTokenParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<CardDetailsToken>> CreateDetailsToken(
        CardCreateDetailsTokenParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="CreateDetailsToken(CardCreateDetailsTokenParams, CancellationToken)"/>
    Task<HttpResponse<CardDetailsToken>> CreateDetailsToken(
        string cardID,
        CardCreateDetailsTokenParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /cards/{card_id}/details</c>, but is otherwise the
    /// same as <see cref="ICardService.Details(CardDetailsParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<CardDetails>> Details(
        CardDetailsParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Details(CardDetailsParams, CancellationToken)"/>
    Task<HttpResponse<CardDetails>> Details(
        string cardID,
        CardDetailsParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /cards/{card_id}/renew</c>, but is otherwise the
    /// same as <see cref="ICardService.Renew(CardRenewParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Card>> Renew(
        CardRenewParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Renew(CardRenewParams, CancellationToken)"/>
    Task<HttpResponse<Card>> Renew(
        string cardID,
        CardRenewParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /cards/{card_id}/update_encrypted_pin</c>, but is otherwise the
    /// same as <see cref="ICardService.UpdateEncryptedPin(CardUpdateEncryptedPinParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Card>> UpdateEncryptedPin(
        CardUpdateEncryptedPinParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="UpdateEncryptedPin(CardUpdateEncryptedPinParams, CancellationToken)"/>
    Task<HttpResponse<Card>> UpdateEncryptedPin(
        string cardID,
        CardUpdateEncryptedPinParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /cards/{card_id}/update_pin</c>, but is otherwise the
    /// same as <see cref="ICardService.UpdatePin(CardUpdatePinParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<CardDetails>> UpdatePin(
        CardUpdatePinParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="UpdatePin(CardUpdatePinParams, CancellationToken)"/>
    Task<HttpResponse<CardDetails>> UpdatePin(
        string cardID,
        CardUpdatePinParams parameters,
        CancellationToken cancellationToken = default
    );
}
