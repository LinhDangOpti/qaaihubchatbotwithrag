using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using EPiServer.Core;
using EPiServer.Editor;
using Ericsson.Core.Services.Interfaces.QbankApiServices;
using Newtonsoft.Json;
using Qbank.Connector.Core.Model;

namespace Ericsson.Website.Reports.VideoWithKalturaId.ViewModels;

public class VideoWithKaltura
{
    public int ContentId { get; set; }

    public string ContentEditLink => PageEditing.GetEditUrlForLanguage(new ContentReference(ContentId), "");

    public string ContentTypeName { get; set; }

    public string LongString { get; set; }

    public string KalturaId
    {
        get
        {
            if (string.IsNullOrEmpty(LongString))
                return string.Empty;

            if (!LongString.StartsWith("[{"))
            {
                var kalturaIdPattern = @"\b\d{1}_[a-zA-Z0-9]{8}\b";
                var matches = Regex.Matches(LongString, kalturaIdPattern);

                if (matches.Count != 0)
                    return matches.Count == 1
                        ? matches.FirstOrDefault()?.Value
                        : string.Join(",", matches.Select(i => i.Value));
                
                return LongString;
            }
            
            var isHotspot = LongString.Contains("[{\"geometry");

            //Kaltura video is used in hotspot
            if (isHotspot)
            {
                HashSet<GeometryInfoResponse> geometryInfoResponses;
                
                try
                {
                    geometryInfoResponses =  JsonConvert.DeserializeObject<HashSet<GeometryInfoResponse>>(LongString);
                }
                catch (Exception e)
                {
                    geometryInfoResponses = [];
                }


                if (!geometryInfoResponses.Any()) return LongString;
                
                var kalturaIdList = geometryInfoResponses.Where(i => !string.IsNullOrEmpty(i.Definitions.KalturaVideoId))
                    .Select(j => j.Definitions.KalturaVideoId)
                    .Distinct()
                    .ToList();

                return kalturaIdList.Count == 1
                    ? kalturaIdList.FirstOrDefault()
                    : string.Join(",", kalturaIdList);
            }

            // Kaltura ID is used in normal case
            List<MediaPropertyData> propertyData;
                
            try
            {
                propertyData = JsonConvert.DeserializeObject<List<MediaPropertyData>>(LongString);
            }
            catch (Exception)
            {
                propertyData = [];
            }

            return propertyData.Any() ? propertyData.FirstOrDefault(p => string.Equals(p.SystemName, "kalturaid"))?.Value : LongString;
        }
    }
}