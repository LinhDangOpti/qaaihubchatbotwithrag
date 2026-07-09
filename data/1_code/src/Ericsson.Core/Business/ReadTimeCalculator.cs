using EPiServer.Core;
using EPiServer.Core.Html;
using EPiServer.ServiceLocation;
using Ericsson.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace Ericsson.Core.Business
{
    /// <summary>
    /// Used to calculate read time for text in xhtml string (tiny mce editor)
    /// </summary>
    public class ReadTimeCalculator
    {
        private readonly double _wordPerMinute = 300;

        public ReadTimeCalculator()
        {
            var generalConfiguration = ServiceLocator.Current.GetService<GeneralConfiguration>();
            var configWpm = generalConfiguration.WordPerMinuteEstimateNumber;
            if (configWpm > 0)
            {
                _wordPerMinute = configWpm;
            }
        }

        public int CalculateSecondsFromHtmlString(XhtmlString content)
        {
            var ct = (content != null) ? content.ToHtmlString() : "";
            return CalculateSecondsFromHtmlString(ct);
        }

        public int CalculateSecondsFromHtmlString(string content)
        {
            double numberResult = 0;

            if (string.IsNullOrWhiteSpace(content)) return (int)numberResult;

            var text = TextIndexer.StripHtml(content, 0);
            var lineLength = text.Split(' ').Length;
            lineLength = (lineLength == 0) ? 1 : lineLength;
            numberResult = lineLength / _wordPerMinute;
            numberResult = numberResult > 0 && numberResult < 1 ? 1 : Math.Round(numberResult);

            return (int)numberResult;
        }
    }
}