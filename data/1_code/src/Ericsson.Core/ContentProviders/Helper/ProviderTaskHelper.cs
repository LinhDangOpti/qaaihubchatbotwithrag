using EPiServer.Logging;
using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Ericsson.Core.Helpers;

namespace Ericsson.Core.ContentProviders.Helper
{
    public static class ProviderTaskHelper
    {
        /// <summary>
        /// will return exception if fail many times
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="task">special task need to run with retry</param>
        /// <param name="maxRetries">max time to try if fail, default is 2</param>
        /// <param name="durationBetweenRetry"> duration of 2 tries time in miliseconds, default is 5000</param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static Task<T> RunWithRetry<T>(this Task<T> task, uint maxRetries = 2, int durationBetweenRetry = 5000)
        {
            return RunWithRetry(() => task, maxRetries, durationBetweenRetry);
        }

        /// <summary>
        /// will return exception if fail many times
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="func"></param>
        /// <param name="maxRetries">max time to try if fail, default is 2</param>
        /// <param name="durationBetweenRetry"> duration of 2 tries time in miliseconds, default is 5000</param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static async Task<T> RunWithRetry<T>(Func<Task<T>> func, uint maxRetries = 2,
            int durationBetweenRetry = 5000)
        {
            var retryCounter = 0;
            while (retryCounter < maxRetries)
            {
                try
                {
                    var result = await func();
                    return result;
                }
                catch (Exception e)
                {
                    retryCounter++;
                    ProviderHelper.ProviderLogger.Value.Error($"Execute task error, retries counter = {retryCounter}",
                        e);
                    if (retryCounter >= maxRetries)
                    {
                        throw;
                    }

                    await Task.Delay(durationBetweenRetry);
                }
            }

            throw new Exception("Retries must greater than 0");
        }

        /// <summary>
        /// 
        /// </summary>
        static readonly SemaphoreSlim NewsProviderSemaphore = new(1, 1);

        /// <summary>
        /// Run a task with a background context, which can separate with current context
        /// </summary>
        /// <param name="taskCreator"></param>
        /// <param name="timeoutMilliseconds"></param>
        /// <param name="caller"></param>
        public static async Task<T> RunBackgroundQueueTask<T>(Func<Task<T>> taskCreator, int timeoutMilliseconds = 1000,
            [CallerMemberName] string caller = "")
        {
            var data = await TaskHelper.RunBackgroundContextQueueTask(taskCreator, NewsProviderSemaphore,
                timeoutMilliseconds, caller);
            return data;
        }

        /// <summary>
        /// Run a task with a background context, which can separate with current context
        /// </summary>
        /// <param name="taskCreator"></param>
        /// <param name="timeoutMilliseconds"></param>
        public static async Task RunBackgroundQueueTask(Func<Task> taskCreator, int timeoutMilliseconds = 1000)
        {
            await TaskHelper.RunBackgroundContextQueueTask(taskCreator, NewsProviderSemaphore, timeoutMilliseconds);
        }
    }
}