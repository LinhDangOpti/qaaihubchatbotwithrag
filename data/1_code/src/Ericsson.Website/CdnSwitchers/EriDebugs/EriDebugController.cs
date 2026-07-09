using EPiServer.ServiceLocation;
using Ericsson.Core;
using Ericsson.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;

namespace Ericsson.Website.CdnSwitchers.EriDebugs
{
    /// <summary>
    /// This controller is used for debugging purposes only.
    /// </summary>
    [Authorize(Roles = Global.CmsRole.AuthorizedAdmin)]
    [Route("[controller]/[action]")]
    public class EriDebugController : Controller
    {
        public IActionResult Index()
        {
            return View("~/CdnSwitchers/EriDebugs/Views/Index.cshtml");
        }

        [Route("{code}")]
        public IActionResult HttpCode(int code)
        {
            return StatusCode(code);
        }

        public IActionResult RequestHeaders()
        {
            return Ok(Request.Headers);
        }

        public async Task<IActionResult> ApplicationInfo()
        {
            EriDbContext dbContext = ServiceLocator.Current.GetRequiredService<EriDbContext>();
            var spDbVersionResult = new SqlParameter
            {
                ParameterName = "ver",
                Size = 20,
                SqlDbType = System.Data.SqlDbType.VarChar,
                Direction = System.Data.ParameterDirection.Output,
            };
            await dbContext.Database.ExecuteSqlRawAsync("exec @ver=sp_DatabaseVersion", spDbVersionResult);

            return Ok(new
            {
                DbVersion = spDbVersionResult.Value,
            });
        }
    }
}
