using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;

namespace Ericsson.Core.Business.Authorization
{
    namespace ExternalReviewAuthorization
    {
        /// <summary>
        /// External review authorize requirement
        /// </summary>
        public class ExternalReviewAuthorizeRequirement : IAuthorizationRequirement
        {

        }

        /// <summary>
        /// External review authorize handler for ExternalReviewAuthorizeRequirement
        /// </summary>
        public class ExternalReviewAuthorizeHandler : AuthorizationHandler<ExternalReviewAuthorizeRequirement>
        {
            public const string ExternalReviewPolicy = "external-review";

            protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, ExternalReviewAuthorizeRequirement requirement)
            {
                if (!UserCanAccessExternalMode(context))
                {
                    return Task.CompletedTask;
                }

                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            /// <summary>
            /// check if user of current context is login or not
            /// </summary>
            /// <param name="context"></param>
            /// <returns></returns>
            private bool UserCanAccessExternalMode(AuthorizationHandlerContext context)
            {
                // if user is login to ericsson, user can access external review mode
                return context.User.Identity?.IsAuthenticated == true;
            }
        }

    }
}
