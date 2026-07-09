using System.Reflection;

namespace Ericsson.Website.Tests;

public class ProjectReferenceTests
{
    /// <summary>
    /// Make sure that Ericsson.Website does not reference Ericsson.Tools.PortfolioFaker
    /// This is to avoid fake data models being used in production code.
    /// </summary>
    [Test]
    public void EricssonWebsite_ShouldNotReference_EricssonToolsPortfolioFaker()
    {
        // Arrange
        var testAssembly = AppDomain.CurrentDomain.GetAssemblies()
            .FirstOrDefault(a => a.GetName().Name == "Ericsson.Website.Tests");
        
        // Act
        var ericssonWebsiteAssemblyName = testAssembly?.GetReferencedAssemblies()
            .FirstOrDefault(a => a.Name == "Ericsson.Website");
        
        var ericssonWebsiteAssembly = Assembly.Load(ericssonWebsiteAssemblyName);
        
        var isReferencedToPortfolioFaker = ericssonWebsiteAssembly.GetReferencedAssemblies()
            .Any(a => a.Name == "Ericsson.Tools.PortfolioFaker");
        
        // Assert
        Assert.False(isReferencedToPortfolioFaker, "Ericsson.Website does not reference Ericsson.Tools.PortfolioFaker");
    }   
}