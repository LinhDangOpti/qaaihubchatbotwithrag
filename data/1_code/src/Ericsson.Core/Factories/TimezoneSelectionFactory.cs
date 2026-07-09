using EPiServer.Shell.ObjectEditing;
using System;
using System.Collections.Generic;
using System.Linq;
using TimeZoneNames;

namespace Ericsson.Core.Factories
{
    /// <summary>
    /// Used to show a list of timezone for selection in Event Page. Timezone have same UTC offset
    /// will be sorted alphabetically
    /// </summary>
    public class TimezoneSelectionFactory : ISelectionFactory
    {
        public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
        {
            return Timezones.Select(z => new SelectItem()
            {
                Text = z.Key,
                Value = z.Value
            });
        }

        private static List<KeyValuePair<string, string>> _timezones;

        // TODO: TimeZoneInfo is dependent on the OS so that they are not unique,
        // this is just for showing, not for calculation, must use another way if requires calculation
        public static IEnumerable<KeyValuePair<string, string>> Timezones
        {
            get
            {
                if (_timezones != null) return _timezones;

                _timezones = new List<KeyValuePair<string, string>>();

                var sysTimezones = new List<TimeZoneInfo>(TimeZoneInfo.GetSystemTimeZones());
                sysTimezones.Sort((TimeZoneInfo left, TimeZoneInfo right) =>
                {
                    int comparison = left.BaseUtcOffset.CompareTo(right.BaseUtcOffset);
                    return comparison == 0 ? string.CompareOrdinal(left.Id, right.Id) : comparison;
                });

                foreach (var zone in sysTimezones)
                {
                    var zoneLen = zone.DisplayName.IndexOf(")", StringComparison.Ordinal);
                    var timeZone = zone.DisplayName.Substring(0, zoneLen + 1);
                    var timezoneAbbreviation = TZNames.GetAbbreviationsForTimeZone(zone.Id, "en-US").Standard;

                    var text = !string.IsNullOrEmpty(timezoneAbbreviation) ?
                        $"{timeZone} {zone.Id} ({timezoneAbbreviation})" :
                        $"{timeZone} {zone.Id}";

                    _timezones.Add(new KeyValuePair<string, string>(text, zone.Id));
                }

                return _timezones;
            }
        }

    }

}