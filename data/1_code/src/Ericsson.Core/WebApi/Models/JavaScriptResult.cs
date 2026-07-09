using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Core.WebApi.Models;

public class JavaScriptResult : ContentResult
{
    public JavaScriptResult(string script)
    {
        Content = script;
        ContentType = "application/javascript";
    }
}