using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Orbit.Trust.Domain;

namespace Orbit.Trust.Application.Services;

/// <summary>
/// Service interface for BusinessCustomer operations.
/// </summary>
public interface IBusinessCustomerService : IBaseService<BusinessCustomer, Guid>
{
    Task<BusinessCustomer?> GetByLegalNameAsync(string legalName, string country);
    Task<IEnumerable<BusinessCustomer>> GetByProductAsync(string productCode);
    Task<IEnumerable<BusinessCustomer>> GetActiveAsync();
}