using Ericsson.Core.Models.Entities;
using Ericsson.Core.Services.Interfaces.CdnSwitchers;
using Ericsson.Infrastructure.Data;
using Ericsson.Infrastructure.Repository.HostnameMappings;
using Microsoft.EntityFrameworkCore;
using MockQueryable.Moq;
using Moq;

namespace Ericsson.Infrastructure.Tests
{
    public class HostnameMappingReadRepositoryTests
    {
        [Test]
        public async Task GetAllMappingAsync_Should_Return_DataFromDb()
        {
            // mocking
            var mockDbContext = new Mock<EriDbContext>(new DbContextOptions<EriDbContext>());
            mockDbContext.Setup(x => x.HostnameMappings).Returns(new List<HostnameMapping>
            {
                new HostnameMapping
                {
                    Id = 3,
                    FromHost = "A3",
                    ToHost = "B3",
                }
            }.AsQueryable().BuildMockDbSet().Object);

            var repository = new HostnameMappingReadRepository(mockDbContext.Object, AutoMapperHelper.CreateMapperAndVerifyConfiguration());

            // executing
            List<HostnameMappingReadModel> actual = await repository.GetAllMappingAsync();

            // asserting
            Assert.That(actual.Count, Is.EqualTo(1));
            Assert.That(actual[0].Id, Is.EqualTo(3));
        }
    }
}