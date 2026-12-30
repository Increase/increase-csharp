using System;
using System.Text.Json;
using Increase.Api.Core;
using Increase.Api.Exceptions;
using Accounts = Increase.Api.Models.Accounts;

namespace Increase.Api.Tests.Models.Accounts;

public class AccountTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Accounts::Account
        {
            ID = "account_in71c4amph0vgo2qllky",
            AccountRevenueRate = null,
            Bank = Accounts::Bank.IncreaseBank,
            ClosedAt = null,
            CreatedAt = DateTimeOffset.Parse("2020-01-31T23:59:59Z"),
            Currency = Accounts::Currency.Usd,
            EntityID = "entity_n8y8tnk2p9339ti393yi",
            Funding = Accounts::AccountFunding.Deposits,
            IdempotencyKey = null,
            InformationalEntityID = null,
            InterestRate = "0.055",
            Name = "My first account!",
            ProgramID = "program_i2v2os4mwza1oetokh9i",
            Restrictions = new()
            {
                Category = Accounts::Category.NoWithdrawals,
                RestrictedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Status = Accounts::AccountStatus.Open,
            Type = Accounts::Type.Account,
        };

        string expectedID = "account_in71c4amph0vgo2qllky";
        ApiEnum<string, Accounts::Bank> expectedBank = Accounts::Bank.IncreaseBank;
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2020-01-31T23:59:59Z");
        ApiEnum<string, Accounts::Currency> expectedCurrency = Accounts::Currency.Usd;
        string expectedEntityID = "entity_n8y8tnk2p9339ti393yi";
        ApiEnum<string, Accounts::AccountFunding> expectedFunding =
            Accounts::AccountFunding.Deposits;
        string expectedInterestRate = "0.055";
        string expectedName = "My first account!";
        string expectedProgramID = "program_i2v2os4mwza1oetokh9i";
        Accounts::Restrictions expectedRestrictions = new()
        {
            Category = Accounts::Category.NoWithdrawals,
            RestrictedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        ApiEnum<string, Accounts::AccountStatus> expectedStatus = Accounts::AccountStatus.Open;
        ApiEnum<string, Accounts::Type> expectedType = Accounts::Type.Account;

        Assert.Equal(expectedID, model.ID);
        Assert.Null(model.AccountRevenueRate);
        Assert.Equal(expectedBank, model.Bank);
        Assert.Null(model.ClosedAt);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedEntityID, model.EntityID);
        Assert.Equal(expectedFunding, model.Funding);
        Assert.Null(model.IdempotencyKey);
        Assert.Null(model.InformationalEntityID);
        Assert.Equal(expectedInterestRate, model.InterestRate);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedProgramID, model.ProgramID);
        Assert.Equal(expectedRestrictions, model.Restrictions);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Accounts::Account
        {
            ID = "account_in71c4amph0vgo2qllky",
            AccountRevenueRate = null,
            Bank = Accounts::Bank.IncreaseBank,
            ClosedAt = null,
            CreatedAt = DateTimeOffset.Parse("2020-01-31T23:59:59Z"),
            Currency = Accounts::Currency.Usd,
            EntityID = "entity_n8y8tnk2p9339ti393yi",
            Funding = Accounts::AccountFunding.Deposits,
            IdempotencyKey = null,
            InformationalEntityID = null,
            InterestRate = "0.055",
            Name = "My first account!",
            ProgramID = "program_i2v2os4mwza1oetokh9i",
            Restrictions = new()
            {
                Category = Accounts::Category.NoWithdrawals,
                RestrictedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Status = Accounts::AccountStatus.Open,
            Type = Accounts::Type.Account,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Accounts::Account>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Accounts::Account
        {
            ID = "account_in71c4amph0vgo2qllky",
            AccountRevenueRate = null,
            Bank = Accounts::Bank.IncreaseBank,
            ClosedAt = null,
            CreatedAt = DateTimeOffset.Parse("2020-01-31T23:59:59Z"),
            Currency = Accounts::Currency.Usd,
            EntityID = "entity_n8y8tnk2p9339ti393yi",
            Funding = Accounts::AccountFunding.Deposits,
            IdempotencyKey = null,
            InformationalEntityID = null,
            InterestRate = "0.055",
            Name = "My first account!",
            ProgramID = "program_i2v2os4mwza1oetokh9i",
            Restrictions = new()
            {
                Category = Accounts::Category.NoWithdrawals,
                RestrictedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Status = Accounts::AccountStatus.Open,
            Type = Accounts::Type.Account,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Accounts::Account>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "account_in71c4amph0vgo2qllky";
        ApiEnum<string, Accounts::Bank> expectedBank = Accounts::Bank.IncreaseBank;
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2020-01-31T23:59:59Z");
        ApiEnum<string, Accounts::Currency> expectedCurrency = Accounts::Currency.Usd;
        string expectedEntityID = "entity_n8y8tnk2p9339ti393yi";
        ApiEnum<string, Accounts::AccountFunding> expectedFunding =
            Accounts::AccountFunding.Deposits;
        string expectedInterestRate = "0.055";
        string expectedName = "My first account!";
        string expectedProgramID = "program_i2v2os4mwza1oetokh9i";
        Accounts::Restrictions expectedRestrictions = new()
        {
            Category = Accounts::Category.NoWithdrawals,
            RestrictedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        ApiEnum<string, Accounts::AccountStatus> expectedStatus = Accounts::AccountStatus.Open;
        ApiEnum<string, Accounts::Type> expectedType = Accounts::Type.Account;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Null(deserialized.AccountRevenueRate);
        Assert.Equal(expectedBank, deserialized.Bank);
        Assert.Null(deserialized.ClosedAt);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedEntityID, deserialized.EntityID);
        Assert.Equal(expectedFunding, deserialized.Funding);
        Assert.Null(deserialized.IdempotencyKey);
        Assert.Null(deserialized.InformationalEntityID);
        Assert.Equal(expectedInterestRate, deserialized.InterestRate);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedProgramID, deserialized.ProgramID);
        Assert.Equal(expectedRestrictions, deserialized.Restrictions);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Accounts::Account
        {
            ID = "account_in71c4amph0vgo2qllky",
            AccountRevenueRate = null,
            Bank = Accounts::Bank.IncreaseBank,
            ClosedAt = null,
            CreatedAt = DateTimeOffset.Parse("2020-01-31T23:59:59Z"),
            Currency = Accounts::Currency.Usd,
            EntityID = "entity_n8y8tnk2p9339ti393yi",
            Funding = Accounts::AccountFunding.Deposits,
            IdempotencyKey = null,
            InformationalEntityID = null,
            InterestRate = "0.055",
            Name = "My first account!",
            ProgramID = "program_i2v2os4mwza1oetokh9i",
            Restrictions = new()
            {
                Category = Accounts::Category.NoWithdrawals,
                RestrictedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Status = Accounts::AccountStatus.Open,
            Type = Accounts::Type.Account,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Accounts::Account
        {
            ID = "account_in71c4amph0vgo2qllky",
            AccountRevenueRate = null,
            Bank = Accounts::Bank.IncreaseBank,
            ClosedAt = null,
            CreatedAt = DateTimeOffset.Parse("2020-01-31T23:59:59Z"),
            Currency = Accounts::Currency.Usd,
            EntityID = "entity_n8y8tnk2p9339ti393yi",
            Funding = Accounts::AccountFunding.Deposits,
            IdempotencyKey = null,
            InformationalEntityID = null,
            InterestRate = "0.055",
            Name = "My first account!",
            ProgramID = "program_i2v2os4mwza1oetokh9i",
            Restrictions = new()
            {
                Category = Accounts::Category.NoWithdrawals,
                RestrictedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Status = Accounts::AccountStatus.Open,
            Type = Accounts::Type.Account,
        };

        Accounts::Account copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class BankTest : TestBase
{
    [Theory]
    [InlineData(Accounts::Bank.CoreBank)]
    [InlineData(Accounts::Bank.FirstInternetBank)]
    [InlineData(Accounts::Bank.GrasshopperBank)]
    [InlineData(Accounts::Bank.IncreaseBank)]
    public void Validation_Works(Accounts::Bank rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Accounts::Bank> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Accounts::Bank>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<IncreaseInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Accounts::Bank.CoreBank)]
    [InlineData(Accounts::Bank.FirstInternetBank)]
    [InlineData(Accounts::Bank.GrasshopperBank)]
    [InlineData(Accounts::Bank.IncreaseBank)]
    public void SerializationRoundtrip_Works(Accounts::Bank rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Accounts::Bank> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Accounts::Bank>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Accounts::Bank>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Accounts::Bank>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class CurrencyTest : TestBase
{
    [Theory]
    [InlineData(Accounts::Currency.Usd)]
    public void Validation_Works(Accounts::Currency rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Accounts::Currency> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Accounts::Currency>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<IncreaseInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Accounts::Currency.Usd)]
    public void SerializationRoundtrip_Works(Accounts::Currency rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Accounts::Currency> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Accounts::Currency>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Accounts::Currency>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Accounts::Currency>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class AccountFundingTest : TestBase
{
    [Theory]
    [InlineData(Accounts::AccountFunding.Loan)]
    [InlineData(Accounts::AccountFunding.Deposits)]
    public void Validation_Works(Accounts::AccountFunding rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Accounts::AccountFunding> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Accounts::AccountFunding>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<IncreaseInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Accounts::AccountFunding.Loan)]
    [InlineData(Accounts::AccountFunding.Deposits)]
    public void SerializationRoundtrip_Works(Accounts::AccountFunding rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Accounts::AccountFunding> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Accounts::AccountFunding>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Accounts::AccountFunding>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Accounts::AccountFunding>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class RestrictionsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Accounts::Restrictions
        {
            Category = Accounts::Category.NoWithdrawals,
            RestrictedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        ApiEnum<string, Accounts::Category> expectedCategory = Accounts::Category.NoWithdrawals;
        DateTimeOffset expectedRestrictedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedCategory, model.Category);
        Assert.Equal(expectedRestrictedAt, model.RestrictedAt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Accounts::Restrictions
        {
            Category = Accounts::Category.NoWithdrawals,
            RestrictedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Accounts::Restrictions>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Accounts::Restrictions
        {
            Category = Accounts::Category.NoWithdrawals,
            RestrictedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Accounts::Restrictions>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, Accounts::Category> expectedCategory = Accounts::Category.NoWithdrawals;
        DateTimeOffset expectedRestrictedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedCategory, deserialized.Category);
        Assert.Equal(expectedRestrictedAt, deserialized.RestrictedAt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Accounts::Restrictions
        {
            Category = Accounts::Category.NoWithdrawals,
            RestrictedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Accounts::Restrictions
        {
            Category = Accounts::Category.NoWithdrawals,
            RestrictedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        Accounts::Restrictions copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CategoryTest : TestBase
{
    [Theory]
    [InlineData(Accounts::Category.NoWithdrawals)]
    [InlineData(Accounts::Category.NoActivity)]
    public void Validation_Works(Accounts::Category rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Accounts::Category> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Accounts::Category>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<IncreaseInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Accounts::Category.NoWithdrawals)]
    [InlineData(Accounts::Category.NoActivity)]
    public void SerializationRoundtrip_Works(Accounts::Category rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Accounts::Category> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Accounts::Category>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Accounts::Category>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Accounts::Category>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class AccountStatusTest : TestBase
{
    [Theory]
    [InlineData(Accounts::AccountStatus.Closed)]
    [InlineData(Accounts::AccountStatus.Open)]
    public void Validation_Works(Accounts::AccountStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Accounts::AccountStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Accounts::AccountStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<IncreaseInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Accounts::AccountStatus.Closed)]
    [InlineData(Accounts::AccountStatus.Open)]
    public void SerializationRoundtrip_Works(Accounts::AccountStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Accounts::AccountStatus> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Accounts::AccountStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Accounts::AccountStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Accounts::AccountStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class TypeTest : TestBase
{
    [Theory]
    [InlineData(Accounts::Type.Account)]
    public void Validation_Works(Accounts::Type rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Accounts::Type> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Accounts::Type>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<IncreaseInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Accounts::Type.Account)]
    public void SerializationRoundtrip_Works(Accounts::Type rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Accounts::Type> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Accounts::Type>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Accounts::Type>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Accounts::Type>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
