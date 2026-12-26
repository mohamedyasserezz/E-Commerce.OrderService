using Polly;

namespace BusinessLogicLayer.Polices;

public interface IProductMicroservicesPolices
{
    IAsyncPolicy<HttpResponseMessage> GetFullbackPolicy();
}
