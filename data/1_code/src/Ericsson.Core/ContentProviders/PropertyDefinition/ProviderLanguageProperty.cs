using EPiServer.DataAbstraction;
using EPiServer.Shell.ObjectEditing;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Core.ContentProviders.PropertyDefinition
{
    public class ProviderLanguageSlectionFactory : ISelectionFactory
    {
        private readonly ILanguageBranchRepository _languageBranchRepository;
        public const string NotSet = "All languages (fetch from Global)";
        public const string AllLanguage = "all";

        public ProviderLanguageSlectionFactory(ILanguageBranchRepository languageBranchRepository)
        {
            _languageBranchRepository = languageBranchRepository;
        }
        public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
        {
            var result = new List<SelectItem>()
            {
                new SelectItem()
                {
                    Text = NotSet,
                    Value = AllLanguage
                }
            };
           result.AddRange(_languageBranchRepository.ListEnabled()
                .Select(m => new SelectItem
                {
                    Text = $"{m.Name} ({m.LanguageID})",
                    Value = m.LanguageID
                }));

            return result;
        }
    }

}
