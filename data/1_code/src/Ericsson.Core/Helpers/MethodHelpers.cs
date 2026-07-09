using System;
using System.Threading;

namespace Ericsson.Core.Helpers;

public static class MethodHelpers
{
    public static T RunWithRetry<T>(Func<T> func, int delayRetrySeconds = 30, int maxAttempts = 1)
    {
        var result = default(T);
        RunWithRetry(() =>
        {
            result = func();
        }, delayRetrySeconds, maxAttempts);
        
        return result;
    }
    
    public static void RunWithRetry(Action func, int delayRetrySeconds = 30, int maxAttempts = 1)
    {
        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                func();
            }
            catch (Exception ex)
            {
                if (attempt == maxAttempts)
                {
                    throw;
                }

                var wait = TimeSpan.FromSeconds(delayRetrySeconds * attempt);
                InjectServicesHelper.WebLogger.Error(
                    ex,
                    $"Retry attempt {attempt} failed. Will retry after {wait}. Max attempts: {maxAttempts}");

                Thread.Sleep(wait);
            }
        }

        throw new InvalidOperationException("Unexpected retry failure.");
    }
}