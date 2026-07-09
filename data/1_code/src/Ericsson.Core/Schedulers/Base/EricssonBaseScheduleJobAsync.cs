using System;
using System.Threading.Tasks;

namespace Ericsson.Core.Schedulers.Base;

public abstract class EricssonBaseScheduleJobAsync : EricssonBaseScheduleJob
{
    protected override string ExecuteInternal()
    {
        Exception exception = null;

        async Task<string> ExecuteInternalAsync()
        {
            try
            {
                var results = await ExecuteAsync();
                return results;
            }
            catch (Exception e)
            {
                exception = e;
                return string.Empty;
            }
        }

        var message = ExecuteInternalAsync().Result;
        if (exception != null)
        {
            throw exception;
        }

        return message;
    }

    protected abstract Task<string> ExecuteAsync();
}