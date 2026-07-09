using Ericsson.Core.WebApi.Graph.Extensions;
using Microsoft.Graph;
using System;
using System.IO;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Website.WebApi.Helpers
{
    public static class GraphService
    {
        /// <summary>
        /// Gets the user sharepoint sites.
        /// </summary>
        /// <param name="graphClient">The graph client.</param>
        /// <param name="hostName">Name of the host.</param>
        /// <returns></returns>
        public static async Task<object> GetUserSharepointSites(this GraphServiceClient graphClient, string hostName)
        {
            if (hostName == null)
                throw new ServiceException(new Error
                {
                    Message = "Host name cannot be null."
                });

            // Load current user's accessible sharepoint sites
            var directoryObject = await graphClient.Me.MemberOf["microsoft.graph.group"].Request().Filter("groupTypes /any(a:a eq 'unified')").GetAsync();
            var groupSiteCollection = new List<object>();
            var groups =
                JsonConvert.DeserializeObject<IGraphServiceGroupsCollectionPage>(
                    directoryObject.AdditionalData.Values.ElementAt(1).ToString()).Take(2);

            foreach (var group in groups)
            {
                var userPicture = await GetUserPictureBase64(graphClient, group.Mail);
                var site = await graphClient.Groups[group.Id].Sites["root"].Request().Select(u => new
                {
                    u.Id,
                    u.DisplayName,
                    u.WebUrl,
                    u.LastModifiedBy,
                    u.LastModifiedDateTime,
                    u.CreatedByUser,
                    u.CreatedBy,
                    u.CreatedDateTime
                }).GetAsync();

                if (site != null)
                {
                    groupSiteCollection.Add(new
                    {
                        Id = site.Id,
                        DisplayName = site.DisplayName,
                        WebUrl = site.WebUrl,
                        LastModifiedBy = site.LastModifiedBy,
                        LastModifiedDateTime = site.LastModifiedDateTime,
                        CreatedByUser = site.CreatedByUser,
                        CreatedBy = site.CreatedBy,
                        CreatedDateTime = site.CreatedDateTime,
                        LastModifiedByUser = group.Mail,
                        UserPicture = userPicture
                    });
                }
            }

            return groupSiteCollection;

            //var sites = await graphClient.Sites[hostName].Sites.Request().Top(10).Filter().Select(u => new
            //{
            //    u.Id,
            //    u.DisplayName,
            //    u.WebUrl,
            //    u.LastModifiedBy,
            //    u.LastModifiedDateTime,
            //    u.CreatedByUser,
            //    u.CreatedBy,
            //    u.CreatedDateTime
            //}).GetAsync();
            //return sites;

            //var requestUrl = graphClient.Me.MemberOf.AppendSegmentToRequestUrl("$/microsoft.graph.group?$filter=groupTypes/any(a:a eq 'unified')");
            //var httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, requestUrl);
            //await graphClient.AuthenticationProvider.AuthenticateRequestAsync(httpRequestMessage);

            //// Send the request and get the response.
            //HttpResponseMessage response = await graphClient.HttpProvider.SendAsync(httpRequestMessage);

            //// Get the OneNote page that we created.
            //if (response.IsSuccessStatusCode)
            //{
            //    // Deserialize into OneNotePage object.
            //    var content = await response.Content.ReadAsStringAsync();
            //    var sites = graphClient.HttpProvider.Serializer.DeserializeObject<SiteCollection>(content);
            //    return sites;
            //}
            //else
            //    throw new ServiceException(
            //        new Error
            //        {
            //            Code = response.StatusCode.ToString(),
            //            Message = await response.Content.ReadAsStringAsync()
            //        });
        }

        /// <summary>
        /// Gets the user sharepoint site information.
        /// </summary>
        /// <param name="graphClient">The graph client.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns></returns>
        public static async Task<object> GetUserSharepointSiteInformation(this GraphServiceClient graphClient, string siteId)
        {
            if (siteId == null)
                throw new ServiceException(new Error
                {
                    Message = "Site ID cannot be null."
                });

            // Load site information
            var siteInfo = await graphClient.Sites[siteId].CreatedByUser.Request().GetAsync();
            return siteInfo;
        }

        /// <summary>
        /// Gets the picture stream.
        /// </summary>
        /// <param name="graphClient">The graph client.</param>
        /// <param name="email">The email.</param>
        /// <returns></returns>
        /// <exception cref="ServiceException">new Error
        ///                 {
        ///                     Message = "Email cannot be null."
        ///                 }</exception>
        /// <exception cref="Error"></exception>
        /// <exception cref="Exception">Resource Not Found</exception>
        public static async Task<Stream> GetPictureStream(this GraphServiceClient graphClient, string email)
        {
            if (email == null)
                throw new ServiceException(new Error
                {
                    Message = "Email cannot be null."
                });

            Stream pictureStream = null;

            try
            {
                try
                {
                    // Load user's profile picture.
                    pictureStream = await graphClient.Users[email].Photo.Content.Request().GetAsync();
                }
                catch (ServiceException e)
                {
                    if (e.Error.Code == "GetUserPhoto") // User is using MSA, we need to use beta endpoint
                    {
                        // Set Microsoft Graph endpoint to beta, to be able to get profile picture for MSAs 
                        graphClient.BaseUrl = "https://graph.microsoft.com/beta";

                        // Get profile picture from Microsoft Graph
                        pictureStream = await graphClient.Users[email].Photo.Content.Request().GetAsync();

                        // Reset Microsoft Graph endpoint to v1.0
                        graphClient.BaseUrl = "https://graph.microsoft.com/v1.0";
                    }
                }
            }
            catch (ServiceException e)
            {
                switch (e.Error.Code)
                {
                    case "Request_ResourceNotFound":
                    case "ResourceNotFound":
                    case "ErrorItemNotFound":
                    case "itemNotFound":
                    case "ErrorInvalidUser":
                        // If picture not found, return the default image.
                        throw new Exception("Resource Not Found");
                    default:
                        return null;
                }
            }

            return pictureStream;
        }

        public static async Task<string> GetUserPictureBase64(this GraphServiceClient graphClient, string email)
        {
            try
            {
                // Load user's profile picture.
                var pictureStream = await GetPictureStream(graphClient, email);

                // Copy stream to MemoryStream object so that it can be converted to byte array.
                var pictureMemoryStream = new MemoryStream();
                await pictureStream.CopyToAsync(pictureMemoryStream);

                // Convert stream to byte array.
                var pictureByteArray = pictureMemoryStream.ToArray();

                // Convert byte array to base64 string.
                var pictureBase64 = Convert.ToBase64String(pictureByteArray);

                return "data:image/jpeg;base64," + pictureBase64;
            }
            catch (Exception e)
            {
                switch (e.Message)
                {
                    case "EmailIsNull":
                        return JsonConvert.SerializeObject(new { Message = "Email address cannot be null." }, Formatting.Indented);
                    default:
                        // If picture not found, return the default image.
                        return "data:image/svg+xml;base64,PD94bWwgdmVyc2lvbj0iMS4wIiBlbmNvZGluZz0iVVRGLTgiPz4NCjwhRE9DVFlQRSBzdmcgIFBVQkxJQyAnLS8vVzNDLy9EVEQgU1ZHIDEuMS8vRU4nICAnaHR0cDovL3d3dy53My5vcmcvR3JhcGhpY3MvU1ZHLzEuMS9EVEQvc3ZnMTEuZHRkJz4NCjxzdmcgd2lkdGg9IjQwMXB4IiBoZWlnaHQ9IjQwMXB4IiBlbmFibGUtYmFja2dyb3VuZD0ibmV3IDMxMi44MDkgMCA0MDEgNDAxIiB2ZXJzaW9uPSIxLjEiIHZpZXdCb3g9IjMxMi44MDkgMCA0MDEgNDAxIiB4bWw6c3BhY2U9InByZXNlcnZlIiB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciPg0KPGcgdHJhbnNmb3JtPSJtYXRyaXgoMS4yMjMgMCAwIDEuMjIzIC00NjcuNSAtODQzLjQ0KSI+DQoJPHJlY3QgeD0iNjAxLjQ1IiB5PSI2NTMuMDciIHdpZHRoPSI0MDEiIGhlaWdodD0iNDAxIiBmaWxsPSIjRTRFNkU3Ii8+DQoJPHBhdGggZD0ibTgwMi4zOCA5MDguMDhjLTg0LjUxNSAwLTE1My41MiA0OC4xODUtMTU3LjM4IDEwOC42MmgzMTQuNzljLTMuODctNjAuNDQtNzIuOS0xMDguNjItMTU3LjQxLTEwOC42MnoiIGZpbGw9IiNBRUI0QjciLz4NCgk8cGF0aCBkPSJtODgxLjM3IDgxOC44NmMwIDQ2Ljc0Ni0zNS4xMDYgODQuNjQxLTc4LjQxIDg0LjY0MXMtNzguNDEtMzcuODk1LTc4LjQxLTg0LjY0MSAzNS4xMDYtODQuNjQxIDc4LjQxLTg0LjY0MWM0My4zMSAwIDc4LjQxIDM3LjkgNzguNDEgODQuNjR6IiBmaWxsPSIjQUVCNEI3Ii8+DQo8L2c+DQo8L3N2Zz4NCg==";
                }
            }
        }
    }
}
