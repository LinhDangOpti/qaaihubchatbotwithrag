#nullable enable
using EPiServer.Logging;
using EPiServer.ServiceLocation;
using Ericsson.Core.Models.Entities;
using Ericsson.Core.Services.Interfaces.Repository;
using Ericsson.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace Ericsson.Infrastructure.Repository.UserRepositories
{
    [ServiceConfiguration(Lifecycle = ServiceInstanceScope.Scoped, ServiceType = typeof(IUserRepository))]
    public class UserRepository : IUserRepository
    {
        private readonly MembershipContext _membershipContext;
        private readonly ILogger _logger;

        public UserRepository(MembershipContext membershipContext)
        {
            _membershipContext = membershipContext;
            _logger = LogManager.GetLogger(typeof(UserRepository));
        }

        public async Task<IList<User>?> GetUsersAsync(Expression<Func<User, bool>> filter, CancellationToken cancellationToken = default)
        {
            try
            {
                var existingUsers = await _membershipContext.Users.Where(filter).ToListAsync(cancellationToken: cancellationToken);
                return existingUsers;
            }
            catch (Exception e)
            {
                _logger.Error("remove users async with filter fail", e);
                return null;
            }
        }

        public async Task<(int totalRemoved, string message)> RemoveUsersAsync(Expression<Func<User, bool>> filter,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var existingUsers = await _membershipContext.Users.Where(filter)
                    .Include(m => m.Roles)
                    .Include(m => m.Membership)
                    .Include(m => m.Application)
                    .Include(m => m.Profiles)
                    .AsTracking().ToListAsync(cancellationToken: cancellationToken);
                if (!existingUsers.Any())
                {
                    return (0, string.Empty);
                }

                _membershipContext.Users.RemoveRange(existingUsers);
                await _membershipContext.SaveChangesAsync(cancellationToken);
                return (existingUsers.Count, string.Empty);
            }
            catch (Exception e)
            {
                _logger.Error("remove users async with filter fail", e);
                return (-1,e.Message);
            }
        }

    }
}
