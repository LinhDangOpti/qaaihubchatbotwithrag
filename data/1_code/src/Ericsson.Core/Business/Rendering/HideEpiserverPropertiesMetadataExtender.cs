using EPiServer.Logging;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Business.Rendering.Helpers;
using System;
using System.Collections.Generic;
using EPiServer.Forms.Implementation.Elements;
using EPiServer.ServiceLocation;
using Ericsson.Application.Contracts.User;

namespace Ericsson.Core.Business.Rendering
{
    public class HideEpiserverPropertiesMetadataExtender : IMetadataExtender
    {
        private readonly Injected<IUserService> _userService;
        private readonly List<EpiserverHideField> _fieldsToHide = new()
        {
            new EpiserverHideField()
            {
                DisplayFors = Global.CmsAdmins,
                FieldName = "callWebhookAfterSubmissionActor",
                TypeApply = typeof(FormContainerBlock)
            }
        };

        public void ModifyMetadata(ExtendedMetadata metadata, IEnumerable<Attribute> attributes)
        {
            try
            {
                foreach (var episerverHideField in _fieldsToHide)
                {
                    var contentType = metadata.Model.GetType();
                    var validType = episerverHideField.Inherited
                        ? episerverHideField.TypeApply.IsAssignableFrom(contentType)
                        : episerverHideField.TypeApply == contentType;

                    if (!validType)
                    {
                        continue;
                    }

                    if (_userService.Service.IsUserInRoles(episerverHideField.DisplayFors))
                    {
                        continue;
                    }

                    metadata.HideProperties(episerverHideField.FieldName);
                }
            }
            catch (Exception e)
            {
                LogManager.GetLogger(typeof(HideEpiserverPropertiesMetadataExtender)).Error("Hide episerver form properties fail", e);
            }
        }
        private class EpiserverHideField
        {
            public string FieldName { get; init; }
            public string[] DisplayFors { get; init; }
            public Type TypeApply { get; init; }
            public bool Inherited { get; set; } = true;
        }
    }


}
