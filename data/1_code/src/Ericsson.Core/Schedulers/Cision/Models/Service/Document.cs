using Ericsson.Core.Schedulers.Cision.Variables;

namespace Ericsson.Core.Schedulers.Cision.Models.Service
{
    public class Document
    {
        /// <summary>
        ///     Gets or sets the ID of the file
        /// </summary>
        /// <summary>
        ///     Get or sets Createddateutc of the file
        /// </summary>
        public string CreatedDateUtc { get; set; }

        /// <summary>
        ///     Gets or sets the description of the file
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        ///     Gets or sets the file type
        /// </summary>
        public FileType Type { get; set; }

        /// <summary>
        ///     Gets or sets the URL of the file
        /// </summary>
        public string URL { get; set; }

        /// <summary>
        ///     Gets or sets the name of the file
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        ///     Gets or sets the MIME type of the file
        /// </summary>
        public string MimeType { get; set; }

        /// <summary>
        ///     Gets or sets the link text of the file
        /// </summary>
        public string LinkText { get; set; }

        /// <summary>
        ///     Gets or sets the ID of the file
        /// </summary>
        public int Size { get; set; }
    }
}