using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Orbit.Trust.Domain;

namespace Orbit.Trust.Application.Services;

/// <summary>
/// Service interface for AdminAuditLog operations.
/// </summary>
public interface IAdminAuditLogService : IBaseService<AdminAuditLog, Guid>
{
    Task<IEnumerable<AdminAuditLog>> GetByOperatorAsync(Guid operatorId);
    Task<IEnumerable<AdminAuditLog>> GetByActionTypeAsync(string actionType);
    Task<IEnumerable<AdminAuditLog>> GetByProductAsync(Guid productId);
    Task<IEnumerable<AdminAuditLog>> GetByDateRangeAsync(DateTime from, DateTime to);
    Task<AdminAuditLog> LogActionAsync(AdminAuditLog auditLog);
    Task<IEnumerable<AdminAuditLog>> GetMfaEventsAsync(Guid? operatorId = null, DateTime? from = null, DateTime? to = null);
    Task<IEnumerable<AdminAuditLog>> GetExportEventsAsync(Guid? operatorId = null, DateTime? from = null, DateTime? to = null);
}