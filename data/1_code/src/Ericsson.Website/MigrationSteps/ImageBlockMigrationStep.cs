using EPiServer.DataAbstraction.Migration;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Pages;

namespace Ericsson.Website.MigrationSteps
{
    public class ImageBlockMigrationStep : MigrationStep
    {
        public override void AddChanges()
        {
            RenameProperty();
        }

        private void RenameProperty()
        {
            ContentType(nameof(ImageBlock))
                .Property(nameof(ImageBlock.StyleWidth))
                .UsedToBeNamed("StyleHeight");
        }
    }
}
