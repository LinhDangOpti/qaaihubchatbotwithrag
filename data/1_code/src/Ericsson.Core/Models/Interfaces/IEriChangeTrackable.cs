using System;

namespace Ericsson.Core.Models.Interfaces;

public interface IEriChangeTrackable
{
    public DateTime ActualSavedTime { get; set; }
    
}