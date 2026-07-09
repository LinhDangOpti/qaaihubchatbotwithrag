using System.Linq;
using System.Text;
using EPiServer.Web.Mvc.Html;
using Ericsson.Core.Business;
using Ericsson.Core.Business.Rendering;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.ViewModels.Pages;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Controllers.Pages;

public class EtrReportPageController : PublicPageControllerBase<EtrReportPage>
{
    [CacheControlFilter]
    public ActionResult Index(EtrReportPage currentPage)
    {
        var model = new EtrReportPageModel(currentPage);
        if (currentPage.Authors != null && currentPage.Authors.Any())
        {
            // Create short name from list authors
            var listAuthorShortName = currentPage.Authors.Where(author => !string.IsNullOrEmpty(author.Heading)).Select(author => CreateShortName(author.Heading)).ToList();
            model.AuthorNames = string.Join(", ", listAuthorShortName);
        }

        if (currentPage.HeroImage != null && currentPage.HeroImage.ID != 0 )
        {
            model.ImageUrl = Url.ContentUrl(currentPage.HeroImage);
        }

        return View($"{TemplateCoordinator.PagesFolder}{currentPage.PageTypeName}.cshtml", model);
    }

    private string CreateShortName(string fullName)
    {
        var strBuilder = new StringBuilder();
        var letters = fullName.Split(' ').ToList();
        if (letters.Any())
        {
            // Take only beginning letter to build short name 
            var shortenLetters = letters.Take(letters.Count - 1).ToList();
            for (int i = 0; i < shortenLetters.Count; i++)
            {
                var letter = shortenLetters[i];
                if (shortenLetters.Count > 1 && i == (shortenLetters.Count - 1))
                {
                    strBuilder.Append(letter[0]);
                }
                else
                {
                    strBuilder.Append(letter[0]);
                    strBuilder.Append('.');
                }
            }

            strBuilder.Append(' ');
            strBuilder.Append(letters[^1]);
        }

        return strBuilder.ToString();
    }
}