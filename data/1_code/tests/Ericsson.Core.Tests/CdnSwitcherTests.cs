using Ericsson.Core.Services.Implementations;
using Microsoft.AspNetCore.Http;
using Moq;


namespace Ericsson.Core.Tests
{
    public class CdnSwitcherTests
    {
        [TestCase(null)]
        [TestCase(false)]
        [Test]
        public void IsRequestComingFromCf_Should_Return_False(object? isComingFromCfValue)
        {
            // mocking
            var mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            mockHttpContextAccessor.Setup(x => x.HttpContext).Returns(new DefaultHttpContext());
            mockHttpContextAccessor.Setup(x => x.HttpContext!.Items).Returns(new Dictionary<object, object?>
            {
                { CdnSwitcher.IS_COMING_FROM_CF, isComingFromCfValue },
            });
            var cdnSwitcher = new CdnSwitcher(mockHttpContextAccessor.Object);

            // executing
            bool actual = cdnSwitcher.IsRequestComingFromCf();

            // asserting
            Assert.IsFalse(actual);
        }

        [TestCase(true)]
        [Test]
        public void IsRequestComingFromCf_Should_Return_True(object? isComingFromCfValue)
        {
            // mocking
            var mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            mockHttpContextAccessor.Setup(x => x.HttpContext).Returns(new DefaultHttpContext());
            mockHttpContextAccessor.Setup(x => x.HttpContext!.Items).Returns(new Dictionary<object, object?>
            {
                { CdnSwitcher.IS_COMING_FROM_CF, isComingFromCfValue },
            });
            var cdnSwitcher = new CdnSwitcher(mockHttpContextAccessor.Object);

            // executing
            bool actual = cdnSwitcher.IsRequestComingFromCf();

            // asserting
            Assert.True(actual);
        }
    }
}
