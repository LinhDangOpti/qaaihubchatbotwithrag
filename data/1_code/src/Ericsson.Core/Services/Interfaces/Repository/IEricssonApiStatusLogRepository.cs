using System.Collections.Generic;
using System.Threading.Tasks;
using Ericsson.Core.Models.Entities;

namespace Ericsson.Core.Services.Interfaces.Repository;

public interface IEricssonApiStatusLogRepository
{
    Task<List<EricssonApiStatusLog>> GetAllAsync();

    Task<EricssonApiStatusLog> WriteAsync(EricssonApiStatusLog log);
}