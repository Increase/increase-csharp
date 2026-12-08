using System.Threading.Tasks;

namespace Increase.Api.Tests.Services.Simulations;

public class CardValidationServiceTest : TestBase
{
    [Fact]
    public async Task Create_Works()
    {
        var cardPayment = await this.client.Simulations.CardValidations.Create(
            new(),
            TestContext.Current.CancellationToken
        );
        cardPayment.Validate();
    }
}
