using Ericsson.Core.Services.Implementations;
using Ericsson.Core.Services.Interfaces.CdnSwitchers;
using Moq;

namespace Ericsson.Core.Tests.Services
{
    public class HostnameMappingReadServiceTests
    {
        [Test]
        public async Task GetAllMappingAsync_Should_Return_DataFromCache()
        {
            // mocking
            var mockCacheService = new Mock<IHostnameMappingCacheService>();
            mockCacheService.Setup(x => x.GetAllAsync()).Returns(Task.FromResult(new List<HostnameMappingReadModel>
            {
                new HostnameMappingReadModel
                {
                    Id = 2,
                    FromHost = "A2",
                    ToHost = "B2",
                },
                new HostnameMappingReadModel
                {
                    Id = 1,
                    FromHost = "A1",
                    ToHost = "B1",
                },
            }));

            var mockRepository = new Mock<IHostnameMappingReadRepository>();
            var service = new HostnameMappingReadService(mockRepository.Object, mockCacheService.Object);

            // executing
            List<HostnameMappingReadModel> actual = await service.GetAllMappingAsync();

            // asserting
            Assert.That(actual.Count, Is.EqualTo(2));
            Assert.That(actual[0].Id, Is.EqualTo(2));
        }

        [Test]
        public async Task GetAllMappingAsync_Should_Return_DataFromDbAndCacheIt()
        {
            // mocking
            var mockCacheService = new Mock<IHostnameMappingCacheService>();
            mockCacheService
                .Setup(x => x.GetAllAsync())
                .Returns(Task.FromResult((List<HostnameMappingReadModel>)null));

            var mockRepository = new Mock<IHostnameMappingReadRepository>();
            mockRepository.Setup(x => x.GetAllMappingAsync()).Returns(Task.FromResult(new List<HostnameMappingReadModel>
            {
                new HostnameMappingReadModel
                {
                    Id = 3,
                    FromHost = "A3",
                    ToHost = "B3",
                },
            }));
            var service = new HostnameMappingReadService(mockRepository.Object, mockCacheService.Object);

            // executing
            List<HostnameMappingReadModel> actual = await service.GetAllMappingAsync();

            // asserting
            Assert.That(actual.Count, Is.EqualTo(1));
            Assert.That(actual[0].Id, Is.EqualTo(3));
            mockCacheService.Verify(x => x.SetAsync(It.IsAny<List<HostnameMappingReadModel>>()), Times.Once());
        }

        [TestCase("www.ericsson.com", "www.ericsson.com")]
        [TestCase("www.notfound.com", null)]
        [Test]
        public async Task GetMappingAsync_Should_Return_CorrectDataOrNull(string inputFromHost, string actualFromHost)
        {
            // mocking
            var mockCacheService = new Mock<IHostnameMappingCacheService>();
            mockCacheService.Setup(x => x.GetAllAsync()).Returns(Task.FromResult(new List<HostnameMappingReadModel>
            {
                new HostnameMappingReadModel
                {
                    Id = 1,
                    FromHost = "A1",
                    ToHost = "B1",
                },
                new HostnameMappingReadModel
                {
                    Id = 2,
                    FromHost = "www.ericsson.com",
                    ToHost = "whatever",
                },
            }));

            var mockRepository = new Mock<IHostnameMappingReadRepository>();
            var service = new HostnameMappingReadService(mockRepository.Object, mockCacheService.Object);

            // executing
            HostnameMappingReadModel actual = await service.GetMappingAsync(inputFromHost);

            // asserting
            if (actualFromHost == null)
            {
                Assert.That(actual, Is.Null);
            }
            else
            {
                Assert.That(actual.FromHost, Is.EqualTo(actualFromHost));
            }
        }
    }
}
