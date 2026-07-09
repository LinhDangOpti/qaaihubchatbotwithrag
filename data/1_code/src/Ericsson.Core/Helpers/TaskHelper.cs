using EPiServer.ServiceLocation;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace Ericsson.Core.Helpers
{
    /// <summary>
    /// Utility class supports calling async method from synchronous context & calling scoped service in background thread.
    /// </summary>
    public class TaskHelper
    {
        public static void CallScopedAsyncServiceInBackgroundTask<T>(Func<T, Task> action)
        {
            Task.Run(async () =>
            {
                using (IServiceScope scope = ServiceLocator.Current.CreateAsyncScope())
                {
                    var service =
                        scope.ServiceProvider.GetRequiredService<T>();
                    await action(service);
                }
            });
        }

        public static void ExecuteAsyncTaskSynchronously<T>(Func<T, Task> action)
        {
            var service =
                ServiceLocator.Current.GetRequiredService<T>();
            Task.Run(async () => await action(service)).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Run a task with a background context, which can separate with current context
        /// </summary>
        /// <param name="taskCreator"></param>
        /// <param name="semaphore"></param>
        /// <param name="timeoutMilliseconds"></param>
        /// <typeparam name="TService"></typeparam>
        public static async Task RunBackgroundContextQueueTask<TService>(Func<TService, Task> taskCreator,
            SemaphoreSlim semaphore,
            int timeoutMilliseconds = 1000)
        {
            async Task TaskWithBackgroundContext()
            {
                using (ServiceLocator.Current.GetInstance<IBackgroundContextFactory>().Create())
                {
                    var service =
                        ServiceLocator.Current.GetRequiredService<TService>();
                    await taskCreator(service);
                }
            }

            await RunQueueTask(TaskWithBackgroundContext, semaphore, timeoutMilliseconds);
        }

        /// <summary>
        /// Run a task with a background context, which can separate with current context
        /// </summary>
        /// <param name="taskCreator"></param>
        /// <param name="semaphore">semaphore lock for this queue</param>
        /// <param name="timeoutMilliseconds"></param>
        /// <param name="caller"></param>
        public static async Task RunBackgroundContextQueueTask(Func<Task> taskCreator, SemaphoreSlim semaphore,
            int timeoutMilliseconds = 1000, [CallerMemberName] string caller = "")
        {
            async Task TaskWithBackgroundContext()
            {
                using (ServiceLocator.Current.GetInstance<IBackgroundContextFactory>().Create())
                {
                    await taskCreator();
                }
            }

            await RunQueueTask(TaskWithBackgroundContext, semaphore, timeoutMilliseconds, caller);
        }

        /// <summary>
        /// Run a task with a background context, which can separate with current context
        /// </summary>
        /// <param name="taskCreator"></param>
        /// <param name="semaphore">semaphore lock for this queue</param>
        /// <param name="timeoutMilliseconds"></param>
        /// <param name="caller"></param>
        public static async Task<T> RunBackgroundContextQueueTask<T>(Func<Task<T>> taskCreator, SemaphoreSlim semaphore,
            int timeoutMilliseconds = 1000, [CallerMemberName] string caller = "")
        {
            async Task<T> TaskWithBackgroundContext()
            {
                using (ServiceLocator.Current.GetInstance<IBackgroundContextFactory>().Create())
                {
                    return await taskCreator();
                }
            }

            var data = await RunQueueTask(TaskWithBackgroundContext, semaphore, timeoutMilliseconds, caller);
            return data;
        }

        /// <summary>
        /// Add a task to queue, then run sync all the task in separate thread
        /// </summary>
        /// <param name="taskCreator"></param>
        /// <param name="timeoutMilliseconds"></param>
        /// <param name="semaphore"></param>
        /// <param name="caller"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static async Task<T> RunQueueTask<T>(Func<Task<T>> taskCreator, SemaphoreSlim semaphore,
            int timeoutMilliseconds = 1000, [CallerMemberName] string caller = "")
        {
            var startTime = DateTime.UtcNow;
            var stopwatch = Stopwatch.StartNew();

            try
            {
                await semaphore.WaitAsync();

                var data = await taskCreator().WaitAsync(TimeSpan.FromMilliseconds(timeoutMilliseconds));

                return data;
            }
            catch (Exception e)
            {
                stopwatch.Stop();
                InjectServicesHelper.WebLogger.Error(e,
                    $"[{caller}]:Run queue task error run at {startTime} take {stopwatch.Elapsed}, timeout: {timeoutMilliseconds}");
                throw;
            }

            finally
            {
                semaphore.Release();
            }
        }

        /// <summary>
        /// Add a task to queue, then run sync all the task in separate thread
        /// </summary>
        /// <param name="taskCreator"></param>
        /// <param name="timeoutMilliseconds"></param>
        /// <param name="semaphore"></param>
        /// <param name="caller"></param>
        /// <returns></returns>
        public static async Task RunQueueTask(Func<Task> taskCreator, SemaphoreSlim semaphore,
            int timeoutMilliseconds = 1000, [CallerMemberName] string caller = "")
        {
            var startTime = DateTime.UtcNow;
            var stopwatch = Stopwatch.StartNew();
            try
            {
                await semaphore.WaitAsync();

                await taskCreator().WaitAsync(TimeSpan.FromMilliseconds(timeoutMilliseconds));
            }
            catch (Exception e)
            {
                stopwatch.Stop();
                InjectServicesHelper.WebLogger.Error(e,
                    $"[{caller}]:Run queue task error run at {startTime} take {stopwatch.Elapsed}, timeout: {timeoutMilliseconds}");
                throw;
            }

            finally
            {
                semaphore.Release();
            }
        }
    }
}