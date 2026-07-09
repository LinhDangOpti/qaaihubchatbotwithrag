using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

namespace Ericsson.Core.Models.CookieAuthentication
{
    /// <summary>
    /// Short Authentication ticket information to store in redis 
    /// </summary>
    public class AuthenticationTicketReduce
    {
        /// <summary>
        /// authentication type
        /// </summary>
        public string AuthenticationType { get; set; }
        
        /// <summary>
        /// authentication scheme
        /// </summary>
        public string AuthenticationScheme { get; set; }
        
        /// <summary>
        /// Properties of authentication
        /// </summary>
        public AuthenticationProperties Properties { get; set; }
        
        /// <summary>
        /// List short claim information 
        /// </summary>
        public List<ClaimReduce> ClaimList { get; set; }

    }

    /// <summary>
    /// Short claim information, use for redis serialize
    /// </summary>
    public class ClaimReduce
    {
        /// <summary>
        /// claim type
        /// </summary>
        public string Type { get; set; }
        
        /// <summary>
        /// claim value value
        /// </summary>
        public string ValueType { get; set; }
        
        /// <summary>
        /// Claim value
        /// </summary>
        public string Value { get; set; }
        public string Issuer { get; set; }
        public string OriginalIssuer { get; set; }
        public IDictionary<string, string> Properties { get; set; }

        public ClaimReduce()
        {

        }
        public ClaimReduce(Claim claim)
        {
            Type = claim.Type;
            Value = claim.Value;
            Issuer = claim.Issuer;
            OriginalIssuer = claim.OriginalIssuer;
            Properties = claim.Properties;
            ValueType = claim.ValueType;
        }

        /// <summary>
        /// create claim from short claim information 
        /// </summary>
        /// <returns></returns>
        public Claim CreateClaim()
        {
            var claim = new Claim(Type, Value, ValueType, Issuer, OriginalIssuer);
            if (Properties?.Any() == true)
            {
                foreach (var prop in Properties)
                {
                    claim.Properties.Add(prop);
                }
            }

            return claim;
        }
    }
}
