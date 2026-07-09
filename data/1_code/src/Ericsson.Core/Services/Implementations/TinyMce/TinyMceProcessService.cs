using System.Linq;
using System.Text.RegularExpressions;
using EPiServer.Core;
using EPiServer.Core.Html.StringParsing;
using EPiServer.ServiceLocation;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Services.Interfaces.TinyMce;

namespace Ericsson.Core.Services.Implementations.TinyMce;

/// <summary>
/// This service used to process tiny mce content
/// </summary>
[ServiceConfiguration(ServiceType = typeof(ITinyMceProcessService), Lifecycle = ServiceInstanceScope.Singleton)]
public class TinyMceProcessService : ITinyMceProcessService
{
    /// <summary>
    /// Create wrapper <div> and wrapper <a> for content in tiny MCE
    /// </summary>
    /// <param name="mainBody">Tiny Mce xhtmlstring</param>
    /// <param name="pageType">Name of current page type</param>
    /// <returns>XhtmlString</returns>
    public XhtmlString ProcessTinyMceContent(XhtmlString mainBody)
    {
        var content = new XhtmlString();
        if (mainBody is {IsEmpty: false})
        {
            var fragments = mainBody.Fragments.ToList(); //Get all fragments from xhtml string
            //Xhtml string has many fragments represent text and block in the database
            foreach (var fragment in fragments)
            {
                if (fragment.GetType() == typeof(StaticFragment)) //Select text fragment from Tiny MCE
                {
                    var newContent = ReplaceContentInFragment(fragment.InternalFormat);
                    content.Fragments.Add(new StaticFragment(newContent));
                }
                else
                {
                    content.Fragments.Add(fragment); //Add block fragment to processed content
                }
            }
        }

        return content;
    }

    /// <summary>
    /// Replace string content in Xhtml String
    /// </summary>
    /// <param name="content">Tiny Mce content</param>
    /// <returns>string</returns>
    private string ReplaceContentInFragment(string content)
    {
        //Create open div wrapper for epi blocks
        var result = Regex.Replace(content, @"<p>\[(full|right|left)\]</p>"
            , @"<div class=""etr-block-inner etr-block-$1"">");

        //Create close div wrapper for epi blocks
        result = Regex.Replace(result, @"<p>\[\/(full|right|left)\]</p>", "</div>");

        return result;
    }
}