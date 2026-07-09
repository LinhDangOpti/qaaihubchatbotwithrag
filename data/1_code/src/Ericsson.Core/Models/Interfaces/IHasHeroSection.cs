using EPiServer.Core;
using Ericsson.Core.Models.Blocks;

namespace Ericsson.Core.Models.Interfaces
{
	public interface IHasHeroSection
	{
		ContentArea HeroSection{ get; set; }
	}
    
    /// <summary>
    /// Alternative interface for content type that directly use <see cref="SmallHeroBlock"/> instead of a ContentArea for Hero section
    /// </summary>
    public interface IUseHeroBlock
    {
        // TODO: remove this property (& related implemetation) if no more use
        SmallHeroBlock Hero { get; set; }

        ContentReference HeroLink { get; set; }
    }

}