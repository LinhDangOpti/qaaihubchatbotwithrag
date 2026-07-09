using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages.Abstractions;
using Moq;
namespace Ericsson.Core.Tests.Helpers
{
    public class DateTimeHelpersTests
    {
        [Test]
        public void ToRssFeedString_Should_Return_Correct_Format()
        {
            var dateTime = new DateTime(2025, 3, 11, 10, 30, 0, DateTimeKind.Utc);
            var expectedFormat = dateTime.ToUniversalTime().ToString(Global.DateTimeFormats.RssFeed);

            var result = dateTime.ToRssFeedString();

            Assert.That(result, Is.EqualTo(expectedFormat));
        }
        
        [TestCase(Global.DateTimeFormats.DateFilterFormat)]
        [TestCase(Global.DateTimeFormats.DateOnlyFormat)]
        [TestCase(Global.DateTimeFormats.DateTimeFormat)]
        [TestCase(Global.DateTimeFormats.TimeOnlyFormat)]
        [TestCase(Global.DateTimeFormats.DateTimeWithGMT)]
        [TestCase(Global.DateTimeFormats.EventEditModeDateTimeFormat)]
        [TestCase(Global.DateTimeFormats.MetaDataDateTimeFormat)]
        public void GetDatePublishedWithSpecificDatetimeFormat_Should_Return_Formatted_Date(string format)
        {
            var mockPageContent = new Mock<PublicContentPage>();
            mockPageContent.Setup(p => p.StartPublish).Returns(new DateTime(2025, 3, 11, 10, 30, 0));
            var expected = new DateTime(2025, 3, 11, 10, 30, 0).ToString(format);

            var result = DateTimeHelpers.GetDatePublishedWithSpecificDatetimeFormat(mockPageContent.Object, format);

            Assert.That(result, Is.EqualTo(expected));
        }
        
        [TestCase(Global.DateTimeFormats.DateFilterFormat)]
        [TestCase(Global.DateTimeFormats.DateOnlyFormat)]
        [TestCase(Global.DateTimeFormats.DateTimeFormat)]
        [TestCase(Global.DateTimeFormats.TimeOnlyFormat)]
        [TestCase(Global.DateTimeFormats.DateTimeWithGMT)]
        [TestCase(Global.DateTimeFormats.EventEditModeDateTimeFormat)]
        [TestCase(Global.DateTimeFormats.MetaDataDateTimeFormat)]
        public void GetDatePublishedWithSpecificDatetimeFormat_Should_Return_MinValue_When_Null(string format)
        {
            // Arrange
            var mockPageContent = new Mock<PublicContentPage>();
            mockPageContent.Setup(p => p.StartPublish).Returns((DateTime?)null);
            var expected = DateTime.MinValue.ToString(format);

            // Act
            var result = DateTimeHelpers.GetDatePublishedWithSpecificDatetimeFormat(mockPageContent.Object, format);

            // Assert
            Assert.That(result, Is.EqualTo(expected));
        }
        
        [TestCase(Global.DateTimeFormats.DateFilterFormat)]
        [TestCase(Global.DateTimeFormats.DateOnlyFormat)]
        [TestCase(Global.DateTimeFormats.DateTimeFormat)]
        [TestCase(Global.DateTimeFormats.TimeOnlyFormat)]
        [TestCase(Global.DateTimeFormats.DateTimeWithGMT)]
        [TestCase(Global.DateTimeFormats.EventEditModeDateTimeFormat)]
        [TestCase(Global.DateTimeFormats.MetaDataDateTimeFormat)]
        public void GetDateModifiedWithSpecificDatetimeFormat_Should_Return_Formatted_Date(string format)
        {
            var mockPageContent = new Mock<PublicContentPage>();
            mockPageContent.Setup(p => p.Changed).Returns(new DateTime(2025, 3, 11, 12, 45, 0));
            var expected = new DateTime(2025, 3, 11, 12, 45, 0).ToString(format);

            var result = DateTimeHelpers.GetDateModifiedWithSpecificDatetimeFormat(mockPageContent.Object, format);

            Assert.That(result, Is.EqualTo(expected));
        }
        
    }
}