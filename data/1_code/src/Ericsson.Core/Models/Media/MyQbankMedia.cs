#nullable enable
using System.Collections.Generic;
using EPiServer.DataAnnotations;
using Qbank.Connector.EpiCore.Interfaces;
using Qbank.Connector.EpiCore.Extend.Models;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Qbank.Connector.Core.Model;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Media
{
    [ContentType(DisplayName = "My QBankMedia", GUID = "C18872AE-E06B-431E-8C7D-E043866A8861")]
    public class MyQbankMedia : QBankMedia, IQBankEpiMedia
    {
        [Display(Name = "Hotspot info", GroupName = TabGroupNames.Metadata)]
        public virtual string GeometriesJson { get; set; } = "[]";

        public virtual int Width { get; set; }
        public virtual int Height { get; set; }
        public virtual bool IsAnimated { get; set; }
        public virtual bool IsCroppedOneOne { get; set; }

        [JsonIgnore] 
        public List<MediaPropertyData> MediaPropertiesData => GetPropertyDataCollection() ?? [];
    }
}