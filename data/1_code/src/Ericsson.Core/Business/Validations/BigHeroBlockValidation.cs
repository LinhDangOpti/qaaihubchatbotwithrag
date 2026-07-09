using EPiServer;
using EPiServer.Core;
using EPiServer.Framework.Localization;
using EPiServer.ServiceLocation;
using EPiServer.Validation;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Blocks;
using System.Collections.Generic;
using Qbank.Connector.EpiCore.Extend.Models;

namespace Ericsson.Core.Business.Validations
{
    /// <summary>
    /// Validation for big hero block
    /// </summary>
    public class BigHeroBlockValidation : IValidate<BigHeroBlock>
    {
        public IEnumerable<ValidationError> Validate(BigHeroBlock instance)
        {
            if (!string.IsNullOrWhiteSpace(instance.Heading))
            {
                var rows = instance.Heading.Split('\n');

                if (rows.Length > 2)
                {
                    yield return new ValidationError
                    {
                        ErrorMessage = LocalizationService.Current.GetString("/validations/bigheroblock/maximumheadingrow"),
                        PropertyName = "Heading",
                        ValidationType = ValidationErrorType.AttributeMatched,
                        Severity = ValidationErrorSeverity.Warning,
                    };
                }

            }

            var hasKalturaId = !ContentReference.IsNullOrEmpty(instance.QBankMediaFile) ||
                               !string.IsNullOrWhiteSpace(instance.VideoEntry);

            if (hasKalturaId && ContentReference.IsNullOrEmpty(instance.BackgroundImage))
            {
                yield return new ValidationError
                {
                    ErrorMessage = LocalizationService.Current.GetString("/validations/bigheroblock/requiredbackgroundimage"),
                    Severity = ValidationErrorSeverity.Error,
                    PropertyName = nameof(instance.BackgroundImage),
                    ValidationType = ValidationErrorType.AttributeMatched,
                };
            }

            if (!string.IsNullOrWhiteSpace(instance.VideoEntry) && !ContentReference.IsNullOrEmpty(instance.QBankMediaFile))
            {
                var contentLoader = ServiceLocator.Current.GetInstance<IContentLoader>();
                if (contentLoader.TryGet<QBankMedia>(instance.QBankMediaFile, out var qbankMedia))
                {
                    var qbankKalturaId = MediaHelpers.GetQBankKalturaId(qbankMedia);
                    if (!string.IsNullOrWhiteSpace(qbankKalturaId))
                    {
                        yield return new ValidationError
                        {
                            ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/bigheroblock/conflictvideo")),
                            Severity = ValidationErrorSeverity.Warning,
                            PropertyName = nameof(instance.QBankMediaFile),
                            ValidationType = ValidationErrorType.AttributeMatched
                        };
                    }
                }
            }
        }
    }
}