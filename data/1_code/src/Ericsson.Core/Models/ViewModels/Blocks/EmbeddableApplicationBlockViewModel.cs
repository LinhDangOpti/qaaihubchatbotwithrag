using Ericsson.Core.Models.Blocks;
using Newtonsoft.Json;

namespace Ericsson.Core.Models.ViewModels.Blocks
{
    /// <summary>
    /// View model for embeddable application block
    /// </summary>
    public class EmbeddableApplicationBlockViewModel : BlockViewModel<EmbeddableApplicationBlock>
    {
        /// <summary>
        /// Manifest object that contains all information of application package
        /// </summary>
        public EmbeddableApplicationManifest Manifest { get; set; }

        public EmbeddableApplicationBlockViewModel(EmbeddableApplicationBlock currentBlock) : base(currentBlock)
        {
            Manifest = JsonConvert.DeserializeObject<EmbeddableApplicationManifest>(currentBlock.ApplicationConfigurations);
        }
    }
}