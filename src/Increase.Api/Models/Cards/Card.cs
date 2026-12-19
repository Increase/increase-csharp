using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Increase.Api.Core;
using Increase.Api.Exceptions;
using System = System;

namespace Increase.Api.Models.Cards;

/// <summary>
/// Cards may operate on credit, debit, or prepaid BINs. They’ll immediately work
/// for online purchases after you create them. All cards work on a good funds model,
/// and maintain a maximum limit of 100% of the Account’s available balance at the
/// time of transaction. Funds are deducted from the Account upon transaction settlement.
/// For more information, see our guide on [managing cards](https://increase.com/documentation/managing-cards).
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Card, CardFromRaw>))]
public sealed record class Card : JsonModel
{
    /// <summary>
    /// The card identifier.
    /// </summary>
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// The identifier for the account this card belongs to.
    /// </summary>
    public required string AccountID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("account_id");
        }
        init { this._rawData.Set("account_id", value); }
    }

    /// <summary>
    /// Controls that restrict how this card can be used.
    /// </summary>
    public required CardAuthorizationControls? AuthorizationControls
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CardAuthorizationControls>(
                "authorization_controls"
            );
        }
        init { this._rawData.Set("authorization_controls", value); }
    }

    /// <summary>
    /// The Card's billing address.
    /// </summary>
    public required CardBillingAddress BillingAddress
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CardBillingAddress>("billing_address");
        }
        init { this._rawData.Set("billing_address", value); }
    }

    /// <summary>
    /// The Bank Identification Number (BIN) of the Card.
    /// </summary>
    public required string Bin
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("bin");
        }
        init { this._rawData.Set("bin", value); }
    }

    /// <summary>
    /// Details about the specific type of card program the Card was created with.
    /// </summary>
    public required CardCardProgram CardProgram
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CardCardProgram>("card_program");
        }
        init { this._rawData.Set("card_program", value); }
    }

    /// <summary>
    /// The name of the cardholder. Used to respond to Account Name Inquiry requests
    /// from acquirers in Card Validations.
    /// </summary>
    public required CardCardholderName? CardholderName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CardCardholderName>("cardholder_name");
        }
        init { this._rawData.Set("cardholder_name", value); }
    }

    /// <summary>
    /// The [ISO 8601](https://en.wikipedia.org/wiki/ISO_8601) date and time at which
    /// the Card was created.
    /// </summary>
    public required System::DateTimeOffset CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("created_at");
        }
        init { this._rawData.Set("created_at", value); }
    }

    /// <summary>
    /// The card's description for display purposes.
    /// </summary>
    public required string? Description
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("description");
        }
        init { this._rawData.Set("description", value); }
    }

    /// <summary>
    /// The contact information used in the two-factor steps for digital wallet card
    /// creation. At least one field must be present to complete the digital wallet steps.
    /// </summary>
    public required CardDigitalWallet? DigitalWallet
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CardDigitalWallet>("digital_wallet");
        }
        init { this._rawData.Set("digital_wallet", value); }
    }

    /// <summary>
    /// The identifier for the entity associated with this card.
    /// </summary>
    public required string? EntityID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("entity_id");
        }
        init { this._rawData.Set("entity_id", value); }
    }

    /// <summary>
    /// The month the card expires in M format (e.g., August is 8).
    /// </summary>
    public required long ExpirationMonth
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("expiration_month");
        }
        init { this._rawData.Set("expiration_month", value); }
    }

    /// <summary>
    /// The year the card expires in YYYY format (e.g., 2025).
    /// </summary>
    public required long ExpirationYear
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("expiration_year");
        }
        init { this._rawData.Set("expiration_year", value); }
    }

    /// <summary>
    /// The idempotency key you chose for this object. This value is unique across
    /// Increase and is used to ensure that a request is only processed once. Learn
    /// more about [idempotency](https://increase.com/documentation/idempotency-keys).
    /// </summary>
    public required string? IdempotencyKey
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("idempotency_key");
        }
        init { this._rawData.Set("idempotency_key", value); }
    }

    /// <summary>
    /// The last 4 digits of the Card's Primary Account Number.
    /// </summary>
    public required string Last4
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("last4");
        }
        init { this._rawData.Set("last4", value); }
    }

    /// <summary>
    /// Completed renewals of this Card, sorted by `renewed_at` in ascending order.
    /// Each renewal records the expiration date the Card had before it was renewed.
    /// </summary>
    public required IReadOnlyList<Renewal> Renewals
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<Renewal>>("renewals");
        }
        init
        {
            this._rawData.Set<ImmutableArray<Renewal>>(
                "renewals",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Details about the Card this Card replaces, if it was created as a replacement.
    /// </summary>
    public required CardReplacementFor? ReplacementFor
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CardReplacementFor>("replacement_for");
        }
        init { this._rawData.Set("replacement_for", value); }
    }

    /// <summary>
    /// This indicates if payments can be made with the card.
    /// </summary>
    public required ApiEnum<string, CardStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, CardStatus>>("status");
        }
        init { this._rawData.Set("status", value); }
    }

    /// <summary>
    /// A constant representing the object's type. For this resource it will always
    /// be `card`.
    /// </summary>
    public required ApiEnum<string, global::Increase.Api.Models.Cards.Type> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, global::Increase.Api.Models.Cards.Type>
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.AccountID;
        this.AuthorizationControls?.Validate();
        this.BillingAddress.Validate();
        _ = this.Bin;
        this.CardProgram.Validate();
        this.CardholderName?.Validate();
        _ = this.CreatedAt;
        _ = this.Description;
        this.DigitalWallet?.Validate();
        _ = this.EntityID;
        _ = this.ExpirationMonth;
        _ = this.ExpirationYear;
        _ = this.IdempotencyKey;
        _ = this.Last4;
        foreach (var item in this.Renewals)
        {
            item.Validate();
        }
        this.ReplacementFor?.Validate();
        this.Status.Validate();
        this.Type.Validate();
    }

    public Card() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Card(Card card)
        : base(card) { }
#pragma warning restore CS8618

    public Card(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Card(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CardFromRaw.FromRawUnchecked"/>
    public static Card FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CardFromRaw : IFromRawJson<Card>
{
    /// <inheritdoc/>
    public Card FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Card.FromRawUnchecked(rawData);
}

/// <summary>
/// Controls that restrict how this card can be used.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<CardAuthorizationControls, CardAuthorizationControlsFromRaw>)
)]
public sealed record class CardAuthorizationControls : JsonModel
{
    /// <summary>
    /// Restricts which Merchant Acceptor IDs are allowed or blocked for authorizations
    /// on this card.
    /// </summary>
    public required CardAuthorizationControlsMerchantAcceptorIdentifier? MerchantAcceptorIdentifier
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CardAuthorizationControlsMerchantAcceptorIdentifier>(
                "merchant_acceptor_identifier"
            );
        }
        init { this._rawData.Set("merchant_acceptor_identifier", value); }
    }

    /// <summary>
    /// Restricts which Merchant Category Codes are allowed or blocked for authorizations
    /// on this card.
    /// </summary>
    public required CardAuthorizationControlsMerchantCategoryCode? MerchantCategoryCode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CardAuthorizationControlsMerchantCategoryCode>(
                "merchant_category_code"
            );
        }
        init { this._rawData.Set("merchant_category_code", value); }
    }

    /// <summary>
    /// Restricts which merchant countries are allowed or blocked for authorizations
    /// on this card.
    /// </summary>
    public required CardAuthorizationControlsMerchantCountry? MerchantCountry
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CardAuthorizationControlsMerchantCountry>(
                "merchant_country"
            );
        }
        init { this._rawData.Set("merchant_country", value); }
    }

    /// <summary>
    /// Controls how many times this card can be used.
    /// </summary>
    public required CardAuthorizationControlsUsage? Usage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CardAuthorizationControlsUsage>("usage");
        }
        init { this._rawData.Set("usage", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.MerchantAcceptorIdentifier?.Validate();
        this.MerchantCategoryCode?.Validate();
        this.MerchantCountry?.Validate();
        this.Usage?.Validate();
    }

    public CardAuthorizationControls() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CardAuthorizationControls(CardAuthorizationControls cardAuthorizationControls)
        : base(cardAuthorizationControls) { }
#pragma warning restore CS8618

    public CardAuthorizationControls(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CardAuthorizationControls(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CardAuthorizationControlsFromRaw.FromRawUnchecked"/>
    public static CardAuthorizationControls FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CardAuthorizationControlsFromRaw : IFromRawJson<CardAuthorizationControls>
{
    /// <inheritdoc/>
    public CardAuthorizationControls FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CardAuthorizationControls.FromRawUnchecked(rawData);
}

/// <summary>
/// Restricts which Merchant Acceptor IDs are allowed or blocked for authorizations
/// on this card.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CardAuthorizationControlsMerchantAcceptorIdentifier,
        CardAuthorizationControlsMerchantAcceptorIdentifierFromRaw
    >)
)]
public sealed record class CardAuthorizationControlsMerchantAcceptorIdentifier : JsonModel
{
    /// <summary>
    /// The Merchant Acceptor IDs that are allowed for authorizations on this card.
    /// </summary>
    public required IReadOnlyList<CardAuthorizationControlsMerchantAcceptorIdentifierAllowed>? Allowed
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<CardAuthorizationControlsMerchantAcceptorIdentifierAllowed>
            >("allowed");
        }
        init
        {
            this._rawData.Set<ImmutableArray<CardAuthorizationControlsMerchantAcceptorIdentifierAllowed>?>(
                "allowed",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The Merchant Acceptor IDs that are blocked for authorizations on this card.
    /// </summary>
    public required IReadOnlyList<CardAuthorizationControlsMerchantAcceptorIdentifierBlocked>? Blocked
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<CardAuthorizationControlsMerchantAcceptorIdentifierBlocked>
            >("blocked");
        }
        init
        {
            this._rawData.Set<ImmutableArray<CardAuthorizationControlsMerchantAcceptorIdentifierBlocked>?>(
                "blocked",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Allowed ?? [])
        {
            item.Validate();
        }
        foreach (var item in this.Blocked ?? [])
        {
            item.Validate();
        }
    }

    public CardAuthorizationControlsMerchantAcceptorIdentifier() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CardAuthorizationControlsMerchantAcceptorIdentifier(
        CardAuthorizationControlsMerchantAcceptorIdentifier cardAuthorizationControlsMerchantAcceptorIdentifier
    )
        : base(cardAuthorizationControlsMerchantAcceptorIdentifier) { }
#pragma warning restore CS8618

    public CardAuthorizationControlsMerchantAcceptorIdentifier(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CardAuthorizationControlsMerchantAcceptorIdentifier(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CardAuthorizationControlsMerchantAcceptorIdentifierFromRaw.FromRawUnchecked"/>
    public static CardAuthorizationControlsMerchantAcceptorIdentifier FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CardAuthorizationControlsMerchantAcceptorIdentifierFromRaw
    : IFromRawJson<CardAuthorizationControlsMerchantAcceptorIdentifier>
{
    /// <inheritdoc/>
    public CardAuthorizationControlsMerchantAcceptorIdentifier FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CardAuthorizationControlsMerchantAcceptorIdentifier.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        CardAuthorizationControlsMerchantAcceptorIdentifierAllowed,
        CardAuthorizationControlsMerchantAcceptorIdentifierAllowedFromRaw
    >)
)]
public sealed record class CardAuthorizationControlsMerchantAcceptorIdentifierAllowed : JsonModel
{
    /// <summary>
    /// The Merchant Acceptor ID.
    /// </summary>
    public required string Identifier
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("identifier");
        }
        init { this._rawData.Set("identifier", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Identifier;
    }

    public CardAuthorizationControlsMerchantAcceptorIdentifierAllowed() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CardAuthorizationControlsMerchantAcceptorIdentifierAllowed(
        CardAuthorizationControlsMerchantAcceptorIdentifierAllowed cardAuthorizationControlsMerchantAcceptorIdentifierAllowed
    )
        : base(cardAuthorizationControlsMerchantAcceptorIdentifierAllowed) { }
#pragma warning restore CS8618

    public CardAuthorizationControlsMerchantAcceptorIdentifierAllowed(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CardAuthorizationControlsMerchantAcceptorIdentifierAllowed(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CardAuthorizationControlsMerchantAcceptorIdentifierAllowedFromRaw.FromRawUnchecked"/>
    public static CardAuthorizationControlsMerchantAcceptorIdentifierAllowed FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CardAuthorizationControlsMerchantAcceptorIdentifierAllowed(string identifier)
        : this()
    {
        this.Identifier = identifier;
    }
}

class CardAuthorizationControlsMerchantAcceptorIdentifierAllowedFromRaw
    : IFromRawJson<CardAuthorizationControlsMerchantAcceptorIdentifierAllowed>
{
    /// <inheritdoc/>
    public CardAuthorizationControlsMerchantAcceptorIdentifierAllowed FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CardAuthorizationControlsMerchantAcceptorIdentifierAllowed.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        CardAuthorizationControlsMerchantAcceptorIdentifierBlocked,
        CardAuthorizationControlsMerchantAcceptorIdentifierBlockedFromRaw
    >)
)]
public sealed record class CardAuthorizationControlsMerchantAcceptorIdentifierBlocked : JsonModel
{
    /// <summary>
    /// The Merchant Acceptor ID.
    /// </summary>
    public required string Identifier
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("identifier");
        }
        init { this._rawData.Set("identifier", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Identifier;
    }

    public CardAuthorizationControlsMerchantAcceptorIdentifierBlocked() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CardAuthorizationControlsMerchantAcceptorIdentifierBlocked(
        CardAuthorizationControlsMerchantAcceptorIdentifierBlocked cardAuthorizationControlsMerchantAcceptorIdentifierBlocked
    )
        : base(cardAuthorizationControlsMerchantAcceptorIdentifierBlocked) { }
#pragma warning restore CS8618

    public CardAuthorizationControlsMerchantAcceptorIdentifierBlocked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CardAuthorizationControlsMerchantAcceptorIdentifierBlocked(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CardAuthorizationControlsMerchantAcceptorIdentifierBlockedFromRaw.FromRawUnchecked"/>
    public static CardAuthorizationControlsMerchantAcceptorIdentifierBlocked FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CardAuthorizationControlsMerchantAcceptorIdentifierBlocked(string identifier)
        : this()
    {
        this.Identifier = identifier;
    }
}

class CardAuthorizationControlsMerchantAcceptorIdentifierBlockedFromRaw
    : IFromRawJson<CardAuthorizationControlsMerchantAcceptorIdentifierBlocked>
{
    /// <inheritdoc/>
    public CardAuthorizationControlsMerchantAcceptorIdentifierBlocked FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CardAuthorizationControlsMerchantAcceptorIdentifierBlocked.FromRawUnchecked(rawData);
}

/// <summary>
/// Restricts which Merchant Category Codes are allowed or blocked for authorizations
/// on this card.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CardAuthorizationControlsMerchantCategoryCode,
        CardAuthorizationControlsMerchantCategoryCodeFromRaw
    >)
)]
public sealed record class CardAuthorizationControlsMerchantCategoryCode : JsonModel
{
    /// <summary>
    /// The Merchant Category Codes that are allowed for authorizations on this card.
    /// </summary>
    public required IReadOnlyList<CardAuthorizationControlsMerchantCategoryCodeAllowed>? Allowed
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<CardAuthorizationControlsMerchantCategoryCodeAllowed>
            >("allowed");
        }
        init
        {
            this._rawData.Set<ImmutableArray<CardAuthorizationControlsMerchantCategoryCodeAllowed>?>(
                "allowed",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The Merchant Category Codes that are blocked for authorizations on this card.
    /// </summary>
    public required IReadOnlyList<CardAuthorizationControlsMerchantCategoryCodeBlocked>? Blocked
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<CardAuthorizationControlsMerchantCategoryCodeBlocked>
            >("blocked");
        }
        init
        {
            this._rawData.Set<ImmutableArray<CardAuthorizationControlsMerchantCategoryCodeBlocked>?>(
                "blocked",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Allowed ?? [])
        {
            item.Validate();
        }
        foreach (var item in this.Blocked ?? [])
        {
            item.Validate();
        }
    }

    public CardAuthorizationControlsMerchantCategoryCode() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CardAuthorizationControlsMerchantCategoryCode(
        CardAuthorizationControlsMerchantCategoryCode cardAuthorizationControlsMerchantCategoryCode
    )
        : base(cardAuthorizationControlsMerchantCategoryCode) { }
#pragma warning restore CS8618

    public CardAuthorizationControlsMerchantCategoryCode(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CardAuthorizationControlsMerchantCategoryCode(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CardAuthorizationControlsMerchantCategoryCodeFromRaw.FromRawUnchecked"/>
    public static CardAuthorizationControlsMerchantCategoryCode FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CardAuthorizationControlsMerchantCategoryCodeFromRaw
    : IFromRawJson<CardAuthorizationControlsMerchantCategoryCode>
{
    /// <inheritdoc/>
    public CardAuthorizationControlsMerchantCategoryCode FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CardAuthorizationControlsMerchantCategoryCode.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        CardAuthorizationControlsMerchantCategoryCodeAllowed,
        CardAuthorizationControlsMerchantCategoryCodeAllowedFromRaw
    >)
)]
public sealed record class CardAuthorizationControlsMerchantCategoryCodeAllowed : JsonModel
{
    /// <summary>
    /// The Merchant Category Code (MCC).
    /// </summary>
    public required string Code
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("code");
        }
        init { this._rawData.Set("code", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Code;
    }

    public CardAuthorizationControlsMerchantCategoryCodeAllowed() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CardAuthorizationControlsMerchantCategoryCodeAllowed(
        CardAuthorizationControlsMerchantCategoryCodeAllowed cardAuthorizationControlsMerchantCategoryCodeAllowed
    )
        : base(cardAuthorizationControlsMerchantCategoryCodeAllowed) { }
#pragma warning restore CS8618

    public CardAuthorizationControlsMerchantCategoryCodeAllowed(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CardAuthorizationControlsMerchantCategoryCodeAllowed(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CardAuthorizationControlsMerchantCategoryCodeAllowedFromRaw.FromRawUnchecked"/>
    public static CardAuthorizationControlsMerchantCategoryCodeAllowed FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CardAuthorizationControlsMerchantCategoryCodeAllowed(string code)
        : this()
    {
        this.Code = code;
    }
}

class CardAuthorizationControlsMerchantCategoryCodeAllowedFromRaw
    : IFromRawJson<CardAuthorizationControlsMerchantCategoryCodeAllowed>
{
    /// <inheritdoc/>
    public CardAuthorizationControlsMerchantCategoryCodeAllowed FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CardAuthorizationControlsMerchantCategoryCodeAllowed.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        CardAuthorizationControlsMerchantCategoryCodeBlocked,
        CardAuthorizationControlsMerchantCategoryCodeBlockedFromRaw
    >)
)]
public sealed record class CardAuthorizationControlsMerchantCategoryCodeBlocked : JsonModel
{
    /// <summary>
    /// The Merchant Category Code (MCC).
    /// </summary>
    public required string Code
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("code");
        }
        init { this._rawData.Set("code", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Code;
    }

    public CardAuthorizationControlsMerchantCategoryCodeBlocked() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CardAuthorizationControlsMerchantCategoryCodeBlocked(
        CardAuthorizationControlsMerchantCategoryCodeBlocked cardAuthorizationControlsMerchantCategoryCodeBlocked
    )
        : base(cardAuthorizationControlsMerchantCategoryCodeBlocked) { }
#pragma warning restore CS8618

    public CardAuthorizationControlsMerchantCategoryCodeBlocked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CardAuthorizationControlsMerchantCategoryCodeBlocked(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CardAuthorizationControlsMerchantCategoryCodeBlockedFromRaw.FromRawUnchecked"/>
    public static CardAuthorizationControlsMerchantCategoryCodeBlocked FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CardAuthorizationControlsMerchantCategoryCodeBlocked(string code)
        : this()
    {
        this.Code = code;
    }
}

class CardAuthorizationControlsMerchantCategoryCodeBlockedFromRaw
    : IFromRawJson<CardAuthorizationControlsMerchantCategoryCodeBlocked>
{
    /// <inheritdoc/>
    public CardAuthorizationControlsMerchantCategoryCodeBlocked FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CardAuthorizationControlsMerchantCategoryCodeBlocked.FromRawUnchecked(rawData);
}

/// <summary>
/// Restricts which merchant countries are allowed or blocked for authorizations
/// on this card.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CardAuthorizationControlsMerchantCountry,
        CardAuthorizationControlsMerchantCountryFromRaw
    >)
)]
public sealed record class CardAuthorizationControlsMerchantCountry : JsonModel
{
    /// <summary>
    /// The merchant countries that are allowed for authorizations on this card.
    /// </summary>
    public required IReadOnlyList<CardAuthorizationControlsMerchantCountryAllowed>? Allowed
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<CardAuthorizationControlsMerchantCountryAllowed>
            >("allowed");
        }
        init
        {
            this._rawData.Set<ImmutableArray<CardAuthorizationControlsMerchantCountryAllowed>?>(
                "allowed",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The merchant countries that are blocked for authorizations on this card.
    /// </summary>
    public required IReadOnlyList<CardAuthorizationControlsMerchantCountryBlocked>? Blocked
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<CardAuthorizationControlsMerchantCountryBlocked>
            >("blocked");
        }
        init
        {
            this._rawData.Set<ImmutableArray<CardAuthorizationControlsMerchantCountryBlocked>?>(
                "blocked",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Allowed ?? [])
        {
            item.Validate();
        }
        foreach (var item in this.Blocked ?? [])
        {
            item.Validate();
        }
    }

    public CardAuthorizationControlsMerchantCountry() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CardAuthorizationControlsMerchantCountry(
        CardAuthorizationControlsMerchantCountry cardAuthorizationControlsMerchantCountry
    )
        : base(cardAuthorizationControlsMerchantCountry) { }
#pragma warning restore CS8618

    public CardAuthorizationControlsMerchantCountry(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CardAuthorizationControlsMerchantCountry(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CardAuthorizationControlsMerchantCountryFromRaw.FromRawUnchecked"/>
    public static CardAuthorizationControlsMerchantCountry FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CardAuthorizationControlsMerchantCountryFromRaw
    : IFromRawJson<CardAuthorizationControlsMerchantCountry>
{
    /// <inheritdoc/>
    public CardAuthorizationControlsMerchantCountry FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CardAuthorizationControlsMerchantCountry.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        CardAuthorizationControlsMerchantCountryAllowed,
        CardAuthorizationControlsMerchantCountryAllowedFromRaw
    >)
)]
public sealed record class CardAuthorizationControlsMerchantCountryAllowed : JsonModel
{
    /// <summary>
    /// The ISO 3166-1 alpha-2 country code.
    /// </summary>
    public required string Country
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("country");
        }
        init { this._rawData.Set("country", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Country;
    }

    public CardAuthorizationControlsMerchantCountryAllowed() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CardAuthorizationControlsMerchantCountryAllowed(
        CardAuthorizationControlsMerchantCountryAllowed cardAuthorizationControlsMerchantCountryAllowed
    )
        : base(cardAuthorizationControlsMerchantCountryAllowed) { }
#pragma warning restore CS8618

    public CardAuthorizationControlsMerchantCountryAllowed(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CardAuthorizationControlsMerchantCountryAllowed(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CardAuthorizationControlsMerchantCountryAllowedFromRaw.FromRawUnchecked"/>
    public static CardAuthorizationControlsMerchantCountryAllowed FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CardAuthorizationControlsMerchantCountryAllowed(string country)
        : this()
    {
        this.Country = country;
    }
}

class CardAuthorizationControlsMerchantCountryAllowedFromRaw
    : IFromRawJson<CardAuthorizationControlsMerchantCountryAllowed>
{
    /// <inheritdoc/>
    public CardAuthorizationControlsMerchantCountryAllowed FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CardAuthorizationControlsMerchantCountryAllowed.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        CardAuthorizationControlsMerchantCountryBlocked,
        CardAuthorizationControlsMerchantCountryBlockedFromRaw
    >)
)]
public sealed record class CardAuthorizationControlsMerchantCountryBlocked : JsonModel
{
    /// <summary>
    /// The ISO 3166-1 alpha-2 country code.
    /// </summary>
    public required string Country
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("country");
        }
        init { this._rawData.Set("country", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Country;
    }

    public CardAuthorizationControlsMerchantCountryBlocked() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CardAuthorizationControlsMerchantCountryBlocked(
        CardAuthorizationControlsMerchantCountryBlocked cardAuthorizationControlsMerchantCountryBlocked
    )
        : base(cardAuthorizationControlsMerchantCountryBlocked) { }
#pragma warning restore CS8618

    public CardAuthorizationControlsMerchantCountryBlocked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CardAuthorizationControlsMerchantCountryBlocked(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CardAuthorizationControlsMerchantCountryBlockedFromRaw.FromRawUnchecked"/>
    public static CardAuthorizationControlsMerchantCountryBlocked FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CardAuthorizationControlsMerchantCountryBlocked(string country)
        : this()
    {
        this.Country = country;
    }
}

class CardAuthorizationControlsMerchantCountryBlockedFromRaw
    : IFromRawJson<CardAuthorizationControlsMerchantCountryBlocked>
{
    /// <inheritdoc/>
    public CardAuthorizationControlsMerchantCountryBlocked FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CardAuthorizationControlsMerchantCountryBlocked.FromRawUnchecked(rawData);
}

/// <summary>
/// Controls how many times this card can be used.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CardAuthorizationControlsUsage,
        CardAuthorizationControlsUsageFromRaw
    >)
)]
public sealed record class CardAuthorizationControlsUsage : JsonModel
{
    /// <summary>
    /// Whether the card is for a single use or multiple uses.
    /// </summary>
    public required ApiEnum<string, CardAuthorizationControlsUsageCategory> Category
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CardAuthorizationControlsUsageCategory>
            >("category");
        }
        init { this._rawData.Set("category", value); }
    }

    /// <summary>
    /// Controls for multi-use cards. Required if and only if `category` is `multi_use`.
    /// </summary>
    public required CardAuthorizationControlsUsageMultiUse? MultiUse
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CardAuthorizationControlsUsageMultiUse>(
                "multi_use"
            );
        }
        init { this._rawData.Set("multi_use", value); }
    }

    /// <summary>
    /// Controls for single-use cards. Required if and only if `category` is `single_use`.
    /// </summary>
    public required CardAuthorizationControlsUsageSingleUse? SingleUse
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CardAuthorizationControlsUsageSingleUse>(
                "single_use"
            );
        }
        init { this._rawData.Set("single_use", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Category.Validate();
        this.MultiUse?.Validate();
        this.SingleUse?.Validate();
    }

    public CardAuthorizationControlsUsage() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CardAuthorizationControlsUsage(
        CardAuthorizationControlsUsage cardAuthorizationControlsUsage
    )
        : base(cardAuthorizationControlsUsage) { }
#pragma warning restore CS8618

    public CardAuthorizationControlsUsage(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CardAuthorizationControlsUsage(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CardAuthorizationControlsUsageFromRaw.FromRawUnchecked"/>
    public static CardAuthorizationControlsUsage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CardAuthorizationControlsUsageFromRaw : IFromRawJson<CardAuthorizationControlsUsage>
{
    /// <inheritdoc/>
    public CardAuthorizationControlsUsage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CardAuthorizationControlsUsage.FromRawUnchecked(rawData);
}

/// <summary>
/// Whether the card is for a single use or multiple uses.
/// </summary>
[JsonConverter(typeof(CardAuthorizationControlsUsageCategoryConverter))]
public enum CardAuthorizationControlsUsageCategory
{
    /// <summary>
    /// The card can only be used for a single authorization.
    /// </summary>
    SingleUse,

    /// <summary>
    /// The card can be used for multiple authorizations.
    /// </summary>
    MultiUse,
}

sealed class CardAuthorizationControlsUsageCategoryConverter
    : JsonConverter<CardAuthorizationControlsUsageCategory>
{
    public override CardAuthorizationControlsUsageCategory Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "single_use" => CardAuthorizationControlsUsageCategory.SingleUse,
            "multi_use" => CardAuthorizationControlsUsageCategory.MultiUse,
            _ => (CardAuthorizationControlsUsageCategory)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CardAuthorizationControlsUsageCategory value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CardAuthorizationControlsUsageCategory.SingleUse => "single_use",
                CardAuthorizationControlsUsageCategory.MultiUse => "multi_use",
                _ => throw new IncreaseInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Controls for multi-use cards. Required if and only if `category` is `multi_use`.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CardAuthorizationControlsUsageMultiUse,
        CardAuthorizationControlsUsageMultiUseFromRaw
    >)
)]
public sealed record class CardAuthorizationControlsUsageMultiUse : JsonModel
{
    /// <summary>
    /// Spending limits for this card. The most restrictive limit applies if multiple
    /// limits match.
    /// </summary>
    public required IReadOnlyList<CardAuthorizationControlsUsageMultiUseSpendingLimit>? SpendingLimits
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<CardAuthorizationControlsUsageMultiUseSpendingLimit>
            >("spending_limits");
        }
        init
        {
            this._rawData.Set<ImmutableArray<CardAuthorizationControlsUsageMultiUseSpendingLimit>?>(
                "spending_limits",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.SpendingLimits ?? [])
        {
            item.Validate();
        }
    }

    public CardAuthorizationControlsUsageMultiUse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CardAuthorizationControlsUsageMultiUse(
        CardAuthorizationControlsUsageMultiUse cardAuthorizationControlsUsageMultiUse
    )
        : base(cardAuthorizationControlsUsageMultiUse) { }
#pragma warning restore CS8618

    public CardAuthorizationControlsUsageMultiUse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CardAuthorizationControlsUsageMultiUse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CardAuthorizationControlsUsageMultiUseFromRaw.FromRawUnchecked"/>
    public static CardAuthorizationControlsUsageMultiUse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CardAuthorizationControlsUsageMultiUse(
        IReadOnlyList<CardAuthorizationControlsUsageMultiUseSpendingLimit>? spendingLimits
    )
        : this()
    {
        this.SpendingLimits = spendingLimits;
    }
}

class CardAuthorizationControlsUsageMultiUseFromRaw
    : IFromRawJson<CardAuthorizationControlsUsageMultiUse>
{
    /// <inheritdoc/>
    public CardAuthorizationControlsUsageMultiUse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CardAuthorizationControlsUsageMultiUse.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        CardAuthorizationControlsUsageMultiUseSpendingLimit,
        CardAuthorizationControlsUsageMultiUseSpendingLimitFromRaw
    >)
)]
public sealed record class CardAuthorizationControlsUsageMultiUseSpendingLimit : JsonModel
{
    /// <summary>
    /// The interval at which the spending limit is enforced.
    /// </summary>
    public required ApiEnum<
        string,
        CardAuthorizationControlsUsageMultiUseSpendingLimitInterval
    > Interval
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CardAuthorizationControlsUsageMultiUseSpendingLimitInterval>
            >("interval");
        }
        init { this._rawData.Set("interval", value); }
    }

    /// <summary>
    /// The Merchant Category Codes (MCCs) this spending limit applies to. If not
    /// set, the limit applies to all transactions.
    /// </summary>
    public required IReadOnlyList<CardAuthorizationControlsUsageMultiUseSpendingLimitMerchantCategoryCode>? MerchantCategoryCodes
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<CardAuthorizationControlsUsageMultiUseSpendingLimitMerchantCategoryCode>
            >("merchant_category_codes");
        }
        init
        {
            this._rawData.Set<ImmutableArray<CardAuthorizationControlsUsageMultiUseSpendingLimitMerchantCategoryCode>?>(
                "merchant_category_codes",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The maximum settlement amount permitted in the given interval.
    /// </summary>
    public required long SettlementAmount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("settlement_amount");
        }
        init { this._rawData.Set("settlement_amount", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Interval.Validate();
        foreach (var item in this.MerchantCategoryCodes ?? [])
        {
            item.Validate();
        }
        _ = this.SettlementAmount;
    }

    public CardAuthorizationControlsUsageMultiUseSpendingLimit() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CardAuthorizationControlsUsageMultiUseSpendingLimit(
        CardAuthorizationControlsUsageMultiUseSpendingLimit cardAuthorizationControlsUsageMultiUseSpendingLimit
    )
        : base(cardAuthorizationControlsUsageMultiUseSpendingLimit) { }
#pragma warning restore CS8618

    public CardAuthorizationControlsUsageMultiUseSpendingLimit(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CardAuthorizationControlsUsageMultiUseSpendingLimit(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CardAuthorizationControlsUsageMultiUseSpendingLimitFromRaw.FromRawUnchecked"/>
    public static CardAuthorizationControlsUsageMultiUseSpendingLimit FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CardAuthorizationControlsUsageMultiUseSpendingLimitFromRaw
    : IFromRawJson<CardAuthorizationControlsUsageMultiUseSpendingLimit>
{
    /// <inheritdoc/>
    public CardAuthorizationControlsUsageMultiUseSpendingLimit FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CardAuthorizationControlsUsageMultiUseSpendingLimit.FromRawUnchecked(rawData);
}

/// <summary>
/// The interval at which the spending limit is enforced.
/// </summary>
[JsonConverter(typeof(CardAuthorizationControlsUsageMultiUseSpendingLimitIntervalConverter))]
public enum CardAuthorizationControlsUsageMultiUseSpendingLimitInterval
{
    /// <summary>
    /// The spending limit applies over the lifetime of the card.
    /// </summary>
    AllTime,

    /// <summary>
    /// The spending limit applies per transaction.
    /// </summary>
    PerTransaction,

    /// <summary>
    /// The spending limit applies per day. Resets nightly at midnight UTC.
    /// </summary>
    PerDay,

    /// <summary>
    /// The spending limit applies per week. Resets weekly on Mondays at midnight UTC.
    /// </summary>
    PerWeek,

    /// <summary>
    /// The spending limit applies per month. Resets on the first of the month, midnight UTC.
    /// </summary>
    PerMonth,
}

sealed class CardAuthorizationControlsUsageMultiUseSpendingLimitIntervalConverter
    : JsonConverter<CardAuthorizationControlsUsageMultiUseSpendingLimitInterval>
{
    public override CardAuthorizationControlsUsageMultiUseSpendingLimitInterval Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "all_time" => CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.AllTime,
            "per_transaction" =>
                CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.PerTransaction,
            "per_day" => CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.PerDay,
            "per_week" => CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.PerWeek,
            "per_month" => CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.PerMonth,
            _ => (CardAuthorizationControlsUsageMultiUseSpendingLimitInterval)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CardAuthorizationControlsUsageMultiUseSpendingLimitInterval value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.AllTime => "all_time",
                CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.PerTransaction =>
                    "per_transaction",
                CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.PerDay => "per_day",
                CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.PerWeek => "per_week",
                CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.PerMonth => "per_month",
                _ => throw new IncreaseInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(
    typeof(JsonModelConverter<
        CardAuthorizationControlsUsageMultiUseSpendingLimitMerchantCategoryCode,
        CardAuthorizationControlsUsageMultiUseSpendingLimitMerchantCategoryCodeFromRaw
    >)
)]
public sealed record class CardAuthorizationControlsUsageMultiUseSpendingLimitMerchantCategoryCode
    : JsonModel
{
    /// <summary>
    /// The Merchant Category Code (MCC).
    /// </summary>
    public required string Code
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("code");
        }
        init { this._rawData.Set("code", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Code;
    }

    public CardAuthorizationControlsUsageMultiUseSpendingLimitMerchantCategoryCode() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CardAuthorizationControlsUsageMultiUseSpendingLimitMerchantCategoryCode(
        CardAuthorizationControlsUsageMultiUseSpendingLimitMerchantCategoryCode cardAuthorizationControlsUsageMultiUseSpendingLimitMerchantCategoryCode
    )
        : base(cardAuthorizationControlsUsageMultiUseSpendingLimitMerchantCategoryCode) { }
#pragma warning restore CS8618

    public CardAuthorizationControlsUsageMultiUseSpendingLimitMerchantCategoryCode(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CardAuthorizationControlsUsageMultiUseSpendingLimitMerchantCategoryCode(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CardAuthorizationControlsUsageMultiUseSpendingLimitMerchantCategoryCodeFromRaw.FromRawUnchecked"/>
    public static CardAuthorizationControlsUsageMultiUseSpendingLimitMerchantCategoryCode FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CardAuthorizationControlsUsageMultiUseSpendingLimitMerchantCategoryCode(string code)
        : this()
    {
        this.Code = code;
    }
}

class CardAuthorizationControlsUsageMultiUseSpendingLimitMerchantCategoryCodeFromRaw
    : IFromRawJson<CardAuthorizationControlsUsageMultiUseSpendingLimitMerchantCategoryCode>
{
    /// <inheritdoc/>
    public CardAuthorizationControlsUsageMultiUseSpendingLimitMerchantCategoryCode FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        CardAuthorizationControlsUsageMultiUseSpendingLimitMerchantCategoryCode.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// Controls for single-use cards. Required if and only if `category` is `single_use`.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CardAuthorizationControlsUsageSingleUse,
        CardAuthorizationControlsUsageSingleUseFromRaw
    >)
)]
public sealed record class CardAuthorizationControlsUsageSingleUse : JsonModel
{
    /// <summary>
    /// The settlement amount constraint for this single-use card.
    /// </summary>
    public required CardAuthorizationControlsUsageSingleUseSettlementAmount SettlementAmount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CardAuthorizationControlsUsageSingleUseSettlementAmount>(
                "settlement_amount"
            );
        }
        init { this._rawData.Set("settlement_amount", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.SettlementAmount.Validate();
    }

    public CardAuthorizationControlsUsageSingleUse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CardAuthorizationControlsUsageSingleUse(
        CardAuthorizationControlsUsageSingleUse cardAuthorizationControlsUsageSingleUse
    )
        : base(cardAuthorizationControlsUsageSingleUse) { }
#pragma warning restore CS8618

    public CardAuthorizationControlsUsageSingleUse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CardAuthorizationControlsUsageSingleUse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CardAuthorizationControlsUsageSingleUseFromRaw.FromRawUnchecked"/>
    public static CardAuthorizationControlsUsageSingleUse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CardAuthorizationControlsUsageSingleUse(
        CardAuthorizationControlsUsageSingleUseSettlementAmount settlementAmount
    )
        : this()
    {
        this.SettlementAmount = settlementAmount;
    }
}

class CardAuthorizationControlsUsageSingleUseFromRaw
    : IFromRawJson<CardAuthorizationControlsUsageSingleUse>
{
    /// <inheritdoc/>
    public CardAuthorizationControlsUsageSingleUse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CardAuthorizationControlsUsageSingleUse.FromRawUnchecked(rawData);
}

/// <summary>
/// The settlement amount constraint for this single-use card.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CardAuthorizationControlsUsageSingleUseSettlementAmount,
        CardAuthorizationControlsUsageSingleUseSettlementAmountFromRaw
    >)
)]
public sealed record class CardAuthorizationControlsUsageSingleUseSettlementAmount : JsonModel
{
    /// <summary>
    /// The operator used to compare the settlement amount.
    /// </summary>
    public required ApiEnum<
        string,
        CardAuthorizationControlsUsageSingleUseSettlementAmountComparison
    > Comparison
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CardAuthorizationControlsUsageSingleUseSettlementAmountComparison>
            >("comparison");
        }
        init { this._rawData.Set("comparison", value); }
    }

    /// <summary>
    /// The settlement amount value.
    /// </summary>
    public required long Value
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("value");
        }
        init { this._rawData.Set("value", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Comparison.Validate();
        _ = this.Value;
    }

    public CardAuthorizationControlsUsageSingleUseSettlementAmount() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CardAuthorizationControlsUsageSingleUseSettlementAmount(
        CardAuthorizationControlsUsageSingleUseSettlementAmount cardAuthorizationControlsUsageSingleUseSettlementAmount
    )
        : base(cardAuthorizationControlsUsageSingleUseSettlementAmount) { }
#pragma warning restore CS8618

    public CardAuthorizationControlsUsageSingleUseSettlementAmount(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CardAuthorizationControlsUsageSingleUseSettlementAmount(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CardAuthorizationControlsUsageSingleUseSettlementAmountFromRaw.FromRawUnchecked"/>
    public static CardAuthorizationControlsUsageSingleUseSettlementAmount FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CardAuthorizationControlsUsageSingleUseSettlementAmountFromRaw
    : IFromRawJson<CardAuthorizationControlsUsageSingleUseSettlementAmount>
{
    /// <inheritdoc/>
    public CardAuthorizationControlsUsageSingleUseSettlementAmount FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CardAuthorizationControlsUsageSingleUseSettlementAmount.FromRawUnchecked(rawData);
}

/// <summary>
/// The operator used to compare the settlement amount.
/// </summary>
[JsonConverter(typeof(CardAuthorizationControlsUsageSingleUseSettlementAmountComparisonConverter))]
public enum CardAuthorizationControlsUsageSingleUseSettlementAmountComparison
{
    /// <summary>
    /// The settlement amount must be exactly the specified value.
    /// </summary>
    Equals,

    /// <summary>
    /// The settlement amount must be less than or equal to the specified value.
    /// </summary>
    LessThanOrEquals,
}

sealed class CardAuthorizationControlsUsageSingleUseSettlementAmountComparisonConverter
    : JsonConverter<CardAuthorizationControlsUsageSingleUseSettlementAmountComparison>
{
    public override CardAuthorizationControlsUsageSingleUseSettlementAmountComparison Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "equals" => CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals,
            "less_than_or_equals" =>
                CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.LessThanOrEquals,
            _ => (CardAuthorizationControlsUsageSingleUseSettlementAmountComparison)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CardAuthorizationControlsUsageSingleUseSettlementAmountComparison value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals =>
                    "equals",
                CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.LessThanOrEquals =>
                    "less_than_or_equals",
                _ => throw new IncreaseInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// The Card's billing address.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<CardBillingAddress, CardBillingAddressFromRaw>))]
public sealed record class CardBillingAddress : JsonModel
{
    /// <summary>
    /// The city of the billing address.
    /// </summary>
    public required string? City
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("city");
        }
        init { this._rawData.Set("city", value); }
    }

    /// <summary>
    /// The first line of the billing address.
    /// </summary>
    public required string? Line1
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("line1");
        }
        init { this._rawData.Set("line1", value); }
    }

    /// <summary>
    /// The second line of the billing address.
    /// </summary>
    public required string? Line2
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("line2");
        }
        init { this._rawData.Set("line2", value); }
    }

    /// <summary>
    /// The postal code of the billing address.
    /// </summary>
    public required string? PostalCode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("postal_code");
        }
        init { this._rawData.Set("postal_code", value); }
    }

    /// <summary>
    /// The US state of the billing address.
    /// </summary>
    public required string? State
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("state");
        }
        init { this._rawData.Set("state", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.City;
        _ = this.Line1;
        _ = this.Line2;
        _ = this.PostalCode;
        _ = this.State;
    }

    public CardBillingAddress() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CardBillingAddress(CardBillingAddress cardBillingAddress)
        : base(cardBillingAddress) { }
#pragma warning restore CS8618

    public CardBillingAddress(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CardBillingAddress(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CardBillingAddressFromRaw.FromRawUnchecked"/>
    public static CardBillingAddress FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CardBillingAddressFromRaw : IFromRawJson<CardBillingAddress>
{
    /// <inheritdoc/>
    public CardBillingAddress FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        CardBillingAddress.FromRawUnchecked(rawData);
}

/// <summary>
/// Details about the specific type of card program the Card was created with.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<CardCardProgram, CardCardProgramFromRaw>))]
public sealed record class CardCardProgram : JsonModel
{
    /// <summary>
    /// Details for a Commercial Choice Omni card. Present if and only if `program_type`
    /// is equal to `commercial_choice_omni`.
    /// </summary>
    public required CardCardProgramCommercialChoiceOmni? CommercialChoiceOmni
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CardCardProgramCommercialChoiceOmni>(
                "commercial_choice_omni"
            );
        }
        init { this._rawData.Set("commercial_choice_omni", value); }
    }

    /// <summary>
    /// Details for a fleet card. Present if and only if `program_type` is equal to `fleet`.
    /// </summary>
    public required CardCardProgramFleet? Fleet
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CardCardProgramFleet>("fleet");
        }
        init { this._rawData.Set("fleet", value); }
    }

    /// <summary>
    /// The type of card.
    /// </summary>
    public required ApiEnum<string, CardCardProgramProgramType> ProgramType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, CardCardProgramProgramType>>(
                "program_type"
            );
        }
        init { this._rawData.Set("program_type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.CommercialChoiceOmni?.Validate();
        this.Fleet?.Validate();
        this.ProgramType.Validate();
    }

    public CardCardProgram() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CardCardProgram(CardCardProgram cardCardProgram)
        : base(cardCardProgram) { }
#pragma warning restore CS8618

    public CardCardProgram(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CardCardProgram(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CardCardProgramFromRaw.FromRawUnchecked"/>
    public static CardCardProgram FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CardCardProgramFromRaw : IFromRawJson<CardCardProgram>
{
    /// <inheritdoc/>
    public CardCardProgram FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        CardCardProgram.FromRawUnchecked(rawData);
}

/// <summary>
/// Details for a Commercial Choice Omni card. Present if and only if `program_type`
/// is equal to `commercial_choice_omni`.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CardCardProgramCommercialChoiceOmni,
        CardCardProgramCommercialChoiceOmniFromRaw
    >)
)]
public sealed record class CardCardProgramCommercialChoiceOmni : JsonModel
{
    /// <summary>
    /// The interchange rate for the card as a string containing a decimal number.
    /// For example, 2.5% would be represented as "0.025".
    /// </summary>
    public required string? Rate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("rate");
        }
        init { this._rawData.Set("rate", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Rate;
    }

    public CardCardProgramCommercialChoiceOmni() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CardCardProgramCommercialChoiceOmni(
        CardCardProgramCommercialChoiceOmni cardCardProgramCommercialChoiceOmni
    )
        : base(cardCardProgramCommercialChoiceOmni) { }
#pragma warning restore CS8618

    public CardCardProgramCommercialChoiceOmni(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CardCardProgramCommercialChoiceOmni(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CardCardProgramCommercialChoiceOmniFromRaw.FromRawUnchecked"/>
    public static CardCardProgramCommercialChoiceOmni FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CardCardProgramCommercialChoiceOmni(string? rate)
        : this()
    {
        this.Rate = rate;
    }
}

class CardCardProgramCommercialChoiceOmniFromRaw : IFromRawJson<CardCardProgramCommercialChoiceOmni>
{
    /// <inheritdoc/>
    public CardCardProgramCommercialChoiceOmni FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CardCardProgramCommercialChoiceOmni.FromRawUnchecked(rawData);
}

/// <summary>
/// Details for a fleet card. Present if and only if `program_type` is equal to `fleet`.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<CardCardProgramFleet, CardCardProgramFleetFromRaw>))]
public sealed record class CardCardProgramFleet : JsonModel
{
    /// <summary>
    /// The data the terminal prompts the cardholder for when the card is used, in
    /// order. If not present, the cardholder is not prompted.
    /// </summary>
    public required IReadOnlyList<CardCardProgramFleetPrompt>? Prompts
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<CardCardProgramFleetPrompt>>(
                "prompts"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<CardCardProgramFleetPrompt>?>(
                "prompts",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Restricts what the card can be used to purchase at fuel merchants. If not
    /// present, the card is not restricted.
    /// </summary>
    public required CardCardProgramFleetPurchaseRestrictions? PurchaseRestrictions
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CardCardProgramFleetPurchaseRestrictions>(
                "purchase_restrictions"
            );
        }
        init { this._rawData.Set("purchase_restrictions", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Prompts ?? [])
        {
            item.Validate();
        }
        this.PurchaseRestrictions?.Validate();
    }

    public CardCardProgramFleet() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CardCardProgramFleet(CardCardProgramFleet cardCardProgramFleet)
        : base(cardCardProgramFleet) { }
#pragma warning restore CS8618

    public CardCardProgramFleet(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CardCardProgramFleet(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CardCardProgramFleetFromRaw.FromRawUnchecked"/>
    public static CardCardProgramFleet FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CardCardProgramFleetFromRaw : IFromRawJson<CardCardProgramFleet>
{
    /// <inheritdoc/>
    public CardCardProgramFleet FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CardCardProgramFleet.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<CardCardProgramFleetPrompt, CardCardProgramFleetPromptFromRaw>)
)]
public sealed record class CardCardProgramFleetPrompt : JsonModel
{
    /// <summary>
    /// The data to prompt for.
    /// </summary>
    public required ApiEnum<string, CardCardProgramFleetPromptCategory> Category
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CardCardProgramFleetPromptCategory>
            >("category");
        }
        init { this._rawData.Set("category", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Category.Validate();
    }

    public CardCardProgramFleetPrompt() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CardCardProgramFleetPrompt(CardCardProgramFleetPrompt cardCardProgramFleetPrompt)
        : base(cardCardProgramFleetPrompt) { }
#pragma warning restore CS8618

    public CardCardProgramFleetPrompt(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CardCardProgramFleetPrompt(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CardCardProgramFleetPromptFromRaw.FromRawUnchecked"/>
    public static CardCardProgramFleetPrompt FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CardCardProgramFleetPrompt(ApiEnum<string, CardCardProgramFleetPromptCategory> category)
        : this()
    {
        this.Category = category;
    }
}

class CardCardProgramFleetPromptFromRaw : IFromRawJson<CardCardProgramFleetPrompt>
{
    /// <inheritdoc/>
    public CardCardProgramFleetPrompt FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CardCardProgramFleetPrompt.FromRawUnchecked(rawData);
}

/// <summary>
/// The data to prompt for.
/// </summary>
[JsonConverter(typeof(CardCardProgramFleetPromptCategoryConverter))]
public enum CardCardProgramFleetPromptCategory
{
    /// <summary>
    /// A generic identifier. The terminal prompts for "User ID".
    /// </summary>
    GenericIdentifier,

    /// <summary>
    /// The identifier of the vehicle.
    /// </summary>
    VehicleIdentifier,

    /// <summary>
    /// The identifier of the driver.
    /// </summary>
    DriverIdentifier,

    /// <summary>
    /// The odometer reading of the vehicle.
    /// </summary>
    OdometerReading,

    /// <summary>
    /// The trailer number.
    /// </summary>
    TrailerNumber,

    /// <summary>
    /// The employee number.
    /// </summary>
    EmployeeNumber,

    /// <summary>
    /// The work order or purchase order number. Do not use this for cards that are
    /// also stored on file with merchants.
    /// </summary>
    WorkOrderOrPurchaseOrderNumber,
}

sealed class CardCardProgramFleetPromptCategoryConverter
    : JsonConverter<CardCardProgramFleetPromptCategory>
{
    public override CardCardProgramFleetPromptCategory Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "generic_identifier" => CardCardProgramFleetPromptCategory.GenericIdentifier,
            "vehicle_identifier" => CardCardProgramFleetPromptCategory.VehicleIdentifier,
            "driver_identifier" => CardCardProgramFleetPromptCategory.DriverIdentifier,
            "odometer_reading" => CardCardProgramFleetPromptCategory.OdometerReading,
            "trailer_number" => CardCardProgramFleetPromptCategory.TrailerNumber,
            "employee_number" => CardCardProgramFleetPromptCategory.EmployeeNumber,
            "work_order_or_purchase_order_number" =>
                CardCardProgramFleetPromptCategory.WorkOrderOrPurchaseOrderNumber,
            _ => (CardCardProgramFleetPromptCategory)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CardCardProgramFleetPromptCategory value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CardCardProgramFleetPromptCategory.GenericIdentifier => "generic_identifier",
                CardCardProgramFleetPromptCategory.VehicleIdentifier => "vehicle_identifier",
                CardCardProgramFleetPromptCategory.DriverIdentifier => "driver_identifier",
                CardCardProgramFleetPromptCategory.OdometerReading => "odometer_reading",
                CardCardProgramFleetPromptCategory.TrailerNumber => "trailer_number",
                CardCardProgramFleetPromptCategory.EmployeeNumber => "employee_number",
                CardCardProgramFleetPromptCategory.WorkOrderOrPurchaseOrderNumber =>
                    "work_order_or_purchase_order_number",
                _ => throw new IncreaseInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Restricts what the card can be used to purchase at fuel merchants. If not present,
/// the card is not restricted.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CardCardProgramFleetPurchaseRestrictions,
        CardCardProgramFleetPurchaseRestrictionsFromRaw
    >)
)]
public sealed record class CardCardProgramFleetPurchaseRestrictions : JsonModel
{
    /// <summary>
    /// The categories of products and services the card can be used to purchase.
    /// Purchases in every other category are restricted.
    /// </summary>
    public required IReadOnlyList<CardCardProgramFleetPurchaseRestrictionsAllowedCategory> AllowedCategories
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<CardCardProgramFleetPurchaseRestrictionsAllowedCategory>
            >("allowed_categories");
        }
        init
        {
            this._rawData.Set<
                ImmutableArray<CardCardProgramFleetPurchaseRestrictionsAllowedCategory>
            >("allowed_categories", ImmutableArray.ToImmutableArray(value));
        }
    }

    /// <summary>
    /// The grades of gasoline the card can be used to purchase. If not present,
    /// every grade is allowed.
    /// </summary>
    public required IReadOnlyList<CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGrade>? AllowedGasolineGrades
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGrade>
            >("allowed_gasoline_grades");
        }
        init
        {
            this._rawData.Set<ImmutableArray<CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGrade>?>(
                "allowed_gasoline_grades",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.AllowedCategories)
        {
            item.Validate();
        }
        foreach (var item in this.AllowedGasolineGrades ?? [])
        {
            item.Validate();
        }
    }

    public CardCardProgramFleetPurchaseRestrictions() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CardCardProgramFleetPurchaseRestrictions(
        CardCardProgramFleetPurchaseRestrictions cardCardProgramFleetPurchaseRestrictions
    )
        : base(cardCardProgramFleetPurchaseRestrictions) { }
#pragma warning restore CS8618

    public CardCardProgramFleetPurchaseRestrictions(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CardCardProgramFleetPurchaseRestrictions(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CardCardProgramFleetPurchaseRestrictionsFromRaw.FromRawUnchecked"/>
    public static CardCardProgramFleetPurchaseRestrictions FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CardCardProgramFleetPurchaseRestrictionsFromRaw
    : IFromRawJson<CardCardProgramFleetPurchaseRestrictions>
{
    /// <inheritdoc/>
    public CardCardProgramFleetPurchaseRestrictions FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CardCardProgramFleetPurchaseRestrictions.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        CardCardProgramFleetPurchaseRestrictionsAllowedCategory,
        CardCardProgramFleetPurchaseRestrictionsAllowedCategoryFromRaw
    >)
)]
public sealed record class CardCardProgramFleetPurchaseRestrictionsAllowedCategory : JsonModel
{
    /// <summary>
    /// The category that is allowed.
    /// </summary>
    public required ApiEnum<
        string,
        CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory
    > Category
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory>
            >("category");
        }
        init { this._rawData.Set("category", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Category.Validate();
    }

    public CardCardProgramFleetPurchaseRestrictionsAllowedCategory() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CardCardProgramFleetPurchaseRestrictionsAllowedCategory(
        CardCardProgramFleetPurchaseRestrictionsAllowedCategory cardCardProgramFleetPurchaseRestrictionsAllowedCategory
    )
        : base(cardCardProgramFleetPurchaseRestrictionsAllowedCategory) { }
#pragma warning restore CS8618

    public CardCardProgramFleetPurchaseRestrictionsAllowedCategory(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CardCardProgramFleetPurchaseRestrictionsAllowedCategory(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CardCardProgramFleetPurchaseRestrictionsAllowedCategoryFromRaw.FromRawUnchecked"/>
    public static CardCardProgramFleetPurchaseRestrictionsAllowedCategory FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CardCardProgramFleetPurchaseRestrictionsAllowedCategory(
        ApiEnum<string, CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory> category
    )
        : this()
    {
        this.Category = category;
    }
}

class CardCardProgramFleetPurchaseRestrictionsAllowedCategoryFromRaw
    : IFromRawJson<CardCardProgramFleetPurchaseRestrictionsAllowedCategory>
{
    /// <inheritdoc/>
    public CardCardProgramFleetPurchaseRestrictionsAllowedCategory FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CardCardProgramFleetPurchaseRestrictionsAllowedCategory.FromRawUnchecked(rawData);
}

/// <summary>
/// The category that is allowed.
/// </summary>
[JsonConverter(typeof(CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategoryConverter))]
public enum CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory
{
    /// <summary>
    /// Dispensed gasoline, including ethanol blends.
    /// </summary>
    Gasoline,

    /// <summary>
    /// Dispensed diesel, including biodiesel, diesel exhaust fluid, and heating oil.
    /// </summary>
    Diesel,

    /// <summary>
    /// Dispensed off-road fuels, such as non-taxable gasoline and diesel and reefer fuel.
    /// </summary>
    OffRoadFuel,

    /// <summary>
    /// Electric vehicle charging.
    /// </summary>
    ElectricVehicleCharging,

    /// <summary>
    /// Dispensed compressed or liquefied natural gas, including hydrogen blends.
    /// </summary>
    NaturalGas,

    /// <summary>
    /// Dispensed kerosene.
    /// </summary>
    Kerosene,

    /// <summary>
    /// Aviation fuels.
    /// </summary>
    AviationFuel,

    /// <summary>
    /// Marine fuels.
    /// </summary>
    MarineFuel,

    /// <summary>
    /// Packaged fuels sold in bulk, including containers of diesel exhaust fluid.
    /// </summary>
    PackagedFuel,

    /// <summary>
    /// Vehicle products and services, such as motor oil, car washes, and repairs.
    /// </summary>
    VehicleProductsAndServices,

    /// <summary>
    /// Aviation products and services.
    /// </summary>
    AviationProductsAndServices,

    /// <summary>
    /// Marine products and services.
    /// </summary>
    MarineProductsAndServices,

    /// <summary>
    /// General merchandise.
    /// </summary>
    Merchandise,

    /// <summary>
    /// Store services.
    /// </summary>
    StoreServices,

    /// <summary>
    /// Tobacco products.
    /// </summary>
    Tobacco,

    /// <summary>
    /// Alcohol.
    /// </summary>
    Alcohol,

    /// <summary>
    /// Food and non-alcoholic beverages.
    /// </summary>
    Food,

    /// <summary>
    /// Lottery tickets.
    /// </summary>
    Lottery,

    /// <summary>
    /// Money orders.
    /// </summary>
    MoneyOrders,

    /// <summary>
    /// Health and beauty care products.
    /// </summary>
    HealthAndBeauty,

    /// <summary>
    /// General publications, such as newspapers and magazines.
    /// </summary>
    GeneralPublications,

    /// <summary>
    /// Prepaid cards and bill payments.
    /// </summary>
    PrepaidAndBillPay,

    /// <summary>
    /// Cannabinoid products.
    /// </summary>
    Cannabinoids,
}

sealed class CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategoryConverter
    : JsonConverter<CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory>
{
    public override CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "gasoline" => CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline,
            "diesel" => CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Diesel,
            "off_road_fuel" =>
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.OffRoadFuel,
            "electric_vehicle_charging" =>
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.ElectricVehicleCharging,
            "natural_gas" =>
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.NaturalGas,
            "kerosene" => CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Kerosene,
            "aviation_fuel" =>
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.AviationFuel,
            "marine_fuel" =>
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.MarineFuel,
            "packaged_fuel" =>
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.PackagedFuel,
            "vehicle_products_and_services" =>
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.VehicleProductsAndServices,
            "aviation_products_and_services" =>
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.AviationProductsAndServices,
            "marine_products_and_services" =>
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.MarineProductsAndServices,
            "merchandise" =>
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Merchandise,
            "store_services" =>
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.StoreServices,
            "tobacco" => CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Tobacco,
            "alcohol" => CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Alcohol,
            "food" => CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Food,
            "lottery" => CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Lottery,
            "money_orders" =>
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.MoneyOrders,
            "health_and_beauty" =>
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.HealthAndBeauty,
            "general_publications" =>
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.GeneralPublications,
            "prepaid_and_bill_pay" =>
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.PrepaidAndBillPay,
            "cannabinoids" =>
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Cannabinoids,
            _ => (CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline =>
                    "gasoline",
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Diesel => "diesel",
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.OffRoadFuel =>
                    "off_road_fuel",
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.ElectricVehicleCharging =>
                    "electric_vehicle_charging",
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.NaturalGas =>
                    "natural_gas",
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Kerosene =>
                    "kerosene",
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.AviationFuel =>
                    "aviation_fuel",
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.MarineFuel =>
                    "marine_fuel",
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.PackagedFuel =>
                    "packaged_fuel",
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.VehicleProductsAndServices =>
                    "vehicle_products_and_services",
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.AviationProductsAndServices =>
                    "aviation_products_and_services",
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.MarineProductsAndServices =>
                    "marine_products_and_services",
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Merchandise =>
                    "merchandise",
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.StoreServices =>
                    "store_services",
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Tobacco =>
                    "tobacco",
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Alcohol =>
                    "alcohol",
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Food => "food",
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Lottery =>
                    "lottery",
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.MoneyOrders =>
                    "money_orders",
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.HealthAndBeauty =>
                    "health_and_beauty",
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.GeneralPublications =>
                    "general_publications",
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.PrepaidAndBillPay =>
                    "prepaid_and_bill_pay",
                CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Cannabinoids =>
                    "cannabinoids",
                _ => throw new IncreaseInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(
    typeof(JsonModelConverter<
        CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGrade,
        CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeFromRaw
    >)
)]
public sealed record class CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGrade : JsonModel
{
    /// <summary>
    /// The grade of gasoline that is allowed.
    /// </summary>
    public required ApiEnum<
        string,
        CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade
    > Grade
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade>
            >("grade");
        }
        init { this._rawData.Set("grade", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Grade.Validate();
    }

    public CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGrade() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGrade(
        CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGrade cardCardProgramFleetPurchaseRestrictionsAllowedGasolineGrade
    )
        : base(cardCardProgramFleetPurchaseRestrictionsAllowedGasolineGrade) { }
#pragma warning restore CS8618

    public CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGrade(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGrade(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeFromRaw.FromRawUnchecked"/>
    public static CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGrade FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGrade(
        ApiEnum<string, CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade> grade
    )
        : this()
    {
        this.Grade = grade;
    }
}

class CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeFromRaw
    : IFromRawJson<CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGrade>
{
    /// <inheritdoc/>
    public CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGrade FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGrade.FromRawUnchecked(rawData);
}

/// <summary>
/// The grade of gasoline that is allowed.
/// </summary>
[JsonConverter(typeof(CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGradeConverter))]
public enum CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade
{
    /// <summary>
    /// Regular gasoline, including blends.
    /// </summary>
    Regular,

    /// <summary>
    /// Mid-grade or plus gasoline, including blends.
    /// </summary>
    MidOrPlus,

    /// <summary>
    /// Premium or super gasoline, including blends.
    /// </summary>
    PremiumOrSuper,
}

sealed class CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGradeConverter
    : JsonConverter<CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade>
{
    public override CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "regular" => CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular,
            "mid_or_plus" =>
                CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.MidOrPlus,
            "premium_or_super" =>
                CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.PremiumOrSuper,
            _ => (CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular =>
                    "regular",
                CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.MidOrPlus =>
                    "mid_or_plus",
                CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.PremiumOrSuper =>
                    "premium_or_super",
                _ => throw new IncreaseInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// The type of card.
/// </summary>
[JsonConverter(typeof(CardCardProgramProgramTypeConverter))]
public enum CardCardProgramProgramType
{
    /// <summary>
    /// A corporate credit card.
    /// </summary>
    CorporateCredit,

    /// <summary>
    /// A corporate prepaid card.
    /// </summary>
    CorporatePrepaid,

    /// <summary>
    /// A business credit card.
    /// </summary>
    BusinessCredit,

    /// <summary>
    /// A business debit card.
    /// </summary>
    BusinessDebit,

    /// <summary>
    /// A consumer credit card.
    /// </summary>
    ConsumerCredit,

    /// <summary>
    /// A consumer debit card.
    /// </summary>
    ConsumerDebit,

    /// <summary>
    /// A prepaid card for workplace benefits (FSA/HRA).
    /// </summary>
    WorkplaceBenefitsPrepaid,

    /// <summary>
    /// A fleet card for managing fuel and vehicle expenses.
    /// </summary>
    Fleet,

    /// <summary>
    /// A virtual-only commercial card product for custom interchange agreements.
    /// </summary>
    CommercialChoiceOmni,

    /// <summary>
    /// A prepaid card for employee benefits, such as a health savings account (HSA).
    /// </summary>
    EmployeeBenefitsPrepaid,
}

sealed class CardCardProgramProgramTypeConverter : JsonConverter<CardCardProgramProgramType>
{
    public override CardCardProgramProgramType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "corporate_credit" => CardCardProgramProgramType.CorporateCredit,
            "corporate_prepaid" => CardCardProgramProgramType.CorporatePrepaid,
            "business_credit" => CardCardProgramProgramType.BusinessCredit,
            "business_debit" => CardCardProgramProgramType.BusinessDebit,
            "consumer_credit" => CardCardProgramProgramType.ConsumerCredit,
            "consumer_debit" => CardCardProgramProgramType.ConsumerDebit,
            "workplace_benefits_prepaid" => CardCardProgramProgramType.WorkplaceBenefitsPrepaid,
            "fleet" => CardCardProgramProgramType.Fleet,
            "commercial_choice_omni" => CardCardProgramProgramType.CommercialChoiceOmni,
            "employee_benefits_prepaid" => CardCardProgramProgramType.EmployeeBenefitsPrepaid,
            _ => (CardCardProgramProgramType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CardCardProgramProgramType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CardCardProgramProgramType.CorporateCredit => "corporate_credit",
                CardCardProgramProgramType.CorporatePrepaid => "corporate_prepaid",
                CardCardProgramProgramType.BusinessCredit => "business_credit",
                CardCardProgramProgramType.BusinessDebit => "business_debit",
                CardCardProgramProgramType.ConsumerCredit => "consumer_credit",
                CardCardProgramProgramType.ConsumerDebit => "consumer_debit",
                CardCardProgramProgramType.WorkplaceBenefitsPrepaid => "workplace_benefits_prepaid",
                CardCardProgramProgramType.Fleet => "fleet",
                CardCardProgramProgramType.CommercialChoiceOmni => "commercial_choice_omni",
                CardCardProgramProgramType.EmployeeBenefitsPrepaid => "employee_benefits_prepaid",
                _ => throw new IncreaseInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// The name of the cardholder. Used to respond to Account Name Inquiry requests from
/// acquirers in Card Validations.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<CardCardholderName, CardCardholderNameFromRaw>))]
public sealed record class CardCardholderName : JsonModel
{
    /// <summary>
    /// The cardholder's first name.
    /// </summary>
    public required string First
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("first");
        }
        init { this._rawData.Set("first", value); }
    }

    /// <summary>
    /// The cardholder's last name.
    /// </summary>
    public required string Last
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("last");
        }
        init { this._rawData.Set("last", value); }
    }

    /// <summary>
    /// The cardholder's middle name.
    /// </summary>
    public required string? Middle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("middle");
        }
        init { this._rawData.Set("middle", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.First;
        _ = this.Last;
        _ = this.Middle;
    }

    public CardCardholderName() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CardCardholderName(CardCardholderName cardCardholderName)
        : base(cardCardholderName) { }
#pragma warning restore CS8618

    public CardCardholderName(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CardCardholderName(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CardCardholderNameFromRaw.FromRawUnchecked"/>
    public static CardCardholderName FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CardCardholderNameFromRaw : IFromRawJson<CardCardholderName>
{
    /// <inheritdoc/>
    public CardCardholderName FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        CardCardholderName.FromRawUnchecked(rawData);
}

/// <summary>
/// The contact information used in the two-factor steps for digital wallet card
/// creation. At least one field must be present to complete the digital wallet steps.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<CardDigitalWallet, CardDigitalWalletFromRaw>))]
public sealed record class CardDigitalWallet : JsonModel
{
    /// <summary>
    /// The digital card profile assigned to this digital card. Card profiles may
    /// also be assigned at the program level.
    /// </summary>
    public required string? DigitalCardProfileID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("digital_card_profile_id");
        }
        init { this._rawData.Set("digital_card_profile_id", value); }
    }

    /// <summary>
    /// An email address that can be used to verify the cardholder via one-time passcode
    /// over email.
    /// </summary>
    public required string? Email
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("email");
        }
        init { this._rawData.Set("email", value); }
    }

    /// <summary>
    /// A phone number that can be used to verify the cardholder via one-time passcode
    /// over SMS. Returned in [E.164](https://en.wikipedia.org/wiki/E.164) format,
    /// for example `+14155550123`.
    /// </summary>
    public required string? Phone
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("phone");
        }
        init { this._rawData.Set("phone", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.DigitalCardProfileID;
        _ = this.Email;
        _ = this.Phone;
    }

    public CardDigitalWallet() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CardDigitalWallet(CardDigitalWallet cardDigitalWallet)
        : base(cardDigitalWallet) { }
#pragma warning restore CS8618

    public CardDigitalWallet(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CardDigitalWallet(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CardDigitalWalletFromRaw.FromRawUnchecked"/>
    public static CardDigitalWallet FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CardDigitalWalletFromRaw : IFromRawJson<CardDigitalWallet>
{
    /// <inheritdoc/>
    public CardDigitalWallet FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        CardDigitalWallet.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<Renewal, RenewalFromRaw>))]
public sealed record class Renewal : JsonModel
{
    /// <summary>
    /// The month the Card expired in before this renewal, in M format (e.g., August
    /// is 8).
    /// </summary>
    public required long PreviousExpirationMonth
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("previous_expiration_month");
        }
        init { this._rawData.Set("previous_expiration_month", value); }
    }

    /// <summary>
    /// The year the Card expired in before this renewal, in YYYY format (e.g., 2025).
    /// </summary>
    public required long PreviousExpirationYear
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("previous_expiration_year");
        }
        init { this._rawData.Set("previous_expiration_year", value); }
    }

    /// <summary>
    /// The [ISO 8601](https://en.wikipedia.org/wiki/ISO_8601) date and time at which
    /// the Card was renewed.
    /// </summary>
    public required System::DateTimeOffset RenewedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("renewed_at");
        }
        init { this._rawData.Set("renewed_at", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.PreviousExpirationMonth;
        _ = this.PreviousExpirationYear;
        _ = this.RenewedAt;
    }

    public Renewal() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Renewal(Renewal renewal)
        : base(renewal) { }
#pragma warning restore CS8618

    public Renewal(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Renewal(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="RenewalFromRaw.FromRawUnchecked"/>
    public static Renewal FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class RenewalFromRaw : IFromRawJson<Renewal>
{
    /// <inheritdoc/>
    public Renewal FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Renewal.FromRawUnchecked(rawData);
}

/// <summary>
/// Details about the Card this Card replaces, if it was created as a replacement.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<CardReplacementFor, CardReplacementForFromRaw>))]
public sealed record class CardReplacementFor : JsonModel
{
    /// <summary>
    /// The identifier of the replaced Card.
    /// </summary>
    public required string CardID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("card_id");
        }
        init { this._rawData.Set("card_id", value); }
    }

    /// <summary>
    /// Why the Card was replaced. Only `expiring` notifies merchants that have the
    /// replaced Card on file of the new Card and moves Digital Wallet Tokens on
    /// the replaced Card that have not been deactivated to the new Card.
    /// </summary>
    public required ApiEnum<string, CardReplacementForReason> Reason
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, CardReplacementForReason>>(
                "reason"
            );
        }
        init { this._rawData.Set("reason", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.CardID;
        this.Reason.Validate();
    }

    public CardReplacementFor() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CardReplacementFor(CardReplacementFor cardReplacementFor)
        : base(cardReplacementFor) { }
#pragma warning restore CS8618

    public CardReplacementFor(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CardReplacementFor(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CardReplacementForFromRaw.FromRawUnchecked"/>
    public static CardReplacementFor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CardReplacementForFromRaw : IFromRawJson<CardReplacementFor>
{
    /// <inheritdoc/>
    public CardReplacementFor FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        CardReplacementFor.FromRawUnchecked(rawData);
}

/// <summary>
/// Why the Card was replaced. Only `expiring` notifies merchants that have the replaced
/// Card on file of the new Card and moves Digital Wallet Tokens on the replaced
/// Card that have not been deactivated to the new Card.
/// </summary>
[JsonConverter(typeof(CardReplacementForReasonConverter))]
public enum CardReplacementForReason
{
    /// <summary>
    /// The replaced card is expiring. Merchants with the replaced card on file will
    /// be notified of the new card, and its digital wallet tokens that have not been
    /// deactivated will move to the new card.
    /// </summary>
    Expiring,

    /// <summary>
    /// The replaced card was lost. Merchants will not be notified of the new card.
    /// </summary>
    Lost,

    /// <summary>
    /// The replaced card was stolen. Merchants will not be notified of the new card.
    /// </summary>
    Stolen,

    /// <summary>
    /// The replaced card was used fraudulently. Merchants will not be notified of
    /// the new card.
    /// </summary>
    Fraud,
}

sealed class CardReplacementForReasonConverter : JsonConverter<CardReplacementForReason>
{
    public override CardReplacementForReason Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expiring" => CardReplacementForReason.Expiring,
            "lost" => CardReplacementForReason.Lost,
            "stolen" => CardReplacementForReason.Stolen,
            "fraud" => CardReplacementForReason.Fraud,
            _ => (CardReplacementForReason)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CardReplacementForReason value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CardReplacementForReason.Expiring => "expiring",
                CardReplacementForReason.Lost => "lost",
                CardReplacementForReason.Stolen => "stolen",
                CardReplacementForReason.Fraud => "fraud",
                _ => throw new IncreaseInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// This indicates if payments can be made with the card.
/// </summary>
[JsonConverter(typeof(CardStatusConverter))]
public enum CardStatus
{
    /// <summary>
    /// The card is active.
    /// </summary>
    Active,

    /// <summary>
    /// The card is temporarily disabled.
    /// </summary>
    Disabled,

    /// <summary>
    /// The card is permanently canceled.
    /// </summary>
    Canceled,
}

sealed class CardStatusConverter : JsonConverter<CardStatus>
{
    public override CardStatus Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "active" => CardStatus.Active,
            "disabled" => CardStatus.Disabled,
            "canceled" => CardStatus.Canceled,
            _ => (CardStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CardStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CardStatus.Active => "active",
                CardStatus.Disabled => "disabled",
                CardStatus.Canceled => "canceled",
                _ => throw new IncreaseInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// A constant representing the object's type. For this resource it will always be `card`.
/// </summary>
[JsonConverter(typeof(TypeConverter))]
public enum Type
{
    Card,
}

sealed class TypeConverter : JsonConverter<global::Increase.Api.Models.Cards.Type>
{
    public override global::Increase.Api.Models.Cards.Type Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "card" => global::Increase.Api.Models.Cards.Type.Card,
            _ => (global::Increase.Api.Models.Cards.Type)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        global::Increase.Api.Models.Cards.Type value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                global::Increase.Api.Models.Cards.Type.Card => "card",
                _ => throw new IncreaseInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
