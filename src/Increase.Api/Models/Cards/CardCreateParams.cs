using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Increase.Api.Core;
using Increase.Api.Exceptions;
using System = System;

namespace Increase.Api.Models.Cards;

/// <summary>
/// Create a Card
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class CardCreateParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    /// <summary>
    /// The Account the card should belong to.
    /// </summary>
    public required string AccountID
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<string>("account_id");
        }
        init { this._rawBodyData.Set("account_id", value); }
    }

    /// <summary>
    /// Controls that restrict how this card can be used.
    /// </summary>
    public AuthorizationControls? AuthorizationControls
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<AuthorizationControls>(
                "authorization_controls"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("authorization_controls", value);
        }
    }

    /// <summary>
    /// The card's billing address. This is used in card authorizations to [validate
    /// the address provided by the acquirer](/documentation/address-verification-system-codes-and-overrides).
    /// If not provided, the address associated with the account's entity will be used.
    /// </summary>
    public BillingAddress? BillingAddress
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<BillingAddress>("billing_address");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("billing_address", value);
        }
    }

    /// <summary>
    /// Details about the specific type of card program being created.
    /// </summary>
    public CardProgram? CardProgram
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<CardProgram>("card_program");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("card_program", value);
        }
    }

    /// <summary>
    /// The name of the cardholder. Used to respond to Account Name Inquiry requests
    /// from acquirers in Card Validations.
    /// </summary>
    public CardholderName? CardholderName
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<CardholderName>("cardholder_name");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("cardholder_name", value);
        }
    }

    /// <summary>
    /// The description you choose to give the card.
    /// </summary>
    public string? Description
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("description");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("description", value);
        }
    }

    /// <summary>
    /// The contact information used in the two-factor steps for digital wallet card
    /// creation. To add the card to a digital wallet, you may supply an email or
    /// phone number with this request. Otherwise, subscribe and then action a Real
    /// Time Decision with the category `digital_wallet_token_requested` or `digital_wallet_authentication_requested`.
    /// </summary>
    public DigitalWallet? DigitalWallet
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<DigitalWallet>("digital_wallet");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("digital_wallet", value);
        }
    }

    /// <summary>
    /// The Entity the card belongs to. You only need to supply this in rare situations
    /// when the card is not for the Account holder.
    /// </summary>
    public string? EntityID
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("entity_id");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("entity_id", value);
        }
    }

    /// <summary>
    /// Details about the Card this Card replaces. Supply this when issuing a new
    /// Card to take over from an existing one. The replaced Card is not canceled.
    /// </summary>
    public ReplacementFor? ReplacementFor
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<ReplacementFor>("replacement_for");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("replacement_for", value);
        }
    }

    public CardCreateParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CardCreateParams(CardCreateParams cardCreateParams)
        : base(cardCreateParams)
    {
        this._rawBodyData = new(cardCreateParams._rawBodyData);
    }
#pragma warning restore CS8618

    public CardCreateParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CardCreateParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static CardCreateParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData)
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["HeaderData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawHeaderData.Freeze())
                    ),
                    ["QueryData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawQueryData.Freeze())
                    ),
                    ["BodyData"] = FriendlyJsonPrinter.PrintValue(this._rawBodyData.Freeze()),
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(CardCreateParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this._rawBodyData.Equals(other._rawBodyData);
    }

    public override System::Uri Url(ClientOptions options)
    {
        return new System::UriBuilder(options.BaseUrl.ToString().TrimEnd('/') + "/cards")
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override HttpContent? BodyContent()
    {
        return new StringContent(
            JsonSerializer.Serialize(this.RawBodyData, ModelBase.SerializerOptions),
            Encoding.UTF8,
            "application/json"
        );
    }

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
        foreach (var item in this.RawHeaderData)
        {
            ParamsBase.AddHeaderElementToRequest(request, item.Key, item.Value);
        }
    }

    public override int GetHashCode()
    {
        return 0;
    }
}

/// <summary>
/// Controls that restrict how this card can be used.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<AuthorizationControls, AuthorizationControlsFromRaw>))]
public sealed record class AuthorizationControls : JsonModel
{
    /// <summary>
    /// Restricts which Merchant Acceptor IDs are allowed or blocked for authorizations
    /// on this card.
    /// </summary>
    public MerchantAcceptorIdentifier? MerchantAcceptorIdentifier
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<MerchantAcceptorIdentifier>(
                "merchant_acceptor_identifier"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("merchant_acceptor_identifier", value);
        }
    }

    /// <summary>
    /// Restricts which Merchant Category Codes are allowed or blocked for authorizations
    /// on this card.
    /// </summary>
    public MerchantCategoryCode? MerchantCategoryCode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<MerchantCategoryCode>("merchant_category_code");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("merchant_category_code", value);
        }
    }

    /// <summary>
    /// Restricts which merchant countries are allowed or blocked for authorizations
    /// on this card.
    /// </summary>
    public MerchantCountry? MerchantCountry
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<MerchantCountry>("merchant_country");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("merchant_country", value);
        }
    }

    /// <summary>
    /// Controls how many times this card can be used.
    /// </summary>
    public Usage? Usage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Usage>("usage");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("usage", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.MerchantAcceptorIdentifier?.Validate();
        this.MerchantCategoryCode?.Validate();
        this.MerchantCountry?.Validate();
        this.Usage?.Validate();
    }

    public AuthorizationControls() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public AuthorizationControls(AuthorizationControls authorizationControls)
        : base(authorizationControls) { }
#pragma warning restore CS8618

    public AuthorizationControls(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    AuthorizationControls(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="AuthorizationControlsFromRaw.FromRawUnchecked"/>
    public static AuthorizationControls FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class AuthorizationControlsFromRaw : IFromRawJson<AuthorizationControls>
{
    /// <inheritdoc/>
    public AuthorizationControls FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => AuthorizationControls.FromRawUnchecked(rawData);
}

/// <summary>
/// Restricts which Merchant Acceptor IDs are allowed or blocked for authorizations
/// on this card.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<MerchantAcceptorIdentifier, MerchantAcceptorIdentifierFromRaw>)
)]
public sealed record class MerchantAcceptorIdentifier : JsonModel
{
    /// <summary>
    /// The Merchant Acceptor IDs that are allowed for authorizations on this card.
    /// Authorizations with Merchant Acceptor IDs not in this list will be declined.
    /// </summary>
    public IReadOnlyList<Allowed>? Allowed
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<Allowed>>("allowed");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<Allowed>?>(
                "allowed",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The Merchant Acceptor IDs that are blocked for authorizations on this card.
    /// Authorizations with Merchant Acceptor IDs in this list will be declined.
    /// </summary>
    public IReadOnlyList<Blocked>? Blocked
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<Blocked>>("blocked");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<Blocked>?>(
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

    public MerchantAcceptorIdentifier() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public MerchantAcceptorIdentifier(MerchantAcceptorIdentifier merchantAcceptorIdentifier)
        : base(merchantAcceptorIdentifier) { }
#pragma warning restore CS8618

    public MerchantAcceptorIdentifier(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    MerchantAcceptorIdentifier(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MerchantAcceptorIdentifierFromRaw.FromRawUnchecked"/>
    public static MerchantAcceptorIdentifier FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class MerchantAcceptorIdentifierFromRaw : IFromRawJson<MerchantAcceptorIdentifier>
{
    /// <inheritdoc/>
    public MerchantAcceptorIdentifier FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => MerchantAcceptorIdentifier.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<Allowed, AllowedFromRaw>))]
public sealed record class Allowed : JsonModel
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

    public Allowed() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Allowed(Allowed allowed)
        : base(allowed) { }
#pragma warning restore CS8618

    public Allowed(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Allowed(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="AllowedFromRaw.FromRawUnchecked"/>
    public static Allowed FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public Allowed(string identifier)
        : this()
    {
        this.Identifier = identifier;
    }
}

class AllowedFromRaw : IFromRawJson<Allowed>
{
    /// <inheritdoc/>
    public Allowed FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Allowed.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<Blocked, BlockedFromRaw>))]
public sealed record class Blocked : JsonModel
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

    public Blocked() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Blocked(Blocked blocked)
        : base(blocked) { }
#pragma warning restore CS8618

    public Blocked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Blocked(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BlockedFromRaw.FromRawUnchecked"/>
    public static Blocked FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public Blocked(string identifier)
        : this()
    {
        this.Identifier = identifier;
    }
}

class BlockedFromRaw : IFromRawJson<Blocked>
{
    /// <inheritdoc/>
    public Blocked FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Blocked.FromRawUnchecked(rawData);
}

/// <summary>
/// Restricts which Merchant Category Codes are allowed or blocked for authorizations
/// on this card.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<MerchantCategoryCode, MerchantCategoryCodeFromRaw>))]
public sealed record class MerchantCategoryCode : JsonModel
{
    /// <summary>
    /// The Merchant Category Codes that are allowed for authorizations on this card.
    /// Authorizations with Merchant Category Codes not in this list will be declined.
    /// </summary>
    public IReadOnlyList<MerchantCategoryCodeAllowed>? Allowed
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<MerchantCategoryCodeAllowed>>(
                "allowed"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<MerchantCategoryCodeAllowed>?>(
                "allowed",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The Merchant Category Codes that are blocked for authorizations on this card.
    /// Authorizations with Merchant Category Codes in this list will be declined.
    /// </summary>
    public IReadOnlyList<MerchantCategoryCodeBlocked>? Blocked
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<MerchantCategoryCodeBlocked>>(
                "blocked"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<MerchantCategoryCodeBlocked>?>(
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

    public MerchantCategoryCode() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public MerchantCategoryCode(MerchantCategoryCode merchantCategoryCode)
        : base(merchantCategoryCode) { }
#pragma warning restore CS8618

    public MerchantCategoryCode(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    MerchantCategoryCode(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MerchantCategoryCodeFromRaw.FromRawUnchecked"/>
    public static MerchantCategoryCode FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class MerchantCategoryCodeFromRaw : IFromRawJson<MerchantCategoryCode>
{
    /// <inheritdoc/>
    public MerchantCategoryCode FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => MerchantCategoryCode.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<MerchantCategoryCodeAllowed, MerchantCategoryCodeAllowedFromRaw>)
)]
public sealed record class MerchantCategoryCodeAllowed : JsonModel
{
    /// <summary>
    /// The Merchant Category Code.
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

    public MerchantCategoryCodeAllowed() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public MerchantCategoryCodeAllowed(MerchantCategoryCodeAllowed merchantCategoryCodeAllowed)
        : base(merchantCategoryCodeAllowed) { }
#pragma warning restore CS8618

    public MerchantCategoryCodeAllowed(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    MerchantCategoryCodeAllowed(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MerchantCategoryCodeAllowedFromRaw.FromRawUnchecked"/>
    public static MerchantCategoryCodeAllowed FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public MerchantCategoryCodeAllowed(string code)
        : this()
    {
        this.Code = code;
    }
}

class MerchantCategoryCodeAllowedFromRaw : IFromRawJson<MerchantCategoryCodeAllowed>
{
    /// <inheritdoc/>
    public MerchantCategoryCodeAllowed FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => MerchantCategoryCodeAllowed.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<MerchantCategoryCodeBlocked, MerchantCategoryCodeBlockedFromRaw>)
)]
public sealed record class MerchantCategoryCodeBlocked : JsonModel
{
    /// <summary>
    /// The Merchant Category Code.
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

    public MerchantCategoryCodeBlocked() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public MerchantCategoryCodeBlocked(MerchantCategoryCodeBlocked merchantCategoryCodeBlocked)
        : base(merchantCategoryCodeBlocked) { }
#pragma warning restore CS8618

    public MerchantCategoryCodeBlocked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    MerchantCategoryCodeBlocked(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MerchantCategoryCodeBlockedFromRaw.FromRawUnchecked"/>
    public static MerchantCategoryCodeBlocked FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public MerchantCategoryCodeBlocked(string code)
        : this()
    {
        this.Code = code;
    }
}

class MerchantCategoryCodeBlockedFromRaw : IFromRawJson<MerchantCategoryCodeBlocked>
{
    /// <inheritdoc/>
    public MerchantCategoryCodeBlocked FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => MerchantCategoryCodeBlocked.FromRawUnchecked(rawData);
}

/// <summary>
/// Restricts which merchant countries are allowed or blocked for authorizations
/// on this card.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<MerchantCountry, MerchantCountryFromRaw>))]
public sealed record class MerchantCountry : JsonModel
{
    /// <summary>
    /// The merchant countries that are allowed for authorizations on this card. Authorizations
    /// with merchant countries not in this list will be declined.
    /// </summary>
    public IReadOnlyList<MerchantCountryAllowed>? Allowed
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<MerchantCountryAllowed>>(
                "allowed"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<MerchantCountryAllowed>?>(
                "allowed",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The merchant countries that are blocked for authorizations on this card. Authorizations
    /// with merchant countries in this list will be declined.
    /// </summary>
    public IReadOnlyList<MerchantCountryBlocked>? Blocked
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<MerchantCountryBlocked>>(
                "blocked"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<MerchantCountryBlocked>?>(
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

    public MerchantCountry() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public MerchantCountry(MerchantCountry merchantCountry)
        : base(merchantCountry) { }
#pragma warning restore CS8618

    public MerchantCountry(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    MerchantCountry(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MerchantCountryFromRaw.FromRawUnchecked"/>
    public static MerchantCountry FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class MerchantCountryFromRaw : IFromRawJson<MerchantCountry>
{
    /// <inheritdoc/>
    public MerchantCountry FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        MerchantCountry.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<MerchantCountryAllowed, MerchantCountryAllowedFromRaw>))]
public sealed record class MerchantCountryAllowed : JsonModel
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

    public MerchantCountryAllowed() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public MerchantCountryAllowed(MerchantCountryAllowed merchantCountryAllowed)
        : base(merchantCountryAllowed) { }
#pragma warning restore CS8618

    public MerchantCountryAllowed(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    MerchantCountryAllowed(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MerchantCountryAllowedFromRaw.FromRawUnchecked"/>
    public static MerchantCountryAllowed FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public MerchantCountryAllowed(string country)
        : this()
    {
        this.Country = country;
    }
}

class MerchantCountryAllowedFromRaw : IFromRawJson<MerchantCountryAllowed>
{
    /// <inheritdoc/>
    public MerchantCountryAllowed FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => MerchantCountryAllowed.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<MerchantCountryBlocked, MerchantCountryBlockedFromRaw>))]
public sealed record class MerchantCountryBlocked : JsonModel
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

    public MerchantCountryBlocked() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public MerchantCountryBlocked(MerchantCountryBlocked merchantCountryBlocked)
        : base(merchantCountryBlocked) { }
#pragma warning restore CS8618

    public MerchantCountryBlocked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    MerchantCountryBlocked(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MerchantCountryBlockedFromRaw.FromRawUnchecked"/>
    public static MerchantCountryBlocked FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public MerchantCountryBlocked(string country)
        : this()
    {
        this.Country = country;
    }
}

class MerchantCountryBlockedFromRaw : IFromRawJson<MerchantCountryBlocked>
{
    /// <inheritdoc/>
    public MerchantCountryBlocked FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => MerchantCountryBlocked.FromRawUnchecked(rawData);
}

/// <summary>
/// Controls how many times this card can be used.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Usage, UsageFromRaw>))]
public sealed record class Usage : JsonModel
{
    /// <summary>
    /// Whether the card is for a single use or multiple uses.
    /// </summary>
    public required ApiEnum<string, Category> Category
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Category>>("category");
        }
        init { this._rawData.Set("category", value); }
    }

    /// <summary>
    /// Controls for multi-use cards. Required if and only if `category` is `multi_use`.
    /// </summary>
    public MultiUse? MultiUse
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<MultiUse>("multi_use");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("multi_use", value);
        }
    }

    /// <summary>
    /// Controls for single-use cards. Required if and only if `category` is `single_use`.
    /// </summary>
    public SingleUse? SingleUse
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<SingleUse>("single_use");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("single_use", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Category.Validate();
        this.MultiUse?.Validate();
        this.SingleUse?.Validate();
    }

    public Usage() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Usage(Usage usage)
        : base(usage) { }
#pragma warning restore CS8618

    public Usage(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Usage(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UsageFromRaw.FromRawUnchecked"/>
    public static Usage FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public Usage(ApiEnum<string, Category> category)
        : this()
    {
        this.Category = category;
    }
}

class UsageFromRaw : IFromRawJson<Usage>
{
    /// <inheritdoc/>
    public Usage FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Usage.FromRawUnchecked(rawData);
}

/// <summary>
/// Whether the card is for a single use or multiple uses.
/// </summary>
[JsonConverter(typeof(CategoryConverter))]
public enum Category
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

sealed class CategoryConverter : JsonConverter<Category>
{
    public override Category Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "single_use" => Category.SingleUse,
            "multi_use" => Category.MultiUse,
            _ => (Category)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Category value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Category.SingleUse => "single_use",
                Category.MultiUse => "multi_use",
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
[JsonConverter(typeof(JsonModelConverter<MultiUse, MultiUseFromRaw>))]
public sealed record class MultiUse : JsonModel
{
    /// <summary>
    /// Spending limits for this card. The most restrictive limit applies if multiple
    /// limits match.
    /// </summary>
    public IReadOnlyList<SpendingLimit>? SpendingLimits
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<SpendingLimit>>(
                "spending_limits"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<SpendingLimit>?>(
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

    public MultiUse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public MultiUse(MultiUse multiUse)
        : base(multiUse) { }
#pragma warning restore CS8618

    public MultiUse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    MultiUse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MultiUseFromRaw.FromRawUnchecked"/>
    public static MultiUse FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class MultiUseFromRaw : IFromRawJson<MultiUse>
{
    /// <inheritdoc/>
    public MultiUse FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        MultiUse.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<SpendingLimit, SpendingLimitFromRaw>))]
public sealed record class SpendingLimit : JsonModel
{
    /// <summary>
    /// The interval at which the spending limit is enforced.
    /// </summary>
    public required ApiEnum<string, Interval> Interval
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Interval>>("interval");
        }
        init { this._rawData.Set("interval", value); }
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

    /// <summary>
    /// The Merchant Category Codes this spending limit applies to. If not set, the
    /// limit applies to all transactions.
    /// </summary>
    public IReadOnlyList<SpendingLimitMerchantCategoryCode>? MerchantCategoryCodes
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<SpendingLimitMerchantCategoryCode>
            >("merchant_category_codes");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<SpendingLimitMerchantCategoryCode>?>(
                "merchant_category_codes",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Interval.Validate();
        _ = this.SettlementAmount;
        foreach (var item in this.MerchantCategoryCodes ?? [])
        {
            item.Validate();
        }
    }

    public SpendingLimit() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SpendingLimit(SpendingLimit spendingLimit)
        : base(spendingLimit) { }
#pragma warning restore CS8618

    public SpendingLimit(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SpendingLimit(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SpendingLimitFromRaw.FromRawUnchecked"/>
    public static SpendingLimit FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SpendingLimitFromRaw : IFromRawJson<SpendingLimit>
{
    /// <inheritdoc/>
    public SpendingLimit FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        SpendingLimit.FromRawUnchecked(rawData);
}

/// <summary>
/// The interval at which the spending limit is enforced.
/// </summary>
[JsonConverter(typeof(IntervalConverter))]
public enum Interval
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

sealed class IntervalConverter : JsonConverter<Interval>
{
    public override Interval Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "all_time" => Interval.AllTime,
            "per_transaction" => Interval.PerTransaction,
            "per_day" => Interval.PerDay,
            "per_week" => Interval.PerWeek,
            "per_month" => Interval.PerMonth,
            _ => (Interval)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Interval value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Interval.AllTime => "all_time",
                Interval.PerTransaction => "per_transaction",
                Interval.PerDay => "per_day",
                Interval.PerWeek => "per_week",
                Interval.PerMonth => "per_month",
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
        SpendingLimitMerchantCategoryCode,
        SpendingLimitMerchantCategoryCodeFromRaw
    >)
)]
public sealed record class SpendingLimitMerchantCategoryCode : JsonModel
{
    /// <summary>
    /// The Merchant Category Code.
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

    public SpendingLimitMerchantCategoryCode() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SpendingLimitMerchantCategoryCode(
        SpendingLimitMerchantCategoryCode spendingLimitMerchantCategoryCode
    )
        : base(spendingLimitMerchantCategoryCode) { }
#pragma warning restore CS8618

    public SpendingLimitMerchantCategoryCode(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SpendingLimitMerchantCategoryCode(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SpendingLimitMerchantCategoryCodeFromRaw.FromRawUnchecked"/>
    public static SpendingLimitMerchantCategoryCode FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public SpendingLimitMerchantCategoryCode(string code)
        : this()
    {
        this.Code = code;
    }
}

class SpendingLimitMerchantCategoryCodeFromRaw : IFromRawJson<SpendingLimitMerchantCategoryCode>
{
    /// <inheritdoc/>
    public SpendingLimitMerchantCategoryCode FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SpendingLimitMerchantCategoryCode.FromRawUnchecked(rawData);
}

/// <summary>
/// Controls for single-use cards. Required if and only if `category` is `single_use`.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<SingleUse, SingleUseFromRaw>))]
public sealed record class SingleUse : JsonModel
{
    /// <summary>
    /// The settlement amount constraint for this single-use card.
    /// </summary>
    public required SettlementAmount SettlementAmount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<SettlementAmount>("settlement_amount");
        }
        init { this._rawData.Set("settlement_amount", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.SettlementAmount.Validate();
    }

    public SingleUse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SingleUse(SingleUse singleUse)
        : base(singleUse) { }
#pragma warning restore CS8618

    public SingleUse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SingleUse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SingleUseFromRaw.FromRawUnchecked"/>
    public static SingleUse FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public SingleUse(SettlementAmount settlementAmount)
        : this()
    {
        this.SettlementAmount = settlementAmount;
    }
}

class SingleUseFromRaw : IFromRawJson<SingleUse>
{
    /// <inheritdoc/>
    public SingleUse FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        SingleUse.FromRawUnchecked(rawData);
}

/// <summary>
/// The settlement amount constraint for this single-use card.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<SettlementAmount, SettlementAmountFromRaw>))]
public sealed record class SettlementAmount : JsonModel
{
    /// <summary>
    /// The operator used to compare the settlement amount.
    /// </summary>
    public required ApiEnum<string, Comparison> Comparison
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Comparison>>("comparison");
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

    public SettlementAmount() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SettlementAmount(SettlementAmount settlementAmount)
        : base(settlementAmount) { }
#pragma warning restore CS8618

    public SettlementAmount(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SettlementAmount(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SettlementAmountFromRaw.FromRawUnchecked"/>
    public static SettlementAmount FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SettlementAmountFromRaw : IFromRawJson<SettlementAmount>
{
    /// <inheritdoc/>
    public SettlementAmount FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        SettlementAmount.FromRawUnchecked(rawData);
}

/// <summary>
/// The operator used to compare the settlement amount.
/// </summary>
[JsonConverter(typeof(ComparisonConverter))]
public enum Comparison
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

sealed class ComparisonConverter : JsonConverter<Comparison>
{
    public override Comparison Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "equals" => Comparison.Equals,
            "less_than_or_equals" => Comparison.LessThanOrEquals,
            _ => (Comparison)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        Comparison value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Comparison.Equals => "equals",
                Comparison.LessThanOrEquals => "less_than_or_equals",
                _ => throw new IncreaseInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// The card's billing address. This is used in card authorizations to [validate
/// the address provided by the acquirer](/documentation/address-verification-system-codes-and-overrides).
/// If not provided, the address associated with the account's entity will be used.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<BillingAddress, BillingAddressFromRaw>))]
public sealed record class BillingAddress : JsonModel
{
    /// <summary>
    /// The city of the billing address.
    /// </summary>
    public required string City
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("city");
        }
        init { this._rawData.Set("city", value); }
    }

    /// <summary>
    /// The first line of the billing address.
    /// </summary>
    public required string Line1
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("line1");
        }
        init { this._rawData.Set("line1", value); }
    }

    /// <summary>
    /// The postal code of the billing address.
    /// </summary>
    public required string PostalCode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("postal_code");
        }
        init { this._rawData.Set("postal_code", value); }
    }

    /// <summary>
    /// The US state of the billing address.
    /// </summary>
    public required string State
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("state");
        }
        init { this._rawData.Set("state", value); }
    }

    /// <summary>
    /// The second line of the billing address.
    /// </summary>
    public string? Line2
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("line2");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("line2", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.City;
        _ = this.Line1;
        _ = this.PostalCode;
        _ = this.State;
        _ = this.Line2;
    }

    public BillingAddress() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BillingAddress(BillingAddress billingAddress)
        : base(billingAddress) { }
#pragma warning restore CS8618

    public BillingAddress(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BillingAddress(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BillingAddressFromRaw.FromRawUnchecked"/>
    public static BillingAddress FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BillingAddressFromRaw : IFromRawJson<BillingAddress>
{
    /// <inheritdoc/>
    public BillingAddress FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        BillingAddress.FromRawUnchecked(rawData);
}

/// <summary>
/// Details about the specific type of card program being created.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<CardProgram, CardProgramFromRaw>))]
public sealed record class CardProgram : JsonModel
{
    /// <summary>
    /// The type of card to create.
    /// </summary>
    public required ApiEnum<string, ProgramType> ProgramType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, ProgramType>>("program_type");
        }
        init { this._rawData.Set("program_type", value); }
    }

    /// <summary>
    /// Details for a Commercial Choice Omni card. Required if `program_type` is equal
    /// to `commercial_choice_omni`.
    /// </summary>
    public CommercialChoiceOmni? CommercialChoiceOmni
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CommercialChoiceOmni>("commercial_choice_omni");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("commercial_choice_omni", value);
        }
    }

    /// <summary>
    /// Details for a fleet card. Required if `program_type` is equal to `fleet`.
    /// </summary>
    public Fleet? Fleet
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Fleet>("fleet");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("fleet", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.ProgramType.Validate();
        this.CommercialChoiceOmni?.Validate();
        this.Fleet?.Validate();
    }

    public CardProgram() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CardProgram(CardProgram cardProgram)
        : base(cardProgram) { }
#pragma warning restore CS8618

    public CardProgram(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CardProgram(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CardProgramFromRaw.FromRawUnchecked"/>
    public static CardProgram FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CardProgram(ApiEnum<string, ProgramType> programType)
        : this()
    {
        this.ProgramType = programType;
    }
}

class CardProgramFromRaw : IFromRawJson<CardProgram>
{
    /// <inheritdoc/>
    public CardProgram FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        CardProgram.FromRawUnchecked(rawData);
}

/// <summary>
/// The type of card to create.
/// </summary>
[JsonConverter(typeof(ProgramTypeConverter))]
public enum ProgramType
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

sealed class ProgramTypeConverter : JsonConverter<ProgramType>
{
    public override ProgramType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "corporate_credit" => ProgramType.CorporateCredit,
            "corporate_prepaid" => ProgramType.CorporatePrepaid,
            "business_credit" => ProgramType.BusinessCredit,
            "business_debit" => ProgramType.BusinessDebit,
            "consumer_credit" => ProgramType.ConsumerCredit,
            "consumer_debit" => ProgramType.ConsumerDebit,
            "workplace_benefits_prepaid" => ProgramType.WorkplaceBenefitsPrepaid,
            "fleet" => ProgramType.Fleet,
            "commercial_choice_omni" => ProgramType.CommercialChoiceOmni,
            "employee_benefits_prepaid" => ProgramType.EmployeeBenefitsPrepaid,
            _ => (ProgramType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ProgramType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ProgramType.CorporateCredit => "corporate_credit",
                ProgramType.CorporatePrepaid => "corporate_prepaid",
                ProgramType.BusinessCredit => "business_credit",
                ProgramType.BusinessDebit => "business_debit",
                ProgramType.ConsumerCredit => "consumer_credit",
                ProgramType.ConsumerDebit => "consumer_debit",
                ProgramType.WorkplaceBenefitsPrepaid => "workplace_benefits_prepaid",
                ProgramType.Fleet => "fleet",
                ProgramType.CommercialChoiceOmni => "commercial_choice_omni",
                ProgramType.EmployeeBenefitsPrepaid => "employee_benefits_prepaid",
                _ => throw new IncreaseInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Details for a Commercial Choice Omni card. Required if `program_type` is equal
/// to `commercial_choice_omni`.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<CommercialChoiceOmni, CommercialChoiceOmniFromRaw>))]
public sealed record class CommercialChoiceOmni : JsonModel
{
    /// <summary>
    /// The interchange rate for the card as a string containing a decimal number.
    /// For example, 2.5% would be represented as "0.025". The rate must be one of
    /// the rates set up for your program, and is required if your program has more
    /// than one.
    /// </summary>
    public string? Rate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("rate");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("rate", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Rate;
    }

    public CommercialChoiceOmni() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CommercialChoiceOmni(CommercialChoiceOmni commercialChoiceOmni)
        : base(commercialChoiceOmni) { }
#pragma warning restore CS8618

    public CommercialChoiceOmni(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CommercialChoiceOmni(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CommercialChoiceOmniFromRaw.FromRawUnchecked"/>
    public static CommercialChoiceOmni FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CommercialChoiceOmniFromRaw : IFromRawJson<CommercialChoiceOmni>
{
    /// <inheritdoc/>
    public CommercialChoiceOmni FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CommercialChoiceOmni.FromRawUnchecked(rawData);
}

/// <summary>
/// Details for a fleet card. Required if `program_type` is equal to `fleet`.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Fleet, FleetFromRaw>))]
public sealed record class Fleet : JsonModel
{
    /// <summary>
    /// The data the terminal prompts the cardholder for when the card is used, in
    /// order. The cardholder enters each value as digits and can skip a prompt. If
    /// not provided, the cardholder is not prompted.
    /// </summary>
    public IReadOnlyList<Prompt>? Prompts
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<Prompt>>("prompts");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<Prompt>?>(
                "prompts",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Restricts what the card can be used to purchase at fuel merchants. The restrictions
    /// are enforced by terminals that support Visa Fleet chip cards. If not provided,
    /// the card is not restricted.
    /// </summary>
    public PurchaseRestrictions? PurchaseRestrictions
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<PurchaseRestrictions>("purchase_restrictions");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("purchase_restrictions", value);
        }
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

    public Fleet() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Fleet(Fleet fleet)
        : base(fleet) { }
#pragma warning restore CS8618

    public Fleet(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Fleet(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="FleetFromRaw.FromRawUnchecked"/>
    public static Fleet FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class FleetFromRaw : IFromRawJson<Fleet>
{
    /// <inheritdoc/>
    public Fleet FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Fleet.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<Prompt, PromptFromRaw>))]
public sealed record class Prompt : JsonModel
{
    /// <summary>
    /// The data to prompt for. Each category can only be prompted for once, and
    /// only one of `generic_identifier`, `vehicle_identifier`, and `driver_identifier`
    /// can be prompted for.
    /// </summary>
    public required ApiEnum<string, PromptCategory> Category
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, PromptCategory>>("category");
        }
        init { this._rawData.Set("category", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Category.Validate();
    }

    public Prompt() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Prompt(Prompt prompt)
        : base(prompt) { }
#pragma warning restore CS8618

    public Prompt(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Prompt(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PromptFromRaw.FromRawUnchecked"/>
    public static Prompt FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public Prompt(ApiEnum<string, PromptCategory> category)
        : this()
    {
        this.Category = category;
    }
}

class PromptFromRaw : IFromRawJson<Prompt>
{
    /// <inheritdoc/>
    public Prompt FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Prompt.FromRawUnchecked(rawData);
}

/// <summary>
/// The data to prompt for. Each category can only be prompted for once, and only
/// one of `generic_identifier`, `vehicle_identifier`, and `driver_identifier` can
/// be prompted for.
/// </summary>
[JsonConverter(typeof(PromptCategoryConverter))]
public enum PromptCategory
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

sealed class PromptCategoryConverter : JsonConverter<PromptCategory>
{
    public override PromptCategory Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "generic_identifier" => PromptCategory.GenericIdentifier,
            "vehicle_identifier" => PromptCategory.VehicleIdentifier,
            "driver_identifier" => PromptCategory.DriverIdentifier,
            "odometer_reading" => PromptCategory.OdometerReading,
            "trailer_number" => PromptCategory.TrailerNumber,
            "employee_number" => PromptCategory.EmployeeNumber,
            "work_order_or_purchase_order_number" => PromptCategory.WorkOrderOrPurchaseOrderNumber,
            _ => (PromptCategory)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PromptCategory value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PromptCategory.GenericIdentifier => "generic_identifier",
                PromptCategory.VehicleIdentifier => "vehicle_identifier",
                PromptCategory.DriverIdentifier => "driver_identifier",
                PromptCategory.OdometerReading => "odometer_reading",
                PromptCategory.TrailerNumber => "trailer_number",
                PromptCategory.EmployeeNumber => "employee_number",
                PromptCategory.WorkOrderOrPurchaseOrderNumber =>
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
/// Restricts what the card can be used to purchase at fuel merchants. The restrictions
/// are enforced by terminals that support Visa Fleet chip cards. If not provided,
/// the card is not restricted.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<PurchaseRestrictions, PurchaseRestrictionsFromRaw>))]
public sealed record class PurchaseRestrictions : JsonModel
{
    /// <summary>
    /// The categories of products and services the card can be used to purchase.
    /// Purchases in every other category are restricted.
    /// </summary>
    public required IReadOnlyList<AllowedCategory> AllowedCategories
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<AllowedCategory>>(
                "allowed_categories"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<AllowedCategory>>(
                "allowed_categories",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The grades of gasoline the card can be used to purchase. Requires `gasoline`
    /// to be an allowed category. If not provided, every grade is allowed.
    /// </summary>
    public IReadOnlyList<AllowedGasolineGrade>? AllowedGasolineGrades
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<AllowedGasolineGrade>>(
                "allowed_gasoline_grades"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<AllowedGasolineGrade>?>(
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

    public PurchaseRestrictions() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PurchaseRestrictions(PurchaseRestrictions purchaseRestrictions)
        : base(purchaseRestrictions) { }
#pragma warning restore CS8618

    public PurchaseRestrictions(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PurchaseRestrictions(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PurchaseRestrictionsFromRaw.FromRawUnchecked"/>
    public static PurchaseRestrictions FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public PurchaseRestrictions(IReadOnlyList<AllowedCategory> allowedCategories)
        : this()
    {
        this.AllowedCategories = allowedCategories;
    }
}

class PurchaseRestrictionsFromRaw : IFromRawJson<PurchaseRestrictions>
{
    /// <inheritdoc/>
    public PurchaseRestrictions FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => PurchaseRestrictions.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<AllowedCategory, AllowedCategoryFromRaw>))]
public sealed record class AllowedCategory : JsonModel
{
    /// <summary>
    /// The category that is allowed.
    /// </summary>
    public required ApiEnum<string, AllowedCategoryCategory> Category
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, AllowedCategoryCategory>>(
                "category"
            );
        }
        init { this._rawData.Set("category", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Category.Validate();
    }

    public AllowedCategory() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public AllowedCategory(AllowedCategory allowedCategory)
        : base(allowedCategory) { }
#pragma warning restore CS8618

    public AllowedCategory(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    AllowedCategory(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="AllowedCategoryFromRaw.FromRawUnchecked"/>
    public static AllowedCategory FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public AllowedCategory(ApiEnum<string, AllowedCategoryCategory> category)
        : this()
    {
        this.Category = category;
    }
}

class AllowedCategoryFromRaw : IFromRawJson<AllowedCategory>
{
    /// <inheritdoc/>
    public AllowedCategory FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        AllowedCategory.FromRawUnchecked(rawData);
}

/// <summary>
/// The category that is allowed.
/// </summary>
[JsonConverter(typeof(AllowedCategoryCategoryConverter))]
public enum AllowedCategoryCategory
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

sealed class AllowedCategoryCategoryConverter : JsonConverter<AllowedCategoryCategory>
{
    public override AllowedCategoryCategory Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "gasoline" => AllowedCategoryCategory.Gasoline,
            "diesel" => AllowedCategoryCategory.Diesel,
            "off_road_fuel" => AllowedCategoryCategory.OffRoadFuel,
            "electric_vehicle_charging" => AllowedCategoryCategory.ElectricVehicleCharging,
            "natural_gas" => AllowedCategoryCategory.NaturalGas,
            "kerosene" => AllowedCategoryCategory.Kerosene,
            "aviation_fuel" => AllowedCategoryCategory.AviationFuel,
            "marine_fuel" => AllowedCategoryCategory.MarineFuel,
            "packaged_fuel" => AllowedCategoryCategory.PackagedFuel,
            "vehicle_products_and_services" => AllowedCategoryCategory.VehicleProductsAndServices,
            "aviation_products_and_services" => AllowedCategoryCategory.AviationProductsAndServices,
            "marine_products_and_services" => AllowedCategoryCategory.MarineProductsAndServices,
            "merchandise" => AllowedCategoryCategory.Merchandise,
            "store_services" => AllowedCategoryCategory.StoreServices,
            "tobacco" => AllowedCategoryCategory.Tobacco,
            "alcohol" => AllowedCategoryCategory.Alcohol,
            "food" => AllowedCategoryCategory.Food,
            "lottery" => AllowedCategoryCategory.Lottery,
            "money_orders" => AllowedCategoryCategory.MoneyOrders,
            "health_and_beauty" => AllowedCategoryCategory.HealthAndBeauty,
            "general_publications" => AllowedCategoryCategory.GeneralPublications,
            "prepaid_and_bill_pay" => AllowedCategoryCategory.PrepaidAndBillPay,
            "cannabinoids" => AllowedCategoryCategory.Cannabinoids,
            _ => (AllowedCategoryCategory)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        AllowedCategoryCategory value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                AllowedCategoryCategory.Gasoline => "gasoline",
                AllowedCategoryCategory.Diesel => "diesel",
                AllowedCategoryCategory.OffRoadFuel => "off_road_fuel",
                AllowedCategoryCategory.ElectricVehicleCharging => "electric_vehicle_charging",
                AllowedCategoryCategory.NaturalGas => "natural_gas",
                AllowedCategoryCategory.Kerosene => "kerosene",
                AllowedCategoryCategory.AviationFuel => "aviation_fuel",
                AllowedCategoryCategory.MarineFuel => "marine_fuel",
                AllowedCategoryCategory.PackagedFuel => "packaged_fuel",
                AllowedCategoryCategory.VehicleProductsAndServices =>
                    "vehicle_products_and_services",
                AllowedCategoryCategory.AviationProductsAndServices =>
                    "aviation_products_and_services",
                AllowedCategoryCategory.MarineProductsAndServices => "marine_products_and_services",
                AllowedCategoryCategory.Merchandise => "merchandise",
                AllowedCategoryCategory.StoreServices => "store_services",
                AllowedCategoryCategory.Tobacco => "tobacco",
                AllowedCategoryCategory.Alcohol => "alcohol",
                AllowedCategoryCategory.Food => "food",
                AllowedCategoryCategory.Lottery => "lottery",
                AllowedCategoryCategory.MoneyOrders => "money_orders",
                AllowedCategoryCategory.HealthAndBeauty => "health_and_beauty",
                AllowedCategoryCategory.GeneralPublications => "general_publications",
                AllowedCategoryCategory.PrepaidAndBillPay => "prepaid_and_bill_pay",
                AllowedCategoryCategory.Cannabinoids => "cannabinoids",
                _ => throw new IncreaseInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(JsonModelConverter<AllowedGasolineGrade, AllowedGasolineGradeFromRaw>))]
public sealed record class AllowedGasolineGrade : JsonModel
{
    /// <summary>
    /// The grade of gasoline that is allowed.
    /// </summary>
    public required ApiEnum<string, Grade> Grade
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Grade>>("grade");
        }
        init { this._rawData.Set("grade", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Grade.Validate();
    }

    public AllowedGasolineGrade() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public AllowedGasolineGrade(AllowedGasolineGrade allowedGasolineGrade)
        : base(allowedGasolineGrade) { }
#pragma warning restore CS8618

    public AllowedGasolineGrade(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    AllowedGasolineGrade(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="AllowedGasolineGradeFromRaw.FromRawUnchecked"/>
    public static AllowedGasolineGrade FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public AllowedGasolineGrade(ApiEnum<string, Grade> grade)
        : this()
    {
        this.Grade = grade;
    }
}

class AllowedGasolineGradeFromRaw : IFromRawJson<AllowedGasolineGrade>
{
    /// <inheritdoc/>
    public AllowedGasolineGrade FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => AllowedGasolineGrade.FromRawUnchecked(rawData);
}

/// <summary>
/// The grade of gasoline that is allowed.
/// </summary>
[JsonConverter(typeof(GradeConverter))]
public enum Grade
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

sealed class GradeConverter : JsonConverter<Grade>
{
    public override Grade Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "regular" => Grade.Regular,
            "mid_or_plus" => Grade.MidOrPlus,
            "premium_or_super" => Grade.PremiumOrSuper,
            _ => (Grade)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Grade value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Grade.Regular => "regular",
                Grade.MidOrPlus => "mid_or_plus",
                Grade.PremiumOrSuper => "premium_or_super",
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
[JsonConverter(typeof(JsonModelConverter<CardholderName, CardholderNameFromRaw>))]
public sealed record class CardholderName : JsonModel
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
    public string? Middle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("middle");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("middle", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.First;
        _ = this.Last;
        _ = this.Middle;
    }

    public CardholderName() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CardholderName(CardholderName cardholderName)
        : base(cardholderName) { }
#pragma warning restore CS8618

    public CardholderName(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CardholderName(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CardholderNameFromRaw.FromRawUnchecked"/>
    public static CardholderName FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CardholderNameFromRaw : IFromRawJson<CardholderName>
{
    /// <inheritdoc/>
    public CardholderName FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        CardholderName.FromRawUnchecked(rawData);
}

/// <summary>
/// The contact information used in the two-factor steps for digital wallet card
/// creation. To add the card to a digital wallet, you may supply an email or phone
/// number with this request. Otherwise, subscribe and then action a Real Time Decision
/// with the category `digital_wallet_token_requested` or `digital_wallet_authentication_requested`.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<DigitalWallet, DigitalWalletFromRaw>))]
public sealed record class DigitalWallet : JsonModel
{
    /// <summary>
    /// The digital card profile assigned to this digital card.
    /// </summary>
    public string? DigitalCardProfileID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("digital_card_profile_id");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("digital_card_profile_id", value);
        }
    }

    /// <summary>
    /// An email address that can be used to contact and verify the cardholder via
    /// one-time passcode over email.
    /// </summary>
    public string? Email
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("email");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("email", value);
        }
    }

    /// <summary>
    /// A phone number that can be used to contact and verify the cardholder via
    /// one-time passcode over SMS. Accepts formats like `+14155550123`, `4155550123`,
    /// `415-555-0123`, or `(415) 555-0123`.
    /// </summary>
    public string? Phone
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("phone");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("phone", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.DigitalCardProfileID;
        _ = this.Email;
        _ = this.Phone;
    }

    public DigitalWallet() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public DigitalWallet(DigitalWallet digitalWallet)
        : base(digitalWallet) { }
#pragma warning restore CS8618

    public DigitalWallet(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    DigitalWallet(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="DigitalWalletFromRaw.FromRawUnchecked"/>
    public static DigitalWallet FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class DigitalWalletFromRaw : IFromRawJson<DigitalWallet>
{
    /// <inheritdoc/>
    public DigitalWallet FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        DigitalWallet.FromRawUnchecked(rawData);
}

/// <summary>
/// Details about the Card this Card replaces. Supply this when issuing a new Card
/// to take over from an existing one. The replaced Card is not canceled.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ReplacementFor, ReplacementForFromRaw>))]
public sealed record class ReplacementFor : JsonModel
{
    /// <summary>
    /// The identifier of the Card being replaced.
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
    /// Why the Card is being replaced. Only `expiring` notifies merchants that have
    /// the replaced Card on file of the new Card and moves Digital Wallet Tokens
    /// on the replaced Card that have not been deactivated to the new Card.
    /// </summary>
    public required ApiEnum<string, Reason> Reason
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Reason>>("reason");
        }
        init { this._rawData.Set("reason", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.CardID;
        this.Reason.Validate();
    }

    public ReplacementFor() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ReplacementFor(ReplacementFor replacementFor)
        : base(replacementFor) { }
#pragma warning restore CS8618

    public ReplacementFor(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ReplacementFor(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ReplacementForFromRaw.FromRawUnchecked"/>
    public static ReplacementFor FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ReplacementForFromRaw : IFromRawJson<ReplacementFor>
{
    /// <inheritdoc/>
    public ReplacementFor FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        ReplacementFor.FromRawUnchecked(rawData);
}

/// <summary>
/// Why the Card is being replaced. Only `expiring` notifies merchants that have
/// the replaced Card on file of the new Card and moves Digital Wallet Tokens on the
/// replaced Card that have not been deactivated to the new Card.
/// </summary>
[JsonConverter(typeof(ReasonConverter))]
public enum Reason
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

sealed class ReasonConverter : JsonConverter<Reason>
{
    public override Reason Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expiring" => Reason.Expiring,
            "lost" => Reason.Lost,
            "stolen" => Reason.Stolen,
            "fraud" => Reason.Fraud,
            _ => (Reason)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Reason value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Reason.Expiring => "expiring",
                Reason.Lost => "lost",
                Reason.Stolen => "stolen",
                Reason.Fraud => "fraud",
                _ => throw new IncreaseInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
