using System;
using Increase.Api.Models.Accounts;

namespace Increase.Api.Tests.Models.Accounts;

public class AccountUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new AccountUpdateParams
        {
            AccountID = "account_in71c4amph0vgo2qllky",
            Name = "My renamed account",
        };

        string expectedAccountID = "account_in71c4amph0vgo2qllky";
        string expectedName = "My renamed account";

        Assert.Equal(expectedAccountID, parameters.AccountID);
        Assert.Equal(expectedName, parameters.Name);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new AccountUpdateParams { AccountID = "account_in71c4amph0vgo2qllky" };

        Assert.Null(parameters.Name);
        Assert.False(parameters.RawBodyData.ContainsKey("name"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new AccountUpdateParams
        {
            AccountID = "account_in71c4amph0vgo2qllky",

            // Null should be interpreted as omitted for these properties
            Name = null,
        };

        Assert.Null(parameters.Name);
        Assert.False(parameters.RawBodyData.ContainsKey("name"));
    }

    [Fact]
    public void Url_Works()
    {
        AccountUpdateParams parameters = new() { AccountID = "account_in71c4amph0vgo2qllky" };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://api.increase.com/accounts/account_in71c4amph0vgo2qllky"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new AccountUpdateParams
        {
            AccountID = "account_in71c4amph0vgo2qllky",
            Name = "My renamed account",
        };

        AccountUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
