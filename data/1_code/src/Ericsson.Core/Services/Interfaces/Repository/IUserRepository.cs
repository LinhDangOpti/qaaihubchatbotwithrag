#nullable enable
using Ericsson.Core.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace Ericsson.Core.Services.Interfaces.Repository
{
    /// <summary>
    /// Get, modify user information
    /// </summary>
    public interface IUserRepository
    {
        /// <summary>
        /// Get users from database with specific filter builder
        /// </summary>
        /// <param name="filter">User filter condition</param>
        /// <param name="cancellationToken"></param>
        /// <returns>List users satisfy condition</returns>
        public Task<IList<User>?> GetUsersAsync(Expression<Func<User, bool>> filter,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Remove users from database satisfy specific filter builder
        /// </summary>
        /// <param name="filter">User filter condition</param>
        /// <param name="cancellationToken"></param>
        /// <returns>Total removed users</returns>
        public Task<(int totalRemoved, string message)> RemoveUsersAsync(Expression<Func<User, bool>> filter,
            CancellationToken cancellationToken = default);

    }
}
