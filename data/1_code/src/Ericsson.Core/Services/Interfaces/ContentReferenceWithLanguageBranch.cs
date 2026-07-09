#nullable enable
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Globalization;

namespace Ericsson.Core.Services.Interfaces
{
    public class ContentReferenceWithLanguageBranch
    {
        public int ContentId { get; set; }

        [JsonIgnore]
        public CultureInfo CultureInfo { get; set; } = CultureInfo.InvariantCulture;
        public string CultureInfoName => CultureInfo?.Name ?? string.Empty;

        public override bool Equals(object? obj)
        {
            return obj is ContentReferenceWithLanguageBranch branch &&
                   ContentId == branch.ContentId &&
                   CultureInfoName == branch.CultureInfoName;
        }

        public override int GetHashCode()
        {
            int hashCode = -1978030071;
            hashCode = hashCode * -1521134295 + ContentId.GetHashCode();
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(CultureInfoName);
            return hashCode;
        }
    }
}