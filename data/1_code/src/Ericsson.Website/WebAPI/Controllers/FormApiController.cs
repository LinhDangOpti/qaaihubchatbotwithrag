using System.Threading.Tasks;
using Ericsson.Website.WebApi.Controllers;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.WebAPI.Controllers;

[Route("api/form")]
public class FormApiController: CommonApiController
{
    private readonly IAntiforgery _antiforgery;

    public FormApiController(IAntiforgery antiforgery)
    {
        _antiforgery = antiforgery;
    }

    [Route("generate-forgery-token")]
    public Task<IActionResult> GetForgeryToken()
    {
       var token= _antiforgery.GetAndStoreTokens(HttpContext);

       return Task.FromResult(Success(token));
    }
    
}