using System.Threading.Tasks;

namespace Increase.Api.Tests.Services.Simulations;

public class CardFinancialServiceTest : TestBase
{
    [Fact]
    public async Task Create_Works()
    {
        var cardPayment = await this.client.Simulations.CardFinancials.Create(
            new() { Amount = 1000 },
            TestContext.Current.CancellationToken
        );
        cardPayment.Validate();
    }
}
