using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Properties.MarketoBlock;
using Ericsson.Core.Services.Interfaces.Configuration;
using FluentAssertions;
using Moq;

namespace Ericsson.Core.Tests.Blocks;

public class MarketoBlockTests : BaseTest
{
    [Test, TestCaseSource(nameof(MockMarketoSettings))]
    public void MarketoInstanceField_ShouldHaveCorrectSelectionItems(List<MarketoSettingsBlock> marketoSettings)
    {
        //Act
        var propertyInfo = typeof(MarketoBlock).GetProperty(nameof(MarketoBlock.MarketoSettings));
        propertyInfo.Should().NotBeNull();

        // Arrange
        var selectOneAttribute =
            propertyInfo!.GetCustomAttributes(typeof(SelectOneAttribute), false).FirstOrDefault() as SelectOneAttribute;
        selectOneAttribute.Should().NotBeNull();
        selectOneAttribute!.SelectionFactoryType.Should().Be(typeof(MarketoSettingsSelectionFactory));

        var mockSettingRepository = new Mock<ISettingRepository>();
        var expectedItems = marketoSettings.Select(i => new SelectItem { Text = i.Name, Value = i.Name });
        mockSettingRepository.Setup(repo => repo.SiteSettings.MarketoSettings).Returns(marketoSettings);

        var selectionFactory = new MarketoSettingsSelectionFactory(mockSettingRepository.Object);
        var selectItems = selectionFactory.GetSelections(_extendedMetadata).ToList();

        // Assert
        selectItems.Should().BeEquivalentTo(expectedItems);
    }

    public static IEnumerable<TestCaseData> MockMarketoSettings
    {
        get
        {
            yield return new TestCaseData(new List<MarketoSettingsBlock>()
            {
                new()
                {
                    Name = "Test 1", MarketoScript = "//foryou.ericsson.com/js/form2/js/forms2.min.js",
                    MarketoCode = "891-BLC-619"
                },
                new()
                {
                    Name = "Test 2", MarketoScript = "//foryou.ericsson.com/js/form2/js/forms2.min.js",
                    MarketoCode = "999-AHZ-413"
                }
            });

            yield return new TestCaseData(new List<MarketoSettingsBlock>(0));
        }
    }
}