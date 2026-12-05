using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Orbit.Trust.Domain;
using Orbit.Trust.Infrastructure;

namespace Orbit.Trust.Application.Services;

/// <summary>
/// Service implementation for BusinessCustomer operations.
/// </summary>
public class BusinessCustomerService : BaseService<BusinessCustomer, Guid>, IBusinessCustomerService
{
    public BusinessCustomerService(OrbitTrustDbContext context) : base(context)
    {
    }

    public async Task<BusinessCustomer?> GetByLegalNameAsync(string legalName, string country)
    {
        return await _dbSet
            .FirstOrDefaultAsync(bc => bc.LegalName == legalName && bc.Country == country);
    }

    public async Task<IEnumerable<BusinessCustomer>> GetByProductAsync(string productCode)
    {
        return await _dbSet
            .Where(bc => bc.ProductCode == productCode)
            .OrderBy(bc => bc.LegalName)
            .ToListAsync();
    }

    public async Task<IEnumerable<BusinessCustomer>> GetActiveAsync()
    {
        return await _dbSet
            .Where(bc => bc.IsActive)
            .OrderBy(bc => bc.LegalName)
            .ToListAsync();
    }

    public override async Task<BusinessCustomer> CreateAsync(BusinessCustomer entity)
    {
        entity.CreatedAt = DateTime.UtcNow;
        entity.UpdatedAt = DateTime.UtcNow;
        return await base.CreateAsync(entity);
    }

    public override async Task<BusinessCustomer?> UpdateAsync(Guid id, BusinessCustomer entity)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        return await base.UpdateAsync(id, entity);
    }
}