#nullable enable
using System;
using System.Text;
using System.Threading;
using Timer = System.Timers.Timer;

namespace Ericsson.Core.Schedulers.Base;

public class JobMessageScope : IDisposable
{
    private static AsyncLocal<JobLogInfo> Current { get; } = new();

    public JobMessageScope(Action<string> onMessageStatus, string logPrefix = "", Guid? scheduleJobId = null)
    {
        Current.Value = new JobLogInfo
        {
            LogPrefix = logPrefix,
            OnMessageChanged = onMessageStatus,
            ScheduleJobId = scheduleJobId,
        };
        
        Console.WriteLine($"Starting Job Message Notifier: {Current.Value} at {DateTime.UtcNow}");
        Current.Value.StartNotifier();
    }

    public static Action<string> OnStatusChanged => s =>
    {
        if (Current.Value?.OnMessageChanged == null)
        {
            return;
        }

        Current.Value.ShowMessage(s);
    };

    public void Dispose()
    {
        Current.Value?.Dispose();
        GC.SuppressFinalize(this);
    }

    public class JobLogInfo : IDisposable
    {
        private readonly StringBuilder _message = new();
        public Guid? ScheduleJobId { get; set; }

        public string? LogPrefix { get; set; }

        public required Action<string> OnMessageChanged { get; set; } = _ => { };

        public Timer Timer { get; set; } = null!;

        public void StartNotifier()
        {
            Timer = new Timer(3.5 * 1000);
            var notifier = this;
            Timer.Elapsed += (_, _) =>
            {
                var messageStr = _message.ToString();
                _message.Clear();
                if (string.IsNullOrWhiteSpace(messageStr))
                {
                    return;
                }

                if (!string.IsNullOrWhiteSpace(LogPrefix))
                {
                    messageStr = $"{LogPrefix} - {messageStr}";
                }

                OnMessageChanged($"{DateTime.UtcNow} - {messageStr}");
            };
            Timer.Disposed += (_, _) =>
            {
                Console.WriteLine($"Dispose timer for notifier: {notifier} at {DateTime.UtcNow}");
            };
            Timer.Start();
        }

        public void ShowMessage(string message)
        {
            _message.Append($" ----- {message};");
        }

        public void Dispose()
        {
            Console.WriteLine($"Dispose Message {this} at {DateTime.UtcNow}");
            Timer.Dispose();
        }

        public override string ToString()
        {
            return
                $"Notifier Data: {LogPrefix}-{ScheduleJobId}-{Thread.CurrentThread.ManagedThreadId}-{Thread.CurrentThread.Name}";
        }
    }
}