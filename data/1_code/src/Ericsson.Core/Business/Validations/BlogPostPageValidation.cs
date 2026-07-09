using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Models.Pages;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Core.Business.Validations
{
    /// <summary>
    /// Validation for blog post page to prevent saving if blog post page doesn't have any contributor.
    /// </summary>
    public class BlogPostPageValidation : IValidate<BlogPostPage>
    {
        public IEnumerable<ValidationError> Validate(BlogPostPage instance)
        {
            if (instance.ContributorTags == null || !instance.ContributorTags.Any())
            {
                yield return new ValidationError
                {
                    ErrorMessage = LocalizationService.Current.GetString("/validations/blogpostpage/emptycontributor"),
                    Severity = ValidationErrorSeverity.Error,
                    PropertyName = nameof(instance.ContributorTags),
                    ValidationType = ValidationErrorType.AttributeMatched
                };
            }
        }
    }
}
