using DocumentFormat.OpenXml.Math;

namespace Ericsson.Core.WebApi.Models
{
    public class AjaxResult : BaseResult
    {
        public bool IsValidCaptcha { get; set; }

        public object Result { get; set; }
    }
}