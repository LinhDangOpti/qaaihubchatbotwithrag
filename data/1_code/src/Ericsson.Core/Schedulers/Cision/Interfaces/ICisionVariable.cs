namespace Ericsson.Core.Schedulers.Cision.Interfaces
{
    /// <summary>
    /// Variables used in Cision import schedule job feature.
    /// </summary>
    public interface ICisionVariable
    {
        /// <summary>
        /// Gets the press release container page type identifier.
        /// </summary>
        /// <value>
        /// The press release container page type identifier.
        /// </value>
        int DateContainerPageTypeId { get; }

        /// <summary>
        /// Gets the press release page type identifier.
        /// </summary>
        /// <value>
        /// The press release page type identifier.
        /// </value>
        int PressReleasePageTypeId { get; }
    }
}
