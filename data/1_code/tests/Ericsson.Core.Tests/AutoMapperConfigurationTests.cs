namespace Ericsson.Core.Tests
{
    public class AutoMapperConfigurationTests
    {
        [Test]
        public void Configuration_Should_Be_Valid()
        {
            AutoMapperHelper.CreateMapperAndVerifyConfiguration();
        }
    }
}
