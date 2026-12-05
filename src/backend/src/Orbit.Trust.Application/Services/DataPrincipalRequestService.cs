using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Orbit.Trust.Domain;
using Orbit.Trust.Infrastructure;

namespace Orbit.Trust.Application.Services;

/// <summary>
/// Service implementation for DataPrincipalRequest operations.
/// </summary>
public class DataPrincipalRequestService : BaseService<DataPrincipalRequest, Guid>, IDataPrincipalRequestService
{
    public DataPrincipalRequestService(OrbitTrustDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<DataPrincipalRequest>> GetByDataPrincipalAsync(string dataPrincipalId)
    {
        return await _dbSet
            .Where(dpr => dpr.DataPrincipalId == dataPrincipalId)
            .OrderByDescending(dpr => dpr.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<DataPrincipalRequest>> GetByProductAsync(Guid productId)
    {
        return await _dbSet
            .Where(dpr => dpr.ProductId == productId)
            .OrderByDescending(dpr => dpr.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<DataPrincipalRequest>> GetByStatusAsync(string status)
    {
        return await _dbSet
            .Where(dpr => dpr.Status == status)
            .OrderByDescending(dpr => dpr.CreatedAt)
            .ToListAsync();
    }

    public async Task<DataPrincipalRequest?> GetByRequestIdAsync(string requestId)
    {
        return await _dbSet
            .FirstOrDefaultAsync(dpr => dpr.RequestId == requestId);
    }

    public async Task<DataPrincipalRequest> SubmitRequestAsync(DataPrincipalRequest request)
    {
        request.Id = Guid.NewGuid();
        request.RequestId = GenerateRequestId();
        request.Status = "PENDING";
        request.CreatedAt = DateTime.UtcNow;
        request.UpdatedAt = DateTime.UtcNow;

        _dbSet.Add(request);
        await _context.SaveChangesAsync();
        return request;
    }

    public async Task<DataPrincipalRequest> UpdateStatusAsync(
        Guid id,
        string status,
        string? resolutionSummary = null,
        string? rejectionReason = null)
    {
        var request = await GetByIdAsync(id);
        if (request == null)
        {
            throw new InvalidOperationException($"Data principal request with ID {id} not found.");
        }

        request.Status = status;
        request.UpdatedAt = DateTime.UtcNow;

        if (status == "RESOLVED" || status == "CLOSED" || status == "REJECTED")
        {
            request.ResolvedAt = DateTime.UtcNow;
        }

        if (!string.IsNullOrEmpty(resolutionSummary))
        {
            request.ResolutionSummary = resolutionSummary;
        }

        if (!string.IsNullOrEmpty(rejectionReason))
        {
            request.RejectionReason = rejectionReason;
        }

        await _context.SaveChangesAsync();
        return request;
    }

    public async Task<DataPrincipalRequest> AssignToAsync(Guid id, Guid operatorId)
    {
        var request = await GetByIdAsync(id);
        if (request == null)
        {
            throw new InvalidOperationException($"Data principal request with ID {id} not found.");
        }

        // Store operator assignment in metadata or add a field
        request.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return request;
    }

    public override async Task<DataPrincipalRequest> CreateAsync(DataPrincipalRequest entity)
    {
        return await SubmitRequestAsync(entity);
    }

    public override async Task<DataPrincipalRequest?> UpdateAsync(Guid id, DataPrincipalRequest entity)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        return await base.UpdateAsync(id, entity);
    }

    private static string GenerateRequestId()
    {
        return $"DPR-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
    }
}