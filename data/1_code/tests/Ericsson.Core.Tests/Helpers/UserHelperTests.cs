using Moq;
using System.Security.Claims;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.Security;
using Ericsson.Application.Contracts.User;
using Microsoft.AspNetCore.Http;

namespace Ericsson.Core.Tests.Helpers;

[TestFixture]
public class UserHelperTests : BaseTest
{
    private IUserService _userHelper;

    /// <summary>
    /// Setup method to initialize services before each test.
    /// </summary>
    [SetUp]
    public void SetUp()
    {
        // Create UserService instance once for all tests
        _userHelper = new Application.User.UserService(
            _mockHttpContextAccessor.Object,
            _mockContentTypeRepository.Object);
    }

    [Test]
    public void CurrentUserInRoles_ShouldReturnTrue_WhenUserInRoles()
    {
        var user = CreateUserWithRoles("Administrators", "WebEditors");
        _mockHttpContextAccessor.Setup(x => x.HttpContext)
            .Returns(new DefaultHttpContext { User = user });

        var result = _userHelper.IsUserInRoles(["Administrators", "WebEditors"]);

        Assert.That(result, Is.True);
    }

    [Test]
    public void CurrentUserInRoles_ShouldReturnFalse_WhenUserNotInRoles()
    {
        var user = CreateUserWithRoles("User");
        _mockHttpContextAccessor.Setup(x => x.HttpContext)
            .Returns(new DefaultHttpContext { User = user });

        var result = _userHelper.IsUserInRoles(["Administrators", "WebEditors"]);

        Assert.That(result, Is.False);
    }

    [Test]
    public void CurrentUserHasAccessRight_ShouldReturnTrue_WhenUserIsNull()
    {
        // Mock user as null
        _mockHttpContextAccessor.Setup(x => x.HttpContext).Returns((HttpContext)null);

        var content = new Mock<IContent>();
        content.Setup(c => c.ContentTypeID).Returns(1);

        // Mock IContentTypeRepository to return mock ContentType with ACL
        _mockContentTypeRepository.Setup(x => x.Load(It.IsAny<int>()))
            .Returns(new ContentType { ACL = new AccessControlList() });

        var result = _userHelper.HasAccessRight(content.Object, AccessLevel.Read, false);

        Assert.That(result, Is.True);
    }

    [Test]
    public void IsCmsUser_ShouldReturnTrue_WhenUserInCmsRole()
    {
        var user = CreateUserWithRoles("CmsAdmins");
        _mockHttpContextAccessor.Setup(x => x.HttpContext)
            .Returns(new DefaultHttpContext { User = user });

        var result = _userHelper.IsCmsUser();

        Assert.That(result, Is.True);
    }

    private ClaimsPrincipal CreateUserWithRoles(params string[] roles)
    {
        var claims = roles.Select(role => new Claim(ClaimTypes.Role, role));
        var identity = new ClaimsIdentity(claims, "TestAuth");
        return new ClaimsPrincipal(identity);
    }
}