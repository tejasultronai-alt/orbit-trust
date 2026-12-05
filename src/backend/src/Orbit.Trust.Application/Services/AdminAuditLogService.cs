using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Orbit.Trust.Domain;
using Orbit.Trust.Infrastructure;

namespace Orbit.Trust.Application.Services;

/// <summary>
/// Service implementation for AdminAuditLog operations.
/// </summary>
public class AdminAuditLogService : BaseService<AdminAuditLog, Guid>, IAdminAuditLogService
{
    public AdminAuditLogService(OrbitTrustDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<AdminAuditLog>> GetByOperatorAsync(Guid operatorId)
    {
        return await _dbSet
            .Where(aal => aal.OperatorId == operatorId)
            .OrderByDescending(aal => aal.ActionTime)
            .ToListAsync();
    }

    public async Task<IEnumerable<AdminAuditLog>> GetByActionTypeAsync(string actionType)
    {
        return await _dbSet
            .Where(aal => aal.ActionType == actionType)
            .OrderByDescending(aal => aal.ActionTime)
            .ToListAsync();
    }

    public async Task<IEnumerable<AdminAuditLog>> GetByProductAsync(Guid productId)
    {
        return await _dbSet
            .Where(aal => aal.ProductId == productId)
            .OrderByDescending(aal => aal.ActionTime)
            .ToListAsync();
    }

    public async Task<IEnumerable<AdminAuditLog>> GetByDateRangeAsync(DateTime from, DateTime to)
    {
        return await _dbSet
            .Where(aal => aal.ActionTime >= from && aal.ActionTime <= to)
            .OrderByDescending(aal => aal.ActionTime)
            .ToListAsync();
    }

    public async Task<AdminAuditLog> LogActionAsync(AdminAuditLog auditLog)
    {
        auditLog.Id = Guid.NewGuid();
        auditLog.ActionTime = DateTime.UtcNow;
        auditLog.Status = "SUCCESS";

        // Hash the IP if provided in metadata
        if (!string.IsNullOrEmpty(auditLog.HashedIp) && auditLog.HashedIp.Length < 64)
        {
            // Assume it's a raw IP, hash it
            using var sha256 = SHA256.Create();
            var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(auditLog.HashedIp));
            auditLog.HashedIp = Convert.ToHexString(hash).ToLowerInvariant()[..16];
        }

        _dbSet.Add(auditLog);
        await _context.SaveChangesAsync();
        return auditLog;
    }

    public async Task<IEnumerable<AdminAuditLog>> GetMfaEventsAsync(Guid? operatorId = null, DateTime? from = null, DateTime? to = null)
    {
        var query = _dbSet.Where(aal => aal.ActionType.StartsWith("MFA_"));

        if (operatorId.HasValue)
            query = query.Where(aal => aal.OperatorId == operatorId.Value);

        if (from.HasValue)
            query = query.Where(aal => aal.ActionTime >= from.Value);

        if (to.HasValue)
            query = query.Where(aal => aal.ActionTime <= to.Value);

        return await query
            .OrderByDescending(aal => aal.ActionTime)
            .ToListAsync();
    }

    public async Task<IEnumerable<AdminAuditLog>> GetExportEventsAsync(Guid? operatorId = null, DateTime? from = null, DateTime? to = null)
    {
        var query = _dbSet.Where(aal => aal.ActionType.StartsWith("EXPORT_") || aal.ActionType.StartsWith("GOVERNMENT_REQUEST_"));

        if (operatorId.HasValue)
            query = query.Where(aal => aal.OperatorId == operatorId.Value);

        if (from.HasValue)
            query = query.Where(aal => aal.ActionTime >= from.Value);

        if (to.HasValue)
            query = query.Where(aal => aal.ActionTime <= to.Value);

        return await query
            .OrderByDescending(aal => aal.ActionTime)
            .ToListAsync();
    }

    public override async Task<AdminAuditLog> CreateAsync(AdminAuditLog entity)
    {
        return await LogActionAsync(entity);
    }

    public override async Task<AdminAuditLog?> UpdateAsync(Guid id, AdminAuditLog entity)
    {
        // Audit logs should be immutable - update not allowed
        throw new InvalidOperationException("Audit logs are immutable and cannot be updated.");
    }
}