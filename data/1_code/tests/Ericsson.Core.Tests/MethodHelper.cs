using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Models.Pages.Abstractions;
using FluentAssertions;
using Microsoft.Graph;

namespace Ericsson.Core.Tests;

public class MethodHelper
{
    public static void VerifySelectionItems(Type contentType, string property, Type selectionFactoryType,
        ExtendedMetadata extendedMetadata, IEnumerable<SelectItem> expectedItems)
    {
        //Act
        var propertyInfo = contentType.GetProperty(property);
        propertyInfo.Should().NotBeNull();

        // Arrange
        var selectOneAttribute =
            propertyInfo!.GetCustomAttributes(typeof(SelectOneAttribute), false).FirstOrDefault() as SelectOneAttribute;
        selectOneAttribute.Should().NotBeNull();
        selectOneAttribute!.SelectionFactoryType.Should().Be(selectionFactoryType);

        var selectionFactory =
            Activator.CreateInstance(selectOneAttribute.SelectionFactoryType) as ISelectionFactory;
        var selections = selectionFactory?.GetSelections(extendedMetadata).ToList();

        // Assert
        selections.Should().BeEquivalentTo(expectedItems);
    }

    public static IEnumerable<SelectItem> GetSearchEngineVisibilitySelectItems()
    {
        return new List<SelectItem>
        {
            new() { Text = Global.RobotConfiguration.IndexFollow, Value = Global.RobotConfiguration.IndexFollow },
            new()
            {
                Text = Global.RobotConfiguration.NoindexNofollow, Value = Global.RobotConfiguration.NoindexNofollow
            },
            new() { Text = Global.RobotConfiguration.IndexNofollow, Value = Global.RobotConfiguration.IndexNofollow },
            new() { Text = Global.RobotConfiguration.NoindexFollow, Value = Global.RobotConfiguration.NoindexFollow }
        };
    }
    
    public static IEnumerable<SelectItem> GetColorThemeSelectItems()
    {
        var color = new List<SelectItem>
        {
            new() {Value = "blue", Text = "Blue"},
            new() {Value = "green4", Text = "Green"},
            new() {Value = "purple4", Text = "Purple"},
            new() {Value = "yellow", Text = "Yellow"},
            new() {Value = "orange4", Text = "Orange"},
            new() {Value = "red4", Text = "Red"},
        };

        return color.OrderBy(i => i.Text).ToList();
    }

    public static T CreatePageInstanceWithMockedProperty<T>() where T: SitePageData, new()
    {
        var pageInstance = new T();
        var contentType = new PageType();
        var pageData = (IContent)pageInstance;

        // Explicitly create and set the property using PropertyDataCollection
        pageData.Property.Add("PageVisibleInMenu", new PropertyBoolean { Value = true });

        // Act
        pageInstance.SetDefaultValues(contentType);

        return pageInstance;
    }
}