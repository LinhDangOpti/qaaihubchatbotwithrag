using EPiServer.DataAbstraction.Migration;
using Ericsson.Core.Models.Pages;

namespace Ericsson.Website.MigrationSteps
{
    public class SiteSettingsPageMigrationStep : MigrationStep
    {
        public override void AddChanges()
        {
            RenameProperty();
        }

        private void RenameProperty()
        {
            ContentType(nameof(SiteSettingsPage))
                .Property("CdnPurgeDomains")
                .UsedToBeNamed("AkamaiPurgeDomains");
        }
    }
}
