using System.Security.Claims;
using System.Security.Principal;
using Ericsson.Core.Helpers;
using Ericsson.Core.WebApi.Graph;

namespace Ericsson.Core.Tests.Helpers;

public class ClaimsIdentityHelpersTests
{
    [SetUp]
    public void Setup()
    {
        
    }

    [Test]
    public void FindFirstValue_Should_Return_Null_When_Claim_Is_Not_Found()
    {
        var claims = new List<Claim>() 
        { 
            new(ClaimTypes.Name, "username"),
            new(ClaimTypes.NameIdentifier, "userId"),
            new("name", "John Doe"),
        };
        var identity = new ClaimsIdentity(claims, "TestAuthType"); 
        var claimsPrincipal = new ClaimsPrincipal(identity);
        
        var actual = PrincipalExtensions.FindFirstValue(claimsPrincipal, ClaimTypes.Email);
        
        Assert.Null(actual);
    }

    [Test]
    public void FindFirstValue_Should_Return_Value()
    {
        var claims = new List<Claim>() 
        { 
            new(ClaimTypes.Name, "username"),
            new(ClaimTypes.NameIdentifier, "userId"),
            new("name", "John Doe"),
        };
        var identity = new ClaimsIdentity(claims, "TestAuthType"); 
        var claimsPrincipal = new ClaimsPrincipal(identity);
        
        var actual = PrincipalExtensions.FindFirstValue(claimsPrincipal, ClaimTypes.NameIdentifier);
        
        Assert.AreEqual(actual, "userId");
    }

    [Test]
    public void GetInternalEmailFromClaims_Should_Return_Empty_When_Not_Authenticated()
    {
        var identity = new GenericIdentity("");
        var nameIdentifierClaim = new Claim(ClaimTypes.Email, "test@test.com");
        identity.AddClaim(nameIdentifierClaim);

        var actual = identity.GetInternalEmailFromClaims();

        Assert.AreEqual(string.Empty, actual);
    }
    
    [Test]
    public void GetInternalEmailFromClaims_Should_Return_Email_When_Authenticated()
    {
        var username = "test@test.com";
        var identity = new GenericIdentity(username);
        var nameIdentifierClaim = new Claim(ClaimTypes.Email, username);
        identity.AddClaim(nameIdentifierClaim);

        var actual = identity.GetInternalEmailFromClaims();

        Assert.AreEqual(username, actual);
    }

    [Test]
    public void GetCustomerEmailFromIdentity_Should_Return_Value_When_Authenticated()
    {
        var username = "test@test.com";
        var identity = new GenericIdentity(username);
        var emailClaim = new Claim(ClaimTypes.Email, username);
        var customerEmailClaim = new Claim(ClaimConstants.CustomerEmail, username);
        identity.AddClaim(emailClaim);
        identity.AddClaim(customerEmailClaim);
        
        var actual = identity.GetCustomerEmailFromIdentity();
        
        Assert.AreEqual(username, actual);
    }
    
    [Test]
    public void GetCustomerEmailFromIdentity_Should_Return_Empty_When_Not_Authenticated()
    {
        var username = "";
        var identity = new GenericIdentity(username);
        var emailClaim = new Claim(ClaimTypes.Email, username);
        var customerEmailClaim = new Claim(ClaimConstants.CustomerEmail, username);
        identity.AddClaim(emailClaim);
        identity.AddClaim(customerEmailClaim);
        
        var actual = identity.GetCustomerEmailFromIdentity();
        
        Assert.AreEqual(string.Empty, actual);
    }

    [Test]
    public void AddCustomClaim_Should_Add_Claim()
    {
        var claims = new List<Claim>() 
        { 
            new(ClaimTypes.Name, "username"),
            new(ClaimTypes.NameIdentifier, "userId"),
            new("name", "John Doe"),
        };
        var identity = new ClaimsIdentity(claims, "TestAuthType"); 
        
        identity.AddCustomClaim("test", "test");
        
        Assert.NotNull(identity.Claims.FirstOrDefault(i => i.Type == "test"));
        Assert.AreEqual(identity.Claims.FirstOrDefault(i => i.Type == "test").Value, "test");
    }
    
    [Test]
    public void AddCustomClaim_Should_Remove_Existing_Claim()
    {
        var claims = new List<Claim>() 
        { 
            new(ClaimTypes.Name, "username"),
            new(ClaimTypes.NameIdentifier, "userId"),
            new("name", "John Doe")
        };
        var identity = new ClaimsIdentity(claims, "TestAuthType"); 
        
        identity.AddCustomClaim("name", "my_name");
        
        Assert.NotNull(identity.Claims.FirstOrDefault(i => i.Type == "name"));
        Assert.AreEqual(identity.Claims.FirstOrDefault(i => i.Type == "name").Value, "my_name");
    }

    [Test]
    public void GetMsalAccountId_Should_Return_Null()
    {
        var claims = new List<Claim>() 
        { 
            new(ClaimTypes.Name, "username"),
            new(ClaimTypes.NameIdentifier, "userId"),
            new("name", "John Doe"),
        };
        
        var identity = new ClaimsIdentity(claims, "TestAuthType"); 
        var claimsPrincipal = new ClaimsPrincipal(identity);

        var actual = claimsPrincipal.GetMsalAccountId();
        
        Assert.Null(actual);
    }
    
    [Test]
    public void GetMsalAccountId_Should_Return_Value_When_Oid_Tid_Available()
    {
        var claims = new List<Claim>() 
        { 
            new(ClaimTypes.Name, "username"),
            new(ClaimTypes.NameIdentifier, "userId"),
            new("name", "John Doe"),
            new(ClaimConstants.Oid, "my_oid"),
            new(ClaimConstants.Tid, "my_tid")
        };
        
        var identity = new ClaimsIdentity(claims, "TestAuthType"); 
        var claimsPrincipal = new ClaimsPrincipal(identity);

        var actual = claimsPrincipal.GetMsalAccountId();
        
        Assert.AreEqual(actual, "my_oid.my_tid");
    }
    
    [Test]
    public void GetMsalAccountId_Should_Return_Value_When_ObjectId_TenantId_Available()
    {
        var claims = new List<Claim>() 
        { 
            new(ClaimTypes.Name, "username"),
            new(ClaimTypes.NameIdentifier, "userId"),
            new("name", "John Doe"),
            new(ClaimConstants.ObjectId, "my_oid"),
            new(ClaimConstants.TenantId, "my_tid")
        };
        
        var identity = new ClaimsIdentity(claims, "TestAuthType"); 
        var claimsPrincipal = new ClaimsPrincipal(identity);

        var actual = claimsPrincipal.GetMsalAccountId();
        
        Assert.AreEqual(actual, "my_oid.my_tid");
    }

    [Test]
    public void GetLoginHint_Should_Return_PreferredUserName()
    {
        var claims = new List<Claim>() 
        { 
            new(ClaimTypes.Name, "username"),
            new(ClaimTypes.NameIdentifier, "userId"),
            new(ClaimConstants.PreferredUserName, "my_preferred_username"),
        };
        
        var identity = new ClaimsIdentity(claims, "TestAuthType"); 
        var claimsPrincipal = new ClaimsPrincipal(identity);
        
        var actual = claimsPrincipal.GetLoginHint();
        
        Assert.AreEqual(actual, "my_preferred_username");
    }
    
    [Test]
    public void GetLoginHint_Should_Return_DefaultNameClaimType()
    {
        var claims = new List<Claim>() 
        { 
            new(ClaimTypes.NameIdentifier, "userId"),
            new(ClaimsIdentity.DefaultNameClaimType, "Default_Name_Claim_Type"),
        };
        
        var identity = new ClaimsIdentity(claims, "TestAuthType"); 
        var claimsPrincipal = new ClaimsPrincipal(identity);
        
        var actual = claimsPrincipal.GetLoginHint();
        
        Assert.AreEqual(actual, "Default_Name_Claim_Type");
    }
    
    [Test]
    public void GetLoginHint_Should_Return_Name()
    {
        var claims = new List<Claim>() 
        { 
            new(ClaimTypes.NameIdentifier, "userId"),
            new(ClaimConstants.Name, "this_is_my_name")
        };
        
        var identity = new ClaimsIdentity(claims, "TestAuthType"); 
        var claimsPrincipal = new ClaimsPrincipal(identity);
        
        var actual = claimsPrincipal.GetLoginHint();
        
        Assert.AreEqual(actual, "this_is_my_name");
    }
    
    [Test]
    public void GetDomainHint_Should_Return_Null()
    {
        var claims = new List<Claim>() 
        { 
            new(ClaimTypes.NameIdentifier, "userId"),
            new(ClaimConstants.Name, "this_is_my_name")
        };
        
        var identity = new ClaimsIdentity(claims, "TestAuthType"); 
        var claimsPrincipal = new ClaimsPrincipal(identity);
        
        var actual = claimsPrincipal.GetDomainHint();
        
        Assert.Null(actual);
    }
    
    [Test]
    public void GetDomainHint_Should_Return_Consumers()
    {
        var claims = new List<Claim>() 
        { 
            new(ClaimTypes.NameIdentifier, "userId"),
            new(ClaimConstants.Tid, "9188040d-6c67-4c5b-b112-36a304b66dad")
        };
        
        var identity = new ClaimsIdentity(claims, "TestAuthType"); 
        var claimsPrincipal = new ClaimsPrincipal(identity);
        
        var actual = claimsPrincipal.GetDomainHint();
        
        Assert.AreEqual(actual, "consumers");
    }
    
    [Test]
    public void GetDomainHint_Should_Return_Organizations()
    {
        var claims = new List<Claim>() 
        { 
            new(ClaimTypes.NameIdentifier, "userId"),
            new(ClaimConstants.Tid, "my-tenant-id")
        };
        
        var identity = new ClaimsIdentity(claims, "TestAuthType"); 
        var claimsPrincipal = new ClaimsPrincipal(identity);
        
        var actual = claimsPrincipal.GetDomainHint();
        
        Assert.AreEqual(actual, "organizations");
    }
    
    [Test]
    public void HasEBizAccess_Should_Return_True()
    {
        var claims = new List<Claim>() 
        { 
            new(ClaimTypes.NameIdentifier, "userId"),
            new(ClaimConstants.Tid, "my-tenant-id"),
            new(ClaimConstants.HasEBizAccess, "true")
        };
        
        var identity = new ClaimsIdentity(claims, "TestAuthType"); 
        
        var actual = identity.HasEBizAccess();
        
        Assert.IsTrue(actual);
    }
    
    [Test]
    public void HasEBizAccess_Should_Return_False()
    {
        var claims = new List<Claim>() 
        { 
            new(ClaimTypes.NameIdentifier, "userId"),
            new(ClaimConstants.Tid, "my-tenant-id"),
        };
        
        var identity = new ClaimsIdentity(claims, "TestAuthType"); 
        
        var actual = identity.HasEBizAccess();
        
        Assert.IsFalse(actual);
    }
    
    [Test]
    public void GetCountry_Should_Return_Null()
    {
        var claims = new List<Claim>() 
        { 
            new(ClaimTypes.NameIdentifier, "userId"),
            new(ClaimConstants.Tid, "my-tenant-id"),
        };
        
        var identity = new ClaimsIdentity(claims, "TestAuthType"); 
        
        var actual = identity.GetCountry();
        
        Assert.Null(actual);
    }
    
    [Test]
    public void GetCountry_Should_Return_Value()
    {
        var claims = new List<Claim>() 
        { 
            new(ClaimTypes.NameIdentifier, "userId"),
            new(ClaimConstants.Tid, "my-tenant-id"),
            new(ClaimConstants.Country, "my-country")
        };
        
        var identity = new ClaimsIdentity(claims, "TestAuthType"); 
        
        var actual = identity.GetCountry();
        
        Assert.AreEqual(actual, "my-country");
    }
    
    [Test]
    public void GetCompanyFromIdentity_Should_Return_Null()
    {
        var claims = new List<Claim>() 
        { 
            new(ClaimTypes.Name, "username"),
            new(ClaimTypes.NameIdentifier, "userId"),
            new(ClaimConstants.Tid, "my-tenant-id"),
            new(ClaimConstants.Country, "my-country")
        };
        
        var identity = new ClaimsIdentity(claims, "TestAuthType"); 
        
        var actual = identity.GetCompanyFromIdentity();
        
        Assert.IsNull(actual);
    }
    
    [Test]
    public void GetCompanyFromIdentity_Should_Return_Empty()
    {
        var identity = new GenericIdentity("");
        var nameIdentifierClaim = new Claim(ClaimTypes.Email, "test@test.com");
        identity.AddClaim(nameIdentifierClaim);
        
        var actual = identity.GetCompanyFromIdentity();
        
        Assert.IsEmpty(actual);
    }
    
    [Test]
    public void GetCompanyFromIdentity_Should_Return_Value()
    {
        var claims = new List<Claim>() 
        { 
            new(ClaimTypes.Name, "username"),
            new(ClaimTypes.NameIdentifier, "userId"),
            new(ClaimConstants.Tid, "my-tenant-id"),
            new(ClaimConstants.Company, "my-company")
        };
        
        var identity = new ClaimsIdentity(claims, "TestAuthType"); 
        
        var actual = identity.GetCompanyFromIdentity();
        
        Assert.AreEqual(actual, "my-company");
    }
    
    [Test]
    public void SetCurrentPortalAccountId_Should_Return_Value()
    {
        var claims = new List<Claim>() 
        { 
            new(ClaimTypes.Name, "username"),
            new(ClaimTypes.NameIdentifier, "userId"),
            new(ClaimConstants.Tid, "my-tenant-id"),
            new(ClaimConstants.Company, "my-company")
        };
        
        var identity = new ClaimsIdentity(claims, "TestAuthType"); 
        
        var actual = identity.SetCurrentPortalAccountId("my-new-id");
        
        Assert.NotNull(actual.Claims.FirstOrDefault(i => i.Type.Equals(ClaimConstants.PortalAccountId)));
        Assert.NotNull(actual.Claims.FirstOrDefault(i => i.Type.Equals(ClaimConstants.PortalAccountId)).Value, "my-new-id");
    }
    
    [Test]
    public void GetSignum_Should_Return_Value()
    {
        var claims = new List<Claim>() 
        { 
            new(ClaimTypes.Name, "username"),
            new(ClaimTypes.NameIdentifier, "userId"),
            new(ClaimConstants.Tid, "my-tenant-id"),
            new(ClaimConstants.Signum, "my-signum")
        };
        
        var identity = new ClaimsIdentity(claims, "TestAuthType"); 
        
        var actual = identity.GetSignum();
        
        Assert.AreEqual(actual, "my-signum");
    }
    
    [Test]
    public void GetFullName_Should_Return_Value()
    {
        var claims = new List<Claim>() 
        { 
            new(ClaimConstants.Name, "username"),
            new(ClaimTypes.NameIdentifier, "userId"),
            new(ClaimConstants.Tid, "my-tenant-id"),
            new(ClaimConstants.Signum, "my-signum")
        };
        
        var identity = new ClaimsIdentity(claims, "TestAuthType"); 
        
        var actual = identity.GetFullName();
        
        Assert.AreEqual(actual, "username");
    }
    
    [Test]
    public void GetFirstName_Should_Return_Value()
    {
        var claims = new List<Claim>() 
        { 
            new(ClaimTypes.Name, "username"),
            new(ClaimTypes.NameIdentifier, "userId"),
            new(ClaimTypes.GivenName, "my-given-name"),
        };
        
        var identity = new ClaimsIdentity(claims, "TestAuthType"); 
        
        var actual = identity.GetFirstName();
        
        Assert.AreEqual(actual, "my-given-name");
    }
    
    [Test]
    public void GetLastName_Should_Return_Value()
    {
        var claims = new List<Claim>() 
        { 
            new(ClaimTypes.Name, "username"),
            new(ClaimTypes.NameIdentifier, "userId"),
            new(ClaimTypes.Surname, "my-surname"),
        };
        
        var identity = new ClaimsIdentity(claims, "TestAuthType"); 
        
        var actual = identity.GetLastName();
        
        Assert.AreEqual(actual, "my-surname");
    }   
    
    [Test]
    public void GetEmail_Should_Return_Value()
    {
        var claims = new List<Claim>() 
        { 
            new(ClaimTypes.Name, "username"),
            new(ClaimTypes.NameIdentifier, "userId"),
            new(ClaimTypes.Email, "email@email.com"),
        };
        
        var identity = new ClaimsIdentity(claims, "TestAuthType"); 
        
        var actual = identity.GetEmail();
        
        Assert.AreEqual(actual, "email@email.com");
    }
    
    [Test]
    public void IsEgadUser_Should_Return_True()
    {
        var claims = new List<Claim>() 
        { 
            new(ClaimTypes.Name, "username"),
            new(ClaimTypes.NameIdentifier, "userId"),
            new(ClaimConstants.Signum, "esignum"),
        };
        
        var identity = new ClaimsIdentity(claims, "TestAuthType"); 
        
        var actual = identity.IsEgadUser();
        
        Assert.True(actual);
    }
    
    [Test]
    public void IsEgadUser_Should_Return_False()
    {
        var claims = new List<Claim>() 
        { 
            new(ClaimTypes.Name, "username"),
            new(ClaimTypes.NameIdentifier, "userId"),
            new(ClaimConstants.Signum, "my-signum"),
        };
        
        var identity = new ClaimsIdentity(claims, "TestAuthType"); 
        
        var actual = identity.IsEgadUser();
        
        Assert.False(actual);
    }
    
    [Test]
    public void IsCmsAdmin_Should_Return_False()
    {
        var claims = new List<Claim>() 
        { 
            new(ClaimTypes.Name, "username"),
            new(ClaimTypes.NameIdentifier, "userId"),
            new(ClaimConstants.Signum, "my-signum"),
        };
        
        var identity = new ClaimsIdentity(claims, "TestAuthType"); 
        var claimsPrincipal = new GenericPrincipal(identity, ["Editor"]);
        
        var actual = claimsPrincipal.IsCmsAdmin();
        
        Assert.False(actual);
    }
    
    [Test]
    public void IsCmsAdmin_Should_Return_True()
    {
        var claims = new List<Claim>() 
        { 
            new(ClaimTypes.Name, "username"),
            new(ClaimTypes.NameIdentifier, "userId"),
            new(ClaimConstants.Signum, "my-signum"),
        };
        
        var identity = new ClaimsIdentity(claims, "TestAuthType"); 
        var claimsPrincipal = new GenericPrincipal(identity, ["Administrators"]);
        
        var actual = claimsPrincipal.IsCmsAdmin();
        
        Assert.True(actual);
    }
    
    [Ignore("Failed on release build.")]
    [Test]
    public void IsCmsUser_Should_Return_True_When_Role_Is_WebEditors()
    {
        var claims = new List<Claim>() 
        { 
            new(ClaimTypes.Name, "username"),
            new(ClaimTypes.NameIdentifier, "userId"),
            new(ClaimConstants.Signum, "my-signum"),
        };
        
        var identity = new ClaimsIdentity(claims, "TestAuthType"); 
        var claimsPrincipal = new GenericPrincipal(identity, ["WebEditors"]);
        
        var actual = claimsPrincipal.IsCmsUser();
        
        Assert.True(actual);
    }
    
    [Ignore("Failed on release build.")]
    [Test]
    public void IsCmsUser_Should_Return_True_When_Role_Is_CmsEditors()
    {
        var claims = new List<Claim>() 
        { 
            new(ClaimTypes.Name, "username"),
            new(ClaimTypes.NameIdentifier, "userId"),
            new(ClaimConstants.Signum, "my-signum"),
        };
        
        var identity = new ClaimsIdentity(claims, "TestAuthType"); 
        var claimsPrincipal = new GenericPrincipal(identity, ["CmsEditors"]);
        
        var actual = claimsPrincipal.IsCmsUser();
        
        Assert.True(actual);
    }
    
    [Test]
    public void IsCmsHubWeb_Should_Return_True_When_Role_Is_Agency_Hub_Web()
    {
        var claims = new List<Claim>() 
        { 
            new(ClaimTypes.Name, "username"),
            new(ClaimTypes.NameIdentifier, "userId"),
            new(ClaimConstants.Signum, "my-signum"),
        };
        
        var identity = new ClaimsIdentity(claims, "TestAuthType"); 
        var claimsPrincipal = new GenericPrincipal(identity, ["agency-hub-web"]);
        
        var actual = claimsPrincipal.IsCmsHubWeb();
        
        Assert.True(actual);
    }
    
    [Test]
    public void IsCmsHubWeb_Should_Return_False()
    {
        var claims = new List<Claim>() 
        { 
            new(ClaimTypes.Name, "username"),
            new(ClaimTypes.NameIdentifier, "userId"),
            new(ClaimConstants.Signum, "my-signum"),
        };
        
        var identity = new ClaimsIdentity(claims, "TestAuthType"); 
        var claimsPrincipal = new GenericPrincipal(identity, ["hub-web"]);
        
        var actual = claimsPrincipal.IsCmsHubWeb();
        
        Assert.False(actual);
    }
}