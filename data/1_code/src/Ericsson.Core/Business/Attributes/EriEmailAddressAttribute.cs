using System.ComponentModel.DataAnnotations;

namespace Ericsson.Core.Business.Attributes
{
    /// <summary>
    /// Validate the string to make sure that it's a valid ericsson email.
    /// </summary>
    public class EriEmailAddressAttribute : DataTypeAttribute
    {
        public EriEmailAddressAttribute() : base(DataType.EmailAddress)
        {
        }

        public override bool IsValid(object value)
        {
            var input = value as string;
            if (string.IsNullOrEmpty(input))
            {
                return true;
            }

            var emailAddressAttribute = new EmailAddressAttribute();
            var regexAttribute = new RegularExpressionAttribute(@".*@ericsson\.com$");
            return emailAddressAttribute.IsValid(input) && regexAttribute.IsValid(input);
        }
    }
}
