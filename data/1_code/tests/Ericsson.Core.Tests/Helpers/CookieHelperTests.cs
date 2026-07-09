using Ericsson.Core.Helpers;
using Microsoft.AspNetCore.Http;
using Moq;
namespace Ericsson.Core.Tests.Helpers
{
    public class CookieHelperTests
    {
        [Test]
        public void AddOrUpdate_Should_Add_Cookie()
        {
            var context = new DefaultHttpContext();
            var key = "TestCookie";
            var value = "TestValue";
            var expiresAt = DateTime.UtcNow.AddDays(1);

            CookieHelper.AddOrUpdate(context, key, value, expiresAt);

            Assert.IsTrue(context.Response.Headers.ContainsKey("Set-Cookie"));

            var setCookieHeader = context.Response.Headers["Set-Cookie"].FirstOrDefault();
            
            Assert.NotNull(setCookieHeader);
            
            Assert.IsTrue(setCookieHeader.Contains("TestCookie=TestValue"));
            
        }
        
        [Test]
        public void RemoveCookie_Should_Remove_Cookie()
        {
            var context = new DefaultHttpContext();
            var key = "TestCookie";

            var mockRequestCookies = new Mock<IRequestCookieCollection>();
            mockRequestCookies.Setup(c => c.ContainsKey(key)).Returns(true);
            mockRequestCookies.Setup(c => c[key]).Returns("TestValue");

            context.Request.Cookies = mockRequestCookies.Object;

            CookieHelper.RemoveCookie(context, key);

            Assert.IsTrue(context.Response.Headers.ContainsKey("Set-Cookie"));

            var setCookieHeader = context.Response.Headers["Set-Cookie"].ToString();
            Assert.IsTrue(setCookieHeader.Contains("TestCookie=;"));
        }
      
        [Test]
        public void GetCookieValue_Should_Return_Correct_Value()
        {
            var context = new DefaultHttpContext();
            var key = "TestCookie";
            var expectedValue = "TestValue";

            var mockRequestCookies = new Mock<IRequestCookieCollection>();
            mockRequestCookies.Setup(c => c.ContainsKey(key)).Returns(true);
            mockRequestCookies.Setup(c => c[key]).Returns(expectedValue);

            context.Request.Cookies = mockRequestCookies.Object;

            var result = CookieHelper.GetCookieValue(context, key);

            Assert.That(result, Is.EqualTo(expectedValue));
            
        }
        
        [Test]
        public void GetCookieValue_Should_Return_Null_If_Not_Exists()
        {
            var context = new DefaultHttpContext();
            var key = "NonExistentCookie";

            var mockRequestCookies = new Mock<IRequestCookieCollection>();
            mockRequestCookies.Setup(c => c.ContainsKey(key)).Returns(false);
            mockRequestCookies.Setup(c => c[key]).Returns((string)null);

            context.Request.Cookies = mockRequestCookies.Object;

            var result = CookieHelper.GetCookieValue(context, key);

            Assert.IsNull(result);
        }
        
    }
}