#nullable enable
using AutoMapper;
using EPiServer;
using EPiServer.Core;
using EPiServer.Editor;
using EPiServer.Web.Routing;
using Ericsson.Core.Services.Interfaces.Repository.PlpBoosters;
using Ericsson.Website.Plugins.PlpSearchBoosters.Controllers.Models;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;

namespace Ericsson.Website.Plugins.PlpSearchBoosters.Services
{
    public class PlpBoosterReadService
    {
        private readonly IPlpBoosterReadRepository _readRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<PlpBoosterReadService> _logger;
        private readonly IUrlResolver _urlResolver;
        private readonly IContentLoader _contentLoader;

        public PlpBoosterReadService(
            ILogger<PlpBoosterReadService> logger,
            IUrlResolver urlResolver,
            IPlpBoosterReadRepository readRepository,
            IMapper mapper,
            IContentLoader contentLoader)
        {
            _logger = logger;
            this._urlResolver = urlResolver;
            _readRepository = readRepository;
            this._mapper = mapper;
            _contentLoader = contentLoader;
        }

        public async Task<PaginationOutput<PlpBoosterViewModel>> GetPaginatedResultAsync(GetPlpBoosterPaginationInput input)
        {
            PaginationOutput<PlpBoosterReadModel> output = await _readRepository.GetPaginatedResultAsync(input);
            List<PlpBoosterViewModel> transformedModels = new();
            foreach (PlpBoosterReadModel item in output.Items)
            {
                ContentReference contentRef = new(item.ContentId);

                if (!_contentLoader.TryGet(contentRef, new CultureInfo(item.ContentLanguage), out IContent content))
                    continue;

                string editUrl = PageEditing.GetEditUrlForLanguage(contentRef, item.ContentLanguage);
                string publicUrl = _urlResolver.GetUrl(contentRef, item.ContentLanguage);
                PlpBoosterViewModel vm = _mapper.Map<PlpBoosterViewModel>(item);
                vm.ContentName = content.Name;
                vm.EditUrl = editUrl;
                vm.PublicUrl = publicUrl;
                transformedModels.Add(vm);
            }

            var vmOutput = _mapper.Map<PaginationOutput<PlpBoosterViewModel>>(output);
            vmOutput.Items = transformedModels;
            return vmOutput;
        }
    }
}