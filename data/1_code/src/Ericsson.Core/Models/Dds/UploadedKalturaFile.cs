using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EPiServer.Data;
using EPiServer.Data.Dynamic;

namespace Ericsson.Core.Models.Dds
{
    [EPiServerDataStore(AutomaticallyCreateStore = true, AutomaticallyRemapStore = true)]
    public class UploadedKalturaFile
    {
        public Identity Id { get; set; }
        public string KalturaId { get; set; } 
        public string Name { get; set; }
        public string Description { get; set; }
        public string Email { get; set; }
        public string UploadedFileName { get; set; }
        public DateTime? UploadedDate { get; set; }
        public string UserName { get; set; }
    }
}
