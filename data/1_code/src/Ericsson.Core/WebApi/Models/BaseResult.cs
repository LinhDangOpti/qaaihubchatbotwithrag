using Newtonsoft.Json.Linq;
using System;

namespace Ericsson.Core.WebApi.Models
{
    public abstract class BaseResult
    {
        public BaseResult()
        {
            ValidForm = false;
        }

        public bool Succeeded { get; set; }
        public bool ValidForm { get; set; }
        public Exception Exception { get; set; }
        public JObject ResponseObject { get; set; }
        public string ResponseError { get; set; }
    }
}
