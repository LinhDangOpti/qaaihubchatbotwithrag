using System;
using EPiServer.Forms.Core.Events;
using EPiServer.Framework;
using EPiServer.Framework.Initialization;
using Ericsson.Core.Business.EPiForms;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using EPiServer.Forms.Core.Validation;
using EPiServer.Forms.Implementation.Elements;
using EPiServer.ServiceLocation;
using Ericsson.Core.Business.Validations;
using Ericsson.Core.Models.Blocks.Forms.Validators;

namespace Ericsson.Core.Business.Initialization
{
    /// <summary>
    /// Init EPi form custom validator
    /// </summary>
    [ModuleDependency(typeof(EPiServer.Web.InitializationModule))]
    [InitializableModule]
    public class FormInitializationModule : IInitializableModule, IConfigurableModule
    {
        public void Initialize(InitializationEngine context)
        {
            context.InitComplete += Context_InitComplete;
        }

        private void Context_InitComplete(object sender, EventArgs e)
        {
            //Add custom validator to existing form element block
            if (ServiceLocator.Current.GetInstance<IValidationService>() is EpiFormCustomValidationService validationService)
            {
                validationService.AddAdditionalValidator(typeof(FileUploadElementBlock),
                    typeof(UploadFileNameValidator));
            }
        }

        public void Uninitialize(InitializationEngine context)
        {
            context.InitComplete -= Context_InitComplete;
        }

        public void ConfigureContainer(ServiceConfigurationContext context)
        {
            context.Services.AddSingleton<IValidationService, EpiFormCustomValidationService>();
        }
    }
}
