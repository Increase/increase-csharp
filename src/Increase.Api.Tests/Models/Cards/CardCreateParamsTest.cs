using System;
using System.Collections.Generic;
using System.Text.Json;
using Increase.Api.Core;
using Increase.Api.Exceptions;
using Cards = Increase.Api.Models.Cards;

namespace Increase.Api.Tests.Models.Cards;

public class CardCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new Cards::CardCreateParams
        {
            AccountID = "account_in71c4amph0vgo2qllky",
            AuthorizationControls = new()
            {
                MerchantAcceptorIdentifier = new() { Allowed = [new("x")], Blocked = [new("x")] },
                MerchantCategoryCode = new() { Allowed = [new("0253")], Blocked = [new("0253")] },
                MerchantCountry = new() { Allowed = [new("xx")], Blocked = [new("xx")] },
                Usage = new()
                {
                    Category = Cards::Category.SingleUse,
                    MultiUse = new()
                    {
                        SpendingLimits =
                        [
                            new()
                            {
                                Interval = Cards::Interval.AllTime,
                                SettlementAmount = 0,
                                MerchantCategoryCodes = [new("0253")],
                            },
                        ],
                    },
                    SingleUse = new(
                        new Cards::SettlementAmount()
                        {
                            Comparison = Cards::Comparison.Equals,
                            Value = 0,
                        }
                    ),
                },
            },
            BillingAddress = new()
            {
                City = "x",
                Line1 = "x",
                PostalCode = "x",
                State = "x",
                Line2 = "x",
            },
            CardProgram = new()
            {
                ProgramType = Cards::ProgramType.CorporateCredit,
                CommercialChoiceOmni = new() { Rate = "-16699" },
                Fleet = new()
                {
                    Prompts = [new(Cards::PromptCategory.GenericIdentifier)],
                    PurchaseRestrictions = new()
                    {
                        AllowedCategories = [new(Cards::AllowedCategoryCategory.Gasoline)],
                        AllowedGasolineGrades = [new(Cards::Grade.Regular)],
                    },
                },
            },
            CardholderName = new()
            {
                First = "x",
                Last = "x",
                Middle = "x",
            },
            Description = "Card for Ian Crease",
            DigitalWallet = new()
            {
                DigitalCardProfileID = "digital_card_profile_id",
                Email = "dev@stainless.com",
                Phone = "x",
            },
            EntityID = "entity_id",
            ReplacementFor = new() { CardID = "card_id", Reason = Cards::Reason.Expiring },
        };

        string expectedAccountID = "account_in71c4amph0vgo2qllky";
        Cards::AuthorizationControls expectedAuthorizationControls = new()
        {
            MerchantAcceptorIdentifier = new() { Allowed = [new("x")], Blocked = [new("x")] },
            MerchantCategoryCode = new() { Allowed = [new("0253")], Blocked = [new("0253")] },
            MerchantCountry = new() { Allowed = [new("xx")], Blocked = [new("xx")] },
            Usage = new()
            {
                Category = Cards::Category.SingleUse,
                MultiUse = new()
                {
                    SpendingLimits =
                    [
                        new()
                        {
                            Interval = Cards::Interval.AllTime,
                            SettlementAmount = 0,
                            MerchantCategoryCodes = [new("0253")],
                        },
                    ],
                },
                SingleUse = new(
                    new Cards::SettlementAmount()
                    {
                        Comparison = Cards::Comparison.Equals,
                        Value = 0,
                    }
                ),
            },
        };
        Cards::BillingAddress expectedBillingAddress = new()
        {
            City = "x",
            Line1 = "x",
            PostalCode = "x",
            State = "x",
            Line2 = "x",
        };
        Cards::CardProgram expectedCardProgram = new()
        {
            ProgramType = Cards::ProgramType.CorporateCredit,
            CommercialChoiceOmni = new() { Rate = "-16699" },
            Fleet = new()
            {
                Prompts = [new(Cards::PromptCategory.GenericIdentifier)],
                PurchaseRestrictions = new()
                {
                    AllowedCategories = [new(Cards::AllowedCategoryCategory.Gasoline)],
                    AllowedGasolineGrades = [new(Cards::Grade.Regular)],
                },
            },
        };
        Cards::CardholderName expectedCardholderName = new()
        {
            First = "x",
            Last = "x",
            Middle = "x",
        };
        string expectedDescription = "Card for Ian Crease";
        Cards::DigitalWallet expectedDigitalWallet = new()
        {
            DigitalCardProfileID = "digital_card_profile_id",
            Email = "dev@stainless.com",
            Phone = "x",
        };
        string expectedEntityID = "entity_id";
        Cards::ReplacementFor expectedReplacementFor = new()
        {
            CardID = "card_id",
            Reason = Cards::Reason.Expiring,
        };

        Assert.Equal(expectedAccountID, parameters.AccountID);
        Assert.Equal(expectedAuthorizationControls, parameters.AuthorizationControls);
        Assert.Equal(expectedBillingAddress, parameters.BillingAddress);
        Assert.Equal(expectedCardProgram, parameters.CardProgram);
        Assert.Equal(expectedCardholderName, parameters.CardholderName);
        Assert.Equal(expectedDescription, parameters.Description);
        Assert.Equal(expectedDigitalWallet, parameters.DigitalWallet);
        Assert.Equal(expectedEntityID, parameters.EntityID);
        Assert.Equal(expectedReplacementFor, parameters.ReplacementFor);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new Cards::CardCreateParams { AccountID = "account_in71c4amph0vgo2qllky" };

        Assert.Null(parameters.AuthorizationControls);
        Assert.False(parameters.RawBodyData.ContainsKey("authorization_controls"));
        Assert.Null(parameters.BillingAddress);
        Assert.False(parameters.RawBodyData.ContainsKey("billing_address"));
        Assert.Null(parameters.CardProgram);
        Assert.False(parameters.RawBodyData.ContainsKey("card_program"));
        Assert.Null(parameters.CardholderName);
        Assert.False(parameters.RawBodyData.ContainsKey("cardholder_name"));
        Assert.Null(parameters.Description);
        Assert.False(parameters.RawBodyData.ContainsKey("description"));
        Assert.Null(parameters.DigitalWallet);
        Assert.False(parameters.RawBodyData.ContainsKey("digital_wallet"));
        Assert.Null(parameters.EntityID);
        Assert.False(parameters.RawBodyData.ContainsKey("entity_id"));
        Assert.Null(parameters.ReplacementFor);
        Assert.False(parameters.RawBodyData.ContainsKey("replacement_for"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new Cards::CardCreateParams
        {
            AccountID = "account_in71c4amph0vgo2qllky",

            // Null should be interpreted as omitted for these properties
            AuthorizationControls = null,
            BillingAddress = null,
            CardProgram = null,
            CardholderName = null,
            Description = null,
            DigitalWallet = null,
            EntityID = null,
            ReplacementFor = null,
        };

        Assert.Null(parameters.AuthorizationControls);
        Assert.False(parameters.RawBodyData.ContainsKey("authorization_controls"));
        Assert.Null(parameters.BillingAddress);
        Assert.False(parameters.RawBodyData.ContainsKey("billing_address"));
        Assert.Null(parameters.CardProgram);
        Assert.False(parameters.RawBodyData.ContainsKey("card_program"));
        Assert.Null(parameters.CardholderName);
        Assert.False(parameters.RawBodyData.ContainsKey("cardholder_name"));
        Assert.Null(parameters.Description);
        Assert.False(parameters.RawBodyData.ContainsKey("description"));
        Assert.Null(parameters.DigitalWallet);
        Assert.False(parameters.RawBodyData.ContainsKey("digital_wallet"));
        Assert.Null(parameters.EntityID);
        Assert.False(parameters.RawBodyData.ContainsKey("entity_id"));
        Assert.Null(parameters.ReplacementFor);
        Assert.False(parameters.RawBodyData.ContainsKey("replacement_for"));
    }

    [Fact]
    public void Url_Works()
    {
        Cards::CardCreateParams parameters = new() { AccountID = "account_in71c4amph0vgo2qllky" };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(TestBase.UrisEqual(new Uri("https://api.increase.com/cards"), url));
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new Cards::CardCreateParams
        {
            AccountID = "account_in71c4amph0vgo2qllky",
            AuthorizationControls = new()
            {
                MerchantAcceptorIdentifier = new() { Allowed = [new("x")], Blocked = [new("x")] },
                MerchantCategoryCode = new() { Allowed = [new("0253")], Blocked = [new("0253")] },
                MerchantCountry = new() { Allowed = [new("xx")], Blocked = [new("xx")] },
                Usage = new()
                {
                    Category = Cards::Category.SingleUse,
                    MultiUse = new()
                    {
                        SpendingLimits =
                        [
                            new()
                            {
                                Interval = Cards::Interval.AllTime,
                                SettlementAmount = 0,
                                MerchantCategoryCodes = [new("0253")],
                            },
                        ],
                    },
                    SingleUse = new(
                        new Cards::SettlementAmount()
                        {
                            Comparison = Cards::Comparison.Equals,
                            Value = 0,
                        }
                    ),
                },
            },
            BillingAddress = new()
            {
                City = "x",
                Line1 = "x",
                PostalCode = "x",
                State = "x",
                Line2 = "x",
            },
            CardProgram = new()
            {
                ProgramType = Cards::ProgramType.CorporateCredit,
                CommercialChoiceOmni = new() { Rate = "-16699" },
                Fleet = new()
                {
                    Prompts = [new(Cards::PromptCategory.GenericIdentifier)],
                    PurchaseRestrictions = new()
                    {
                        AllowedCategories = [new(Cards::AllowedCategoryCategory.Gasoline)],
                        AllowedGasolineGrades = [new(Cards::Grade.Regular)],
                    },
                },
            },
            CardholderName = new()
            {
                First = "x",
                Last = "x",
                Middle = "x",
            },
            Description = "Card for Ian Crease",
            DigitalWallet = new()
            {
                DigitalCardProfileID = "digital_card_profile_id",
                Email = "dev@stainless.com",
                Phone = "x",
            },
            EntityID = "entity_id",
            ReplacementFor = new() { CardID = "card_id", Reason = Cards::Reason.Expiring },
        };

        Cards::CardCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class AuthorizationControlsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::AuthorizationControls
        {
            MerchantAcceptorIdentifier = new() { Allowed = [new("x")], Blocked = [new("x")] },
            MerchantCategoryCode = new() { Allowed = [new("0253")], Blocked = [new("0253")] },
            MerchantCountry = new() { Allowed = [new("xx")], Blocked = [new("xx")] },
            Usage = new()
            {
                Category = Cards::Category.SingleUse,
                MultiUse = new()
                {
                    SpendingLimits =
                    [
                        new()
                        {
                            Interval = Cards::Interval.AllTime,
                            SettlementAmount = 0,
                            MerchantCategoryCodes = [new("0253")],
                        },
                    ],
                },
                SingleUse = new(
                    new Cards::SettlementAmount()
                    {
                        Comparison = Cards::Comparison.Equals,
                        Value = 0,
                    }
                ),
            },
        };

        Cards::MerchantAcceptorIdentifier expectedMerchantAcceptorIdentifier = new()
        {
            Allowed = [new("x")],
            Blocked = [new("x")],
        };
        Cards::MerchantCategoryCode expectedMerchantCategoryCode = new()
        {
            Allowed = [new("0253")],
            Blocked = [new("0253")],
        };
        Cards::MerchantCountry expectedMerchantCountry = new()
        {
            Allowed = [new("xx")],
            Blocked = [new("xx")],
        };
        Cards::Usage expectedUsage = new()
        {
            Category = Cards::Category.SingleUse,
            MultiUse = new()
            {
                SpendingLimits =
                [
                    new()
                    {
                        Interval = Cards::Interval.AllTime,
                        SettlementAmount = 0,
                        MerchantCategoryCodes = [new("0253")],
                    },
                ],
            },
            SingleUse = new(
                new Cards::SettlementAmount() { Comparison = Cards::Comparison.Equals, Value = 0 }
            ),
        };

        Assert.Equal(expectedMerchantAcceptorIdentifier, model.MerchantAcceptorIdentifier);
        Assert.Equal(expectedMerchantCategoryCode, model.MerchantCategoryCode);
        Assert.Equal(expectedMerchantCountry, model.MerchantCountry);
        Assert.Equal(expectedUsage, model.Usage);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::AuthorizationControls
        {
            MerchantAcceptorIdentifier = new() { Allowed = [new("x")], Blocked = [new("x")] },
            MerchantCategoryCode = new() { Allowed = [new("0253")], Blocked = [new("0253")] },
            MerchantCountry = new() { Allowed = [new("xx")], Blocked = [new("xx")] },
            Usage = new()
            {
                Category = Cards::Category.SingleUse,
                MultiUse = new()
                {
                    SpendingLimits =
                    [
                        new()
                        {
                            Interval = Cards::Interval.AllTime,
                            SettlementAmount = 0,
                            MerchantCategoryCodes = [new("0253")],
                        },
                    ],
                },
                SingleUse = new(
                    new Cards::SettlementAmount()
                    {
                        Comparison = Cards::Comparison.Equals,
                        Value = 0,
                    }
                ),
            },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::AuthorizationControls>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::AuthorizationControls
        {
            MerchantAcceptorIdentifier = new() { Allowed = [new("x")], Blocked = [new("x")] },
            MerchantCategoryCode = new() { Allowed = [new("0253")], Blocked = [new("0253")] },
            MerchantCountry = new() { Allowed = [new("xx")], Blocked = [new("xx")] },
            Usage = new()
            {
                Category = Cards::Category.SingleUse,
                MultiUse = new()
                {
                    SpendingLimits =
                    [
                        new()
                        {
                            Interval = Cards::Interval.AllTime,
                            SettlementAmount = 0,
                            MerchantCategoryCodes = [new("0253")],
                        },
                    ],
                },
                SingleUse = new(
                    new Cards::SettlementAmount()
                    {
                        Comparison = Cards::Comparison.Equals,
                        Value = 0,
                    }
                ),
            },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::AuthorizationControls>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        Cards::MerchantAcceptorIdentifier expectedMerchantAcceptorIdentifier = new()
        {
            Allowed = [new("x")],
            Blocked = [new("x")],
        };
        Cards::MerchantCategoryCode expectedMerchantCategoryCode = new()
        {
            Allowed = [new("0253")],
            Blocked = [new("0253")],
        };
        Cards::MerchantCountry expectedMerchantCountry = new()
        {
            Allowed = [new("xx")],
            Blocked = [new("xx")],
        };
        Cards::Usage expectedUsage = new()
        {
            Category = Cards::Category.SingleUse,
            MultiUse = new()
            {
                SpendingLimits =
                [
                    new()
                    {
                        Interval = Cards::Interval.AllTime,
                        SettlementAmount = 0,
                        MerchantCategoryCodes = [new("0253")],
                    },
                ],
            },
            SingleUse = new(
                new Cards::SettlementAmount() { Comparison = Cards::Comparison.Equals, Value = 0 }
            ),
        };

        Assert.Equal(expectedMerchantAcceptorIdentifier, deserialized.MerchantAcceptorIdentifier);
        Assert.Equal(expectedMerchantCategoryCode, deserialized.MerchantCategoryCode);
        Assert.Equal(expectedMerchantCountry, deserialized.MerchantCountry);
        Assert.Equal(expectedUsage, deserialized.Usage);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::AuthorizationControls
        {
            MerchantAcceptorIdentifier = new() { Allowed = [new("x")], Blocked = [new("x")] },
            MerchantCategoryCode = new() { Allowed = [new("0253")], Blocked = [new("0253")] },
            MerchantCountry = new() { Allowed = [new("xx")], Blocked = [new("xx")] },
            Usage = new()
            {
                Category = Cards::Category.SingleUse,
                MultiUse = new()
                {
                    SpendingLimits =
                    [
                        new()
                        {
                            Interval = Cards::Interval.AllTime,
                            SettlementAmount = 0,
                            MerchantCategoryCodes = [new("0253")],
                        },
                    ],
                },
                SingleUse = new(
                    new Cards::SettlementAmount()
                    {
                        Comparison = Cards::Comparison.Equals,
                        Value = 0,
                    }
                ),
            },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Cards::AuthorizationControls { };

        Assert.Null(model.MerchantAcceptorIdentifier);
        Assert.False(model.RawData.ContainsKey("merchant_acceptor_identifier"));
        Assert.Null(model.MerchantCategoryCode);
        Assert.False(model.RawData.ContainsKey("merchant_category_code"));
        Assert.Null(model.MerchantCountry);
        Assert.False(model.RawData.ContainsKey("merchant_country"));
        Assert.Null(model.Usage);
        Assert.False(model.RawData.ContainsKey("usage"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Cards::AuthorizationControls { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Cards::AuthorizationControls
        {
            // Null should be interpreted as omitted for these properties
            MerchantAcceptorIdentifier = null,
            MerchantCategoryCode = null,
            MerchantCountry = null,
            Usage = null,
        };

        Assert.Null(model.MerchantAcceptorIdentifier);
        Assert.False(model.RawData.ContainsKey("merchant_acceptor_identifier"));
        Assert.Null(model.MerchantCategoryCode);
        Assert.False(model.RawData.ContainsKey("merchant_category_code"));
        Assert.Null(model.MerchantCountry);
        Assert.False(model.RawData.ContainsKey("merchant_country"));
        Assert.Null(model.Usage);
        Assert.False(model.RawData.ContainsKey("usage"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Cards::AuthorizationControls
        {
            // Null should be interpreted as omitted for these properties
            MerchantAcceptorIdentifier = null,
            MerchantCategoryCode = null,
            MerchantCountry = null,
            Usage = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::AuthorizationControls
        {
            MerchantAcceptorIdentifier = new() { Allowed = [new("x")], Blocked = [new("x")] },
            MerchantCategoryCode = new() { Allowed = [new("0253")], Blocked = [new("0253")] },
            MerchantCountry = new() { Allowed = [new("xx")], Blocked = [new("xx")] },
            Usage = new()
            {
                Category = Cards::Category.SingleUse,
                MultiUse = new()
                {
                    SpendingLimits =
                    [
                        new()
                        {
                            Interval = Cards::Interval.AllTime,
                            SettlementAmount = 0,
                            MerchantCategoryCodes = [new("0253")],
                        },
                    ],
                },
                SingleUse = new(
                    new Cards::SettlementAmount()
                    {
                        Comparison = Cards::Comparison.Equals,
                        Value = 0,
                    }
                ),
            },
        };

        Cards::AuthorizationControls copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class MerchantAcceptorIdentifierTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::MerchantAcceptorIdentifier
        {
            Allowed = [new("x")],
            Blocked = [new("x")],
        };

        List<Cards::Allowed> expectedAllowed = [new("x")];
        List<Cards::Blocked> expectedBlocked = [new("x")];

        Assert.NotNull(model.Allowed);
        Assert.Equal(expectedAllowed.Count, model.Allowed.Count);
        for (int i = 0; i < expectedAllowed.Count; i++)
        {
            Assert.Equal(expectedAllowed[i], model.Allowed[i]);
        }
        Assert.NotNull(model.Blocked);
        Assert.Equal(expectedBlocked.Count, model.Blocked.Count);
        for (int i = 0; i < expectedBlocked.Count; i++)
        {
            Assert.Equal(expectedBlocked[i], model.Blocked[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::MerchantAcceptorIdentifier
        {
            Allowed = [new("x")],
            Blocked = [new("x")],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::MerchantAcceptorIdentifier>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::MerchantAcceptorIdentifier
        {
            Allowed = [new("x")],
            Blocked = [new("x")],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::MerchantAcceptorIdentifier>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<Cards::Allowed> expectedAllowed = [new("x")];
        List<Cards::Blocked> expectedBlocked = [new("x")];

        Assert.NotNull(deserialized.Allowed);
        Assert.Equal(expectedAllowed.Count, deserialized.Allowed.Count);
        for (int i = 0; i < expectedAllowed.Count; i++)
        {
            Assert.Equal(expectedAllowed[i], deserialized.Allowed[i]);
        }
        Assert.NotNull(deserialized.Blocked);
        Assert.Equal(expectedBlocked.Count, deserialized.Blocked.Count);
        for (int i = 0; i < expectedBlocked.Count; i++)
        {
            Assert.Equal(expectedBlocked[i], deserialized.Blocked[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::MerchantAcceptorIdentifier
        {
            Allowed = [new("x")],
            Blocked = [new("x")],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Cards::MerchantAcceptorIdentifier { };

        Assert.Null(model.Allowed);
        Assert.False(model.RawData.ContainsKey("allowed"));
        Assert.Null(model.Blocked);
        Assert.False(model.RawData.ContainsKey("blocked"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Cards::MerchantAcceptorIdentifier { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Cards::MerchantAcceptorIdentifier
        {
            // Null should be interpreted as omitted for these properties
            Allowed = null,
            Blocked = null,
        };

        Assert.Null(model.Allowed);
        Assert.False(model.RawData.ContainsKey("allowed"));
        Assert.Null(model.Blocked);
        Assert.False(model.RawData.ContainsKey("blocked"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Cards::MerchantAcceptorIdentifier
        {
            // Null should be interpreted as omitted for these properties
            Allowed = null,
            Blocked = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::MerchantAcceptorIdentifier
        {
            Allowed = [new("x")],
            Blocked = [new("x")],
        };

        Cards::MerchantAcceptorIdentifier copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class AllowedTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::Allowed { Identifier = "x" };

        string expectedIdentifier = "x";

        Assert.Equal(expectedIdentifier, model.Identifier);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::Allowed { Identifier = "x" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::Allowed>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::Allowed { Identifier = "x" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::Allowed>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedIdentifier = "x";

        Assert.Equal(expectedIdentifier, deserialized.Identifier);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::Allowed { Identifier = "x" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::Allowed { Identifier = "x" };

        Cards::Allowed copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class BlockedTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::Blocked { Identifier = "x" };

        string expectedIdentifier = "x";

        Assert.Equal(expectedIdentifier, model.Identifier);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::Blocked { Identifier = "x" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::Blocked>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::Blocked { Identifier = "x" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::Blocked>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedIdentifier = "x";

        Assert.Equal(expectedIdentifier, deserialized.Identifier);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::Blocked { Identifier = "x" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::Blocked { Identifier = "x" };

        Cards::Blocked copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class MerchantCategoryCodeTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::MerchantCategoryCode
        {
            Allowed = [new("0253")],
            Blocked = [new("0253")],
        };

        List<Cards::MerchantCategoryCodeAllowed> expectedAllowed = [new("0253")];
        List<Cards::MerchantCategoryCodeBlocked> expectedBlocked = [new("0253")];

        Assert.NotNull(model.Allowed);
        Assert.Equal(expectedAllowed.Count, model.Allowed.Count);
        for (int i = 0; i < expectedAllowed.Count; i++)
        {
            Assert.Equal(expectedAllowed[i], model.Allowed[i]);
        }
        Assert.NotNull(model.Blocked);
        Assert.Equal(expectedBlocked.Count, model.Blocked.Count);
        for (int i = 0; i < expectedBlocked.Count; i++)
        {
            Assert.Equal(expectedBlocked[i], model.Blocked[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::MerchantCategoryCode
        {
            Allowed = [new("0253")],
            Blocked = [new("0253")],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::MerchantCategoryCode>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::MerchantCategoryCode
        {
            Allowed = [new("0253")],
            Blocked = [new("0253")],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::MerchantCategoryCode>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<Cards::MerchantCategoryCodeAllowed> expectedAllowed = [new("0253")];
        List<Cards::MerchantCategoryCodeBlocked> expectedBlocked = [new("0253")];

        Assert.NotNull(deserialized.Allowed);
        Assert.Equal(expectedAllowed.Count, deserialized.Allowed.Count);
        for (int i = 0; i < expectedAllowed.Count; i++)
        {
            Assert.Equal(expectedAllowed[i], deserialized.Allowed[i]);
        }
        Assert.NotNull(deserialized.Blocked);
        Assert.Equal(expectedBlocked.Count, deserialized.Blocked.Count);
        for (int i = 0; i < expectedBlocked.Count; i++)
        {
            Assert.Equal(expectedBlocked[i], deserialized.Blocked[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::MerchantCategoryCode
        {
            Allowed = [new("0253")],
            Blocked = [new("0253")],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Cards::MerchantCategoryCode { };

        Assert.Null(model.Allowed);
        Assert.False(model.RawData.ContainsKey("allowed"));
        Assert.Null(model.Blocked);
        Assert.False(model.RawData.ContainsKey("blocked"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Cards::MerchantCategoryCode { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Cards::MerchantCategoryCode
        {
            // Null should be interpreted as omitted for these properties
            Allowed = null,
            Blocked = null,
        };

        Assert.Null(model.Allowed);
        Assert.False(model.RawData.ContainsKey("allowed"));
        Assert.Null(model.Blocked);
        Assert.False(model.RawData.ContainsKey("blocked"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Cards::MerchantCategoryCode
        {
            // Null should be interpreted as omitted for these properties
            Allowed = null,
            Blocked = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::MerchantCategoryCode
        {
            Allowed = [new("0253")],
            Blocked = [new("0253")],
        };

        Cards::MerchantCategoryCode copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class MerchantCategoryCodeAllowedTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::MerchantCategoryCodeAllowed { Code = "0253" };

        string expectedCode = "0253";

        Assert.Equal(expectedCode, model.Code);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::MerchantCategoryCodeAllowed { Code = "0253" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::MerchantCategoryCodeAllowed>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::MerchantCategoryCodeAllowed { Code = "0253" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::MerchantCategoryCodeAllowed>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedCode = "0253";

        Assert.Equal(expectedCode, deserialized.Code);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::MerchantCategoryCodeAllowed { Code = "0253" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::MerchantCategoryCodeAllowed { Code = "0253" };

        Cards::MerchantCategoryCodeAllowed copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class MerchantCategoryCodeBlockedTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::MerchantCategoryCodeBlocked { Code = "0253" };

        string expectedCode = "0253";

        Assert.Equal(expectedCode, model.Code);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::MerchantCategoryCodeBlocked { Code = "0253" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::MerchantCategoryCodeBlocked>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::MerchantCategoryCodeBlocked { Code = "0253" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::MerchantCategoryCodeBlocked>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedCode = "0253";

        Assert.Equal(expectedCode, deserialized.Code);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::MerchantCategoryCodeBlocked { Code = "0253" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::MerchantCategoryCodeBlocked { Code = "0253" };

        Cards::MerchantCategoryCodeBlocked copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class MerchantCountryTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::MerchantCountry { Allowed = [new("xx")], Blocked = [new("xx")] };

        List<Cards::MerchantCountryAllowed> expectedAllowed = [new("xx")];
        List<Cards::MerchantCountryBlocked> expectedBlocked = [new("xx")];

        Assert.NotNull(model.Allowed);
        Assert.Equal(expectedAllowed.Count, model.Allowed.Count);
        for (int i = 0; i < expectedAllowed.Count; i++)
        {
            Assert.Equal(expectedAllowed[i], model.Allowed[i]);
        }
        Assert.NotNull(model.Blocked);
        Assert.Equal(expectedBlocked.Count, model.Blocked.Count);
        for (int i = 0; i < expectedBlocked.Count; i++)
        {
            Assert.Equal(expectedBlocked[i], model.Blocked[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::MerchantCountry { Allowed = [new("xx")], Blocked = [new("xx")] };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::MerchantCountry>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::MerchantCountry { Allowed = [new("xx")], Blocked = [new("xx")] };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::MerchantCountry>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<Cards::MerchantCountryAllowed> expectedAllowed = [new("xx")];
        List<Cards::MerchantCountryBlocked> expectedBlocked = [new("xx")];

        Assert.NotNull(deserialized.Allowed);
        Assert.Equal(expectedAllowed.Count, deserialized.Allowed.Count);
        for (int i = 0; i < expectedAllowed.Count; i++)
        {
            Assert.Equal(expectedAllowed[i], deserialized.Allowed[i]);
        }
        Assert.NotNull(deserialized.Blocked);
        Assert.Equal(expectedBlocked.Count, deserialized.Blocked.Count);
        for (int i = 0; i < expectedBlocked.Count; i++)
        {
            Assert.Equal(expectedBlocked[i], deserialized.Blocked[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::MerchantCountry { Allowed = [new("xx")], Blocked = [new("xx")] };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Cards::MerchantCountry { };

        Assert.Null(model.Allowed);
        Assert.False(model.RawData.ContainsKey("allowed"));
        Assert.Null(model.Blocked);
        Assert.False(model.RawData.ContainsKey("blocked"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Cards::MerchantCountry { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Cards::MerchantCountry
        {
            // Null should be interpreted as omitted for these properties
            Allowed = null,
            Blocked = null,
        };

        Assert.Null(model.Allowed);
        Assert.False(model.RawData.ContainsKey("allowed"));
        Assert.Null(model.Blocked);
        Assert.False(model.RawData.ContainsKey("blocked"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Cards::MerchantCountry
        {
            // Null should be interpreted as omitted for these properties
            Allowed = null,
            Blocked = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::MerchantCountry { Allowed = [new("xx")], Blocked = [new("xx")] };

        Cards::MerchantCountry copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class MerchantCountryAllowedTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::MerchantCountryAllowed { Country = "xx" };

        string expectedCountry = "xx";

        Assert.Equal(expectedCountry, model.Country);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::MerchantCountryAllowed { Country = "xx" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::MerchantCountryAllowed>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::MerchantCountryAllowed { Country = "xx" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::MerchantCountryAllowed>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedCountry = "xx";

        Assert.Equal(expectedCountry, deserialized.Country);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::MerchantCountryAllowed { Country = "xx" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::MerchantCountryAllowed { Country = "xx" };

        Cards::MerchantCountryAllowed copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class MerchantCountryBlockedTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::MerchantCountryBlocked { Country = "xx" };

        string expectedCountry = "xx";

        Assert.Equal(expectedCountry, model.Country);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::MerchantCountryBlocked { Country = "xx" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::MerchantCountryBlocked>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::MerchantCountryBlocked { Country = "xx" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::MerchantCountryBlocked>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedCountry = "xx";

        Assert.Equal(expectedCountry, deserialized.Country);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::MerchantCountryBlocked { Country = "xx" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::MerchantCountryBlocked { Country = "xx" };

        Cards::MerchantCountryBlocked copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class UsageTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::Usage
        {
            Category = Cards::Category.SingleUse,
            MultiUse = new()
            {
                SpendingLimits =
                [
                    new()
                    {
                        Interval = Cards::Interval.AllTime,
                        SettlementAmount = 0,
                        MerchantCategoryCodes = [new("0253")],
                    },
                ],
            },
            SingleUse = new(
                new Cards::SettlementAmount() { Comparison = Cards::Comparison.Equals, Value = 0 }
            ),
        };

        ApiEnum<string, Cards::Category> expectedCategory = Cards::Category.SingleUse;
        Cards::MultiUse expectedMultiUse = new()
        {
            SpendingLimits =
            [
                new()
                {
                    Interval = Cards::Interval.AllTime,
                    SettlementAmount = 0,
                    MerchantCategoryCodes = [new("0253")],
                },
            ],
        };
        Cards::SingleUse expectedSingleUse = new(
            new Cards::SettlementAmount() { Comparison = Cards::Comparison.Equals, Value = 0 }
        );

        Assert.Equal(expectedCategory, model.Category);
        Assert.Equal(expectedMultiUse, model.MultiUse);
        Assert.Equal(expectedSingleUse, model.SingleUse);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::Usage
        {
            Category = Cards::Category.SingleUse,
            MultiUse = new()
            {
                SpendingLimits =
                [
                    new()
                    {
                        Interval = Cards::Interval.AllTime,
                        SettlementAmount = 0,
                        MerchantCategoryCodes = [new("0253")],
                    },
                ],
            },
            SingleUse = new(
                new Cards::SettlementAmount() { Comparison = Cards::Comparison.Equals, Value = 0 }
            ),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::Usage>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::Usage
        {
            Category = Cards::Category.SingleUse,
            MultiUse = new()
            {
                SpendingLimits =
                [
                    new()
                    {
                        Interval = Cards::Interval.AllTime,
                        SettlementAmount = 0,
                        MerchantCategoryCodes = [new("0253")],
                    },
                ],
            },
            SingleUse = new(
                new Cards::SettlementAmount() { Comparison = Cards::Comparison.Equals, Value = 0 }
            ),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::Usage>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, Cards::Category> expectedCategory = Cards::Category.SingleUse;
        Cards::MultiUse expectedMultiUse = new()
        {
            SpendingLimits =
            [
                new()
                {
                    Interval = Cards::Interval.AllTime,
                    SettlementAmount = 0,
                    MerchantCategoryCodes = [new("0253")],
                },
            ],
        };
        Cards::SingleUse expectedSingleUse = new(
            new Cards::SettlementAmount() { Comparison = Cards::Comparison.Equals, Value = 0 }
        );

        Assert.Equal(expectedCategory, deserialized.Category);
        Assert.Equal(expectedMultiUse, deserialized.MultiUse);
        Assert.Equal(expectedSingleUse, deserialized.SingleUse);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::Usage
        {
            Category = Cards::Category.SingleUse,
            MultiUse = new()
            {
                SpendingLimits =
                [
                    new()
                    {
                        Interval = Cards::Interval.AllTime,
                        SettlementAmount = 0,
                        MerchantCategoryCodes = [new("0253")],
                    },
                ],
            },
            SingleUse = new(
                new Cards::SettlementAmount() { Comparison = Cards::Comparison.Equals, Value = 0 }
            ),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Cards::Usage { Category = Cards::Category.SingleUse };

        Assert.Null(model.MultiUse);
        Assert.False(model.RawData.ContainsKey("multi_use"));
        Assert.Null(model.SingleUse);
        Assert.False(model.RawData.ContainsKey("single_use"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Cards::Usage { Category = Cards::Category.SingleUse };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Cards::Usage
        {
            Category = Cards::Category.SingleUse,

            // Null should be interpreted as omitted for these properties
            MultiUse = null,
            SingleUse = null,
        };

        Assert.Null(model.MultiUse);
        Assert.False(model.RawData.ContainsKey("multi_use"));
        Assert.Null(model.SingleUse);
        Assert.False(model.RawData.ContainsKey("single_use"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Cards::Usage
        {
            Category = Cards::Category.SingleUse,

            // Null should be interpreted as omitted for these properties
            MultiUse = null,
            SingleUse = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::Usage
        {
            Category = Cards::Category.SingleUse,
            MultiUse = new()
            {
                SpendingLimits =
                [
                    new()
                    {
                        Interval = Cards::Interval.AllTime,
                        SettlementAmount = 0,
                        MerchantCategoryCodes = [new("0253")],
                    },
                ],
            },
            SingleUse = new(
                new Cards::SettlementAmount() { Comparison = Cards::Comparison.Equals, Value = 0 }
            ),
        };

        Cards::Usage copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CategoryTest : TestBase
{
    [Theory]
    [InlineData(Cards::Category.SingleUse)]
    [InlineData(Cards::Category.MultiUse)]
    public void Validation_Works(Cards::Category rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Cards::Category> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Cards::Category>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<IncreaseInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Cards::Category.SingleUse)]
    [InlineData(Cards::Category.MultiUse)]
    public void SerializationRoundtrip_Works(Cards::Category rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Cards::Category> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Cards::Category>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Cards::Category>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Cards::Category>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class MultiUseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::MultiUse
        {
            SpendingLimits =
            [
                new()
                {
                    Interval = Cards::Interval.AllTime,
                    SettlementAmount = 0,
                    MerchantCategoryCodes = [new("0253")],
                },
            ],
        };

        List<Cards::SpendingLimit> expectedSpendingLimits =
        [
            new()
            {
                Interval = Cards::Interval.AllTime,
                SettlementAmount = 0,
                MerchantCategoryCodes = [new("0253")],
            },
        ];

        Assert.NotNull(model.SpendingLimits);
        Assert.Equal(expectedSpendingLimits.Count, model.SpendingLimits.Count);
        for (int i = 0; i < expectedSpendingLimits.Count; i++)
        {
            Assert.Equal(expectedSpendingLimits[i], model.SpendingLimits[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::MultiUse
        {
            SpendingLimits =
            [
                new()
                {
                    Interval = Cards::Interval.AllTime,
                    SettlementAmount = 0,
                    MerchantCategoryCodes = [new("0253")],
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::MultiUse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::MultiUse
        {
            SpendingLimits =
            [
                new()
                {
                    Interval = Cards::Interval.AllTime,
                    SettlementAmount = 0,
                    MerchantCategoryCodes = [new("0253")],
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::MultiUse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<Cards::SpendingLimit> expectedSpendingLimits =
        [
            new()
            {
                Interval = Cards::Interval.AllTime,
                SettlementAmount = 0,
                MerchantCategoryCodes = [new("0253")],
            },
        ];

        Assert.NotNull(deserialized.SpendingLimits);
        Assert.Equal(expectedSpendingLimits.Count, deserialized.SpendingLimits.Count);
        for (int i = 0; i < expectedSpendingLimits.Count; i++)
        {
            Assert.Equal(expectedSpendingLimits[i], deserialized.SpendingLimits[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::MultiUse
        {
            SpendingLimits =
            [
                new()
                {
                    Interval = Cards::Interval.AllTime,
                    SettlementAmount = 0,
                    MerchantCategoryCodes = [new("0253")],
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Cards::MultiUse { };

        Assert.Null(model.SpendingLimits);
        Assert.False(model.RawData.ContainsKey("spending_limits"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Cards::MultiUse { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Cards::MultiUse
        {
            // Null should be interpreted as omitted for these properties
            SpendingLimits = null,
        };

        Assert.Null(model.SpendingLimits);
        Assert.False(model.RawData.ContainsKey("spending_limits"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Cards::MultiUse
        {
            // Null should be interpreted as omitted for these properties
            SpendingLimits = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::MultiUse
        {
            SpendingLimits =
            [
                new()
                {
                    Interval = Cards::Interval.AllTime,
                    SettlementAmount = 0,
                    MerchantCategoryCodes = [new("0253")],
                },
            ],
        };

        Cards::MultiUse copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SpendingLimitTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::SpendingLimit
        {
            Interval = Cards::Interval.AllTime,
            SettlementAmount = 0,
            MerchantCategoryCodes = [new("0253")],
        };

        ApiEnum<string, Cards::Interval> expectedInterval = Cards::Interval.AllTime;
        long expectedSettlementAmount = 0;
        List<Cards::SpendingLimitMerchantCategoryCode> expectedMerchantCategoryCodes =
        [
            new("0253"),
        ];

        Assert.Equal(expectedInterval, model.Interval);
        Assert.Equal(expectedSettlementAmount, model.SettlementAmount);
        Assert.NotNull(model.MerchantCategoryCodes);
        Assert.Equal(expectedMerchantCategoryCodes.Count, model.MerchantCategoryCodes.Count);
        for (int i = 0; i < expectedMerchantCategoryCodes.Count; i++)
        {
            Assert.Equal(expectedMerchantCategoryCodes[i], model.MerchantCategoryCodes[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::SpendingLimit
        {
            Interval = Cards::Interval.AllTime,
            SettlementAmount = 0,
            MerchantCategoryCodes = [new("0253")],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::SpendingLimit>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::SpendingLimit
        {
            Interval = Cards::Interval.AllTime,
            SettlementAmount = 0,
            MerchantCategoryCodes = [new("0253")],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::SpendingLimit>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, Cards::Interval> expectedInterval = Cards::Interval.AllTime;
        long expectedSettlementAmount = 0;
        List<Cards::SpendingLimitMerchantCategoryCode> expectedMerchantCategoryCodes =
        [
            new("0253"),
        ];

        Assert.Equal(expectedInterval, deserialized.Interval);
        Assert.Equal(expectedSettlementAmount, deserialized.SettlementAmount);
        Assert.NotNull(deserialized.MerchantCategoryCodes);
        Assert.Equal(expectedMerchantCategoryCodes.Count, deserialized.MerchantCategoryCodes.Count);
        for (int i = 0; i < expectedMerchantCategoryCodes.Count; i++)
        {
            Assert.Equal(expectedMerchantCategoryCodes[i], deserialized.MerchantCategoryCodes[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::SpendingLimit
        {
            Interval = Cards::Interval.AllTime,
            SettlementAmount = 0,
            MerchantCategoryCodes = [new("0253")],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Cards::SpendingLimit
        {
            Interval = Cards::Interval.AllTime,
            SettlementAmount = 0,
        };

        Assert.Null(model.MerchantCategoryCodes);
        Assert.False(model.RawData.ContainsKey("merchant_category_codes"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Cards::SpendingLimit
        {
            Interval = Cards::Interval.AllTime,
            SettlementAmount = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Cards::SpendingLimit
        {
            Interval = Cards::Interval.AllTime,
            SettlementAmount = 0,

            // Null should be interpreted as omitted for these properties
            MerchantCategoryCodes = null,
        };

        Assert.Null(model.MerchantCategoryCodes);
        Assert.False(model.RawData.ContainsKey("merchant_category_codes"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Cards::SpendingLimit
        {
            Interval = Cards::Interval.AllTime,
            SettlementAmount = 0,

            // Null should be interpreted as omitted for these properties
            MerchantCategoryCodes = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::SpendingLimit
        {
            Interval = Cards::Interval.AllTime,
            SettlementAmount = 0,
            MerchantCategoryCodes = [new("0253")],
        };

        Cards::SpendingLimit copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class IntervalTest : TestBase
{
    [Theory]
    [InlineData(Cards::Interval.AllTime)]
    [InlineData(Cards::Interval.PerTransaction)]
    [InlineData(Cards::Interval.PerDay)]
    [InlineData(Cards::Interval.PerWeek)]
    [InlineData(Cards::Interval.PerMonth)]
    public void Validation_Works(Cards::Interval rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Cards::Interval> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Cards::Interval>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<IncreaseInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Cards::Interval.AllTime)]
    [InlineData(Cards::Interval.PerTransaction)]
    [InlineData(Cards::Interval.PerDay)]
    [InlineData(Cards::Interval.PerWeek)]
    [InlineData(Cards::Interval.PerMonth)]
    public void SerializationRoundtrip_Works(Cards::Interval rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Cards::Interval> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Cards::Interval>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Cards::Interval>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Cards::Interval>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class SpendingLimitMerchantCategoryCodeTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::SpendingLimitMerchantCategoryCode { Code = "0253" };

        string expectedCode = "0253";

        Assert.Equal(expectedCode, model.Code);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::SpendingLimitMerchantCategoryCode { Code = "0253" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::SpendingLimitMerchantCategoryCode>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::SpendingLimitMerchantCategoryCode { Code = "0253" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::SpendingLimitMerchantCategoryCode>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedCode = "0253";

        Assert.Equal(expectedCode, deserialized.Code);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::SpendingLimitMerchantCategoryCode { Code = "0253" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::SpendingLimitMerchantCategoryCode { Code = "0253" };

        Cards::SpendingLimitMerchantCategoryCode copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SingleUseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::SingleUse
        {
            SettlementAmount = new() { Comparison = Cards::Comparison.Equals, Value = 0 },
        };

        Cards::SettlementAmount expectedSettlementAmount = new()
        {
            Comparison = Cards::Comparison.Equals,
            Value = 0,
        };

        Assert.Equal(expectedSettlementAmount, model.SettlementAmount);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::SingleUse
        {
            SettlementAmount = new() { Comparison = Cards::Comparison.Equals, Value = 0 },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::SingleUse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::SingleUse
        {
            SettlementAmount = new() { Comparison = Cards::Comparison.Equals, Value = 0 },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::SingleUse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        Cards::SettlementAmount expectedSettlementAmount = new()
        {
            Comparison = Cards::Comparison.Equals,
            Value = 0,
        };

        Assert.Equal(expectedSettlementAmount, deserialized.SettlementAmount);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::SingleUse
        {
            SettlementAmount = new() { Comparison = Cards::Comparison.Equals, Value = 0 },
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::SingleUse
        {
            SettlementAmount = new() { Comparison = Cards::Comparison.Equals, Value = 0 },
        };

        Cards::SingleUse copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SettlementAmountTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::SettlementAmount
        {
            Comparison = Cards::Comparison.Equals,
            Value = 0,
        };

        ApiEnum<string, Cards::Comparison> expectedComparison = Cards::Comparison.Equals;
        long expectedValue = 0;

        Assert.Equal(expectedComparison, model.Comparison);
        Assert.Equal(expectedValue, model.Value);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::SettlementAmount
        {
            Comparison = Cards::Comparison.Equals,
            Value = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::SettlementAmount>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::SettlementAmount
        {
            Comparison = Cards::Comparison.Equals,
            Value = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::SettlementAmount>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, Cards::Comparison> expectedComparison = Cards::Comparison.Equals;
        long expectedValue = 0;

        Assert.Equal(expectedComparison, deserialized.Comparison);
        Assert.Equal(expectedValue, deserialized.Value);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::SettlementAmount
        {
            Comparison = Cards::Comparison.Equals,
            Value = 0,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::SettlementAmount
        {
            Comparison = Cards::Comparison.Equals,
            Value = 0,
        };

        Cards::SettlementAmount copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ComparisonTest : TestBase
{
    [Theory]
    [InlineData(Cards::Comparison.Equals)]
    [InlineData(Cards::Comparison.LessThanOrEquals)]
    public void Validation_Works(Cards::Comparison rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Cards::Comparison> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Cards::Comparison>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<IncreaseInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Cards::Comparison.Equals)]
    [InlineData(Cards::Comparison.LessThanOrEquals)]
    public void SerializationRoundtrip_Works(Cards::Comparison rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Cards::Comparison> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Cards::Comparison>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Cards::Comparison>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Cards::Comparison>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class BillingAddressTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::BillingAddress
        {
            City = "x",
            Line1 = "x",
            PostalCode = "x",
            State = "x",
            Line2 = "x",
        };

        string expectedCity = "x";
        string expectedLine1 = "x";
        string expectedPostalCode = "x";
        string expectedState = "x";
        string expectedLine2 = "x";

        Assert.Equal(expectedCity, model.City);
        Assert.Equal(expectedLine1, model.Line1);
        Assert.Equal(expectedPostalCode, model.PostalCode);
        Assert.Equal(expectedState, model.State);
        Assert.Equal(expectedLine2, model.Line2);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::BillingAddress
        {
            City = "x",
            Line1 = "x",
            PostalCode = "x",
            State = "x",
            Line2 = "x",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::BillingAddress>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::BillingAddress
        {
            City = "x",
            Line1 = "x",
            PostalCode = "x",
            State = "x",
            Line2 = "x",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::BillingAddress>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedCity = "x";
        string expectedLine1 = "x";
        string expectedPostalCode = "x";
        string expectedState = "x";
        string expectedLine2 = "x";

        Assert.Equal(expectedCity, deserialized.City);
        Assert.Equal(expectedLine1, deserialized.Line1);
        Assert.Equal(expectedPostalCode, deserialized.PostalCode);
        Assert.Equal(expectedState, deserialized.State);
        Assert.Equal(expectedLine2, deserialized.Line2);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::BillingAddress
        {
            City = "x",
            Line1 = "x",
            PostalCode = "x",
            State = "x",
            Line2 = "x",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Cards::BillingAddress
        {
            City = "x",
            Line1 = "x",
            PostalCode = "x",
            State = "x",
        };

        Assert.Null(model.Line2);
        Assert.False(model.RawData.ContainsKey("line2"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Cards::BillingAddress
        {
            City = "x",
            Line1 = "x",
            PostalCode = "x",
            State = "x",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Cards::BillingAddress
        {
            City = "x",
            Line1 = "x",
            PostalCode = "x",
            State = "x",

            // Null should be interpreted as omitted for these properties
            Line2 = null,
        };

        Assert.Null(model.Line2);
        Assert.False(model.RawData.ContainsKey("line2"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Cards::BillingAddress
        {
            City = "x",
            Line1 = "x",
            PostalCode = "x",
            State = "x",

            // Null should be interpreted as omitted for these properties
            Line2 = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::BillingAddress
        {
            City = "x",
            Line1 = "x",
            PostalCode = "x",
            State = "x",
            Line2 = "x",
        };

        Cards::BillingAddress copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CardProgramTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::CardProgram
        {
            ProgramType = Cards::ProgramType.CorporateCredit,
            CommercialChoiceOmni = new() { Rate = "-16699" },
            Fleet = new()
            {
                Prompts = [new(Cards::PromptCategory.GenericIdentifier)],
                PurchaseRestrictions = new()
                {
                    AllowedCategories = [new(Cards::AllowedCategoryCategory.Gasoline)],
                    AllowedGasolineGrades = [new(Cards::Grade.Regular)],
                },
            },
        };

        ApiEnum<string, Cards::ProgramType> expectedProgramType =
            Cards::ProgramType.CorporateCredit;
        Cards::CommercialChoiceOmni expectedCommercialChoiceOmni = new() { Rate = "-16699" };
        Cards::Fleet expectedFleet = new()
        {
            Prompts = [new(Cards::PromptCategory.GenericIdentifier)],
            PurchaseRestrictions = new()
            {
                AllowedCategories = [new(Cards::AllowedCategoryCategory.Gasoline)],
                AllowedGasolineGrades = [new(Cards::Grade.Regular)],
            },
        };

        Assert.Equal(expectedProgramType, model.ProgramType);
        Assert.Equal(expectedCommercialChoiceOmni, model.CommercialChoiceOmni);
        Assert.Equal(expectedFleet, model.Fleet);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::CardProgram
        {
            ProgramType = Cards::ProgramType.CorporateCredit,
            CommercialChoiceOmni = new() { Rate = "-16699" },
            Fleet = new()
            {
                Prompts = [new(Cards::PromptCategory.GenericIdentifier)],
                PurchaseRestrictions = new()
                {
                    AllowedCategories = [new(Cards::AllowedCategoryCategory.Gasoline)],
                    AllowedGasolineGrades = [new(Cards::Grade.Regular)],
                },
            },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::CardProgram>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::CardProgram
        {
            ProgramType = Cards::ProgramType.CorporateCredit,
            CommercialChoiceOmni = new() { Rate = "-16699" },
            Fleet = new()
            {
                Prompts = [new(Cards::PromptCategory.GenericIdentifier)],
                PurchaseRestrictions = new()
                {
                    AllowedCategories = [new(Cards::AllowedCategoryCategory.Gasoline)],
                    AllowedGasolineGrades = [new(Cards::Grade.Regular)],
                },
            },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::CardProgram>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, Cards::ProgramType> expectedProgramType =
            Cards::ProgramType.CorporateCredit;
        Cards::CommercialChoiceOmni expectedCommercialChoiceOmni = new() { Rate = "-16699" };
        Cards::Fleet expectedFleet = new()
        {
            Prompts = [new(Cards::PromptCategory.GenericIdentifier)],
            PurchaseRestrictions = new()
            {
                AllowedCategories = [new(Cards::AllowedCategoryCategory.Gasoline)],
                AllowedGasolineGrades = [new(Cards::Grade.Regular)],
            },
        };

        Assert.Equal(expectedProgramType, deserialized.ProgramType);
        Assert.Equal(expectedCommercialChoiceOmni, deserialized.CommercialChoiceOmni);
        Assert.Equal(expectedFleet, deserialized.Fleet);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::CardProgram
        {
            ProgramType = Cards::ProgramType.CorporateCredit,
            CommercialChoiceOmni = new() { Rate = "-16699" },
            Fleet = new()
            {
                Prompts = [new(Cards::PromptCategory.GenericIdentifier)],
                PurchaseRestrictions = new()
                {
                    AllowedCategories = [new(Cards::AllowedCategoryCategory.Gasoline)],
                    AllowedGasolineGrades = [new(Cards::Grade.Regular)],
                },
            },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Cards::CardProgram { ProgramType = Cards::ProgramType.CorporateCredit };

        Assert.Null(model.CommercialChoiceOmni);
        Assert.False(model.RawData.ContainsKey("commercial_choice_omni"));
        Assert.Null(model.Fleet);
        Assert.False(model.RawData.ContainsKey("fleet"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Cards::CardProgram { ProgramType = Cards::ProgramType.CorporateCredit };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Cards::CardProgram
        {
            ProgramType = Cards::ProgramType.CorporateCredit,

            // Null should be interpreted as omitted for these properties
            CommercialChoiceOmni = null,
            Fleet = null,
        };

        Assert.Null(model.CommercialChoiceOmni);
        Assert.False(model.RawData.ContainsKey("commercial_choice_omni"));
        Assert.Null(model.Fleet);
        Assert.False(model.RawData.ContainsKey("fleet"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Cards::CardProgram
        {
            ProgramType = Cards::ProgramType.CorporateCredit,

            // Null should be interpreted as omitted for these properties
            CommercialChoiceOmni = null,
            Fleet = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::CardProgram
        {
            ProgramType = Cards::ProgramType.CorporateCredit,
            CommercialChoiceOmni = new() { Rate = "-16699" },
            Fleet = new()
            {
                Prompts = [new(Cards::PromptCategory.GenericIdentifier)],
                PurchaseRestrictions = new()
                {
                    AllowedCategories = [new(Cards::AllowedCategoryCategory.Gasoline)],
                    AllowedGasolineGrades = [new(Cards::Grade.Regular)],
                },
            },
        };

        Cards::CardProgram copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ProgramTypeTest : TestBase
{
    [Theory]
    [InlineData(Cards::ProgramType.CorporateCredit)]
    [InlineData(Cards::ProgramType.CorporatePrepaid)]
    [InlineData(Cards::ProgramType.BusinessCredit)]
    [InlineData(Cards::ProgramType.BusinessDebit)]
    [InlineData(Cards::ProgramType.ConsumerCredit)]
    [InlineData(Cards::ProgramType.ConsumerDebit)]
    [InlineData(Cards::ProgramType.WorkplaceBenefitsPrepaid)]
    [InlineData(Cards::ProgramType.Fleet)]
    [InlineData(Cards::ProgramType.CommercialChoiceOmni)]
    [InlineData(Cards::ProgramType.EmployeeBenefitsPrepaid)]
    public void Validation_Works(Cards::ProgramType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Cards::ProgramType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Cards::ProgramType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<IncreaseInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Cards::ProgramType.CorporateCredit)]
    [InlineData(Cards::ProgramType.CorporatePrepaid)]
    [InlineData(Cards::ProgramType.BusinessCredit)]
    [InlineData(Cards::ProgramType.BusinessDebit)]
    [InlineData(Cards::ProgramType.ConsumerCredit)]
    [InlineData(Cards::ProgramType.ConsumerDebit)]
    [InlineData(Cards::ProgramType.WorkplaceBenefitsPrepaid)]
    [InlineData(Cards::ProgramType.Fleet)]
    [InlineData(Cards::ProgramType.CommercialChoiceOmni)]
    [InlineData(Cards::ProgramType.EmployeeBenefitsPrepaid)]
    public void SerializationRoundtrip_Works(Cards::ProgramType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Cards::ProgramType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Cards::ProgramType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Cards::ProgramType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Cards::ProgramType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class CommercialChoiceOmniTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::CommercialChoiceOmni { Rate = "-16699" };

        string expectedRate = "-16699";

        Assert.Equal(expectedRate, model.Rate);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::CommercialChoiceOmni { Rate = "-16699" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::CommercialChoiceOmni>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::CommercialChoiceOmni { Rate = "-16699" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::CommercialChoiceOmni>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedRate = "-16699";

        Assert.Equal(expectedRate, deserialized.Rate);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::CommercialChoiceOmni { Rate = "-16699" };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Cards::CommercialChoiceOmni { };

        Assert.Null(model.Rate);
        Assert.False(model.RawData.ContainsKey("rate"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Cards::CommercialChoiceOmni { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Cards::CommercialChoiceOmni
        {
            // Null should be interpreted as omitted for these properties
            Rate = null,
        };

        Assert.Null(model.Rate);
        Assert.False(model.RawData.ContainsKey("rate"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Cards::CommercialChoiceOmni
        {
            // Null should be interpreted as omitted for these properties
            Rate = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::CommercialChoiceOmni { Rate = "-16699" };

        Cards::CommercialChoiceOmni copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class FleetTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::Fleet
        {
            Prompts = [new(Cards::PromptCategory.GenericIdentifier)],
            PurchaseRestrictions = new()
            {
                AllowedCategories = [new(Cards::AllowedCategoryCategory.Gasoline)],
                AllowedGasolineGrades = [new(Cards::Grade.Regular)],
            },
        };

        List<Cards::Prompt> expectedPrompts = [new(Cards::PromptCategory.GenericIdentifier)];
        Cards::PurchaseRestrictions expectedPurchaseRestrictions = new()
        {
            AllowedCategories = [new(Cards::AllowedCategoryCategory.Gasoline)],
            AllowedGasolineGrades = [new(Cards::Grade.Regular)],
        };

        Assert.NotNull(model.Prompts);
        Assert.Equal(expectedPrompts.Count, model.Prompts.Count);
        for (int i = 0; i < expectedPrompts.Count; i++)
        {
            Assert.Equal(expectedPrompts[i], model.Prompts[i]);
        }
        Assert.Equal(expectedPurchaseRestrictions, model.PurchaseRestrictions);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::Fleet
        {
            Prompts = [new(Cards::PromptCategory.GenericIdentifier)],
            PurchaseRestrictions = new()
            {
                AllowedCategories = [new(Cards::AllowedCategoryCategory.Gasoline)],
                AllowedGasolineGrades = [new(Cards::Grade.Regular)],
            },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::Fleet>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::Fleet
        {
            Prompts = [new(Cards::PromptCategory.GenericIdentifier)],
            PurchaseRestrictions = new()
            {
                AllowedCategories = [new(Cards::AllowedCategoryCategory.Gasoline)],
                AllowedGasolineGrades = [new(Cards::Grade.Regular)],
            },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::Fleet>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<Cards::Prompt> expectedPrompts = [new(Cards::PromptCategory.GenericIdentifier)];
        Cards::PurchaseRestrictions expectedPurchaseRestrictions = new()
        {
            AllowedCategories = [new(Cards::AllowedCategoryCategory.Gasoline)],
            AllowedGasolineGrades = [new(Cards::Grade.Regular)],
        };

        Assert.NotNull(deserialized.Prompts);
        Assert.Equal(expectedPrompts.Count, deserialized.Prompts.Count);
        for (int i = 0; i < expectedPrompts.Count; i++)
        {
            Assert.Equal(expectedPrompts[i], deserialized.Prompts[i]);
        }
        Assert.Equal(expectedPurchaseRestrictions, deserialized.PurchaseRestrictions);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::Fleet
        {
            Prompts = [new(Cards::PromptCategory.GenericIdentifier)],
            PurchaseRestrictions = new()
            {
                AllowedCategories = [new(Cards::AllowedCategoryCategory.Gasoline)],
                AllowedGasolineGrades = [new(Cards::Grade.Regular)],
            },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Cards::Fleet { };

        Assert.Null(model.Prompts);
        Assert.False(model.RawData.ContainsKey("prompts"));
        Assert.Null(model.PurchaseRestrictions);
        Assert.False(model.RawData.ContainsKey("purchase_restrictions"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Cards::Fleet { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Cards::Fleet
        {
            // Null should be interpreted as omitted for these properties
            Prompts = null,
            PurchaseRestrictions = null,
        };

        Assert.Null(model.Prompts);
        Assert.False(model.RawData.ContainsKey("prompts"));
        Assert.Null(model.PurchaseRestrictions);
        Assert.False(model.RawData.ContainsKey("purchase_restrictions"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Cards::Fleet
        {
            // Null should be interpreted as omitted for these properties
            Prompts = null,
            PurchaseRestrictions = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::Fleet
        {
            Prompts = [new(Cards::PromptCategory.GenericIdentifier)],
            PurchaseRestrictions = new()
            {
                AllowedCategories = [new(Cards::AllowedCategoryCategory.Gasoline)],
                AllowedGasolineGrades = [new(Cards::Grade.Regular)],
            },
        };

        Cards::Fleet copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PromptTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::Prompt { Category = Cards::PromptCategory.GenericIdentifier };

        ApiEnum<string, Cards::PromptCategory> expectedCategory =
            Cards::PromptCategory.GenericIdentifier;

        Assert.Equal(expectedCategory, model.Category);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::Prompt { Category = Cards::PromptCategory.GenericIdentifier };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::Prompt>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::Prompt { Category = Cards::PromptCategory.GenericIdentifier };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::Prompt>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, Cards::PromptCategory> expectedCategory =
            Cards::PromptCategory.GenericIdentifier;

        Assert.Equal(expectedCategory, deserialized.Category);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::Prompt { Category = Cards::PromptCategory.GenericIdentifier };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::Prompt { Category = Cards::PromptCategory.GenericIdentifier };

        Cards::Prompt copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PromptCategoryTest : TestBase
{
    [Theory]
    [InlineData(Cards::PromptCategory.GenericIdentifier)]
    [InlineData(Cards::PromptCategory.VehicleIdentifier)]
    [InlineData(Cards::PromptCategory.DriverIdentifier)]
    [InlineData(Cards::PromptCategory.OdometerReading)]
    [InlineData(Cards::PromptCategory.TrailerNumber)]
    [InlineData(Cards::PromptCategory.EmployeeNumber)]
    [InlineData(Cards::PromptCategory.WorkOrderOrPurchaseOrderNumber)]
    public void Validation_Works(Cards::PromptCategory rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Cards::PromptCategory> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Cards::PromptCategory>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<IncreaseInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Cards::PromptCategory.GenericIdentifier)]
    [InlineData(Cards::PromptCategory.VehicleIdentifier)]
    [InlineData(Cards::PromptCategory.DriverIdentifier)]
    [InlineData(Cards::PromptCategory.OdometerReading)]
    [InlineData(Cards::PromptCategory.TrailerNumber)]
    [InlineData(Cards::PromptCategory.EmployeeNumber)]
    [InlineData(Cards::PromptCategory.WorkOrderOrPurchaseOrderNumber)]
    public void SerializationRoundtrip_Works(Cards::PromptCategory rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Cards::PromptCategory> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Cards::PromptCategory>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Cards::PromptCategory>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Cards::PromptCategory>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class PurchaseRestrictionsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::PurchaseRestrictions
        {
            AllowedCategories = [new(Cards::AllowedCategoryCategory.Gasoline)],
            AllowedGasolineGrades = [new(Cards::Grade.Regular)],
        };

        List<Cards::AllowedCategory> expectedAllowedCategories =
        [
            new(Cards::AllowedCategoryCategory.Gasoline),
        ];
        List<Cards::AllowedGasolineGrade> expectedAllowedGasolineGrades =
        [
            new(Cards::Grade.Regular),
        ];

        Assert.Equal(expectedAllowedCategories.Count, model.AllowedCategories.Count);
        for (int i = 0; i < expectedAllowedCategories.Count; i++)
        {
            Assert.Equal(expectedAllowedCategories[i], model.AllowedCategories[i]);
        }
        Assert.NotNull(model.AllowedGasolineGrades);
        Assert.Equal(expectedAllowedGasolineGrades.Count, model.AllowedGasolineGrades.Count);
        for (int i = 0; i < expectedAllowedGasolineGrades.Count; i++)
        {
            Assert.Equal(expectedAllowedGasolineGrades[i], model.AllowedGasolineGrades[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::PurchaseRestrictions
        {
            AllowedCategories = [new(Cards::AllowedCategoryCategory.Gasoline)],
            AllowedGasolineGrades = [new(Cards::Grade.Regular)],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::PurchaseRestrictions>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::PurchaseRestrictions
        {
            AllowedCategories = [new(Cards::AllowedCategoryCategory.Gasoline)],
            AllowedGasolineGrades = [new(Cards::Grade.Regular)],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::PurchaseRestrictions>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<Cards::AllowedCategory> expectedAllowedCategories =
        [
            new(Cards::AllowedCategoryCategory.Gasoline),
        ];
        List<Cards::AllowedGasolineGrade> expectedAllowedGasolineGrades =
        [
            new(Cards::Grade.Regular),
        ];

        Assert.Equal(expectedAllowedCategories.Count, deserialized.AllowedCategories.Count);
        for (int i = 0; i < expectedAllowedCategories.Count; i++)
        {
            Assert.Equal(expectedAllowedCategories[i], deserialized.AllowedCategories[i]);
        }
        Assert.NotNull(deserialized.AllowedGasolineGrades);
        Assert.Equal(expectedAllowedGasolineGrades.Count, deserialized.AllowedGasolineGrades.Count);
        for (int i = 0; i < expectedAllowedGasolineGrades.Count; i++)
        {
            Assert.Equal(expectedAllowedGasolineGrades[i], deserialized.AllowedGasolineGrades[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::PurchaseRestrictions
        {
            AllowedCategories = [new(Cards::AllowedCategoryCategory.Gasoline)],
            AllowedGasolineGrades = [new(Cards::Grade.Regular)],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Cards::PurchaseRestrictions
        {
            AllowedCategories = [new(Cards::AllowedCategoryCategory.Gasoline)],
        };

        Assert.Null(model.AllowedGasolineGrades);
        Assert.False(model.RawData.ContainsKey("allowed_gasoline_grades"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Cards::PurchaseRestrictions
        {
            AllowedCategories = [new(Cards::AllowedCategoryCategory.Gasoline)],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Cards::PurchaseRestrictions
        {
            AllowedCategories = [new(Cards::AllowedCategoryCategory.Gasoline)],

            // Null should be interpreted as omitted for these properties
            AllowedGasolineGrades = null,
        };

        Assert.Null(model.AllowedGasolineGrades);
        Assert.False(model.RawData.ContainsKey("allowed_gasoline_grades"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Cards::PurchaseRestrictions
        {
            AllowedCategories = [new(Cards::AllowedCategoryCategory.Gasoline)],

            // Null should be interpreted as omitted for these properties
            AllowedGasolineGrades = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::PurchaseRestrictions
        {
            AllowedCategories = [new(Cards::AllowedCategoryCategory.Gasoline)],
            AllowedGasolineGrades = [new(Cards::Grade.Regular)],
        };

        Cards::PurchaseRestrictions copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class AllowedCategoryTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::AllowedCategory
        {
            Category = Cards::AllowedCategoryCategory.Gasoline,
        };

        ApiEnum<string, Cards::AllowedCategoryCategory> expectedCategory =
            Cards::AllowedCategoryCategory.Gasoline;

        Assert.Equal(expectedCategory, model.Category);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::AllowedCategory
        {
            Category = Cards::AllowedCategoryCategory.Gasoline,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::AllowedCategory>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::AllowedCategory
        {
            Category = Cards::AllowedCategoryCategory.Gasoline,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::AllowedCategory>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, Cards::AllowedCategoryCategory> expectedCategory =
            Cards::AllowedCategoryCategory.Gasoline;

        Assert.Equal(expectedCategory, deserialized.Category);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::AllowedCategory
        {
            Category = Cards::AllowedCategoryCategory.Gasoline,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::AllowedCategory
        {
            Category = Cards::AllowedCategoryCategory.Gasoline,
        };

        Cards::AllowedCategory copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class AllowedCategoryCategoryTest : TestBase
{
    [Theory]
    [InlineData(Cards::AllowedCategoryCategory.Gasoline)]
    [InlineData(Cards::AllowedCategoryCategory.Diesel)]
    [InlineData(Cards::AllowedCategoryCategory.OffRoadFuel)]
    [InlineData(Cards::AllowedCategoryCategory.ElectricVehicleCharging)]
    [InlineData(Cards::AllowedCategoryCategory.NaturalGas)]
    [InlineData(Cards::AllowedCategoryCategory.Kerosene)]
    [InlineData(Cards::AllowedCategoryCategory.AviationFuel)]
    [InlineData(Cards::AllowedCategoryCategory.MarineFuel)]
    [InlineData(Cards::AllowedCategoryCategory.PackagedFuel)]
    [InlineData(Cards::AllowedCategoryCategory.VehicleProductsAndServices)]
    [InlineData(Cards::AllowedCategoryCategory.AviationProductsAndServices)]
    [InlineData(Cards::AllowedCategoryCategory.MarineProductsAndServices)]
    [InlineData(Cards::AllowedCategoryCategory.Merchandise)]
    [InlineData(Cards::AllowedCategoryCategory.StoreServices)]
    [InlineData(Cards::AllowedCategoryCategory.Tobacco)]
    [InlineData(Cards::AllowedCategoryCategory.Alcohol)]
    [InlineData(Cards::AllowedCategoryCategory.Food)]
    [InlineData(Cards::AllowedCategoryCategory.Lottery)]
    [InlineData(Cards::AllowedCategoryCategory.MoneyOrders)]
    [InlineData(Cards::AllowedCategoryCategory.HealthAndBeauty)]
    [InlineData(Cards::AllowedCategoryCategory.GeneralPublications)]
    [InlineData(Cards::AllowedCategoryCategory.PrepaidAndBillPay)]
    [InlineData(Cards::AllowedCategoryCategory.Cannabinoids)]
    public void Validation_Works(Cards::AllowedCategoryCategory rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Cards::AllowedCategoryCategory> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Cards::AllowedCategoryCategory>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<IncreaseInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Cards::AllowedCategoryCategory.Gasoline)]
    [InlineData(Cards::AllowedCategoryCategory.Diesel)]
    [InlineData(Cards::AllowedCategoryCategory.OffRoadFuel)]
    [InlineData(Cards::AllowedCategoryCategory.ElectricVehicleCharging)]
    [InlineData(Cards::AllowedCategoryCategory.NaturalGas)]
    [InlineData(Cards::AllowedCategoryCategory.Kerosene)]
    [InlineData(Cards::AllowedCategoryCategory.AviationFuel)]
    [InlineData(Cards::AllowedCategoryCategory.MarineFuel)]
    [InlineData(Cards::AllowedCategoryCategory.PackagedFuel)]
    [InlineData(Cards::AllowedCategoryCategory.VehicleProductsAndServices)]
    [InlineData(Cards::AllowedCategoryCategory.AviationProductsAndServices)]
    [InlineData(Cards::AllowedCategoryCategory.MarineProductsAndServices)]
    [InlineData(Cards::AllowedCategoryCategory.Merchandise)]
    [InlineData(Cards::AllowedCategoryCategory.StoreServices)]
    [InlineData(Cards::AllowedCategoryCategory.Tobacco)]
    [InlineData(Cards::AllowedCategoryCategory.Alcohol)]
    [InlineData(Cards::AllowedCategoryCategory.Food)]
    [InlineData(Cards::AllowedCategoryCategory.Lottery)]
    [InlineData(Cards::AllowedCategoryCategory.MoneyOrders)]
    [InlineData(Cards::AllowedCategoryCategory.HealthAndBeauty)]
    [InlineData(Cards::AllowedCategoryCategory.GeneralPublications)]
    [InlineData(Cards::AllowedCategoryCategory.PrepaidAndBillPay)]
    [InlineData(Cards::AllowedCategoryCategory.Cannabinoids)]
    public void SerializationRoundtrip_Works(Cards::AllowedCategoryCategory rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Cards::AllowedCategoryCategory> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Cards::AllowedCategoryCategory>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Cards::AllowedCategoryCategory>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Cards::AllowedCategoryCategory>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class AllowedGasolineGradeTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::AllowedGasolineGrade { Grade = Cards::Grade.Regular };

        ApiEnum<string, Cards::Grade> expectedGrade = Cards::Grade.Regular;

        Assert.Equal(expectedGrade, model.Grade);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::AllowedGasolineGrade { Grade = Cards::Grade.Regular };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::AllowedGasolineGrade>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::AllowedGasolineGrade { Grade = Cards::Grade.Regular };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::AllowedGasolineGrade>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, Cards::Grade> expectedGrade = Cards::Grade.Regular;

        Assert.Equal(expectedGrade, deserialized.Grade);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::AllowedGasolineGrade { Grade = Cards::Grade.Regular };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::AllowedGasolineGrade { Grade = Cards::Grade.Regular };

        Cards::AllowedGasolineGrade copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class GradeTest : TestBase
{
    [Theory]
    [InlineData(Cards::Grade.Regular)]
    [InlineData(Cards::Grade.MidOrPlus)]
    [InlineData(Cards::Grade.PremiumOrSuper)]
    public void Validation_Works(Cards::Grade rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Cards::Grade> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Cards::Grade>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<IncreaseInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Cards::Grade.Regular)]
    [InlineData(Cards::Grade.MidOrPlus)]
    [InlineData(Cards::Grade.PremiumOrSuper)]
    public void SerializationRoundtrip_Works(Cards::Grade rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Cards::Grade> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Cards::Grade>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Cards::Grade>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Cards::Grade>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class CardholderNameTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::CardholderName
        {
            First = "x",
            Last = "x",
            Middle = "x",
        };

        string expectedFirst = "x";
        string expectedLast = "x";
        string expectedMiddle = "x";

        Assert.Equal(expectedFirst, model.First);
        Assert.Equal(expectedLast, model.Last);
        Assert.Equal(expectedMiddle, model.Middle);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::CardholderName
        {
            First = "x",
            Last = "x",
            Middle = "x",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::CardholderName>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::CardholderName
        {
            First = "x",
            Last = "x",
            Middle = "x",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::CardholderName>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedFirst = "x";
        string expectedLast = "x";
        string expectedMiddle = "x";

        Assert.Equal(expectedFirst, deserialized.First);
        Assert.Equal(expectedLast, deserialized.Last);
        Assert.Equal(expectedMiddle, deserialized.Middle);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::CardholderName
        {
            First = "x",
            Last = "x",
            Middle = "x",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Cards::CardholderName { First = "x", Last = "x" };

        Assert.Null(model.Middle);
        Assert.False(model.RawData.ContainsKey("middle"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Cards::CardholderName { First = "x", Last = "x" };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Cards::CardholderName
        {
            First = "x",
            Last = "x",

            // Null should be interpreted as omitted for these properties
            Middle = null,
        };

        Assert.Null(model.Middle);
        Assert.False(model.RawData.ContainsKey("middle"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Cards::CardholderName
        {
            First = "x",
            Last = "x",

            // Null should be interpreted as omitted for these properties
            Middle = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::CardholderName
        {
            First = "x",
            Last = "x",
            Middle = "x",
        };

        Cards::CardholderName copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class DigitalWalletTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::DigitalWallet
        {
            DigitalCardProfileID = "digital_card_profile_id",
            Email = "dev@stainless.com",
            Phone = "x",
        };

        string expectedDigitalCardProfileID = "digital_card_profile_id";
        string expectedEmail = "dev@stainless.com";
        string expectedPhone = "x";

        Assert.Equal(expectedDigitalCardProfileID, model.DigitalCardProfileID);
        Assert.Equal(expectedEmail, model.Email);
        Assert.Equal(expectedPhone, model.Phone);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::DigitalWallet
        {
            DigitalCardProfileID = "digital_card_profile_id",
            Email = "dev@stainless.com",
            Phone = "x",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::DigitalWallet>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::DigitalWallet
        {
            DigitalCardProfileID = "digital_card_profile_id",
            Email = "dev@stainless.com",
            Phone = "x",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::DigitalWallet>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedDigitalCardProfileID = "digital_card_profile_id";
        string expectedEmail = "dev@stainless.com";
        string expectedPhone = "x";

        Assert.Equal(expectedDigitalCardProfileID, deserialized.DigitalCardProfileID);
        Assert.Equal(expectedEmail, deserialized.Email);
        Assert.Equal(expectedPhone, deserialized.Phone);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::DigitalWallet
        {
            DigitalCardProfileID = "digital_card_profile_id",
            Email = "dev@stainless.com",
            Phone = "x",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Cards::DigitalWallet { };

        Assert.Null(model.DigitalCardProfileID);
        Assert.False(model.RawData.ContainsKey("digital_card_profile_id"));
        Assert.Null(model.Email);
        Assert.False(model.RawData.ContainsKey("email"));
        Assert.Null(model.Phone);
        Assert.False(model.RawData.ContainsKey("phone"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Cards::DigitalWallet { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Cards::DigitalWallet
        {
            // Null should be interpreted as omitted for these properties
            DigitalCardProfileID = null,
            Email = null,
            Phone = null,
        };

        Assert.Null(model.DigitalCardProfileID);
        Assert.False(model.RawData.ContainsKey("digital_card_profile_id"));
        Assert.Null(model.Email);
        Assert.False(model.RawData.ContainsKey("email"));
        Assert.Null(model.Phone);
        Assert.False(model.RawData.ContainsKey("phone"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Cards::DigitalWallet
        {
            // Null should be interpreted as omitted for these properties
            DigitalCardProfileID = null,
            Email = null,
            Phone = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::DigitalWallet
        {
            DigitalCardProfileID = "digital_card_profile_id",
            Email = "dev@stainless.com",
            Phone = "x",
        };

        Cards::DigitalWallet copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ReplacementForTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::ReplacementFor
        {
            CardID = "card_id",
            Reason = Cards::Reason.Expiring,
        };

        string expectedCardID = "card_id";
        ApiEnum<string, Cards::Reason> expectedReason = Cards::Reason.Expiring;

        Assert.Equal(expectedCardID, model.CardID);
        Assert.Equal(expectedReason, model.Reason);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::ReplacementFor
        {
            CardID = "card_id",
            Reason = Cards::Reason.Expiring,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::ReplacementFor>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::ReplacementFor
        {
            CardID = "card_id",
            Reason = Cards::Reason.Expiring,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::ReplacementFor>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedCardID = "card_id";
        ApiEnum<string, Cards::Reason> expectedReason = Cards::Reason.Expiring;

        Assert.Equal(expectedCardID, deserialized.CardID);
        Assert.Equal(expectedReason, deserialized.Reason);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::ReplacementFor
        {
            CardID = "card_id",
            Reason = Cards::Reason.Expiring,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::ReplacementFor
        {
            CardID = "card_id",
            Reason = Cards::Reason.Expiring,
        };

        Cards::ReplacementFor copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ReasonTest : TestBase
{
    [Theory]
    [InlineData(Cards::Reason.Expiring)]
    [InlineData(Cards::Reason.Lost)]
    [InlineData(Cards::Reason.Stolen)]
    [InlineData(Cards::Reason.Fraud)]
    public void Validation_Works(Cards::Reason rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Cards::Reason> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Cards::Reason>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<IncreaseInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Cards::Reason.Expiring)]
    [InlineData(Cards::Reason.Lost)]
    [InlineData(Cards::Reason.Stolen)]
    [InlineData(Cards::Reason.Fraud)]
    public void SerializationRoundtrip_Works(Cards::Reason rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Cards::Reason> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Cards::Reason>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Cards::Reason>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Cards::Reason>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
