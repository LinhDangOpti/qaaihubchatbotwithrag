using EPiServer.Shell;
using Ericsson.Core.Models.Pages;

namespace Ericsson.Core.Business.EditorDescriptors
{
    [UIDescriptorRegistration]
	public class TagPageUIDescriptor: UIDescriptor<TagPage>
	{
		public TagPageUIDescriptor() : base("epi-iconObjectProduct")
		{

		}
	}
}