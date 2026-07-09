using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ericsson.Core.Helpers
{
    public static class TaskExtensions
    {
        public static async Task RunTaskWithTimeout(this Task redisModifiedTask, int timeoutMilliseconds = 1000)
        {
            var cancelTimeoutSource = new CancellationTokenSource();
            var timeoutTask = Task.Delay(timeoutMilliseconds, cancelTimeoutSource.Token);
            var tasksWithTimeout = new List<Task>()
            {
                redisModifiedTask,
                timeoutTask
            };
            var finishFirst = await Task.WhenAny(tasksWithTimeout);
            if (finishFirst == timeoutTask)
            {
                throw new TimeoutException();
            }
            cancelTimeoutSource.Cancel();
            await finishFirst;
        }

        public static async Task<T> RunTaskWithTimeout<T>(this Task<T> redisModifiedTask, int timeoutMilliseconds = 2000) where T : class
        {
            var cancelTimeoutSource =  new CancellationTokenSource();
            var timeoutTask = Task.Delay(timeoutMilliseconds, cancelTimeoutSource.Token);
            var tasksWithTimeout = new List<Task>()
            {
                redisModifiedTask,
                timeoutTask
            };
            var finishFirst = await Task.WhenAny(tasksWithTimeout);
            if (finishFirst == timeoutTask)
            {
                throw new TimeoutException();
            }
            cancelTimeoutSource.Cancel();
            var data = await redisModifiedTask;
            return data;
        }
    }
}
