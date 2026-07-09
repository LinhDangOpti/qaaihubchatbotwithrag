using EPiServer.Validation;
using Ericsson.Core.Business.Validations;
using Ericsson.Core.Models.Pages;
using Moq;

namespace Ericsson.Core.Tests.Pages
{
    internal class SiteSettingsPageValidationTests : BaseTest
    {
        [Test]
        public void When_EnableChatbot_Is_False_And_ChatBotUrl_Is_Empty_Then_Validation_Passes()
        {
            var mock = new Mock<SiteSettingsPage>();
            mock.Setup(page => page.Property).Returns(new EPiServer.Core.PropertyDataCollection());
            mock.Setup(page => page.EnableChatbot).Returns(false);
            mock.Setup(page => page.ChatBotUrl).Returns(string.Empty);

            var validator = new SiteSettingsPageValidation();
            IEnumerable<ValidationError> actual = validator.Validate(mock.Object);

            // asserts
            Assert.That(!actual.Any(error => error.PropertyName == nameof(mock.Object.ChatBotUrl)), Is.True);
        }

        [Test]
        public void When_EnableChatbot_Is_True_And_ChatBotUrl_Is_Empty_Then_Validation_Fails()
        {
            var mock = new Mock<SiteSettingsPage>();
            mock.Setup(page => page.Property).Returns(new EPiServer.Core.PropertyDataCollection());
            mock.Setup(page => page.EnableChatbot).Returns(true);
            mock.Setup(page => page.ChatBotUrl).Returns(string.Empty);

            var validator = new SiteSettingsPageValidation();
            IEnumerable<ValidationError> actual = validator.Validate(mock.Object);

            // asserts
            Assert.That(actual.Any(error => error.PropertyName == nameof(mock.Object.ChatBotUrl)), Is.True);
        }

        [Test]
        public void When_EnableChatbot_Is_True_And_ChatBotUrl_Is_NotEmpty_Then_Validation_Passes()
        {
            var mock = new Mock<SiteSettingsPage>();
            mock.Setup(page => page.Property).Returns(new EPiServer.Core.PropertyDataCollection());
            mock.Setup(page => page.EnableChatbot).Returns(true);
            mock.Setup(page => page.ChatBotUrl).Returns("https://google.com");

            var validator = new SiteSettingsPageValidation();
            IEnumerable<ValidationError> actual = validator.Validate(mock.Object);

            // asserts
            Assert.That(!actual.Any(error => error.PropertyName == nameof(mock.Object.ChatBotUrl)), Is.True);
        }

        [Test]
        public void When_EnableChatBotForAnonymousUser_Is_False_And_ChatBotForAnonymousUserUrl_Is_Empty_Then_Validation_Passes()
        {
            var mock = new Mock<SiteSettingsPage>();
            mock.Setup(page => page.Property).Returns(new EPiServer.Core.PropertyDataCollection());
            mock.Setup(page => page.EnableChatBotForAnonymousUser).Returns(false);
            mock.Setup(page => page.ChatBotForAnonymousUserUrl).Returns(string.Empty);

            var validator = new SiteSettingsPageValidation();
            IEnumerable<ValidationError> actual = validator.Validate(mock.Object);

            // asserts
            Assert.That(!actual.Any(error => error.PropertyName == nameof(mock.Object.ChatBotUrl)), Is.True);
        }

        [Test]
        public void When_EnableChatBotForAnonymousUser_Is_True_And_ChatBotForAnonymousUserUrl_Is_Empty_Then_Validation_Fails()
        {
            var mock = new Mock<SiteSettingsPage>();
            mock.Setup(page => page.Property).Returns(new EPiServer.Core.PropertyDataCollection());
            mock.Setup(page => page.EnableChatbot).Returns(true);
            mock.Setup(page => page.ChatBotForAnonymousUserUrl).Returns(string.Empty);

            var validator = new SiteSettingsPageValidation();
            IEnumerable<ValidationError> actual = validator.Validate(mock.Object);

            // asserts
            Assert.That(actual.Any(error => error.PropertyName == nameof(mock.Object.ChatBotUrl)), Is.True);
        }

        [Test]
        public void When_EnableChatBotForAnonymousUser_Is_True_And_ChatBotForAnonymousUserUrl_Is_NotEmpty_Then_Validation_Passes()
        {
            var mock = new Mock<SiteSettingsPage>();
            mock.Setup(page => page.Property).Returns(new EPiServer.Core.PropertyDataCollection());
            mock.Setup(page => page.EnableChatbot).Returns(true);
            mock.Setup(page => page.ChatBotForAnonymousUserUrl).Returns("https://google.com");

            var validator = new SiteSettingsPageValidation();
            IEnumerable<ValidationError> actual = validator.Validate(mock.Object);

            // asserts
            Assert.That(!actual.Any(error => error.PropertyName == nameof(mock.Object.ChatBotForAnonymousUserUrl)), Is.True);
        }
    }
}
