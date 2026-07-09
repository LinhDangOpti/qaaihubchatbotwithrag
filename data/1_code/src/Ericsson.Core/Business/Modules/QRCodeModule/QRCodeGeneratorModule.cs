using EPiServer.DataAbstraction;
using EPiServer.Framework.TypeScanner;
using EPiServer.Framework.Web.Resources;
using EPiServer.ServiceLocation;
using EPiServer.Shell.Modules;
using Microsoft.Extensions.FileProviders;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Core.Business.Modules.QRCodeModule
{
    /// <summary>
    /// QR Code generator module
    /// </summary>
    public class QRCodeGeneratorModule : ShellModule
    {
        public QRCodeGeneratorModule(string name, string routeBasePath, string resourceBasePath) : base(name, routeBasePath, resourceBasePath)
        {
        }

        public QRCodeGeneratorModule(string name, string routeBasePath, string resourceBasePath, ITypeScannerLookup typeScannerLookup, IFileProvider virtualPathProvider) : base(name, routeBasePath, resourceBasePath, typeScannerLookup, virtualPathProvider)
        {
        }

        public override ModuleViewModel CreateViewModel(ModuleTable moduleTable, IClientResourceService clientResourceService)
        {
            var qrCodeGeneratorViewModel = new QRCodeGeneratorViewModel(this, clientResourceService)
            {
                AllowedTypes = new List<string>()
            };

            var contentTypeRepository = ServiceLocator.Current.GetInstance<IContentTypeRepository>();
            var contentTypes = contentTypeRepository.List().ToList();

            var mediaTypes = contentTypes.Where(i => i.Base == ContentTypeBase.Media).ToList();

            if (mediaTypes.Any())
            {
                foreach (var contentType in mediaTypes)
                {
                    qrCodeGeneratorViewModel.AllowedTypes.Add(contentType.DisplayName);
                }
            }

            return qrCodeGeneratorViewModel;
        }
    }
}