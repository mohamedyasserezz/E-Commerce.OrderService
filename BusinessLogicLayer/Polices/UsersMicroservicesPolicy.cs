using Microsoft.Extensions.Logging;
using Polly;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogicLayer.Polices;

internal class UsersMicroservicesPolicy(ILogger<UsersMicroservicesPolicy> _logger) : IUserMicroservicesPolices
{
    public IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
    => Policy.HandleResult<HttpResponseMessage>(r => !r.IsSuccessStatusCode)
             .WaitAndRetryAsync(
            retryCount: 3,
            sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(2),
            onRetry: (outcome, timespan, retryAttempt, context) =>
            {
                // Log the retry attempt
                _logger.LogWarning($"Retry attempt {retryAttempt} after {timespan.TotalSeconds} seconds due to: {outcome.Result?.StatusCode}");
            });

    public IAsyncPolicy<HttpResponseMessage> GetExponentialBackoffPolicy()
    {
        var jitter = new Random();
        return Policy.HandleResult<HttpResponseMessage>(r => !r.IsSuccessStatusCode)
             .WaitAndRetryAsync(
                 retryCount: 5,
                 sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt))
                 + TimeSpan.FromMilliseconds(jitter.Next(0, 500)), // Exponential backoff
                 onRetry: (outcome, timespan, retryAttempt, context) =>
                 {
                     // Log the retry attempt
                     _logger.LogWarning($"Exponential backoff retry attempt {retryAttempt} after {timespan.TotalSeconds} seconds due to: {outcome.Result?.StatusCode}");
                 });

    }

    public IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy()
    {
        return Policy.HandleResult<HttpResponseMessage>(r => !r.IsSuccessStatusCode)
             .CircuitBreakerAsync(
                 handledEventsAllowedBeforeBreaking: 3,
                 durationOfBreak: TimeSpan.FromSeconds(30),
                 onBreak: (outcome, timespan) =>
                 {
                     // Log the circuit breaker state change
                     _logger.LogWarning($"Circuit breaker opened for {timespan.TotalSeconds} seconds due to: {outcome.Result?.StatusCode}");
                 },
                 onReset: () =>
                 {
                     // Log the circuit breaker reset
                     _logger.LogInformation("Circuit breaker reset.");
                 });
    }

}