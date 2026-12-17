using System;
using System.Collections.Generic;
using System.Text.Json;
using Increase.Api.Core;
using Increase.Api.Exceptions;
using Cards = Increase.Api.Models.Cards;

namespace Increase.Api.Tests.Models.Cards;

public class CardTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::Card
        {
            ID = "card_oubs0hwk5rn6knuecxg2",
            AccountID = "account_in71c4amph0vgo2qllky",
            AuthorizationControls = new()
            {
                MerchantAcceptorIdentifier = new()
                {
                    Allowed = [new("identifier")],
                    Blocked = [new("identifier")],
                },
                MerchantCategoryCode = new() { Allowed = [new("code")], Blocked = [new("5734")] },
                MerchantCountry = new() { Allowed = [new("country")], Blocked = [new("country")] },
                Usage = new()
                {
                    Category = Cards::CardAuthorizationControlsUsageCategory.MultiUse,
                    MultiUse = new(
                        [
                            new()
                            {
                                Interval =
                                    Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.PerMonth,
                                MerchantCategoryCodes = [new("code")],
                                SettlementAmount = 100000,
                            },
                        ]
                    ),
                    SingleUse = new(
                        new Cards::CardAuthorizationControlsUsageSingleUseSettlementAmount()
                        {
                            Comparison =
                                Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals,
                            Value = 0,
                        }
                    ),
                },
            },
            BillingAddress = new()
            {
                City = "New York",
                Line1 = "33 Liberty Street",
                Line2 = null,
                PostalCode = "10045",
                State = "NY",
            },
            Bin = "42424242",
            CardProgram = new()
            {
                CommercialChoiceOmni = new("-16699"),
                Fleet = new()
                {
                    Prompts = [new(Cards::CardCardProgramFleetPromptCategory.GenericIdentifier)],
                    PurchaseRestrictions = new()
                    {
                        AllowedCategories =
                        [
                            new(
                                Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline
                            ),
                        ],
                        AllowedGasolineGrades =
                        [
                            new(
                                Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular
                            ),
                        ],
                    },
                },
                ProgramType = Cards::CardCardProgramProgramType.CorporateCredit,
            },
            CardholderName = new()
            {
                First = "Ian",
                Last = "Crease",
                Middle = null,
            },
            CreatedAt = DateTimeOffset.Parse("2020-01-31T23:59:59Z"),
            Description = "Office Expenses",
            DigitalWallet = new()
            {
                DigitalCardProfileID = "digital_card_profile_s3puplu90f04xhcwkiga",
                Email = "user@example.com",
                Phone = "+16505046304",
            },
            EntityID = null,
            ExpirationMonth = 11,
            ExpirationYear = 2028,
            IdempotencyKey = null,
            Last4 = "4242",
            Renewals =
            [
                new()
                {
                    PreviousExpirationMonth = 11,
                    PreviousExpirationYear = 2024,
                    RenewedAt = DateTimeOffset.Parse("2020-01-31T23:59:59Z"),
                },
            ],
            ReplacementFor = new()
            {
                CardID = "card_id",
                Reason = Cards::CardReplacementForReason.Expiring,
            },
            Status = Cards::CardStatus.Active,
            Type = Cards::Type.Card,
        };

        string expectedID = "card_oubs0hwk5rn6knuecxg2";
        string expectedAccountID = "account_in71c4amph0vgo2qllky";
        Cards::CardAuthorizationControls expectedAuthorizationControls = new()
        {
            MerchantAcceptorIdentifier = new()
            {
                Allowed = [new("identifier")],
                Blocked = [new("identifier")],
            },
            MerchantCategoryCode = new() { Allowed = [new("code")], Blocked = [new("5734")] },
            MerchantCountry = new() { Allowed = [new("country")], Blocked = [new("country")] },
            Usage = new()
            {
                Category = Cards::CardAuthorizationControlsUsageCategory.MultiUse,
                MultiUse = new(
                    [
                        new()
                        {
                            Interval =
                                Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.PerMonth,
                            MerchantCategoryCodes = [new("code")],
                            SettlementAmount = 100000,
                        },
                    ]
                ),
                SingleUse = new(
                    new Cards::CardAuthorizationControlsUsageSingleUseSettlementAmount()
                    {
                        Comparison =
                            Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals,
                        Value = 0,
                    }
                ),
            },
        };
        Cards::CardBillingAddress expectedBillingAddress = new()
        {
            City = "New York",
            Line1 = "33 Liberty Street",
            Line2 = null,
            PostalCode = "10045",
            State = "NY",
        };
        string expectedBin = "42424242";
        Cards::CardCardProgram expectedCardProgram = new()
        {
            CommercialChoiceOmni = new("-16699"),
            Fleet = new()
            {
                Prompts = [new(Cards::CardCardProgramFleetPromptCategory.GenericIdentifier)],
                PurchaseRestrictions = new()
                {
                    AllowedCategories =
                    [
                        new(
                            Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline
                        ),
                    ],
                    AllowedGasolineGrades =
                    [
                        new(
                            Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular
                        ),
                    ],
                },
            },
            ProgramType = Cards::CardCardProgramProgramType.CorporateCredit,
        };
        Cards::CardCardholderName expectedCardholderName = new()
        {
            First = "Ian",
            Last = "Crease",
            Middle = null,
        };
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2020-01-31T23:59:59Z");
        string expectedDescription = "Office Expenses";
        Cards::CardDigitalWallet expectedDigitalWallet = new()
        {
            DigitalCardProfileID = "digital_card_profile_s3puplu90f04xhcwkiga",
            Email = "user@example.com",
            Phone = "+16505046304",
        };
        long expectedExpirationMonth = 11;
        long expectedExpirationYear = 2028;
        string expectedLast4 = "4242";
        List<Cards::Renewal> expectedRenewals =
        [
            new()
            {
                PreviousExpirationMonth = 11,
                PreviousExpirationYear = 2024,
                RenewedAt = DateTimeOffset.Parse("2020-01-31T23:59:59Z"),
            },
        ];
        Cards::CardReplacementFor expectedReplacementFor = new()
        {
            CardID = "card_id",
            Reason = Cards::CardReplacementForReason.Expiring,
        };
        ApiEnum<string, Cards::CardStatus> expectedStatus = Cards::CardStatus.Active;
        ApiEnum<string, Cards::Type> expectedType = Cards::Type.Card;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedAccountID, model.AccountID);
        Assert.Equal(expectedAuthorizationControls, model.AuthorizationControls);
        Assert.Equal(expectedBillingAddress, model.BillingAddress);
        Assert.Equal(expectedBin, model.Bin);
        Assert.Equal(expectedCardProgram, model.CardProgram);
        Assert.Equal(expectedCardholderName, model.CardholderName);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedDescription, model.Description);
        Assert.Equal(expectedDigitalWallet, model.DigitalWallet);
        Assert.Null(model.EntityID);
        Assert.Equal(expectedExpirationMonth, model.ExpirationMonth);
        Assert.Equal(expectedExpirationYear, model.ExpirationYear);
        Assert.Null(model.IdempotencyKey);
        Assert.Equal(expectedLast4, model.Last4);
        Assert.Equal(expectedRenewals.Count, model.Renewals.Count);
        for (int i = 0; i < expectedRenewals.Count; i++)
        {
            Assert.Equal(expectedRenewals[i], model.Renewals[i]);
        }
        Assert.Equal(expectedReplacementFor, model.ReplacementFor);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::Card
        {
            ID = "card_oubs0hwk5rn6knuecxg2",
            AccountID = "account_in71c4amph0vgo2qllky",
            AuthorizationControls = new()
            {
                MerchantAcceptorIdentifier = new()
                {
                    Allowed = [new("identifier")],
                    Blocked = [new("identifier")],
                },
                MerchantCategoryCode = new() { Allowed = [new("code")], Blocked = [new("5734")] },
                MerchantCountry = new() { Allowed = [new("country")], Blocked = [new("country")] },
                Usage = new()
                {
                    Category = Cards::CardAuthorizationControlsUsageCategory.MultiUse,
                    MultiUse = new(
                        [
                            new()
                            {
                                Interval =
                                    Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.PerMonth,
                                MerchantCategoryCodes = [new("code")],
                                SettlementAmount = 100000,
                            },
                        ]
                    ),
                    SingleUse = new(
                        new Cards::CardAuthorizationControlsUsageSingleUseSettlementAmount()
                        {
                            Comparison =
                                Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals,
                            Value = 0,
                        }
                    ),
                },
            },
            BillingAddress = new()
            {
                City = "New York",
                Line1 = "33 Liberty Street",
                Line2 = null,
                PostalCode = "10045",
                State = "NY",
            },
            Bin = "42424242",
            CardProgram = new()
            {
                CommercialChoiceOmni = new("-16699"),
                Fleet = new()
                {
                    Prompts = [new(Cards::CardCardProgramFleetPromptCategory.GenericIdentifier)],
                    PurchaseRestrictions = new()
                    {
                        AllowedCategories =
                        [
                            new(
                                Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline
                            ),
                        ],
                        AllowedGasolineGrades =
                        [
                            new(
                                Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular
                            ),
                        ],
                    },
                },
                ProgramType = Cards::CardCardProgramProgramType.CorporateCredit,
            },
            CardholderName = new()
            {
                First = "Ian",
                Last = "Crease",
                Middle = null,
            },
            CreatedAt = DateTimeOffset.Parse("2020-01-31T23:59:59Z"),
            Description = "Office Expenses",
            DigitalWallet = new()
            {
                DigitalCardProfileID = "digital_card_profile_s3puplu90f04xhcwkiga",
                Email = "user@example.com",
                Phone = "+16505046304",
            },
            EntityID = null,
            ExpirationMonth = 11,
            ExpirationYear = 2028,
            IdempotencyKey = null,
            Last4 = "4242",
            Renewals =
            [
                new()
                {
                    PreviousExpirationMonth = 11,
                    PreviousExpirationYear = 2024,
                    RenewedAt = DateTimeOffset.Parse("2020-01-31T23:59:59Z"),
                },
            ],
            ReplacementFor = new()
            {
                CardID = "card_id",
                Reason = Cards::CardReplacementForReason.Expiring,
            },
            Status = Cards::CardStatus.Active,
            Type = Cards::Type.Card,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::Card>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::Card
        {
            ID = "card_oubs0hwk5rn6knuecxg2",
            AccountID = "account_in71c4amph0vgo2qllky",
            AuthorizationControls = new()
            {
                MerchantAcceptorIdentifier = new()
                {
                    Allowed = [new("identifier")],
                    Blocked = [new("identifier")],
                },
                MerchantCategoryCode = new() { Allowed = [new("code")], Blocked = [new("5734")] },
                MerchantCountry = new() { Allowed = [new("country")], Blocked = [new("country")] },
                Usage = new()
                {
                    Category = Cards::CardAuthorizationControlsUsageCategory.MultiUse,
                    MultiUse = new(
                        [
                            new()
                            {
                                Interval =
                                    Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.PerMonth,
                                MerchantCategoryCodes = [new("code")],
                                SettlementAmount = 100000,
                            },
                        ]
                    ),
                    SingleUse = new(
                        new Cards::CardAuthorizationControlsUsageSingleUseSettlementAmount()
                        {
                            Comparison =
                                Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals,
                            Value = 0,
                        }
                    ),
                },
            },
            BillingAddress = new()
            {
                City = "New York",
                Line1 = "33 Liberty Street",
                Line2 = null,
                PostalCode = "10045",
                State = "NY",
            },
            Bin = "42424242",
            CardProgram = new()
            {
                CommercialChoiceOmni = new("-16699"),
                Fleet = new()
                {
                    Prompts = [new(Cards::CardCardProgramFleetPromptCategory.GenericIdentifier)],
                    PurchaseRestrictions = new()
                    {
                        AllowedCategories =
                        [
                            new(
                                Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline
                            ),
                        ],
                        AllowedGasolineGrades =
                        [
                            new(
                                Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular
                            ),
                        ],
                    },
                },
                ProgramType = Cards::CardCardProgramProgramType.CorporateCredit,
            },
            CardholderName = new()
            {
                First = "Ian",
                Last = "Crease",
                Middle = null,
            },
            CreatedAt = DateTimeOffset.Parse("2020-01-31T23:59:59Z"),
            Description = "Office Expenses",
            DigitalWallet = new()
            {
                DigitalCardProfileID = "digital_card_profile_s3puplu90f04xhcwkiga",
                Email = "user@example.com",
                Phone = "+16505046304",
            },
            EntityID = null,
            ExpirationMonth = 11,
            ExpirationYear = 2028,
            IdempotencyKey = null,
            Last4 = "4242",
            Renewals =
            [
                new()
                {
                    PreviousExpirationMonth = 11,
                    PreviousExpirationYear = 2024,
                    RenewedAt = DateTimeOffset.Parse("2020-01-31T23:59:59Z"),
                },
            ],
            ReplacementFor = new()
            {
                CardID = "card_id",
                Reason = Cards::CardReplacementForReason.Expiring,
            },
            Status = Cards::CardStatus.Active,
            Type = Cards::Type.Card,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::Card>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "card_oubs0hwk5rn6knuecxg2";
        string expectedAccountID = "account_in71c4amph0vgo2qllky";
        Cards::CardAuthorizationControls expectedAuthorizationControls = new()
        {
            MerchantAcceptorIdentifier = new()
            {
                Allowed = [new("identifier")],
                Blocked = [new("identifier")],
            },
            MerchantCategoryCode = new() { Allowed = [new("code")], Blocked = [new("5734")] },
            MerchantCountry = new() { Allowed = [new("country")], Blocked = [new("country")] },
            Usage = new()
            {
                Category = Cards::CardAuthorizationControlsUsageCategory.MultiUse,
                MultiUse = new(
                    [
                        new()
                        {
                            Interval =
                                Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.PerMonth,
                            MerchantCategoryCodes = [new("code")],
                            SettlementAmount = 100000,
                        },
                    ]
                ),
                SingleUse = new(
                    new Cards::CardAuthorizationControlsUsageSingleUseSettlementAmount()
                    {
                        Comparison =
                            Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals,
                        Value = 0,
                    }
                ),
            },
        };
        Cards::CardBillingAddress expectedBillingAddress = new()
        {
            City = "New York",
            Line1 = "33 Liberty Street",
            Line2 = null,
            PostalCode = "10045",
            State = "NY",
        };
        string expectedBin = "42424242";
        Cards::CardCardProgram expectedCardProgram = new()
        {
            CommercialChoiceOmni = new("-16699"),
            Fleet = new()
            {
                Prompts = [new(Cards::CardCardProgramFleetPromptCategory.GenericIdentifier)],
                PurchaseRestrictions = new()
                {
                    AllowedCategories =
                    [
                        new(
                            Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline
                        ),
                    ],
                    AllowedGasolineGrades =
                    [
                        new(
                            Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular
                        ),
                    ],
                },
            },
            ProgramType = Cards::CardCardProgramProgramType.CorporateCredit,
        };
        Cards::CardCardholderName expectedCardholderName = new()
        {
            First = "Ian",
            Last = "Crease",
            Middle = null,
        };
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2020-01-31T23:59:59Z");
        string expectedDescription = "Office Expenses";
        Cards::CardDigitalWallet expectedDigitalWallet = new()
        {
            DigitalCardProfileID = "digital_card_profile_s3puplu90f04xhcwkiga",
            Email = "user@example.com",
            Phone = "+16505046304",
        };
        long expectedExpirationMonth = 11;
        long expectedExpirationYear = 2028;
        string expectedLast4 = "4242";
        List<Cards::Renewal> expectedRenewals =
        [
            new()
            {
                PreviousExpirationMonth = 11,
                PreviousExpirationYear = 2024,
                RenewedAt = DateTimeOffset.Parse("2020-01-31T23:59:59Z"),
            },
        ];
        Cards::CardReplacementFor expectedReplacementFor = new()
        {
            CardID = "card_id",
            Reason = Cards::CardReplacementForReason.Expiring,
        };
        ApiEnum<string, Cards::CardStatus> expectedStatus = Cards::CardStatus.Active;
        ApiEnum<string, Cards::Type> expectedType = Cards::Type.Card;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedAccountID, deserialized.AccountID);
        Assert.Equal(expectedAuthorizationControls, deserialized.AuthorizationControls);
        Assert.Equal(expectedBillingAddress, deserialized.BillingAddress);
        Assert.Equal(expectedBin, deserialized.Bin);
        Assert.Equal(expectedCardProgram, deserialized.CardProgram);
        Assert.Equal(expectedCardholderName, deserialized.CardholderName);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedDescription, deserialized.Description);
        Assert.Equal(expectedDigitalWallet, deserialized.DigitalWallet);
        Assert.Null(deserialized.EntityID);
        Assert.Equal(expectedExpirationMonth, deserialized.ExpirationMonth);
        Assert.Equal(expectedExpirationYear, deserialized.ExpirationYear);
        Assert.Null(deserialized.IdempotencyKey);
        Assert.Equal(expectedLast4, deserialized.Last4);
        Assert.Equal(expectedRenewals.Count, deserialized.Renewals.Count);
        for (int i = 0; i < expectedRenewals.Count; i++)
        {
            Assert.Equal(expectedRenewals[i], deserialized.Renewals[i]);
        }
        Assert.Equal(expectedReplacementFor, deserialized.ReplacementFor);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::Card
        {
            ID = "card_oubs0hwk5rn6knuecxg2",
            AccountID = "account_in71c4amph0vgo2qllky",
            AuthorizationControls = new()
            {
                MerchantAcceptorIdentifier = new()
                {
                    Allowed = [new("identifier")],
                    Blocked = [new("identifier")],
                },
                MerchantCategoryCode = new() { Allowed = [new("code")], Blocked = [new("5734")] },
                MerchantCountry = new() { Allowed = [new("country")], Blocked = [new("country")] },
                Usage = new()
                {
                    Category = Cards::CardAuthorizationControlsUsageCategory.MultiUse,
                    MultiUse = new(
                        [
                            new()
                            {
                                Interval =
                                    Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.PerMonth,
                                MerchantCategoryCodes = [new("code")],
                                SettlementAmount = 100000,
                            },
                        ]
                    ),
                    SingleUse = new(
                        new Cards::CardAuthorizationControlsUsageSingleUseSettlementAmount()
                        {
                            Comparison =
                                Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals,
                            Value = 0,
                        }
                    ),
                },
            },
            BillingAddress = new()
            {
                City = "New York",
                Line1 = "33 Liberty Street",
                Line2 = null,
                PostalCode = "10045",
                State = "NY",
            },
            Bin = "42424242",
            CardProgram = new()
            {
                CommercialChoiceOmni = new("-16699"),
                Fleet = new()
                {
                    Prompts = [new(Cards::CardCardProgramFleetPromptCategory.GenericIdentifier)],
                    PurchaseRestrictions = new()
                    {
                        AllowedCategories =
                        [
                            new(
                                Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline
                            ),
                        ],
                        AllowedGasolineGrades =
                        [
                            new(
                                Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular
                            ),
                        ],
                    },
                },
                ProgramType = Cards::CardCardProgramProgramType.CorporateCredit,
            },
            CardholderName = new()
            {
                First = "Ian",
                Last = "Crease",
                Middle = null,
            },
            CreatedAt = DateTimeOffset.Parse("2020-01-31T23:59:59Z"),
            Description = "Office Expenses",
            DigitalWallet = new()
            {
                DigitalCardProfileID = "digital_card_profile_s3puplu90f04xhcwkiga",
                Email = "user@example.com",
                Phone = "+16505046304",
            },
            EntityID = null,
            ExpirationMonth = 11,
            ExpirationYear = 2028,
            IdempotencyKey = null,
            Last4 = "4242",
            Renewals =
            [
                new()
                {
                    PreviousExpirationMonth = 11,
                    PreviousExpirationYear = 2024,
                    RenewedAt = DateTimeOffset.Parse("2020-01-31T23:59:59Z"),
                },
            ],
            ReplacementFor = new()
            {
                CardID = "card_id",
                Reason = Cards::CardReplacementForReason.Expiring,
            },
            Status = Cards::CardStatus.Active,
            Type = Cards::Type.Card,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::Card
        {
            ID = "card_oubs0hwk5rn6knuecxg2",
            AccountID = "account_in71c4amph0vgo2qllky",
            AuthorizationControls = new()
            {
                MerchantAcceptorIdentifier = new()
                {
                    Allowed = [new("identifier")],
                    Blocked = [new("identifier")],
                },
                MerchantCategoryCode = new() { Allowed = [new("code")], Blocked = [new("5734")] },
                MerchantCountry = new() { Allowed = [new("country")], Blocked = [new("country")] },
                Usage = new()
                {
                    Category = Cards::CardAuthorizationControlsUsageCategory.MultiUse,
                    MultiUse = new(
                        [
                            new()
                            {
                                Interval =
                                    Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.PerMonth,
                                MerchantCategoryCodes = [new("code")],
                                SettlementAmount = 100000,
                            },
                        ]
                    ),
                    SingleUse = new(
                        new Cards::CardAuthorizationControlsUsageSingleUseSettlementAmount()
                        {
                            Comparison =
                                Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals,
                            Value = 0,
                        }
                    ),
                },
            },
            BillingAddress = new()
            {
                City = "New York",
                Line1 = "33 Liberty Street",
                Line2 = null,
                PostalCode = "10045",
                State = "NY",
            },
            Bin = "42424242",
            CardProgram = new()
            {
                CommercialChoiceOmni = new("-16699"),
                Fleet = new()
                {
                    Prompts = [new(Cards::CardCardProgramFleetPromptCategory.GenericIdentifier)],
                    PurchaseRestrictions = new()
                    {
                        AllowedCategories =
                        [
                            new(
                                Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline
                            ),
                        ],
                        AllowedGasolineGrades =
                        [
                            new(
                                Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular
                            ),
                        ],
                    },
                },
                ProgramType = Cards::CardCardProgramProgramType.CorporateCredit,
            },
            CardholderName = new()
            {
                First = "Ian",
                Last = "Crease",
                Middle = null,
            },
            CreatedAt = DateTimeOffset.Parse("2020-01-31T23:59:59Z"),
            Description = "Office Expenses",
            DigitalWallet = new()
            {
                DigitalCardProfileID = "digital_card_profile_s3puplu90f04xhcwkiga",
                Email = "user@example.com",
                Phone = "+16505046304",
            },
            EntityID = null,
            ExpirationMonth = 11,
            ExpirationYear = 2028,
            IdempotencyKey = null,
            Last4 = "4242",
            Renewals =
            [
                new()
                {
                    PreviousExpirationMonth = 11,
                    PreviousExpirationYear = 2024,
                    RenewedAt = DateTimeOffset.Parse("2020-01-31T23:59:59Z"),
                },
            ],
            ReplacementFor = new()
            {
                CardID = "card_id",
                Reason = Cards::CardReplacementForReason.Expiring,
            },
            Status = Cards::CardStatus.Active,
            Type = Cards::Type.Card,
        };

        Cards::Card copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CardAuthorizationControlsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::CardAuthorizationControls
        {
            MerchantAcceptorIdentifier = new()
            {
                Allowed = [new("identifier")],
                Blocked = [new("identifier")],
            },
            MerchantCategoryCode = new() { Allowed = [new("code")], Blocked = [new("code")] },
            MerchantCountry = new() { Allowed = [new("country")], Blocked = [new("country")] },
            Usage = new()
            {
                Category = Cards::CardAuthorizationControlsUsageCategory.SingleUse,
                MultiUse = new(
                    [
                        new()
                        {
                            Interval =
                                Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.AllTime,
                            MerchantCategoryCodes = [new("code")],
                            SettlementAmount = 0,
                        },
                    ]
                ),
                SingleUse = new(
                    new Cards::CardAuthorizationControlsUsageSingleUseSettlementAmount()
                    {
                        Comparison =
                            Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals,
                        Value = 0,
                    }
                ),
            },
        };

        Cards::CardAuthorizationControlsMerchantAcceptorIdentifier expectedMerchantAcceptorIdentifier =
            new() { Allowed = [new("identifier")], Blocked = [new("identifier")] };
        Cards::CardAuthorizationControlsMerchantCategoryCode expectedMerchantCategoryCode = new()
        {
            Allowed = [new("code")],
            Blocked = [new("code")],
        };
        Cards::CardAuthorizationControlsMerchantCountry expectedMerchantCountry = new()
        {
            Allowed = [new("country")],
            Blocked = [new("country")],
        };
        Cards::CardAuthorizationControlsUsage expectedUsage = new()
        {
            Category = Cards::CardAuthorizationControlsUsageCategory.SingleUse,
            MultiUse = new(
                [
                    new()
                    {
                        Interval =
                            Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.AllTime,
                        MerchantCategoryCodes = [new("code")],
                        SettlementAmount = 0,
                    },
                ]
            ),
            SingleUse = new(
                new Cards::CardAuthorizationControlsUsageSingleUseSettlementAmount()
                {
                    Comparison =
                        Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals,
                    Value = 0,
                }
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
        var model = new Cards::CardAuthorizationControls
        {
            MerchantAcceptorIdentifier = new()
            {
                Allowed = [new("identifier")],
                Blocked = [new("identifier")],
            },
            MerchantCategoryCode = new() { Allowed = [new("code")], Blocked = [new("code")] },
            MerchantCountry = new() { Allowed = [new("country")], Blocked = [new("country")] },
            Usage = new()
            {
                Category = Cards::CardAuthorizationControlsUsageCategory.SingleUse,
                MultiUse = new(
                    [
                        new()
                        {
                            Interval =
                                Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.AllTime,
                            MerchantCategoryCodes = [new("code")],
                            SettlementAmount = 0,
                        },
                    ]
                ),
                SingleUse = new(
                    new Cards::CardAuthorizationControlsUsageSingleUseSettlementAmount()
                    {
                        Comparison =
                            Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals,
                        Value = 0,
                    }
                ),
            },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::CardAuthorizationControls>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::CardAuthorizationControls
        {
            MerchantAcceptorIdentifier = new()
            {
                Allowed = [new("identifier")],
                Blocked = [new("identifier")],
            },
            MerchantCategoryCode = new() { Allowed = [new("code")], Blocked = [new("code")] },
            MerchantCountry = new() { Allowed = [new("country")], Blocked = [new("country")] },
            Usage = new()
            {
                Category = Cards::CardAuthorizationControlsUsageCategory.SingleUse,
                MultiUse = new(
                    [
                        new()
                        {
                            Interval =
                                Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.AllTime,
                            MerchantCategoryCodes = [new("code")],
                            SettlementAmount = 0,
                        },
                    ]
                ),
                SingleUse = new(
                    new Cards::CardAuthorizationControlsUsageSingleUseSettlementAmount()
                    {
                        Comparison =
                            Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals,
                        Value = 0,
                    }
                ),
            },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::CardAuthorizationControls>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        Cards::CardAuthorizationControlsMerchantAcceptorIdentifier expectedMerchantAcceptorIdentifier =
            new() { Allowed = [new("identifier")], Blocked = [new("identifier")] };
        Cards::CardAuthorizationControlsMerchantCategoryCode expectedMerchantCategoryCode = new()
        {
            Allowed = [new("code")],
            Blocked = [new("code")],
        };
        Cards::CardAuthorizationControlsMerchantCountry expectedMerchantCountry = new()
        {
            Allowed = [new("country")],
            Blocked = [new("country")],
        };
        Cards::CardAuthorizationControlsUsage expectedUsage = new()
        {
            Category = Cards::CardAuthorizationControlsUsageCategory.SingleUse,
            MultiUse = new(
                [
                    new()
                    {
                        Interval =
                            Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.AllTime,
                        MerchantCategoryCodes = [new("code")],
                        SettlementAmount = 0,
                    },
                ]
            ),
            SingleUse = new(
                new Cards::CardAuthorizationControlsUsageSingleUseSettlementAmount()
                {
                    Comparison =
                        Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals,
                    Value = 0,
                }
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
        var model = new Cards::CardAuthorizationControls
        {
            MerchantAcceptorIdentifier = new()
            {
                Allowed = [new("identifier")],
                Blocked = [new("identifier")],
            },
            MerchantCategoryCode = new() { Allowed = [new("code")], Blocked = [new("code")] },
            MerchantCountry = new() { Allowed = [new("country")], Blocked = [new("country")] },
            Usage = new()
            {
                Category = Cards::CardAuthorizationControlsUsageCategory.SingleUse,
                MultiUse = new(
                    [
                        new()
                        {
                            Interval =
                                Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.AllTime,
                            MerchantCategoryCodes = [new("code")],
                            SettlementAmount = 0,
                        },
                    ]
                ),
                SingleUse = new(
                    new Cards::CardAuthorizationControlsUsageSingleUseSettlementAmount()
                    {
                        Comparison =
                            Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals,
                        Value = 0,
                    }
                ),
            },
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::CardAuthorizationControls
        {
            MerchantAcceptorIdentifier = new()
            {
                Allowed = [new("identifier")],
                Blocked = [new("identifier")],
            },
            MerchantCategoryCode = new() { Allowed = [new("code")], Blocked = [new("code")] },
            MerchantCountry = new() { Allowed = [new("country")], Blocked = [new("country")] },
            Usage = new()
            {
                Category = Cards::CardAuthorizationControlsUsageCategory.SingleUse,
                MultiUse = new(
                    [
                        new()
                        {
                            Interval =
                                Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.AllTime,
                            MerchantCategoryCodes = [new("code")],
                            SettlementAmount = 0,
                        },
                    ]
                ),
                SingleUse = new(
                    new Cards::CardAuthorizationControlsUsageSingleUseSettlementAmount()
                    {
                        Comparison =
                            Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals,
                        Value = 0,
                    }
                ),
            },
        };

        Cards::CardAuthorizationControls copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CardAuthorizationControlsMerchantAcceptorIdentifierTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantAcceptorIdentifier
        {
            Allowed = [new("identifier")],
            Blocked = [new("identifier")],
        };

        List<Cards::CardAuthorizationControlsMerchantAcceptorIdentifierAllowed> expectedAllowed =
        [
            new("identifier"),
        ];
        List<Cards::CardAuthorizationControlsMerchantAcceptorIdentifierBlocked> expectedBlocked =
        [
            new("identifier"),
        ];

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
        var model = new Cards::CardAuthorizationControlsMerchantAcceptorIdentifier
        {
            Allowed = [new("identifier")],
            Blocked = [new("identifier")],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Cards::CardAuthorizationControlsMerchantAcceptorIdentifier>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantAcceptorIdentifier
        {
            Allowed = [new("identifier")],
            Blocked = [new("identifier")],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Cards::CardAuthorizationControlsMerchantAcceptorIdentifier>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        List<Cards::CardAuthorizationControlsMerchantAcceptorIdentifierAllowed> expectedAllowed =
        [
            new("identifier"),
        ];
        List<Cards::CardAuthorizationControlsMerchantAcceptorIdentifierBlocked> expectedBlocked =
        [
            new("identifier"),
        ];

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
        var model = new Cards::CardAuthorizationControlsMerchantAcceptorIdentifier
        {
            Allowed = [new("identifier")],
            Blocked = [new("identifier")],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantAcceptorIdentifier
        {
            Allowed = [new("identifier")],
            Blocked = [new("identifier")],
        };

        Cards::CardAuthorizationControlsMerchantAcceptorIdentifier copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CardAuthorizationControlsMerchantAcceptorIdentifierAllowedTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantAcceptorIdentifierAllowed
        {
            Identifier = "identifier",
        };

        string expectedIdentifier = "identifier";

        Assert.Equal(expectedIdentifier, model.Identifier);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantAcceptorIdentifierAllowed
        {
            Identifier = "identifier",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Cards::CardAuthorizationControlsMerchantAcceptorIdentifierAllowed>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantAcceptorIdentifierAllowed
        {
            Identifier = "identifier",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Cards::CardAuthorizationControlsMerchantAcceptorIdentifierAllowed>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedIdentifier = "identifier";

        Assert.Equal(expectedIdentifier, deserialized.Identifier);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantAcceptorIdentifierAllowed
        {
            Identifier = "identifier",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantAcceptorIdentifierAllowed
        {
            Identifier = "identifier",
        };

        Cards::CardAuthorizationControlsMerchantAcceptorIdentifierAllowed copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CardAuthorizationControlsMerchantAcceptorIdentifierBlockedTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantAcceptorIdentifierBlocked
        {
            Identifier = "identifier",
        };

        string expectedIdentifier = "identifier";

        Assert.Equal(expectedIdentifier, model.Identifier);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantAcceptorIdentifierBlocked
        {
            Identifier = "identifier",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Cards::CardAuthorizationControlsMerchantAcceptorIdentifierBlocked>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantAcceptorIdentifierBlocked
        {
            Identifier = "identifier",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Cards::CardAuthorizationControlsMerchantAcceptorIdentifierBlocked>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedIdentifier = "identifier";

        Assert.Equal(expectedIdentifier, deserialized.Identifier);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantAcceptorIdentifierBlocked
        {
            Identifier = "identifier",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantAcceptorIdentifierBlocked
        {
            Identifier = "identifier",
        };

        Cards::CardAuthorizationControlsMerchantAcceptorIdentifierBlocked copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CardAuthorizationControlsMerchantCategoryCodeTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantCategoryCode
        {
            Allowed = [new("code")],
            Blocked = [new("code")],
        };

        List<Cards::CardAuthorizationControlsMerchantCategoryCodeAllowed> expectedAllowed =
        [
            new("code"),
        ];
        List<Cards::CardAuthorizationControlsMerchantCategoryCodeBlocked> expectedBlocked =
        [
            new("code"),
        ];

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
        var model = new Cards::CardAuthorizationControlsMerchantCategoryCode
        {
            Allowed = [new("code")],
            Blocked = [new("code")],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Cards::CardAuthorizationControlsMerchantCategoryCode>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantCategoryCode
        {
            Allowed = [new("code")],
            Blocked = [new("code")],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Cards::CardAuthorizationControlsMerchantCategoryCode>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        List<Cards::CardAuthorizationControlsMerchantCategoryCodeAllowed> expectedAllowed =
        [
            new("code"),
        ];
        List<Cards::CardAuthorizationControlsMerchantCategoryCodeBlocked> expectedBlocked =
        [
            new("code"),
        ];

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
        var model = new Cards::CardAuthorizationControlsMerchantCategoryCode
        {
            Allowed = [new("code")],
            Blocked = [new("code")],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantCategoryCode
        {
            Allowed = [new("code")],
            Blocked = [new("code")],
        };

        Cards::CardAuthorizationControlsMerchantCategoryCode copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CardAuthorizationControlsMerchantCategoryCodeAllowedTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantCategoryCodeAllowed
        {
            Code = "code",
        };

        string expectedCode = "code";

        Assert.Equal(expectedCode, model.Code);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantCategoryCodeAllowed
        {
            Code = "code",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Cards::CardAuthorizationControlsMerchantCategoryCodeAllowed>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantCategoryCodeAllowed
        {
            Code = "code",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Cards::CardAuthorizationControlsMerchantCategoryCodeAllowed>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedCode = "code";

        Assert.Equal(expectedCode, deserialized.Code);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantCategoryCodeAllowed
        {
            Code = "code",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantCategoryCodeAllowed
        {
            Code = "code",
        };

        Cards::CardAuthorizationControlsMerchantCategoryCodeAllowed copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CardAuthorizationControlsMerchantCategoryCodeBlockedTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantCategoryCodeBlocked
        {
            Code = "code",
        };

        string expectedCode = "code";

        Assert.Equal(expectedCode, model.Code);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantCategoryCodeBlocked
        {
            Code = "code",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Cards::CardAuthorizationControlsMerchantCategoryCodeBlocked>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantCategoryCodeBlocked
        {
            Code = "code",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Cards::CardAuthorizationControlsMerchantCategoryCodeBlocked>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedCode = "code";

        Assert.Equal(expectedCode, deserialized.Code);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantCategoryCodeBlocked
        {
            Code = "code",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantCategoryCodeBlocked
        {
            Code = "code",
        };

        Cards::CardAuthorizationControlsMerchantCategoryCodeBlocked copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CardAuthorizationControlsMerchantCountryTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantCountry
        {
            Allowed = [new("country")],
            Blocked = [new("country")],
        };

        List<Cards::CardAuthorizationControlsMerchantCountryAllowed> expectedAllowed =
        [
            new("country"),
        ];
        List<Cards::CardAuthorizationControlsMerchantCountryBlocked> expectedBlocked =
        [
            new("country"),
        ];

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
        var model = new Cards::CardAuthorizationControlsMerchantCountry
        {
            Allowed = [new("country")],
            Blocked = [new("country")],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Cards::CardAuthorizationControlsMerchantCountry>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantCountry
        {
            Allowed = [new("country")],
            Blocked = [new("country")],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Cards::CardAuthorizationControlsMerchantCountry>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        List<Cards::CardAuthorizationControlsMerchantCountryAllowed> expectedAllowed =
        [
            new("country"),
        ];
        List<Cards::CardAuthorizationControlsMerchantCountryBlocked> expectedBlocked =
        [
            new("country"),
        ];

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
        var model = new Cards::CardAuthorizationControlsMerchantCountry
        {
            Allowed = [new("country")],
            Blocked = [new("country")],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantCountry
        {
            Allowed = [new("country")],
            Blocked = [new("country")],
        };

        Cards::CardAuthorizationControlsMerchantCountry copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CardAuthorizationControlsMerchantCountryAllowedTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantCountryAllowed
        {
            Country = "country",
        };

        string expectedCountry = "country";

        Assert.Equal(expectedCountry, model.Country);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantCountryAllowed
        {
            Country = "country",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Cards::CardAuthorizationControlsMerchantCountryAllowed>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantCountryAllowed
        {
            Country = "country",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Cards::CardAuthorizationControlsMerchantCountryAllowed>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedCountry = "country";

        Assert.Equal(expectedCountry, deserialized.Country);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantCountryAllowed
        {
            Country = "country",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantCountryAllowed
        {
            Country = "country",
        };

        Cards::CardAuthorizationControlsMerchantCountryAllowed copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CardAuthorizationControlsMerchantCountryBlockedTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantCountryBlocked
        {
            Country = "country",
        };

        string expectedCountry = "country";

        Assert.Equal(expectedCountry, model.Country);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantCountryBlocked
        {
            Country = "country",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Cards::CardAuthorizationControlsMerchantCountryBlocked>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantCountryBlocked
        {
            Country = "country",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Cards::CardAuthorizationControlsMerchantCountryBlocked>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedCountry = "country";

        Assert.Equal(expectedCountry, deserialized.Country);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantCountryBlocked
        {
            Country = "country",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::CardAuthorizationControlsMerchantCountryBlocked
        {
            Country = "country",
        };

        Cards::CardAuthorizationControlsMerchantCountryBlocked copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CardAuthorizationControlsUsageTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::CardAuthorizationControlsUsage
        {
            Category = Cards::CardAuthorizationControlsUsageCategory.SingleUse,
            MultiUse = new(
                [
                    new()
                    {
                        Interval =
                            Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.AllTime,
                        MerchantCategoryCodes = [new("code")],
                        SettlementAmount = 0,
                    },
                ]
            ),
            SingleUse = new(
                new Cards::CardAuthorizationControlsUsageSingleUseSettlementAmount()
                {
                    Comparison =
                        Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals,
                    Value = 0,
                }
            ),
        };

        ApiEnum<string, Cards::CardAuthorizationControlsUsageCategory> expectedCategory =
            Cards::CardAuthorizationControlsUsageCategory.SingleUse;
        Cards::CardAuthorizationControlsUsageMultiUse expectedMultiUse = new(
            [
                new()
                {
                    Interval =
                        Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.AllTime,
                    MerchantCategoryCodes = [new("code")],
                    SettlementAmount = 0,
                },
            ]
        );
        Cards::CardAuthorizationControlsUsageSingleUse expectedSingleUse = new(
            new Cards::CardAuthorizationControlsUsageSingleUseSettlementAmount()
            {
                Comparison =
                    Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals,
                Value = 0,
            }
        );

        Assert.Equal(expectedCategory, model.Category);
        Assert.Equal(expectedMultiUse, model.MultiUse);
        Assert.Equal(expectedSingleUse, model.SingleUse);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::CardAuthorizationControlsUsage
        {
            Category = Cards::CardAuthorizationControlsUsageCategory.SingleUse,
            MultiUse = new(
                [
                    new()
                    {
                        Interval =
                            Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.AllTime,
                        MerchantCategoryCodes = [new("code")],
                        SettlementAmount = 0,
                    },
                ]
            ),
            SingleUse = new(
                new Cards::CardAuthorizationControlsUsageSingleUseSettlementAmount()
                {
                    Comparison =
                        Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals,
                    Value = 0,
                }
            ),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::CardAuthorizationControlsUsage>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::CardAuthorizationControlsUsage
        {
            Category = Cards::CardAuthorizationControlsUsageCategory.SingleUse,
            MultiUse = new(
                [
                    new()
                    {
                        Interval =
                            Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.AllTime,
                        MerchantCategoryCodes = [new("code")],
                        SettlementAmount = 0,
                    },
                ]
            ),
            SingleUse = new(
                new Cards::CardAuthorizationControlsUsageSingleUseSettlementAmount()
                {
                    Comparison =
                        Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals,
                    Value = 0,
                }
            ),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::CardAuthorizationControlsUsage>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, Cards::CardAuthorizationControlsUsageCategory> expectedCategory =
            Cards::CardAuthorizationControlsUsageCategory.SingleUse;
        Cards::CardAuthorizationControlsUsageMultiUse expectedMultiUse = new(
            [
                new()
                {
                    Interval =
                        Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.AllTime,
                    MerchantCategoryCodes = [new("code")],
                    SettlementAmount = 0,
                },
            ]
        );
        Cards::CardAuthorizationControlsUsageSingleUse expectedSingleUse = new(
            new Cards::CardAuthorizationControlsUsageSingleUseSettlementAmount()
            {
                Comparison =
                    Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals,
                Value = 0,
            }
        );

        Assert.Equal(expectedCategory, deserialized.Category);
        Assert.Equal(expectedMultiUse, deserialized.MultiUse);
        Assert.Equal(expectedSingleUse, deserialized.SingleUse);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::CardAuthorizationControlsUsage
        {
            Category = Cards::CardAuthorizationControlsUsageCategory.SingleUse,
            MultiUse = new(
                [
                    new()
                    {
                        Interval =
                            Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.AllTime,
                        MerchantCategoryCodes = [new("code")],
                        SettlementAmount = 0,
                    },
                ]
            ),
            SingleUse = new(
                new Cards::CardAuthorizationControlsUsageSingleUseSettlementAmount()
                {
                    Comparison =
                        Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals,
                    Value = 0,
                }
            ),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::CardAuthorizationControlsUsage
        {
            Category = Cards::CardAuthorizationControlsUsageCategory.SingleUse,
            MultiUse = new(
                [
                    new()
                    {
                        Interval =
                            Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.AllTime,
                        MerchantCategoryCodes = [new("code")],
                        SettlementAmount = 0,
                    },
                ]
            ),
            SingleUse = new(
                new Cards::CardAuthorizationControlsUsageSingleUseSettlementAmount()
                {
                    Comparison =
                        Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals,
                    Value = 0,
                }
            ),
        };

        Cards::CardAuthorizationControlsUsage copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CardAuthorizationControlsUsageCategoryTest : TestBase
{
    [Theory]
    [InlineData(Cards::CardAuthorizationControlsUsageCategory.SingleUse)]
    [InlineData(Cards::CardAuthorizationControlsUsageCategory.MultiUse)]
    public void Validation_Works(Cards::CardAuthorizationControlsUsageCategory rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Cards::CardAuthorizationControlsUsageCategory> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Cards::CardAuthorizationControlsUsageCategory>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<IncreaseInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Cards::CardAuthorizationControlsUsageCategory.SingleUse)]
    [InlineData(Cards::CardAuthorizationControlsUsageCategory.MultiUse)]
    public void SerializationRoundtrip_Works(Cards::CardAuthorizationControlsUsageCategory rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Cards::CardAuthorizationControlsUsageCategory> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Cards::CardAuthorizationControlsUsageCategory>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Cards::CardAuthorizationControlsUsageCategory>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Cards::CardAuthorizationControlsUsageCategory>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CardAuthorizationControlsUsageMultiUseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::CardAuthorizationControlsUsageMultiUse
        {
            SpendingLimits =
            [
                new()
                {
                    Interval =
                        Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.AllTime,
                    MerchantCategoryCodes = [new("code")],
                    SettlementAmount = 0,
                },
            ],
        };

        List<Cards::CardAuthorizationControlsUsageMultiUseSpendingLimit> expectedSpendingLimits =
        [
            new()
            {
                Interval =
                    Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.AllTime,
                MerchantCategoryCodes = [new("code")],
                SettlementAmount = 0,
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
        var model = new Cards::CardAuthorizationControlsUsageMultiUse
        {
            SpendingLimits =
            [
                new()
                {
                    Interval =
                        Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.AllTime,
                    MerchantCategoryCodes = [new("code")],
                    SettlementAmount = 0,
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Cards::CardAuthorizationControlsUsageMultiUse>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::CardAuthorizationControlsUsageMultiUse
        {
            SpendingLimits =
            [
                new()
                {
                    Interval =
                        Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.AllTime,
                    MerchantCategoryCodes = [new("code")],
                    SettlementAmount = 0,
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Cards::CardAuthorizationControlsUsageMultiUse>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        List<Cards::CardAuthorizationControlsUsageMultiUseSpendingLimit> expectedSpendingLimits =
        [
            new()
            {
                Interval =
                    Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.AllTime,
                MerchantCategoryCodes = [new("code")],
                SettlementAmount = 0,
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
        var model = new Cards::CardAuthorizationControlsUsageMultiUse
        {
            SpendingLimits =
            [
                new()
                {
                    Interval =
                        Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.AllTime,
                    MerchantCategoryCodes = [new("code")],
                    SettlementAmount = 0,
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::CardAuthorizationControlsUsageMultiUse
        {
            SpendingLimits =
            [
                new()
                {
                    Interval =
                        Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.AllTime,
                    MerchantCategoryCodes = [new("code")],
                    SettlementAmount = 0,
                },
            ],
        };

        Cards::CardAuthorizationControlsUsageMultiUse copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CardAuthorizationControlsUsageMultiUseSpendingLimitTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::CardAuthorizationControlsUsageMultiUseSpendingLimit
        {
            Interval = Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.AllTime,
            MerchantCategoryCodes = [new("code")],
            SettlementAmount = 0,
        };

        ApiEnum<
            string,
            Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval
        > expectedInterval =
            Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.AllTime;
        List<Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitMerchantCategoryCode> expectedMerchantCategoryCodes =
        [
            new("code"),
        ];
        long expectedSettlementAmount = 0;

        Assert.Equal(expectedInterval, model.Interval);
        Assert.NotNull(model.MerchantCategoryCodes);
        Assert.Equal(expectedMerchantCategoryCodes.Count, model.MerchantCategoryCodes.Count);
        for (int i = 0; i < expectedMerchantCategoryCodes.Count; i++)
        {
            Assert.Equal(expectedMerchantCategoryCodes[i], model.MerchantCategoryCodes[i]);
        }
        Assert.Equal(expectedSettlementAmount, model.SettlementAmount);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::CardAuthorizationControlsUsageMultiUseSpendingLimit
        {
            Interval = Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.AllTime,
            MerchantCategoryCodes = [new("code")],
            SettlementAmount = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Cards::CardAuthorizationControlsUsageMultiUseSpendingLimit>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::CardAuthorizationControlsUsageMultiUseSpendingLimit
        {
            Interval = Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.AllTime,
            MerchantCategoryCodes = [new("code")],
            SettlementAmount = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Cards::CardAuthorizationControlsUsageMultiUseSpendingLimit>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        ApiEnum<
            string,
            Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval
        > expectedInterval =
            Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.AllTime;
        List<Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitMerchantCategoryCode> expectedMerchantCategoryCodes =
        [
            new("code"),
        ];
        long expectedSettlementAmount = 0;

        Assert.Equal(expectedInterval, deserialized.Interval);
        Assert.NotNull(deserialized.MerchantCategoryCodes);
        Assert.Equal(expectedMerchantCategoryCodes.Count, deserialized.MerchantCategoryCodes.Count);
        for (int i = 0; i < expectedMerchantCategoryCodes.Count; i++)
        {
            Assert.Equal(expectedMerchantCategoryCodes[i], deserialized.MerchantCategoryCodes[i]);
        }
        Assert.Equal(expectedSettlementAmount, deserialized.SettlementAmount);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::CardAuthorizationControlsUsageMultiUseSpendingLimit
        {
            Interval = Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.AllTime,
            MerchantCategoryCodes = [new("code")],
            SettlementAmount = 0,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::CardAuthorizationControlsUsageMultiUseSpendingLimit
        {
            Interval = Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.AllTime,
            MerchantCategoryCodes = [new("code")],
            SettlementAmount = 0,
        };

        Cards::CardAuthorizationControlsUsageMultiUseSpendingLimit copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CardAuthorizationControlsUsageMultiUseSpendingLimitIntervalTest : TestBase
{
    [Theory]
    [InlineData(Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.AllTime)]
    [InlineData(Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.PerTransaction)]
    [InlineData(Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.PerDay)]
    [InlineData(Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.PerWeek)]
    [InlineData(Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.PerMonth)]
    public void Validation_Works(
        Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<IncreaseInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.AllTime)]
    [InlineData(Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.PerTransaction)]
    [InlineData(Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.PerDay)]
    [InlineData(Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.PerWeek)]
    [InlineData(Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval.PerMonth)]
    public void SerializationRoundtrip_Works(
        Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitInterval>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CardAuthorizationControlsUsageMultiUseSpendingLimitMerchantCategoryCodeTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitMerchantCategoryCode
            {
                Code = "code",
            };

        string expectedCode = "code";

        Assert.Equal(expectedCode, model.Code);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model =
            new Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitMerchantCategoryCode
            {
                Code = "code",
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitMerchantCategoryCode>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitMerchantCategoryCode
            {
                Code = "code",
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitMerchantCategoryCode>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedCode = "code";

        Assert.Equal(expectedCode, deserialized.Code);
    }

    [Fact]
    public void Validation_Works()
    {
        var model =
            new Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitMerchantCategoryCode
            {
                Code = "code",
            };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model =
            new Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitMerchantCategoryCode
            {
                Code = "code",
            };

        Cards::CardAuthorizationControlsUsageMultiUseSpendingLimitMerchantCategoryCode copied = new(
            model
        );

        Assert.Equal(model, copied);
    }
}

public class CardAuthorizationControlsUsageSingleUseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::CardAuthorizationControlsUsageSingleUse
        {
            SettlementAmount = new()
            {
                Comparison =
                    Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals,
                Value = 0,
            },
        };

        Cards::CardAuthorizationControlsUsageSingleUseSettlementAmount expectedSettlementAmount =
            new()
            {
                Comparison =
                    Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals,
                Value = 0,
            };

        Assert.Equal(expectedSettlementAmount, model.SettlementAmount);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::CardAuthorizationControlsUsageSingleUse
        {
            SettlementAmount = new()
            {
                Comparison =
                    Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals,
                Value = 0,
            },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Cards::CardAuthorizationControlsUsageSingleUse>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::CardAuthorizationControlsUsageSingleUse
        {
            SettlementAmount = new()
            {
                Comparison =
                    Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals,
                Value = 0,
            },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Cards::CardAuthorizationControlsUsageSingleUse>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        Cards::CardAuthorizationControlsUsageSingleUseSettlementAmount expectedSettlementAmount =
            new()
            {
                Comparison =
                    Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals,
                Value = 0,
            };

        Assert.Equal(expectedSettlementAmount, deserialized.SettlementAmount);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::CardAuthorizationControlsUsageSingleUse
        {
            SettlementAmount = new()
            {
                Comparison =
                    Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals,
                Value = 0,
            },
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::CardAuthorizationControlsUsageSingleUse
        {
            SettlementAmount = new()
            {
                Comparison =
                    Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals,
                Value = 0,
            },
        };

        Cards::CardAuthorizationControlsUsageSingleUse copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CardAuthorizationControlsUsageSingleUseSettlementAmountTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::CardAuthorizationControlsUsageSingleUseSettlementAmount
        {
            Comparison =
                Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals,
            Value = 0,
        };

        ApiEnum<
            string,
            Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison
        > expectedComparison =
            Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals;
        long expectedValue = 0;

        Assert.Equal(expectedComparison, model.Comparison);
        Assert.Equal(expectedValue, model.Value);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::CardAuthorizationControlsUsageSingleUseSettlementAmount
        {
            Comparison =
                Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals,
            Value = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Cards::CardAuthorizationControlsUsageSingleUseSettlementAmount>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::CardAuthorizationControlsUsageSingleUseSettlementAmount
        {
            Comparison =
                Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals,
            Value = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Cards::CardAuthorizationControlsUsageSingleUseSettlementAmount>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        ApiEnum<
            string,
            Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison
        > expectedComparison =
            Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals;
        long expectedValue = 0;

        Assert.Equal(expectedComparison, deserialized.Comparison);
        Assert.Equal(expectedValue, deserialized.Value);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::CardAuthorizationControlsUsageSingleUseSettlementAmount
        {
            Comparison =
                Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals,
            Value = 0,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::CardAuthorizationControlsUsageSingleUseSettlementAmount
        {
            Comparison =
                Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals,
            Value = 0,
        };

        Cards::CardAuthorizationControlsUsageSingleUseSettlementAmount copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CardAuthorizationControlsUsageSingleUseSettlementAmountComparisonTest : TestBase
{
    [Theory]
    [InlineData(Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals)]
    [InlineData(
        Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.LessThanOrEquals
    )]
    public void Validation_Works(
        Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<IncreaseInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.Equals)]
    [InlineData(
        Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison.LessThanOrEquals
    )]
    public void SerializationRoundtrip_Works(
        Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Cards::CardAuthorizationControlsUsageSingleUseSettlementAmountComparison
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CardBillingAddressTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::CardBillingAddress
        {
            City = "New York",
            Line1 = "33 Liberty Street",
            Line2 = null,
            PostalCode = "10045",
            State = "NY",
        };

        string expectedCity = "New York";
        string expectedLine1 = "33 Liberty Street";
        string expectedPostalCode = "10045";
        string expectedState = "NY";

        Assert.Equal(expectedCity, model.City);
        Assert.Equal(expectedLine1, model.Line1);
        Assert.Null(model.Line2);
        Assert.Equal(expectedPostalCode, model.PostalCode);
        Assert.Equal(expectedState, model.State);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::CardBillingAddress
        {
            City = "New York",
            Line1 = "33 Liberty Street",
            Line2 = null,
            PostalCode = "10045",
            State = "NY",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::CardBillingAddress>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::CardBillingAddress
        {
            City = "New York",
            Line1 = "33 Liberty Street",
            Line2 = null,
            PostalCode = "10045",
            State = "NY",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::CardBillingAddress>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedCity = "New York";
        string expectedLine1 = "33 Liberty Street";
        string expectedPostalCode = "10045";
        string expectedState = "NY";

        Assert.Equal(expectedCity, deserialized.City);
        Assert.Equal(expectedLine1, deserialized.Line1);
        Assert.Null(deserialized.Line2);
        Assert.Equal(expectedPostalCode, deserialized.PostalCode);
        Assert.Equal(expectedState, deserialized.State);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::CardBillingAddress
        {
            City = "New York",
            Line1 = "33 Liberty Street",
            Line2 = null,
            PostalCode = "10045",
            State = "NY",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::CardBillingAddress
        {
            City = "New York",
            Line1 = "33 Liberty Street",
            Line2 = null,
            PostalCode = "10045",
            State = "NY",
        };

        Cards::CardBillingAddress copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CardCardProgramTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::CardCardProgram
        {
            CommercialChoiceOmni = new("-16699"),
            Fleet = new()
            {
                Prompts = [new(Cards::CardCardProgramFleetPromptCategory.GenericIdentifier)],
                PurchaseRestrictions = new()
                {
                    AllowedCategories =
                    [
                        new(
                            Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline
                        ),
                    ],
                    AllowedGasolineGrades =
                    [
                        new(
                            Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular
                        ),
                    ],
                },
            },
            ProgramType = Cards::CardCardProgramProgramType.CorporateCredit,
        };

        Cards::CardCardProgramCommercialChoiceOmni expectedCommercialChoiceOmni = new("-16699");
        Cards::CardCardProgramFleet expectedFleet = new()
        {
            Prompts = [new(Cards::CardCardProgramFleetPromptCategory.GenericIdentifier)],
            PurchaseRestrictions = new()
            {
                AllowedCategories =
                [
                    new(
                        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline
                    ),
                ],
                AllowedGasolineGrades =
                [
                    new(
                        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular
                    ),
                ],
            },
        };
        ApiEnum<string, Cards::CardCardProgramProgramType> expectedProgramType =
            Cards::CardCardProgramProgramType.CorporateCredit;

        Assert.Equal(expectedCommercialChoiceOmni, model.CommercialChoiceOmni);
        Assert.Equal(expectedFleet, model.Fleet);
        Assert.Equal(expectedProgramType, model.ProgramType);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::CardCardProgram
        {
            CommercialChoiceOmni = new("-16699"),
            Fleet = new()
            {
                Prompts = [new(Cards::CardCardProgramFleetPromptCategory.GenericIdentifier)],
                PurchaseRestrictions = new()
                {
                    AllowedCategories =
                    [
                        new(
                            Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline
                        ),
                    ],
                    AllowedGasolineGrades =
                    [
                        new(
                            Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular
                        ),
                    ],
                },
            },
            ProgramType = Cards::CardCardProgramProgramType.CorporateCredit,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::CardCardProgram>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::CardCardProgram
        {
            CommercialChoiceOmni = new("-16699"),
            Fleet = new()
            {
                Prompts = [new(Cards::CardCardProgramFleetPromptCategory.GenericIdentifier)],
                PurchaseRestrictions = new()
                {
                    AllowedCategories =
                    [
                        new(
                            Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline
                        ),
                    ],
                    AllowedGasolineGrades =
                    [
                        new(
                            Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular
                        ),
                    ],
                },
            },
            ProgramType = Cards::CardCardProgramProgramType.CorporateCredit,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::CardCardProgram>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        Cards::CardCardProgramCommercialChoiceOmni expectedCommercialChoiceOmni = new("-16699");
        Cards::CardCardProgramFleet expectedFleet = new()
        {
            Prompts = [new(Cards::CardCardProgramFleetPromptCategory.GenericIdentifier)],
            PurchaseRestrictions = new()
            {
                AllowedCategories =
                [
                    new(
                        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline
                    ),
                ],
                AllowedGasolineGrades =
                [
                    new(
                        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular
                    ),
                ],
            },
        };
        ApiEnum<string, Cards::CardCardProgramProgramType> expectedProgramType =
            Cards::CardCardProgramProgramType.CorporateCredit;

        Assert.Equal(expectedCommercialChoiceOmni, deserialized.CommercialChoiceOmni);
        Assert.Equal(expectedFleet, deserialized.Fleet);
        Assert.Equal(expectedProgramType, deserialized.ProgramType);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::CardCardProgram
        {
            CommercialChoiceOmni = new("-16699"),
            Fleet = new()
            {
                Prompts = [new(Cards::CardCardProgramFleetPromptCategory.GenericIdentifier)],
                PurchaseRestrictions = new()
                {
                    AllowedCategories =
                    [
                        new(
                            Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline
                        ),
                    ],
                    AllowedGasolineGrades =
                    [
                        new(
                            Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular
                        ),
                    ],
                },
            },
            ProgramType = Cards::CardCardProgramProgramType.CorporateCredit,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::CardCardProgram
        {
            CommercialChoiceOmni = new("-16699"),
            Fleet = new()
            {
                Prompts = [new(Cards::CardCardProgramFleetPromptCategory.GenericIdentifier)],
                PurchaseRestrictions = new()
                {
                    AllowedCategories =
                    [
                        new(
                            Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline
                        ),
                    ],
                    AllowedGasolineGrades =
                    [
                        new(
                            Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular
                        ),
                    ],
                },
            },
            ProgramType = Cards::CardCardProgramProgramType.CorporateCredit,
        };

        Cards::CardCardProgram copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CardCardProgramCommercialChoiceOmniTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::CardCardProgramCommercialChoiceOmni { Rate = "-16699" };

        string expectedRate = "-16699";

        Assert.Equal(expectedRate, model.Rate);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::CardCardProgramCommercialChoiceOmni { Rate = "-16699" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::CardCardProgramCommercialChoiceOmni>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::CardCardProgramCommercialChoiceOmni { Rate = "-16699" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::CardCardProgramCommercialChoiceOmni>(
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
        var model = new Cards::CardCardProgramCommercialChoiceOmni { Rate = "-16699" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::CardCardProgramCommercialChoiceOmni { Rate = "-16699" };

        Cards::CardCardProgramCommercialChoiceOmni copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CardCardProgramFleetTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::CardCardProgramFleet
        {
            Prompts = [new(Cards::CardCardProgramFleetPromptCategory.GenericIdentifier)],
            PurchaseRestrictions = new()
            {
                AllowedCategories =
                [
                    new(
                        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline
                    ),
                ],
                AllowedGasolineGrades =
                [
                    new(
                        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular
                    ),
                ],
            },
        };

        List<Cards::CardCardProgramFleetPrompt> expectedPrompts =
        [
            new(Cards::CardCardProgramFleetPromptCategory.GenericIdentifier),
        ];
        Cards::CardCardProgramFleetPurchaseRestrictions expectedPurchaseRestrictions = new()
        {
            AllowedCategories =
            [
                new(
                    Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline
                ),
            ],
            AllowedGasolineGrades =
            [
                new(
                    Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular
                ),
            ],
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
        var model = new Cards::CardCardProgramFleet
        {
            Prompts = [new(Cards::CardCardProgramFleetPromptCategory.GenericIdentifier)],
            PurchaseRestrictions = new()
            {
                AllowedCategories =
                [
                    new(
                        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline
                    ),
                ],
                AllowedGasolineGrades =
                [
                    new(
                        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular
                    ),
                ],
            },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::CardCardProgramFleet>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::CardCardProgramFleet
        {
            Prompts = [new(Cards::CardCardProgramFleetPromptCategory.GenericIdentifier)],
            PurchaseRestrictions = new()
            {
                AllowedCategories =
                [
                    new(
                        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline
                    ),
                ],
                AllowedGasolineGrades =
                [
                    new(
                        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular
                    ),
                ],
            },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::CardCardProgramFleet>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<Cards::CardCardProgramFleetPrompt> expectedPrompts =
        [
            new(Cards::CardCardProgramFleetPromptCategory.GenericIdentifier),
        ];
        Cards::CardCardProgramFleetPurchaseRestrictions expectedPurchaseRestrictions = new()
        {
            AllowedCategories =
            [
                new(
                    Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline
                ),
            ],
            AllowedGasolineGrades =
            [
                new(
                    Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular
                ),
            ],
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
        var model = new Cards::CardCardProgramFleet
        {
            Prompts = [new(Cards::CardCardProgramFleetPromptCategory.GenericIdentifier)],
            PurchaseRestrictions = new()
            {
                AllowedCategories =
                [
                    new(
                        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline
                    ),
                ],
                AllowedGasolineGrades =
                [
                    new(
                        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular
                    ),
                ],
            },
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::CardCardProgramFleet
        {
            Prompts = [new(Cards::CardCardProgramFleetPromptCategory.GenericIdentifier)],
            PurchaseRestrictions = new()
            {
                AllowedCategories =
                [
                    new(
                        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline
                    ),
                ],
                AllowedGasolineGrades =
                [
                    new(
                        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular
                    ),
                ],
            },
        };

        Cards::CardCardProgramFleet copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CardCardProgramFleetPromptTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::CardCardProgramFleetPrompt
        {
            Category = Cards::CardCardProgramFleetPromptCategory.GenericIdentifier,
        };

        ApiEnum<string, Cards::CardCardProgramFleetPromptCategory> expectedCategory =
            Cards::CardCardProgramFleetPromptCategory.GenericIdentifier;

        Assert.Equal(expectedCategory, model.Category);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::CardCardProgramFleetPrompt
        {
            Category = Cards::CardCardProgramFleetPromptCategory.GenericIdentifier,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::CardCardProgramFleetPrompt>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::CardCardProgramFleetPrompt
        {
            Category = Cards::CardCardProgramFleetPromptCategory.GenericIdentifier,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::CardCardProgramFleetPrompt>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, Cards::CardCardProgramFleetPromptCategory> expectedCategory =
            Cards::CardCardProgramFleetPromptCategory.GenericIdentifier;

        Assert.Equal(expectedCategory, deserialized.Category);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::CardCardProgramFleetPrompt
        {
            Category = Cards::CardCardProgramFleetPromptCategory.GenericIdentifier,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::CardCardProgramFleetPrompt
        {
            Category = Cards::CardCardProgramFleetPromptCategory.GenericIdentifier,
        };

        Cards::CardCardProgramFleetPrompt copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CardCardProgramFleetPromptCategoryTest : TestBase
{
    [Theory]
    [InlineData(Cards::CardCardProgramFleetPromptCategory.GenericIdentifier)]
    [InlineData(Cards::CardCardProgramFleetPromptCategory.VehicleIdentifier)]
    [InlineData(Cards::CardCardProgramFleetPromptCategory.DriverIdentifier)]
    [InlineData(Cards::CardCardProgramFleetPromptCategory.OdometerReading)]
    [InlineData(Cards::CardCardProgramFleetPromptCategory.TrailerNumber)]
    [InlineData(Cards::CardCardProgramFleetPromptCategory.EmployeeNumber)]
    [InlineData(Cards::CardCardProgramFleetPromptCategory.WorkOrderOrPurchaseOrderNumber)]
    public void Validation_Works(Cards::CardCardProgramFleetPromptCategory rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Cards::CardCardProgramFleetPromptCategory> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Cards::CardCardProgramFleetPromptCategory>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<IncreaseInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Cards::CardCardProgramFleetPromptCategory.GenericIdentifier)]
    [InlineData(Cards::CardCardProgramFleetPromptCategory.VehicleIdentifier)]
    [InlineData(Cards::CardCardProgramFleetPromptCategory.DriverIdentifier)]
    [InlineData(Cards::CardCardProgramFleetPromptCategory.OdometerReading)]
    [InlineData(Cards::CardCardProgramFleetPromptCategory.TrailerNumber)]
    [InlineData(Cards::CardCardProgramFleetPromptCategory.EmployeeNumber)]
    [InlineData(Cards::CardCardProgramFleetPromptCategory.WorkOrderOrPurchaseOrderNumber)]
    public void SerializationRoundtrip_Works(Cards::CardCardProgramFleetPromptCategory rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Cards::CardCardProgramFleetPromptCategory> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Cards::CardCardProgramFleetPromptCategory>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Cards::CardCardProgramFleetPromptCategory>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Cards::CardCardProgramFleetPromptCategory>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CardCardProgramFleetPurchaseRestrictionsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::CardCardProgramFleetPurchaseRestrictions
        {
            AllowedCategories =
            [
                new(
                    Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline
                ),
            ],
            AllowedGasolineGrades =
            [
                new(
                    Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular
                ),
            ],
        };

        List<Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategory> expectedAllowedCategories =
        [
            new(Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline),
        ];
        List<Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGrade> expectedAllowedGasolineGrades =
        [
            new(Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular),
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
        var model = new Cards::CardCardProgramFleetPurchaseRestrictions
        {
            AllowedCategories =
            [
                new(
                    Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline
                ),
            ],
            AllowedGasolineGrades =
            [
                new(
                    Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular
                ),
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Cards::CardCardProgramFleetPurchaseRestrictions>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::CardCardProgramFleetPurchaseRestrictions
        {
            AllowedCategories =
            [
                new(
                    Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline
                ),
            ],
            AllowedGasolineGrades =
            [
                new(
                    Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular
                ),
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Cards::CardCardProgramFleetPurchaseRestrictions>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        List<Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategory> expectedAllowedCategories =
        [
            new(Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline),
        ];
        List<Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGrade> expectedAllowedGasolineGrades =
        [
            new(Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular),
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
        var model = new Cards::CardCardProgramFleetPurchaseRestrictions
        {
            AllowedCategories =
            [
                new(
                    Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline
                ),
            ],
            AllowedGasolineGrades =
            [
                new(
                    Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular
                ),
            ],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::CardCardProgramFleetPurchaseRestrictions
        {
            AllowedCategories =
            [
                new(
                    Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline
                ),
            ],
            AllowedGasolineGrades =
            [
                new(
                    Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular
                ),
            ],
        };

        Cards::CardCardProgramFleetPurchaseRestrictions copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CardCardProgramFleetPurchaseRestrictionsAllowedCategoryTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategory
        {
            Category =
                Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline,
        };

        ApiEnum<
            string,
            Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory
        > expectedCategory =
            Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline;

        Assert.Equal(expectedCategory, model.Category);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategory
        {
            Category =
                Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategory>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategory
        {
            Category =
                Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategory>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        ApiEnum<
            string,
            Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory
        > expectedCategory =
            Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline;

        Assert.Equal(expectedCategory, deserialized.Category);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategory
        {
            Category =
                Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategory
        {
            Category =
                Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline,
        };

        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategory copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategoryTest : TestBase
{
    [Theory]
    [InlineData(Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline)]
    [InlineData(Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Diesel)]
    [InlineData(Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.OffRoadFuel)]
    [InlineData(
        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.ElectricVehicleCharging
    )]
    [InlineData(Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.NaturalGas)]
    [InlineData(Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Kerosene)]
    [InlineData(
        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.AviationFuel
    )]
    [InlineData(Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.MarineFuel)]
    [InlineData(
        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.PackagedFuel
    )]
    [InlineData(
        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.VehicleProductsAndServices
    )]
    [InlineData(
        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.AviationProductsAndServices
    )]
    [InlineData(
        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.MarineProductsAndServices
    )]
    [InlineData(Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Merchandise)]
    [InlineData(
        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.StoreServices
    )]
    [InlineData(Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Tobacco)]
    [InlineData(Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Alcohol)]
    [InlineData(Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Food)]
    [InlineData(Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Lottery)]
    [InlineData(Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.MoneyOrders)]
    [InlineData(
        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.HealthAndBeauty
    )]
    [InlineData(
        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.GeneralPublications
    )]
    [InlineData(
        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.PrepaidAndBillPay
    )]
    [InlineData(
        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Cannabinoids
    )]
    public void Validation_Works(
        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<IncreaseInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Gasoline)]
    [InlineData(Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Diesel)]
    [InlineData(Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.OffRoadFuel)]
    [InlineData(
        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.ElectricVehicleCharging
    )]
    [InlineData(Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.NaturalGas)]
    [InlineData(Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Kerosene)]
    [InlineData(
        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.AviationFuel
    )]
    [InlineData(Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.MarineFuel)]
    [InlineData(
        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.PackagedFuel
    )]
    [InlineData(
        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.VehicleProductsAndServices
    )]
    [InlineData(
        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.AviationProductsAndServices
    )]
    [InlineData(
        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.MarineProductsAndServices
    )]
    [InlineData(Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Merchandise)]
    [InlineData(
        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.StoreServices
    )]
    [InlineData(Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Tobacco)]
    [InlineData(Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Alcohol)]
    [InlineData(Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Food)]
    [InlineData(Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Lottery)]
    [InlineData(Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.MoneyOrders)]
    [InlineData(
        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.HealthAndBeauty
    )]
    [InlineData(
        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.GeneralPublications
    )]
    [InlineData(
        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.PrepaidAndBillPay
    )]
    [InlineData(
        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory.Cannabinoids
    )]
    public void SerializationRoundtrip_Works(
        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Cards::CardCardProgramFleetPurchaseRestrictionsAllowedCategoryCategory>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGrade
        {
            Grade =
                Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular,
        };

        ApiEnum<
            string,
            Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade
        > expectedGrade =
            Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular;

        Assert.Equal(expectedGrade, model.Grade);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGrade
        {
            Grade =
                Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGrade>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGrade
        {
            Grade =
                Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGrade>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        ApiEnum<
            string,
            Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade
        > expectedGrade =
            Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular;

        Assert.Equal(expectedGrade, deserialized.Grade);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGrade
        {
            Grade =
                Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGrade
        {
            Grade =
                Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular,
        };

        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGrade copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGradeTest : TestBase
{
    [Theory]
    [InlineData(Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular)]
    [InlineData(Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.MidOrPlus)]
    [InlineData(
        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.PremiumOrSuper
    )]
    public void Validation_Works(
        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<IncreaseInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.Regular)]
    [InlineData(Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.MidOrPlus)]
    [InlineData(
        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade.PremiumOrSuper
    )]
    public void SerializationRoundtrip_Works(
        Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Cards::CardCardProgramFleetPurchaseRestrictionsAllowedGasolineGradeGrade
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CardCardProgramProgramTypeTest : TestBase
{
    [Theory]
    [InlineData(Cards::CardCardProgramProgramType.CorporateCredit)]
    [InlineData(Cards::CardCardProgramProgramType.CorporatePrepaid)]
    [InlineData(Cards::CardCardProgramProgramType.BusinessCredit)]
    [InlineData(Cards::CardCardProgramProgramType.BusinessDebit)]
    [InlineData(Cards::CardCardProgramProgramType.ConsumerCredit)]
    [InlineData(Cards::CardCardProgramProgramType.ConsumerDebit)]
    [InlineData(Cards::CardCardProgramProgramType.WorkplaceBenefitsPrepaid)]
    [InlineData(Cards::CardCardProgramProgramType.Fleet)]
    [InlineData(Cards::CardCardProgramProgramType.CommercialChoiceOmni)]
    [InlineData(Cards::CardCardProgramProgramType.EmployeeBenefitsPrepaid)]
    public void Validation_Works(Cards::CardCardProgramProgramType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Cards::CardCardProgramProgramType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Cards::CardCardProgramProgramType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<IncreaseInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Cards::CardCardProgramProgramType.CorporateCredit)]
    [InlineData(Cards::CardCardProgramProgramType.CorporatePrepaid)]
    [InlineData(Cards::CardCardProgramProgramType.BusinessCredit)]
    [InlineData(Cards::CardCardProgramProgramType.BusinessDebit)]
    [InlineData(Cards::CardCardProgramProgramType.ConsumerCredit)]
    [InlineData(Cards::CardCardProgramProgramType.ConsumerDebit)]
    [InlineData(Cards::CardCardProgramProgramType.WorkplaceBenefitsPrepaid)]
    [InlineData(Cards::CardCardProgramProgramType.Fleet)]
    [InlineData(Cards::CardCardProgramProgramType.CommercialChoiceOmni)]
    [InlineData(Cards::CardCardProgramProgramType.EmployeeBenefitsPrepaid)]
    public void SerializationRoundtrip_Works(Cards::CardCardProgramProgramType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Cards::CardCardProgramProgramType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Cards::CardCardProgramProgramType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Cards::CardCardProgramProgramType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Cards::CardCardProgramProgramType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CardCardholderNameTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::CardCardholderName
        {
            First = "first",
            Last = "last",
            Middle = "middle",
        };

        string expectedFirst = "first";
        string expectedLast = "last";
        string expectedMiddle = "middle";

        Assert.Equal(expectedFirst, model.First);
        Assert.Equal(expectedLast, model.Last);
        Assert.Equal(expectedMiddle, model.Middle);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::CardCardholderName
        {
            First = "first",
            Last = "last",
            Middle = "middle",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::CardCardholderName>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::CardCardholderName
        {
            First = "first",
            Last = "last",
            Middle = "middle",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::CardCardholderName>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedFirst = "first";
        string expectedLast = "last";
        string expectedMiddle = "middle";

        Assert.Equal(expectedFirst, deserialized.First);
        Assert.Equal(expectedLast, deserialized.Last);
        Assert.Equal(expectedMiddle, deserialized.Middle);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::CardCardholderName
        {
            First = "first",
            Last = "last",
            Middle = "middle",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::CardCardholderName
        {
            First = "first",
            Last = "last",
            Middle = "middle",
        };

        Cards::CardCardholderName copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CardDigitalWalletTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::CardDigitalWallet
        {
            DigitalCardProfileID = "digital_card_profile_id",
            Email = "email",
            Phone = "phone",
        };

        string expectedDigitalCardProfileID = "digital_card_profile_id";
        string expectedEmail = "email";
        string expectedPhone = "phone";

        Assert.Equal(expectedDigitalCardProfileID, model.DigitalCardProfileID);
        Assert.Equal(expectedEmail, model.Email);
        Assert.Equal(expectedPhone, model.Phone);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::CardDigitalWallet
        {
            DigitalCardProfileID = "digital_card_profile_id",
            Email = "email",
            Phone = "phone",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::CardDigitalWallet>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::CardDigitalWallet
        {
            DigitalCardProfileID = "digital_card_profile_id",
            Email = "email",
            Phone = "phone",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::CardDigitalWallet>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedDigitalCardProfileID = "digital_card_profile_id";
        string expectedEmail = "email";
        string expectedPhone = "phone";

        Assert.Equal(expectedDigitalCardProfileID, deserialized.DigitalCardProfileID);
        Assert.Equal(expectedEmail, deserialized.Email);
        Assert.Equal(expectedPhone, deserialized.Phone);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::CardDigitalWallet
        {
            DigitalCardProfileID = "digital_card_profile_id",
            Email = "email",
            Phone = "phone",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::CardDigitalWallet
        {
            DigitalCardProfileID = "digital_card_profile_id",
            Email = "email",
            Phone = "phone",
        };

        Cards::CardDigitalWallet copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class RenewalTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::Renewal
        {
            PreviousExpirationMonth = 0,
            PreviousExpirationYear = 0,
            RenewedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        long expectedPreviousExpirationMonth = 0;
        long expectedPreviousExpirationYear = 0;
        DateTimeOffset expectedRenewedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedPreviousExpirationMonth, model.PreviousExpirationMonth);
        Assert.Equal(expectedPreviousExpirationYear, model.PreviousExpirationYear);
        Assert.Equal(expectedRenewedAt, model.RenewedAt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::Renewal
        {
            PreviousExpirationMonth = 0,
            PreviousExpirationYear = 0,
            RenewedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::Renewal>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::Renewal
        {
            PreviousExpirationMonth = 0,
            PreviousExpirationYear = 0,
            RenewedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::Renewal>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        long expectedPreviousExpirationMonth = 0;
        long expectedPreviousExpirationYear = 0;
        DateTimeOffset expectedRenewedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedPreviousExpirationMonth, deserialized.PreviousExpirationMonth);
        Assert.Equal(expectedPreviousExpirationYear, deserialized.PreviousExpirationYear);
        Assert.Equal(expectedRenewedAt, deserialized.RenewedAt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::Renewal
        {
            PreviousExpirationMonth = 0,
            PreviousExpirationYear = 0,
            RenewedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::Renewal
        {
            PreviousExpirationMonth = 0,
            PreviousExpirationYear = 0,
            RenewedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        Cards::Renewal copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CardReplacementForTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Cards::CardReplacementFor
        {
            CardID = "card_id",
            Reason = Cards::CardReplacementForReason.Expiring,
        };

        string expectedCardID = "card_id";
        ApiEnum<string, Cards::CardReplacementForReason> expectedReason =
            Cards::CardReplacementForReason.Expiring;

        Assert.Equal(expectedCardID, model.CardID);
        Assert.Equal(expectedReason, model.Reason);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Cards::CardReplacementFor
        {
            CardID = "card_id",
            Reason = Cards::CardReplacementForReason.Expiring,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::CardReplacementFor>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Cards::CardReplacementFor
        {
            CardID = "card_id",
            Reason = Cards::CardReplacementForReason.Expiring,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Cards::CardReplacementFor>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedCardID = "card_id";
        ApiEnum<string, Cards::CardReplacementForReason> expectedReason =
            Cards::CardReplacementForReason.Expiring;

        Assert.Equal(expectedCardID, deserialized.CardID);
        Assert.Equal(expectedReason, deserialized.Reason);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Cards::CardReplacementFor
        {
            CardID = "card_id",
            Reason = Cards::CardReplacementForReason.Expiring,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Cards::CardReplacementFor
        {
            CardID = "card_id",
            Reason = Cards::CardReplacementForReason.Expiring,
        };

        Cards::CardReplacementFor copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CardReplacementForReasonTest : TestBase
{
    [Theory]
    [InlineData(Cards::CardReplacementForReason.Expiring)]
    [InlineData(Cards::CardReplacementForReason.Lost)]
    [InlineData(Cards::CardReplacementForReason.Stolen)]
    [InlineData(Cards::CardReplacementForReason.Fraud)]
    public void Validation_Works(Cards::CardReplacementForReason rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Cards::CardReplacementForReason> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Cards::CardReplacementForReason>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<IncreaseInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Cards::CardReplacementForReason.Expiring)]
    [InlineData(Cards::CardReplacementForReason.Lost)]
    [InlineData(Cards::CardReplacementForReason.Stolen)]
    [InlineData(Cards::CardReplacementForReason.Fraud)]
    public void SerializationRoundtrip_Works(Cards::CardReplacementForReason rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Cards::CardReplacementForReason> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Cards::CardReplacementForReason>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Cards::CardReplacementForReason>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Cards::CardReplacementForReason>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CardStatusTest : TestBase
{
    [Theory]
    [InlineData(Cards::CardStatus.Active)]
    [InlineData(Cards::CardStatus.Disabled)]
    [InlineData(Cards::CardStatus.Canceled)]
    public void Validation_Works(Cards::CardStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Cards::CardStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Cards::CardStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<IncreaseInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Cards::CardStatus.Active)]
    [InlineData(Cards::CardStatus.Disabled)]
    [InlineData(Cards::CardStatus.Canceled)]
    public void SerializationRoundtrip_Works(Cards::CardStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Cards::CardStatus> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Cards::CardStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Cards::CardStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Cards::CardStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class TypeTest : TestBase
{
    [Theory]
    [InlineData(Cards::Type.Card)]
    public void Validation_Works(Cards::Type rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Cards::Type> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Cards::Type>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<IncreaseInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Cards::Type.Card)]
    public void SerializationRoundtrip_Works(Cards::Type rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Cards::Type> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Cards::Type>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Cards::Type>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Cards::Type>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
