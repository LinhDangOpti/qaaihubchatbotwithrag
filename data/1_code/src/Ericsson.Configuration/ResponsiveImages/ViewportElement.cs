namespace Ericsson.Configuration.ResponsiveImages
{
    /// <inheritdoc />
    /// <summary>
    /// An viewport which specifies image width (in percent or pixel) and media query.
    /// This parameter will be used to scale images accordingly.
    /// </summary>
    public class ViewportElement
    {
        public string Media { get; set; }

        public double Width { get; set; }

        /// <summary>Gets a value indicating whether this <see cref="ViewportElement" /> is desktop media query (screen width &gt;= 1200px).</summary>
        /// <value>
        ///   <c>true</c> if the element is desktop media query; otherwise, <c>false</c>.</value>
        public bool Desktop { get; set; }
    }
}