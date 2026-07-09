using Ericsson.Core.Services.Implementations;
using Ericsson.Core.Services.Interfaces.CdnSwitchers;
using Ericsson.Core.Tests.Helpers;
using Moq;

namespace Ericsson.Core.Tests.Services
{
    public class HostnameMappingWriteServiceTests
    {
        [Test]
        public async Task AddAsync_Should_Call_SaveChangesAndPurgeCache()
        {
            // mocking
            var mockCacheService = new Mock<IHostnameMappingCacheService>();
            var mockWriteRepository = new Mock<IHostnameMappingWriteRepository>();
            var service = new HostnameMappingWriteService(AutoMapperHelper.CreateMapperAndVerifyConfiguration(), mockWriteRepository.Object, mockCacheService.Object);

            // executing
            int actual = await service.AddAsync(new HostnameMappingAddInput());

            // asserting
            mockCacheService.Verify(x => x.PurgeAsync(), Times.Once());
            mockWriteRepository.Verify(x => x.SaveChangesAsync(), Times.Once());
        }

        [Test]
        public async Task DeleteAsync_Should_Call_SaveChangesAndPurgeCache()
        {
            // mocking
            var mockCacheService = new Mock<IHostnameMappingCacheService>();
            var mockWriteRepository = new Mock<IHostnameMappingWriteRepository>();
            var service = new HostnameMappingWriteService(AutoMapperHelper.CreateMapperAndVerifyConfiguration(), mockWriteRepository.Object, mockCacheService.Object);

            // executing
            var actual = await service.DeleteAsync(It.IsAny<int>());

            // asserting
            mockCacheService.Verify(x => x.PurgeAsync(), Times.Once());
            mockWriteRepository.Verify(x => x.SaveChangesAsync(), Times.Once());
        }

        [Test]
        public async Task UpdateAsync_Should_Call_SaveChangesAndPurgeCache()
        {
            // mocking
            var mockCacheService = new Mock<IHostnameMappingCacheService>();
            var mockWriteRepository = new Mock<IHostnameMappingWriteRepository>();
            var service = new HostnameMappingWriteService(AutoMapperHelper.CreateMapperAndVerifyConfiguration(), mockWriteRepository.Object, mockCacheService.Object);

            // executing
            var actual = await service.UpdateAsync(new HostnameMappingUpdateInput());

            // asserting
            mockCacheService.Verify(x => x.PurgeAsync(), Times.Once());
            mockWriteRepository.Verify(x => x.SaveChangesAsync(), Times.Once());
        }
    }
}
