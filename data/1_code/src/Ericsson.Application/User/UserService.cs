using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.Security;
using Ericsson.Application.Contracts.User;
using Ericsson.Core;
using Microsoft.AspNetCore.Http;

namespace Ericsson.Application.User;

public class UserService : IUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IContentTypeRepository _contentTypeRepository;

    public UserService(IHttpContextAccessor httpContextAccessor, IContentTypeRepository contentTypeRepository)
    {
        _httpContextAccessor = httpContextAccessor;
        _contentTypeRepository = contentTypeRepository;
    }

    public bool IsUserInRoles(string[] roles)
    {
        var currentUser = _httpContextAccessor?.HttpContext?.User;
        if (currentUser == null || roles.Length == 0)
        {
            return false;
        }

        return roles.Any(r => currentUser.IsInRole(r));
    }

    public bool HasAccessRight(IContent content, AccessLevel accessLevel, bool isCopyEvent)
    {
        var contentType = _contentTypeRepository.Load(content.ContentTypeID);

        var currentUser = _httpContextAccessor?.HttpContext?.User;

        /* In case current user is null, that means content is publishing by scheduled job,
         * and allow it to do that.
         */
        if (currentUser == null) return true;

        // Do not allow copy & paste un-authorized content type to authorized folder
        if (isCopyEvent)
        {
            return contentType.ACL.HasAccess(currentUser, AccessLevel.Create);
        }

        var hasAccessOnSpecificContent = false;

        if (content is ContentData and ISecurable securable)
        {
            ISecurityDescriptor securityDescriptor = securable.GetSecurityDescriptor();

            hasAccessOnSpecificContent = securityDescriptor.HasAccess(currentUser, accessLevel);
        }

        return hasAccessOnSpecificContent || contentType.ACL.HasAccess(currentUser, accessLevel);
    }

    public bool IsCmsUser()
    {
        var currentUser = _httpContextAccessor?.HttpContext?.User;

        return currentUser != null && Global.CmsUsers.Any(role => currentUser.IsInRole(role));
    }
}