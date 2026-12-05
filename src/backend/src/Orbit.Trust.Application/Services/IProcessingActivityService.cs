using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Orbit.Trust.Domain;

namespace Orbit.Trust.Application.Services;

/// <summary>
/// Service interface for ProcessingActivity operations.
/// </summary>
public interface IProcessingActivityService : IBaseService<ProcessingActivity, Guid>
{
    Task<IEnumerable<ProcessingActivity>> GetByProductAsync(Guid productId);
    Task<IEnumerable<ProcessingActivity>> GetByOrganizationAsync(Guid organizationId);
    Task<IEnumerable<ProcessingActivity>> GetByLegalRoleAsync(string legalRole);
    Task<ProcessingActivity?> GetByNameAsync(Guid productId, string name);
}