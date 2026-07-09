using EPiServer.Core;
using EPiServer.Validation;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Reflection;

namespace Ericsson.Core.Business.Attributes
{
    public abstract class CustomValidateContent : Attribute
    {
        static CustomValidateContent()
        {
            var allValidation = new List<CustomValidateContent>();
            foreach (var type in Assembly.GetExecutingAssembly().GetTypes())
            {
                var customValidationContent = type.GetCustomAttributes<CustomValidateContent>().ToList();
                if (customValidationContent.Any())
                {
                    allValidation.AddRange(customValidationContent);
                }
            }

            AllCustomValidationContent = allValidation.ToImmutableList();
        }
        public static ImmutableList<CustomValidateContent> AllCustomValidationContent { get; }
        public abstract List<ValidationError> Validate(IContent content);
    }
}
