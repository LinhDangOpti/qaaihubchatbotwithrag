using EPiServer.Core;
using EPiServer.Validation;
using Ericsson.Core.Business.Attributes;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using EPiServer;

namespace Ericsson.Core.Business.Validations
{
    public class ContentAreaAvailableContentValidation : IValidate<IContent>
    {
        public IEnumerable<ValidationError> Validate(IContent instance)
        {
            return instance.GetOriginalType().GetCustomAttributes<CustomValidateContent>().FirstOrDefault()
                ?.Validate(instance) ?? new List<ValidationError>(0);
        }
    }
}