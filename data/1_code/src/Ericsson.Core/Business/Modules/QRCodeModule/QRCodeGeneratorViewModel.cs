using EPiServer.Framework.Web.Resources;
using EPiServer.Shell.Modules;
using System.Collections.Generic;

namespace Ericsson.Core.Business.Modules.QRCodeModule
{   /// <summary>
    /// QR Code view model
    /// </summary>
    public class QRCodeGeneratorViewModel : ModuleViewModel
    {
        public QRCodeGeneratorViewModel(ShellModule module, IClientResourceService clientResourceService) : base(module, clientResourceService)
        {
        }

        public List<string> AllowedTypes { get; set; }
    }
}