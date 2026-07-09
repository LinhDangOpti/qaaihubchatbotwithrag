using Ericsson.Core.Helpers;
using Ericsson.Core.Services.Interfaces.AvaamoBots;
using Ericsson.Core.Services.Interfaces.IBusinessPortalFeedServices;
using Ericsson.Core.WebApi.Graph.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using Ericsson.Configuration;

namespace Ericsson.Website.WebApi.Controllers.AvaamoBotControllers
{
    [Authorize(Policy = Core.WebApi.Graph.ClaimConstants.HasEBizAccess)]
    [Route("avaamo-bot")]
    public class AvaamoBotController : BaseApiController
    {
        private readonly IAvaamoBotTokenService _tokenService;
        private readonly IBusinessPortalFeedService _businessPortalService;
        private readonly IGraphAuthProvider _graphAuthProvider;
        private readonly GraphConfiguration _graphConfiguration;

        public AvaamoBotController(
            IAvaamoBotTokenService tokenService,
            IBusinessPortalFeedService businessPortalService,
            IGraphAuthProvider graphAuthProvider,
            GraphConfiguration graphConfiguration)
        {
            _tokenService = tokenService;
            _businessPortalService = businessPortalService;
            _graphAuthProvider = graphAuthProvider;
            _graphConfiguration = graphConfiguration;
        }

        [HttpGet]
        [Route("get-token")]
        public async Task<IActionResult> GetToken()
        {
            ClaimsIdentity identity = User.Identity.ToClaimsIdentity();
            string azureToken = await _graphAuthProvider.GetUserAccessTokenAsync(User.GetMsalAccountId(), _graphConfiguration.AvaamoScope);

            var userData = new ChatBotUserData
            {
                AccountId = HttpContext.Session.GetCurrentPortalAccountId(),
                AccountName = HttpContext.Session.GetCurrentPortalAccountName(),
                Email = identity.GetEmail(),
                FirstName = identity.GetFirstName(),
                LastName = identity.GetLastName(),
                FullName = identity.GetFullName(),
                ProductManuals = HttpContext.Session.GetProductManuals(),
                Signum = identity.GetSignum(),
                Token = azureToken,
            };

            return Ok(new
            {
                userInfo = _tokenService.GetUserInfoJwt(userData),
                authorization = azureToken,
            });
        }

        [HttpPost]
        [Route("on-open")]
        public async Task<IActionResult> OnChatbotOpenAsync()
        {
            ClaimsIdentity identity = User.Identity.ToClaimsIdentity();
            InsertChatbotLogResponse result = await _businessPortalService.InsertChatbotLogAsync(new ChatbotLogInput { Signum = identity.GetSignum() });
            return Ok(result);
        }
    }
}