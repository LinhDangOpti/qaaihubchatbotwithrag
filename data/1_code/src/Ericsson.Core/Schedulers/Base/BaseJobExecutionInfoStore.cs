using System;
using System.Collections.Generic;
using EPiServer.Data;
using EPiServer.Data.Dynamic;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Ericsson.Core.Schedulers.Base;

/// <summary>
/// base job execution information
/// </summary>
[EPiServerDataStore(AutomaticallyCreateStore = true, AutomaticallyRemapStore = true)]
public class BaseJobExecutionInfoStore
{
    public Identity Id { get; set; }
    
    public Guid JobId { get; set; }
    
    /// <summary>
    /// job last time run successfully
    /// </summary>
    public DateTime LastExecTime { get; set; }

    [BindNever] public string LastExecTimeStr => LastExecTime.ToString("");
    
    public IList<ErrorItem> ErrorItems { get; set; } = new List<ErrorItem>();
}