using System.Collections.Generic;
using Microsoft.AspNetCore.Http;

namespace Ericsson.Core.Models
{
    public class MailRequest
    {
        public string SenderName { get; set; }
        public string ToEmail { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        
        public IList<string> CcTo { get; set; } = new List<string>();
        public List<IFormFile> Attachments { get; set; }
    }
}