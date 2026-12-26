namespace BusinessLogicLayer.Polices;

using Polly;
public interface IUserMicroservicesPolices
{
    IAsyncPolicy<HttpResponseMessage> GetRetryPolicy();
    IAsyncPolicy<HttpResponseMessage> GetExponentialBackoffPolicy();
    IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy();
}
