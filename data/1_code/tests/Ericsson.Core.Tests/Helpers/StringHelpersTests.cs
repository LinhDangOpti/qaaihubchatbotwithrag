using Ericsson.Core.Helpers;
using HtmlAgilityPack;

namespace Ericsson.Core.Tests.Helpers
{
    public class StringHelpersTests
    {
        private readonly HtmlDocument _doc;

        public StringHelpersTests()
        {
            _doc ??= new HtmlDocument();
        }

        [Test]
        public void RemoveSpecialCharacters_Should_Allow_Vietnamese_Letters()
        {
            string input = "tất #@@cẢ$%  * %!@# .- đề_u ổn";
            string actual = input.ToHeadingId();
            string expect = "tấtcảđề_uổn";
            Assert.That(actual, Is.EqualTo(expect));
        }

        [Test]
        public void RemoveSpecialCharacters_Should_Allow_Arabic_Letters()
        {
            string input = "كن @  لا بد  .- أن # أوضح";
            string actual = input.ToHeadingId();
            string expect = "كنلابدأنأوضح";
            Assert.That(actual, Is.EqualTo(expect));
        }
    }
}