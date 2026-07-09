#nullable enable
using Ericsson.Core.Helpers;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Ericsson.Website.Extensions
{
    public static class AppBuilderExtensions
    {
        /// <summary>
        /// restricted specific roles that can access resource
        /// </summary>
        /// <param name="app"></param>
        /// <param name="allowRoles">roles can access resources</param>
        /// <param name="staticOptions">static file option</param>
        public static void UseRestrictedStaticResource(this IApplicationBuilder app, string[] allowRoles,
            StaticFileOptions staticOptions)
        {
            // add role check to response prepare
            staticOptions.OnPrepareResponse = fileResponseContext =>
            {
                if (fileResponseContext.Context.User.IsInAnyRoles(allowRoles))
                {
                    return;
                }

                fileResponseContext.Context.Response.StatusCode = 403;
                fileResponseContext.Context.Response.WriteAsync("you don't have permission");
            };

            // call use static with specific response prepare role check
            app.UseStaticFiles(staticOptions);
        }
    }
}