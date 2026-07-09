using System.Collections.Generic;
using System.Linq;
using Ericsson.Core.Models.Pages.Abstractions;
using Newtonsoft.Json;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models
{
    public enum HtmlFetchingStatus
    {
        None,
        Ok,
        Error
    }

    public class WordCloudRequestDetail
    {
        [JsonProperty("id")] public string Id { get; set; }

        [JsonProperty("fields")] public FieldsModel Fields { get; set; }

        public class FieldsModel
        {
            [JsonProperty("content_en")] public string Content_En { get; set; }
        }

        [JsonIgnore] public string Message { get; set; }

        [JsonIgnore] public HtmlFetchingStatus HtmlFetchingStatus { get; set; }


        public static WordCloudRequestDetail Success(PublicContentPage page, string text, string message = null)
        {
            return new WordCloudRequestDetail
            {
                Fields = new FieldsModel
                {
                    Content_En = text
                },
                Message = message,
                Id = page.ContentLink.ID.ToString(),
                HtmlFetchingStatus = HtmlFetchingStatus.Ok
            };
        }

        public static WordCloudRequestDetail Error(PublicContentPage page, string message)
        {
            return new WordCloudRequestDetail
            {
                Message = message,
                Id = page.ContentLink.ID.ToString(),
                HtmlFetchingStatus = HtmlFetchingStatus.Error
            };
        }

        public static WordCloudRequestDetail None(PublicContentPage page, string message)
        {
            return new WordCloudRequestDetail
            {
                Message = message,
                Id = page.ContentLink.ID.ToString(),
                HtmlFetchingStatus = HtmlFetchingStatus.None
            };
        }
    }

    public class WordCloudResponseModel
    {
        public bool Truncated { get; set; }

        public List<WordCloudResponseDetail> Keywords { get; set; }

        public class WordCloudResponseDetail
        {
            public string Id { get; set; }

            public string[] Np_chunks
            {
                set
                {
                    var splitChar = ':';
                    WordsCount = value?.FirstOrDefault()
                        ?.Split(',')
                        .Select(m => m?.Trim()?.Split(splitChar))
                        .Where(m => m?.Length > 1)
                        .Select(m => new WordCountModel()
                        {
                            Count = int.TryParse(m[1], out var count) ? count : 0,
                            Word = m[0]
                        });
                }
            }

            public IEnumerable<WordCountModel> WordsCount;

            public class WordCountModel
            {
                public string Word { get; set; }

                public int Count { get; set; }
            }
        }
    }

    public class WordCloudKeyword
    {
        public int Count { get; set; }
        public string Relevance { get; set; }
        public string parsed_value { get; set; }
    }
}