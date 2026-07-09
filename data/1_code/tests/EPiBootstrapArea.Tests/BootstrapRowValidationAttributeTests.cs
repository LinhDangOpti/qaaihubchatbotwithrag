using NUnit.Framework;
using System.Reflection;

namespace EPiBootstrapArea.Tests
{
    [TestFixture]
    public class BootstrapRowValidationAttributeTests
    {
        [SetUp]
        public void SetUp()
        {
            var fallbackList = new List<DisplayModeFallback>
            {
                new DisplayModeFallback { Tag = "wide-4", LargeScreenWidth = 4 },
                new DisplayModeFallback { Tag = "wide-6", LargeScreenWidth = 6 },
                new DisplayModeFallback { Tag = "wide-12", LargeScreenWidth = 12 }
            };

            typeof(BootstrapAwareContentAreaRenderer)
                .GetField("_fallbacks", BindingFlags.Static | BindingFlags.NonPublic)
                .SetValue(null, fallbackList);
        }

        [Test]
        public void GetDisplayOptionTag_ShouldReturnCorrectWidth()
        {
            var width = BootstrapRowValidationAttribute.GetDisplayOptionTag("wide-6");
            Assert.That(width, Is.EqualTo(6));
        }

        [Test]
        public void GetDisplayOptionTag_ShouldReturn12_WhenTagNotFound()
        {
            var width = BootstrapRowValidationAttribute.GetDisplayOptionTag("unknown-tag");
            Assert.That(width, Is.EqualTo(12)); // 
        }
    }
}