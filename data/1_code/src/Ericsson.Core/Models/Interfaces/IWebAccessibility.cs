namespace Ericsson.Core.Models.Interfaces;

/// <summary>
/// Interface indicates that any inherited content type has the AriaDescribedby will using by screen reader
/// </summary>
public interface IWebAccessibility
{
    /// <summary>
    /// For screen reader
    /// </summary>
    string AriaDescribedby { get; set; }
}