using EPiServer.Data;
using EPiServer.Data.Dynamic;
using Ericsson.Core.Models.Dds;
using System.Collections.Generic;

namespace Ericsson.Core.Services.Interfaces.Dds
{
    public interface IUploadedKalturaFileService
    {
        DynamicDataStore GetStore();

        Identity Save(UploadedKalturaFile item);

        IList<UploadedKalturaFile> GetAllItems(string userName, string currentId = "");

        UploadedKalturaFile Get(string id);

        public void Delete(string id);

        public void Delete(Identity id);
    }
}