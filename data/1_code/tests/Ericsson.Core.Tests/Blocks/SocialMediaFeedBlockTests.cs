using EPiServer.ServiceLocation;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Dds.SocialMedia;
using Ericsson.Core.Models.Properties.SocialMediaSelectors;
using Ericsson.Core.Services.Interfaces.Dds;
using FluentAssertions;
using Moq;

namespace Ericsson.Core.Tests.Blocks;

public class SocialMediaFeedBlockTests : BaseTest
{
    [Test]
    public void TwitterAccountField_ShouldHaveCorrectCheckboxItems()
    {
        // Init Dds service to prepare DI for baseDdsService
        InitDdsService();
        
        // mock data
        var expectedItems = new List<SelectItem>()
        {
            new()
            {
                Text = "Ericsson",
                Value = "Ericsson|abc|abc|abc|abc|600"
            },
            new()
            {
                Text = "EricssonIoT", 
                Value = "EricssonIoT|abc|abc|abc|abc|600"
            },
        }; 
        
        //Act
        var propertyInfo = typeof(SocialMediaFeedsBlock).GetProperty(nameof(SocialMediaFeedsBlock.TwitterAccountName));
        propertyInfo.Should().NotBeNull();

        // Arrange
        var selectOneAttribute =
            propertyInfo!.GetCustomAttributes(typeof(SelectManyAttribute), false).FirstOrDefault() as SelectManyAttribute;
        selectOneAttribute.Should().NotBeNull();
        selectOneAttribute!.SelectionFactoryType.Should().Be(typeof(TwitterSelectionFactoryNew));

        var selectionFactory =
            Activator.CreateInstance(selectOneAttribute.SelectionFactoryType) as ISelectionFactory;
        var selections = selectionFactory?.GetSelections(_extendedMetadata).ToList();

        // Assert
        selections.Should().BeEquivalentTo(expectedItems);
    }
    
    private void InitDdsService()
    {
        var expectedItems = new List<TwitterConfig>()
        {
            new()
            {
                ScreenName = "Ericsson", ConsumerKey = "abc",
                ConsumerSecret = "abc",
                AccessToken = "abc",
                AccessTokenSecret = "abc", 
                TwitterCacheTimeOutInSec = "600"
            },
            new()
            {
                ScreenName = "EricssonIoT", ConsumerKey = "abc",
                ConsumerSecret = "abc",
                AccessToken = "abc",
                AccessTokenSecret = "abc", 
                TwitterCacheTimeOutInSec = "600"
            },
        }; 
        
        // as serviceProvide is global access so when running test concurrently
        // it might be overriden and lead to unexpected issue
        _mockServiceProvider = new Mock<IServiceProvider>();
        var mockService = new Mock<IBaseDdsService<TwitterConfig>>();
        mockService.Setup(m => m.ListAll()).Returns(expectedItems);
        _mockServiceProvider.Setup(x => x.GetService(typeof(IBaseDdsService<TwitterConfig>))).Returns(mockService.Object);
        
        ServiceLocator.SetServiceProvider(_mockServiceProvider.Object);
    }
}