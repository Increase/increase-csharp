using System;
using Increase.Api.Models.Cards;

namespace Increase.Api.Tests.Models.Cards;

public class CardUpdateEncryptedPinParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new CardUpdateEncryptedPinParams
        {
            CardID = "card_oubs0hwk5rn6knuecxg2",
            EncryptedPin = "gV6PRtNPz0DTU0PPQrPnPQ==",
        };

        string expectedCardID = "card_oubs0hwk5rn6knuecxg2";
        string expectedEncryptedPin = "gV6PRtNPz0DTU0PPQrPnPQ==";

        Assert.Equal(expectedCardID, parameters.CardID);
        Assert.Equal(expectedEncryptedPin, parameters.EncryptedPin);
    }

    [Fact]
    public void Url_Works()
    {
        CardUpdateEncryptedPinParams parameters = new()
        {
            CardID = "card_oubs0hwk5rn6knuecxg2",
            EncryptedPin = "gV6PRtNPz0DTU0PPQrPnPQ==",
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.increase.com/cards/card_oubs0hwk5rn6knuecxg2/update_encrypted_pin"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new CardUpdateEncryptedPinParams
        {
            CardID = "card_oubs0hwk5rn6knuecxg2",
            EncryptedPin = "gV6PRtNPz0DTU0PPQrPnPQ==",
        };

        CardUpdateEncryptedPinParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
