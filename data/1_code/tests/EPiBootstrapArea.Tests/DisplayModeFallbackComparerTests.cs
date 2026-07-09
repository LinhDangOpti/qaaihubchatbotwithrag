using NUnit.Framework;

namespace EPiBootstrapArea.Tests;

[TestFixture]
public class DisplayModeFallbackComparerTests
{
    private DisplayModeFallbackComparer _comparer;

    [SetUp]
    public void SetUp()
    {
        _comparer = new DisplayModeFallbackComparer();
    }

    [Test]
    public void Equals_ShouldReturnTrue_WhenAllPropertiesAreEqual()
    {
        // Arrange
        var fallback1 = new DisplayModeFallback
        {
            LargeScreenWidth = 12,
            MediumScreenWidth = 6,
            SmallScreenWidth = 4,
            ExtraSmallScreenWidth = 2,
            Tag = "test"
        };

        var fallback2 = new DisplayModeFallback
        {
            LargeScreenWidth = 12,
            MediumScreenWidth = 6,
            SmallScreenWidth = 4,
            ExtraSmallScreenWidth = 2,
            Tag = "test"
        };

        // Act & Assert
        Assert.That(_comparer.Equals(fallback1, fallback2), Is.True);
    }

    [Test]
    public void Equals_ShouldReturnFalse_WhenAnyPropertyDiffers()
    {
        var fallback1 = new DisplayModeFallback
        {
            LargeScreenWidth = 12,
            MediumScreenWidth = 6,
            SmallScreenWidth = 4,
            ExtraSmallScreenWidth = 2,
            Tag = "test"
        };

        var fallback2 = new DisplayModeFallback
        {
            LargeScreenWidth = 11, // different
            MediumScreenWidth = 6,
            SmallScreenWidth = 4,
            ExtraSmallScreenWidth = 2,
            Tag = "test"
        };

        Assert.That(_comparer.Equals(fallback1, fallback2), Is.False);
    }

    [Test]
    public void GetHashCode_ShouldReturnSameHashCode_WhenObjectsAreEqual()
    {
        var fallback1 = new DisplayModeFallback
        {
            LargeScreenWidth = 12,
            MediumScreenWidth = 6,
            SmallScreenWidth = 4,
            ExtraSmallScreenWidth = 2,
            Tag = "test"
        };

        var fallback2 = new DisplayModeFallback
        {
            LargeScreenWidth = 12,
            MediumScreenWidth = 6,
            SmallScreenWidth = 4,
            ExtraSmallScreenWidth = 2,
            Tag = "test"
        };

        Assert.That(_comparer.GetHashCode(fallback1), Is.EqualTo(_comparer.GetHashCode(fallback2)));
    }

    [Test]
    public void GetHashCode_ShouldThrowArgumentNullException_WhenObjectIsNull()
    {
        Assert.Throws<ArgumentNullException>(() => _comparer.GetHashCode(null));
    }
}