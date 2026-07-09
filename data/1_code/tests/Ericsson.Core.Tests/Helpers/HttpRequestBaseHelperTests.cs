using Microsoft.AspNetCore.Http;
using Moq;
using Ericsson.Core.Helpers;

namespace Ericsson.Core.Tests.Helpers
{
    public class HttpRequestBaseHelperTests
    {
        private Mock<HttpRequest> _mockRequest;

        [SetUp]
        public void SetUp()
        {
            _mockRequest = new Mock<HttpRequest>();
        }

        [Test]
        public void GetCountryFromHeader_Should_Return_Correct_Country()
        {
            var headers = new HeaderDictionary
            {
                { "ip-country-fixed", "US" },
                { "Country", "CA" }
            };
            _mockRequest.Setup(r => r.Headers).Returns(headers);

            var result = _mockRequest.Object.GetCountryFromHeader();

            Assert.That(result, Is.EqualTo("US"));
        }

        [Test]
        public void GetUri_Should_Return_Correct_Uri()
        {
            var expectedUri = new Uri("https://example.com");

            var mockHttpContext = new Mock<HttpContext>();

            var mockRequest = new Mock<HttpRequest>();

            mockRequest.Setup(r => r.Scheme).Returns("https");
            mockRequest.Setup(r => r.Host).Returns(new HostString("example.com"));
            mockRequest.Setup(r => r.Path).Returns(new PathString("/"));
            mockRequest.Setup(r => r.QueryString).Returns(new QueryString(""));

            mockHttpContext.Setup(c => c.Request).Returns(mockRequest.Object);

            var result = mockHttpContext.Object.Request.GetUri();

            Assert.That(result, Is.EqualTo(expectedUri));
        }

        [Test]
        public void GetVideoEntryFromQueryParameters_Should_Return_Query_Value()
        {
            var query = new QueryCollection(new Dictionary<string, Microsoft.Extensions.Primitives.StringValues>
            {
                { Global.VideoDialogConstants.QueryParamName, "test-video" }
            });
            _mockRequest.Setup(r => r.Query).Returns(query);

            var result = _mockRequest.Object.GetVideoEntryFromQueryParameters();

            Assert.That(result, Is.EqualTo("test-video"));
        }

  
        [Test]
        public void IsXhrRequest_Should_Return_True_When_Header_Is_Set()
        {
            var headers = new HeaderDictionary { { "X-Requested-With", "XMLHttpRequest" } };

            _mockRequest.Setup(r => r.Headers).Returns(headers);
            _mockRequest.Setup(r => r.Query).Returns(new QueryCollection()); 

            var result = _mockRequest.Object.IsXhrRequest();

            Assert.That(result, Is.True);
        }

        [Test]
        public void IsXhrRequest_Should_Return_True_When_Query_Is_Set()
        {
            var query = new QueryCollection(new Dictionary<string, Microsoft.Extensions.Primitives.StringValues>
            {
                { "X-Requested-With", "XMLHttpRequest" }
            });

            _mockRequest.Setup(r => r.Query).Returns(query);
            _mockRequest.Setup(r => r.Headers).Returns(new HeaderDictionary());

            var result = _mockRequest.Object.IsXhrRequest();

            Assert.That(result, Is.True);
        }

    }
}
