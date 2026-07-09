using EPiServer.Web;
using Ericsson.Core.Exceptions;
using Ericsson.Core.Helpers;
using Moq;

namespace Ericsson.Core.Tests.Helpers
{
    public class ISiteDefinitionRepositoryExtensionsTests
    {
        private Mock<ISiteDefinitionRepository> _mockSiteDefinitionRepository;

        [SetUp]
        public void SetUp()
        {
            _mockSiteDefinitionRepository = new Mock<ISiteDefinitionRepository>();
        }

        [Test]
        public void GetGlobalSiteDefinition_Should_Return_GlobalSite_When_Found()
        {
            // Arrange
            var globalSite = new SiteDefinition { Name = ISiteDefinitionRepositoryExtensions.GLOBAL_SITE_NAME };
            _mockSiteDefinitionRepository.Setup(repo => repo.List())
                .Returns(new List<SiteDefinition> { globalSite });

            // Act
            var result = _mockSiteDefinitionRepository.Object.GetGlobalSiteDefinition();

            // Assert
            Assert.That(result, Is.EqualTo(globalSite));
        }

        [Test]
        public void GetGlobalSiteDefinition_Should_Throw_NotFoundException_When_GlobalSite_Not_Found()
        {
            // Arrange
            _mockSiteDefinitionRepository.Setup(repo => repo.List())
                .Returns(new List<SiteDefinition>());

            // Act & Assert
            var ex = Assert.Throws<NotFoundException>(() => _mockSiteDefinitionRepository.Object.GetGlobalSiteDefinition());
            Assert.That(ex.Message, Is.EqualTo($"Unable to find '{ISiteDefinitionRepositoryExtensions.GLOBAL_SITE_NAME}' site."));
        }
    }
}