using Microsoft.AspNetCore.Http;
using System;

namespace Ericsson.Core.Helpers
{
    /// <summary>
    /// Class contains helper methods to read/write cookie
    /// </summary>
    public class CookieHelper
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="expiresAt"></param>
        public static void AddOrUpdate(HttpContext context, string key, string value, DateTime? expiresAt)
        {
            context.Response.Cookies.Append(key, value, new CookieOptions { Expires = expiresAt ?? null });
        }

        /// <summary>
        /// Removes the cookie.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="key">The key.</param>
        public static void RemoveCookie(HttpContext context, string key)
        {
            string cookie = GetCookieValue(context, key);
            if (cookie != null)
            {
                context.Response.Cookies.Delete(key);
            }
        }

        /// <summary>
        /// Gets the cookie value.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="key">The key.</param>
        /// <returns></returns>
        public static string GetCookieValue(HttpContext context, string key)
        {
            string cookie = context.Request.Cookies[key];
            return cookie ?? null;
        }
    }
}
