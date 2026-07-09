using EPiServer;
using EPiServer.Core;
using EPiServer.DataAccess;
using EPiServer.Security;
using EPiServer.ServiceLocation;
using System;
using System.Linq;

namespace Ericsson.Core.Helpers
{
    public static class AssetHelper
    {
        private static readonly IContentRepository ContentRepository = ServiceLocator.Current.GetInstance<IContentRepository>();

        /// <summary>
        /// Create new asset folder in global asset folder
        /// </summary>
        /// <param name="name">name of folder that want to create</param>
        /// <returns></returns>
        public static ContentAssetFolder CreateFolder(string name)
        {
            var globalAssetFolders = ContentRepository.GetChildren<ContentAssetFolder>(ContentReference.GlobalBlockFolder);

            var newAssetFolder = globalAssetFolders.FirstOrDefault(c => c.Name.Equals(name, StringComparison.InvariantCultureIgnoreCase));

            if (newAssetFolder == null)
            {
                newAssetFolder = ContentRepository.GetDefault<ContentAssetFolder>(ContentReference.GlobalBlockFolder);
                newAssetFolder.Name = name;

                ContentRepository.Save(newAssetFolder, SaveAction.Publish, AccessLevel.NoAccess);
            }

            return newAssetFolder;
        }
    }
}