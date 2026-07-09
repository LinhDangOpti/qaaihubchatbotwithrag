namespace Ericsson.Core.Services.Interfaces.CdnSwitchers
{
    public class HostnameMappingAddInput
    {
        public string FromHost { get; set; }
        public string ToHost { get; set; }
        public bool IsActive { get; set; }
        public string LastModifiedBy { get; set; }
    }
}