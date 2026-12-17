using System;
using System.Collections.Generic;
using System.Text.Json;
using Increase.Api.Core;
using Increase.Api.Exceptions;
using Increase.Api.Models.Accounts;

namespace Increase.Api.Tests.Models.Accounts;

public class AccountCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new AccountCreateParams
        {
            Name = "New Account!",
            EntityID = "entity_n8y8tnk2p9339ti393yi",
            Funding = Funding.Loan,
            InformationalEntityID = "informational_entity_id",
            Loan = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            ProgramID = "program_i2v2os4mwza1oetokh9i",
        };

        string expectedName = "New Account!";
        string expectedEntityID = "entity_n8y8tnk2p9339ti393yi";
        ApiEnum<string, Funding> expectedFunding = Funding.Loan;
        string expectedInformationalEntityID = "informational_entity_id";
        Dictionary<string, JsonElement> expectedLoan = new()
        {
            { "foo", JsonSerializer.SerializeToElement("bar") },
        };
        string expectedProgramID = "program_i2v2os4mwza1oetokh9i";

        Assert.Equal(expectedName, parameters.Name);
        Assert.Equal(expectedEntityID, parameters.EntityID);
        Assert.Equal(expectedFunding, parameters.Funding);
        Assert.Equal(expectedInformationalEntityID, parameters.InformationalEntityID);
        Assert.NotNull(parameters.Loan);
        Assert.Equal(expectedLoan.Count, parameters.Loan.Count);
        foreach (var item in expectedLoan)
        {
            Assert.True(parameters.Loan.TryGetValue(item.Key, out var value));

            Assert.True(JsonElement.DeepEquals(value, parameters.Loan[item.Key]));
        }
        Assert.Equal(expectedProgramID, parameters.ProgramID);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new AccountCreateParams { Name = "New Account!" };

        Assert.Null(parameters.EntityID);
        Assert.False(parameters.RawBodyData.ContainsKey("entity_id"));
        Assert.Null(parameters.Funding);
        Assert.False(parameters.RawBodyData.ContainsKey("funding"));
        Assert.Null(parameters.InformationalEntityID);
        Assert.False(parameters.RawBodyData.ContainsKey("informational_entity_id"));
        Assert.Null(parameters.Loan);
        Assert.False(parameters.RawBodyData.ContainsKey("loan"));
        Assert.Null(parameters.ProgramID);
        Assert.False(parameters.RawBodyData.ContainsKey("program_id"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new AccountCreateParams
        {
            Name = "New Account!",

            // Null should be interpreted as omitted for these properties
            EntityID = null,
            Funding = null,
            InformationalEntityID = null,
            Loan = null,
            ProgramID = null,
        };

        Assert.Null(parameters.EntityID);
        Assert.False(parameters.RawBodyData.ContainsKey("entity_id"));
        Assert.Null(parameters.Funding);
        Assert.False(parameters.RawBodyData.ContainsKey("funding"));
        Assert.Null(parameters.InformationalEntityID);
        Assert.False(parameters.RawBodyData.ContainsKey("informational_entity_id"));
        Assert.Null(parameters.Loan);
        Assert.False(parameters.RawBodyData.ContainsKey("loan"));
        Assert.Null(parameters.ProgramID);
        Assert.False(parameters.RawBodyData.ContainsKey("program_id"));
    }

    [Fact]
    public void Url_Works()
    {
        AccountCreateParams parameters = new() { Name = "New Account!" };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(TestBase.UrisEqual(new Uri("https://api.increase.com/accounts"), url));
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new AccountCreateParams
        {
            Name = "New Account!",
            EntityID = "entity_n8y8tnk2p9339ti393yi",
            Funding = Funding.Loan,
            InformationalEntityID = "informational_entity_id",
            Loan = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            ProgramID = "program_i2v2os4mwza1oetokh9i",
        };

        AccountCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class FundingTest : TestBase
{
    [Theory]
    [InlineData(Funding.Loan)]
    [InlineData(Funding.Deposits)]
    public void Validation_Works(Funding rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Funding> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Funding>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<IncreaseInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Funding.Loan)]
    [InlineData(Funding.Deposits)]
    public void SerializationRoundtrip_Works(Funding rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Funding> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Funding>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Funding>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Funding>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
