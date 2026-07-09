using System.ComponentModel.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using EPiServer.Web;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Properties.BackgroundColor;
using FluentAssertions;

namespace Ericsson.Core.Tests.Blocks;

public class TileTeasersBlockTests : BaseTest
{
    [Test]
    public void BackgroundColorField_ShouldHaveCorrectDefaultValue()
    {
        //Arrange
        var block = new TileTeasersBlock();

        //Act
        block.SetDefaultValues(null);

        //Assert
        block.BackgroundColor.Should().Be("dark-grey");
    }

    [Test, TestCaseSource(nameof(BackgroundColorSelectionItems))]
    public void BackgroundColorField_ShouldHaveCorrectSelections(string uiHint, List<SelectItem> expectedItems)
    {
        // Act
        var propertyInfo = typeof(TileTeasersBlock).GetProperty(nameof(TileTeasersBlock.BackgroundColor));
        propertyInfo.Should().NotBeNull();

        var uiHintAttribute =
            propertyInfo!.GetCustomAttributes(typeof(UIHintAttribute), false)
                .Cast<UIHintAttribute>()
                .FirstOrDefault();
        uiHintAttribute.Should().NotBeNull();

        // Arrange
        uiHintAttribute!.UIHint.Should().Be(BackgroundColorEditorDescriptor.UIHint.BackgroundColor_DarkLight);

        var backgroundColorEditorDescriptor = new BackgroundColorEditorDescriptor();
        backgroundColorEditorDescriptor.ModifyMetadata(_extendedMetadata, new List<Attribute>());
        backgroundColorEditorDescriptor.SelectionFactoryType.Should().Be(typeof(BackgroundColorSelectionFactory));

        var backgroundSelectionFactory = new BackgroundColorSelectionFactory();
        _extendedMetadata.UIHint = uiHint;

        // Assert
        var selectionItems = backgroundSelectionFactory.GetSelections(_extendedMetadata).ToList();
        selectionItems.Should().BeEquivalentTo(expectedItems);
    }

    public static IEnumerable<TestCaseData> BackgroundColorSelectionItems
    {
        get
        {
            yield return new TestCaseData(
                BackgroundColorEditorDescriptor.UIHint.BackgroundColor_DarkLight,
                new List<SelectItem>
                {
                    new() { Value = "blue-bg", Text = "Blue" },
                    new() { Value = "dark-grey", Text = "Dark Gray" }
                }
            );

            yield return new TestCaseData(
                BackgroundColorEditorDescriptor.UIHint.BackgroundColor,
                new List<SelectItem>
                {
                    new() { Value = "", Text = "No color" },
                    new() { Value = "dark-grey", Text = "Dark Gray" }
                }
            );
        }
    }
}