using EPiServer.ServiceLocation;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Services.Interfaces.Dds;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Core.Factories
{
    /// <summary>
    /// Get uploaded video by logged in user and show them in Kaltura picker control
    /// addition implement ISelectionQuery to support dijit/form/ComboBox style editor, see <see cref="AutoSuggestSelectionAttribute"/>
    /// </summary>
    [ServiceConfiguration(typeof(ISelectionQuery))]
    public class KalturaIdSelectionFactory : ISelectionFactory, ISelectionQuery
    {
        private readonly IUploadedKalturaFileService _uploadedKalturaFileService
            = ServiceLocator.Current.GetService<IUploadedKalturaFileService>();

        private readonly IHttpContextAccessor _httpContextAccessor =
            ServiceLocator.Current.GetService<IHttpContextAccessor>();

        public ISelectItem GetItemByValue(string value)
        {
            // NOTE: seem that this is not called (from client) then not impelment
            throw new System.NotImplementedException();
        }

        public IEnumerable<ISelectItem> GetItems(string query)
        {
            if (_httpContextAccessor.HttpContext?.User.Identity != null)
            {
                var userName = _httpContextAccessor.HttpContext.User.Identity.Name;
                var kalturaIds = _uploadedKalturaFileService.GetAllItems(userName)
                    .Select(x => new SelectItem { Text = x.KalturaId, Value = x.KalturaId }).ToList();
                return kalturaIds;
            }

            return Enumerable.Empty<ISelectItem>();
        }

        public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
        {
            var currentValue = metadata.InitialValue?.ToString();
            if (_httpContextAccessor.HttpContext?.User.Identity != null)
            {
                var userName = _httpContextAccessor.HttpContext.User.Identity.Name;
                var kalturaIds = _uploadedKalturaFileService
                    .GetAllItems(userName, currentValue)
                    .Select(x => new SelectItem {Text = x.Name, Value = x.KalturaId}).ToList();

                // Add an item for the current value if the service's result does not contain it
                if (!string.IsNullOrEmpty(currentValue) && !kalturaIds.Any(i => i.Value.Equals(currentValue)))
                    kalturaIds.Add(new SelectItem {Text = $"Current Id: {currentValue}", Value = currentValue});

                kalturaIds.Insert(0, new SelectItem {Text = "-- Select an Id --", Value = "None"});

                return kalturaIds;
            }
            return Enumerable.Empty<ISelectItem>();
        }
    }
}