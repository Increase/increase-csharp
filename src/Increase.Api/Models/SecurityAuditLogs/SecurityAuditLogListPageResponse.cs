using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Increase.Api.Core;

namespace Increase.Api.Models.SecurityAuditLogs;

/// <summary>
/// A list of Security Audit Log objects.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SecurityAuditLogListPageResponse,
        SecurityAuditLogListPageResponseFromRaw
    >)
)]
public sealed record class SecurityAuditLogListPageResponse : JsonModel
{
    /// <summary>
    /// The contents of the list.
    /// </summary>
    public required IReadOnlyList<SecurityAuditLog> Data
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<SecurityAuditLog>>("data");
        }
        init
        {
            this._rawData.Set<ImmutableArray<SecurityAuditLog>>(
                "data",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// A pointer to a place in the list. Pass this as the `cursor` parameter to retrieve
    /// the next page of results. If there are no more results, the value will be `null`.
    /// </summary>
    public required string? NextCursor
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("next_cursor");
        }
        init { this._rawData.Set("next_cursor", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Data)
        {
            item.Validate();
        }
        _ = this.NextCursor;
    }

    public SecurityAuditLogListPageResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SecurityAuditLogListPageResponse(
        SecurityAuditLogListPageResponse securityAuditLogListPageResponse
    )
        : base(securityAuditLogListPageResponse) { }
#pragma warning restore CS8618

    public SecurityAuditLogListPageResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SecurityAuditLogListPageResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SecurityAuditLogListPageResponseFromRaw.FromRawUnchecked"/>
    public static SecurityAuditLogListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SecurityAuditLogListPageResponseFromRaw : IFromRawJson<SecurityAuditLogListPageResponse>
{
    /// <inheritdoc/>
    public SecurityAuditLogListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SecurityAuditLogListPageResponse.FromRawUnchecked(rawData);
}
