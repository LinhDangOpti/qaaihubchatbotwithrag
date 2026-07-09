using System.Xml.Serialization;

namespace Ericsson.Core.WebApi.Models.BusinessPortals
{
    [XmlRoot("item", Namespace = "")]
    public class CsrItem
    {
        public string CsrNo { get; set; }

        public string Slogan { get; set; }

        public string StatusText { get; set; }

        public string RemedyProv { get; set; }

        public string SolProv { get; set; }

        public string CsrType { get; set; }

        public string StpName { get; set; }

        public string CreatedAt { get; set; }
    }
}