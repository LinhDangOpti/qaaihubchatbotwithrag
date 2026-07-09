using System.Threading.Tasks;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.ViewModels.Pages.Speaker;
using Ericsson.Core.Services.Interfaces.MappingServices;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Controllers.Blocks
{
    public class SpeakerPagePartialComponent(IMwcDtoMappingService dtoMappingService) : AsyncPageComponentBase<SpeakerPage>
    {
        protected override Task<IViewComponentResult> ViewComponentResultAsync(SpeakerPage currentContent)
        {
            var speakerDto = dtoMappingService.CreateSpeakerDto(currentContent);
            var model = new SpeakerViewModel(speakerDto);
            return base.ViewComponentResultAsync(currentContent, model);
        }
    }
}