using System.Collections.Generic;
using EPiServer.DataAbstraction;
using EPiServer.ServiceLocation;
using EPiServer.Shell.ObjectEditing;

namespace Ericsson.Core.Models.Properties.OrderBy
{
    public class CultureSelectionFactory : ISelectionFactory
    {
        public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
        {
            return GetAllCultures();
        }

        private List<SelectItem> GetAllCultures()
        {
            List<SelectItem> selectItems = new List<SelectItem>();

            var languageBranches = ServiceLocator.Current.GetInstance<ILanguageBranchRepository>().ListEnabled();

            selectItems.Add(new SelectItem
            {
                Text = "None",
                Value = ""
            });

            foreach (var lang in languageBranches)
            {
                selectItems.Add(new SelectItem
                {
                    Text = lang.Culture.DisplayName,
                    Value = lang.Culture.Name
                });
            }

            return selectItems;
        }
    }
}