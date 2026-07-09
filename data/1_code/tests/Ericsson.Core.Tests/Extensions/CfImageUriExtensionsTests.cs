using Ericsson.Core.Services.Interfaces.CdnImageResizers;

namespace Ericsson.Core.Tests.Extensions
{
    public class CfImageUriExtensionsTests
    {
        [Test]
        public void ToCfImageUriHashSet_Should_Eliminate_Duplicate_Value()
        {
            List<Uri> input = new()
            {
                new Uri("https://www.ericsson.com/"),
                new Uri("https://www.ericsson.com/"),
                new Uri("https://ewstest.ericsson.com/"),
            };
            int actual = input.ToCfUriHashSet().Count;
            int expected = 2;
            Assert.That(actual, Is.EqualTo(expected));
        }
    }
}
