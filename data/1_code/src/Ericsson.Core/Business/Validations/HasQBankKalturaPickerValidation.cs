using System;
using EPiServer;
using EPiServer.Core;
using EPiServer.Framework.Localization;
using EPiServer.ServiceLocation;
using EPiServer.Validation;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Interfaces;
using Qbank.Connector.EpiCore.Extend.Models;
using System.Collections.Generic;
using Ericsson.Core.Models.Blocks;

namespace Ericsson.Core.Business.Validations
{
    /// <summary>
    /// Validation class for any page / block type that has Kaltura video / audio picked by QBank media picker.
    /// </summary>
    /// <seealso cref="IHasQBankKalturaPicker" />
    public class HasQBankKalturaPickerValidation : IValidate<IHasQBankKalturaPicker>
    {
        public IEnumerable<ValidationError> Validate(IHasQBankKalturaPicker instance)
        {
            if (instance != null && !ContentReference.IsNullOrEmpty(instance.QBankMediaFile))
            {
                var contentLoader = ServiceLocator.Current.GetInstance<IContentLoader>();
                if (contentLoader.TryGet<QBankMedia>(instance.QBankMediaFile, out var qbankMedia))
                {
                    var qbankKalturaId = qbankMedia.GetQBankKalturaId();
                    if (string.IsNullOrWhiteSpace(qbankKalturaId))
                    {
                        var listShouldThrowErrorType = new List<Type>()
                        {
                            typeof(BigHeroBlock)
                        };
                        var originType = instance.GetOriginalType();
                        yield return new ValidationError
                        {
                            ErrorMessage = LocalizationService.Current.GetString("/validations/videoblock/wrongkalturaid"),
                            Severity = listShouldThrowErrorType.Contains(originType) ? ValidationErrorSeverity.Error : ValidationErrorSeverity.Warning,
                            PropertyName = nameof(instance.QBankMediaFile),
                            ValidationType = ValidationErrorType.AttributeMatched
                        };
                    }
                }
            }
        }
    }
}