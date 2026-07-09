using Microsoft.Extensions.Configuration;
using System.Collections.Generic;

namespace Ericsson.Configuration.ResponsiveImages
{
    /// <inheritdoc />
    /// <summary>
    /// The Responsive Images configuration section in web.config file.
    /// </summary>
    public class ResponsiveImageSection
    {
        private const string _sectionName = "responsiveImages";
        public ICollection<ImageTypeElement> ImageTypes { get; set; }


        public ResponsiveImageSection(IConfiguration configuration)
        {
            ImageTypes = new HashSet<ImageTypeElement>();
            configuration.GetSection(_sectionName).Bind(this);
        }
    }
}