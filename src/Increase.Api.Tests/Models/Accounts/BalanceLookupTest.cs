using System.Text.Json;
using Increase.Api.Core;
using Increase.Api.Exceptions;
using Increase.Api.Models.Accounts;

namespace Increase.Api.Tests.Models.Accounts;

public class BalanceLookupTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BalanceLookup
        {
            AccountID = "account_in71c4amph0vgo2qllky",
            AvailableBalance = 100,
            CurrentBalance = 100,
            Type = BalanceLookupType.BalanceLookup,
        };

        string expectedAccountID = "account_in71c4amph0vgo2qllky";
        long expectedAvailableBalance = 100;
        long expectedCurrentBalance = 100;
        ApiEnum<string, BalanceLookupType> expectedType = BalanceLookupType.BalanceLookup;

        Assert.Equal(expectedAccountID, model.AccountID);
        Assert.Equal(expectedAvailableBalance, model.AvailableBalance);
        Assert.Equal(expectedCurrentBalance, model.CurrentBalance);
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BalanceLookup
        {
            AccountID = "account_in71c4amph0vgo2qllky",
            AvailableBalance = 100,
            CurrentBalance = 100,
            Type = BalanceLookupType.BalanceLookup,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BalanceLookup>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BalanceLookup
        {
            AccountID = "account_in71c4amph0vgo2qllky",
            AvailableBalance = 100,
            CurrentBalance = 100,
            Type = BalanceLookupType.BalanceLookup,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BalanceLookup>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedAccountID = "account_in71c4amph0vgo2qllky";
        long expectedAvailableBalance = 100;
        long expectedCurrentBalance = 100;
        ApiEnum<string, BalanceLookupType> expectedType = BalanceLookupType.BalanceLookup;

        Assert.Equal(expectedAccountID, deserialized.AccountID);
        Assert.Equal(expectedAvailableBalance, deserialized.AvailableBalance);
        Assert.Equal(expectedCurrentBalance, deserialized.CurrentBalance);
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BalanceLookup
        {
            AccountID = "account_in71c4amph0vgo2qllky",
            AvailableBalance = 100,
            CurrentBalance = 100,
            Type = BalanceLookupType.BalanceLookup,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BalanceLookup
        {
            AccountID = "account_in71c4amph0vgo2qllky",
            AvailableBalance = 100,
            CurrentBalance = 100,
            Type = BalanceLookupType.BalanceLookup,
        };

        BalanceLookup copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class BalanceLookupTypeTest : TestBase
{
    [Theory]
    [InlineData(BalanceLookupType.BalanceLookup)]
    public void Validation_Works(BalanceLookupType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BalanceLookupType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BalanceLookupType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<IncreaseInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BalanceLookupType.BalanceLookup)]
    public void SerializationRoundtrip_Works(BalanceLookupType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BalanceLookupType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, BalanceLookupType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BalanceLookupType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, BalanceLookupType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
