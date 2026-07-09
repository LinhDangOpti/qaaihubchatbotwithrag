using EPiServer.Core;
using System;
using System.Globalization;

namespace Ericsson.Core.Helpers
{
    public static class IContentLanguageAccessorHelper
    {
        /// <summary>
        /// Set PreferredCulture for current thread. Bypass all exceptions when trying to call <see cref="CultureInfo.GetCultureInfo(string)"/>.
        /// </summary>
        /// <param name="contentLanguageAccessor"></param>
        /// <param name="lang"></param>
        /// <returns>Used CultureInfo or null.</returns>
        public static CultureInfo SetPreferredCulture(this IContentLanguageAccessor contentLanguageAccessor, string lang)
        {
            CultureInfo cultureInfo = null;
            try
            {
                cultureInfo = string.IsNullOrEmpty(lang) ? null : CultureInfo.GetCultureInfo(lang);
                contentLanguageAccessor.Language = cultureInfo;
            }
            catch (Exception)
            {
                // Do nothing as this block is used to prevent exception.
            }
            return cultureInfo;
        }
    }
}