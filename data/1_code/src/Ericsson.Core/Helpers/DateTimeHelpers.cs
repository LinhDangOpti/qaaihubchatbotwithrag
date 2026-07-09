using Ericsson.Core.Models.Pages.Abstractions;
using System;
using System.Globalization;
using System.Runtime.Serialization;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Helpers
{
    public static class DateTimeHelpers
    {
        public static string ToRssFeedString(this DateTime dateTime)
        {
            return dateTime.ToUniversalTime().ToString(DateTimeFormats.RssFeed);
        }

        public static string GetDatePublishedWithSpecificDatetimeFormat(
            PublicContentPage pageContent,
            string datetimeFormat,
            CultureInfo cultureInfo = null)
        {
            return (pageContent.StartPublish ?? DateTime.MinValue).ToString(datetimeFormat, cultureInfo);
        }

        public static string GetDateModifiedWithSpecificDatetimeFormat(
            PublicContentPage pageContent,
            string datetimeFormat,
            CultureInfo cultureInfo = null)
        {
            return pageContent.Changed.ToString(datetimeFormat, cultureInfo);
        }

        public static string ToCommonDateFormatOnly(
            this DateTime? dateTime, CultureInfo cultureInfo)
        {
            return dateTime?.ToCommonDateFormatOnly(cultureInfo);
        }
        
        public static string ToCommonDateFormatOnly(
            this DateTime dateTime, CultureInfo cultureInfo)
        {
            return dateTime.ToString(DateTimeFormats.DateOnlyFormat, cultureInfo);
        }
        
        public static string ToCommonDateFormatOnly(
            this DateTime dateTime)
        {
            return dateTime.ToCommonDateFormatOnly(CultureInfo.CurrentCulture);
        }
        
        public static string ToCommonDateFormatOnly(
            this DateTime? dateTime)
        {
            return dateTime?.ToCommonDateFormatOnly();
        }
        
        public static DateTime ConvertToUtcDateTime(DateTime dateTime, string timezone)
        {
            if (string.IsNullOrEmpty(timezone))
            {
                return dateTime;
            }

            var result = dateTime; 
            
            try
            {
                var timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(timezone);
            
                result = TimeZoneInfo.ConvertTimeToUtc(dateTime, timeZoneInfo);
            }
            catch (Exception e)
            {
                // ignored
            }

            return DateTime.SpecifyKind(result, DateTimeKind.Utc);
        }

        public static string ToTimezoneFormat(this DateTime startTime, string timeZoneAbbr, string dateFormat = null,
            CultureInfo culture = null)
        {
            return startTime.ToTimeZone(timeZoneAbbr).ToString(dateFormat, culture);
        }

        public static string ToTimezoneFormat(this DateTime? startTime, string timeZoneAbbr, string dateFormat = null,
            CultureInfo culture = null)
        {
            var startTimeUtc = startTime ?? DateTime.MinValue;
           
            return startTimeUtc.ToTimezoneFormat(timeZoneAbbr, dateFormat, culture);
        }

        public static DateTime ToTimeZone(this DateTime dateTime, string timeZoneAbbr)
        {
            if (!string.IsNullOrWhiteSpace(timeZoneAbbr))
            {
                try
                {
                    var timezoneInfo = TimeZoneInfo.FindSystemTimeZoneById(timeZoneAbbr);
                    dateTime = TimeZoneInfo.ConvertTimeToUtc(dateTime, timezoneInfo);
                }
                catch (Exception)
                {
                    // ignore
                }
            }

            return dateTime;
        }
    }
}
