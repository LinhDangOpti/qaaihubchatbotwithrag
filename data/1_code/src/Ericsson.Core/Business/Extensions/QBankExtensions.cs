using System;
using System.Collections.Generic;
using System.Linq;
using Ericsson.Core.Models.Media;
using Qbank.Connector.Core.Model;
using Qbank.Connector.EpiCore.Extend.Models;
using QBankConstants = Ericsson.Core.Global.QBank;

namespace Ericsson.Core.Business.Extensions;

public static class QBankExtensions
{
    public static int TryAddProperties(this MyQbankMedia media, params MediaPropertyData[] newMediaPropertyCollection)
    {
        var mediaProperties = media.MediaPropertiesData;
        var totalAdded = 0;
        foreach (var newPropertyData in newMediaPropertyCollection)
        {
            if (TryAddProperty(mediaProperties, newPropertyData))
            {
                totalAdded++;
            }
        }

        if (totalAdded > 0)
        {
            media.SetPropertyDataCollection(mediaProperties);
        }

        return totalAdded;
    }

    public static bool TryAddProperty(this MyQbankMedia media, MediaPropertyData mediaPropertyData)
    {
        return TryAddProperty(media.MediaPropertiesData, mediaPropertyData);
    }

    private static bool TryAddProperty(List<MediaPropertyData> collection, MediaPropertyData mediaPropertyData)
    {
        if (collection.Any(s => s.SystemName == mediaPropertyData.SystemName))
        {
            return false;
        }

        collection.Add(mediaPropertyData);

        return true;
    }

    public static bool HasAiTags(this QBankMedia? media)
    {
        if (media == null)
        {
            return false;
        }

        if (media is MyQbankMedia myQBankMedia)
        {
            return myQBankMedia.MediaPropertiesData.Any(IsAiTagEnable);
        }

        return media.GetPropertyDataCollection()?.Any(IsAiTagEnable) == true;
    }

    private static bool IsAiTagEnable(MediaPropertyData mediaPropertyData)
    {
        return mediaPropertyData != null
               && QBankConstants.IsAiTag(mediaPropertyData.SystemName)
               && QBankConstants.YesValue.Equals(mediaPropertyData.Value, StringComparison.InvariantCultureIgnoreCase);
    }
}