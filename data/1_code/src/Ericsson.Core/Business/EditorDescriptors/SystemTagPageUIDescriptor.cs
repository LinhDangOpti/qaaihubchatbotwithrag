using EPiServer.Shell;
using Ericsson.Core.Models.Pages;

namespace Ericsson.Core.Business.EditorDescriptors
{
    [UIDescriptorRegistration]
    public class SystemTagPageUIDescriptor : UIDescriptor<SystemTagPage>
    {
        public SystemTagPageUIDescriptor() : base("epi-iconObjectProduct")
        {

        }
    }
}