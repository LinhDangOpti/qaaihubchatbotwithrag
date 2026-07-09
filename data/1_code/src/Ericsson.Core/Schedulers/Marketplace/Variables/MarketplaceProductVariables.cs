using EPiServer.DataAbstraction;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Schedulers.Marketplace.Interfaces;

namespace Ericsson.Core.Schedulers.Marketplace.Variables
{
    public class MarketplaceProductVariables : IMarketplaceProductVariables
    {
        private readonly IContentTypeRepository _contentTypeRepository;
        private int _marketplaceProductPageTypeId;

        public MarketplaceProductVariables(IContentTypeRepository contentTypeRepository)
        {
            _contentTypeRepository = contentTypeRepository;
        }

        public int MarketplaceProductPageTypeId
        {
            get
            {
                if (_marketplaceProductPageTypeId != default)
                {
                    return _marketplaceProductPageTypeId;
                }

                var contentType = _contentTypeRepository.Load<MarketplaceProductPage>();
                _marketplaceProductPageTypeId = contentType?.ID ?? default(int);
                return _marketplaceProductPageTypeId;
            }
        }
    }
}