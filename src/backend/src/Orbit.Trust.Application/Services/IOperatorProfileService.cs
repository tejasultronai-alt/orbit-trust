using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Orbit.Trust.Domain;

namespace Orbit.Trust.Application.Services;

/// <summary>
/// Service interface for OperatorProfile operations.
/// </summary>
public interface IOperatorProfileService : IBaseService<OperatorProfile, Guid>
{
    Task<OperatorProfile?> GetDefaultAsync();
    Task<OperatorProfile> CreateOrUpdateDefaultAsync(OperatorProfile profile);
}