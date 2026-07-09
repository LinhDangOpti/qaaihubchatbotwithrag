using AutoMapper;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.ViewModels.Pages.Marketplaces;

namespace Ericsson.Core.MappingProfiles
{
    public class MarketplaceMappingProfile : Profile
    {
        public MarketplaceMappingProfile()
        {
            CreateMap<MarketplaceProductPage, MarketplaceSimilarProductViewModel>()
                .ForMember(x => x.Badges, opt => opt.Ignore())
                .ForMember(x => x.Url, opt => opt.Ignore())
                .ForMember(x => x.Thumbnail, opt => opt.Ignore())
                .ForMember(x => x.CompanyLogo, opt => opt.Ignore());
        }
    }
}