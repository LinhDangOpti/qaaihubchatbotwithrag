namespace Ericsson.Application.Contracts.User;
using EPiServer.Core;
using EPiServer.Security;

public interface IUserService
{
    bool IsUserInRoles(string[] roles);
    bool HasAccessRight(IContent content, AccessLevel accessLevel, bool isCopyEvent);
    bool IsCmsUser();

}