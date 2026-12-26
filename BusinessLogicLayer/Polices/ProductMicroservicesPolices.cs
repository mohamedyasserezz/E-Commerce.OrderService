using Polly;

namespace BusinessLogicLayer.Polices;

internal class ProductMicroservicesPolices : IProductMicroservicesPolices
{
    public IAsyncPolicy<HttpResponseMessage> GetFullbackPolicy()
    {
        Policy<HttpResponseMessage> fallbackPolicy = Policy<HttpResponseMessage>
            .Handle<HttpRequestException>()
            .OrResult(msg => !msg.IsSuccessStatusCode)
            .FallbackAsync(new HttpResponseMessage(System.Net.HttpStatusCode.OK)
            {
                Content = new StringContent("Fallback response from Product Microservice")
            });
    }
}
