using EPiServer.DataAbstraction;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Schedulers.ProductCatalog.Interfaces;

namespace Ericsson.Core.Schedulers.ProductCatalog.Variables
{
    /// <summary>
    /// Get product page type id from content type repository
    /// </summary>
    public class ProductVariables : IProductVariables
    {
        private readonly IContentTypeRepository _contentTypeRepository;
        private int _ProductPageTypeId;

        public ProductVariables(IContentTypeRepository contentTypeRepository)
        {
            _contentTypeRepository = contentTypeRepository;
        }

        public int ProductPageTypeId
        {
            get
            {
                if (_ProductPageTypeId != default(int))
                {
                    return _ProductPageTypeId;
                }

                var contentType = _contentTypeRepository.Load<ProductPage>();
                _ProductPageTypeId = contentType?.ID ?? default(int);
                return _ProductPageTypeId;
            }
        }
    }
}
