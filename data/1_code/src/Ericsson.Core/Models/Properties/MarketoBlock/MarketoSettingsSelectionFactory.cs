using System.Collections.Generic;
using System.Linq;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Services.Interfaces.Configuration;

namespace Ericsson.Core.Models.Properties.MarketoBlock;

public class MarketoSettingsSelectionFactory : ISelectionFactory
{
    private readonly ISettingRepository _settingRepository;

    public MarketoSettingsSelectionFactory(ISettingRepository settingRepository)
    {
        _settingRepository = settingRepository;
    }

    public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
    {
        var marketoSettings = _settingRepository.SiteSettings.MarketoSettings;
        if (marketoSettings == null || !marketoSettings.Any())
        {
            return new List<SelectItem>();
        }

        return marketoSettings.Select(setting => new SelectItem()
            { Text = setting.Name, Value = setting.Name }).ToList();
    }
}