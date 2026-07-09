using EPiServer.DataAbstraction;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Schedulers.Marketplace.Interfaces;

namespace Ericsson.Core.Schedulers.Marketplace.Variables
{
    public class CompanyVariables : ICompanyVariables
    {
        private readonly IContentTypeRepository _contentTypeRepository;
        private int _companyPageTypeId;

        public CompanyVariables(IContentTypeRepository contentTypeRepository)
        {
            _contentTypeRepository = contentTypeRepository;
        }

        public int CompanyPageTypeId
        {
            get
            {
                if (_companyPageTypeId != default)
                {
                    return _companyPageTypeId;
                }

                var contentType = _contentTypeRepository.Load<CompanyPage>();
                _companyPageTypeId = contentType?.ID ?? default(int);
                return _companyPageTypeId;
            }
        }
    }
}