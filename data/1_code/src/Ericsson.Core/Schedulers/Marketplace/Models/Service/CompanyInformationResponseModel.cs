using System;

namespace Ericsson.Core.Schedulers.Marketplace.Models.Service
{
    public class CompanyInformationResponseModel
    {
        public string Id { get; set; }
        public string Description { get; set; }
        public string Name { get; set; }
        public Uri Url { get; set; }
    }
}