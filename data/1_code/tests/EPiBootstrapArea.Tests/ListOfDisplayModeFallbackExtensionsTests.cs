using NUnit.Framework;

namespace EPiBootstrapArea.Tests
{
    public class SampleFallback : DisplayModeFallback;

    [TestFixture]
    public class ListOfDisplayModeFallbackExtensionsTests
    {
        [Test]
        public void Add_ShouldAddInstanceOfTToList()
        {
            // Arrange
            var list = new List<DisplayModeFallback>();

            // Act
            var result = list.Add<SampleFallback>();

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result[0], Is.TypeOf<SampleFallback>());
        }

        [Test]
        public void Add_ShouldReturnSameListReference()
        {
            // Arrange
            var list = new List<DisplayModeFallback>();

            // Act
            var result = list.Add<SampleFallback>();

            // Assert
            Assert.That(result, Is.SameAs(list));
        }
    }
}