using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Orbit.Trust.Domain;

namespace Orbit.Trust.Application.Services;

/// <summary>
/// Service interface for ComplianceEvidence operations.
/// </summary>
public interface IComplianceEvidenceService : IBaseService<ComplianceEvidence, Guid>
{
    Task<IEnumerable<ComplianceEvidence>> GetByProductAsync(Guid productId);
    Task<IEnumerable<ComplianceEvidence>> GetByTenantAsync(Guid tenantId);
    Task<IEnumerable<ComplianceEvidence>> GetByCustomerAsync(Guid customerId);
    Task<IEnumerable<ComplianceEvidence>> GetByStatusAsync(string status);
    Task<IEnumerable<ComplianceEvidence>> GetByDateRangeAsync(DateTime from, DateTime to);
    Task<IEnumerable<ComplianceEvidence>> GetByLegalRoleAsync(string legalRole);
    Task<ComplianceEvidence> RegisterEvidenceAsync(ComplianceEvidence evidence);
    Task<ComplianceEvidence> UpdateStatusAsync(Guid id, string status);
    Task<ComplianceEvidence> ReviewEvidenceAsync(Guid id, Guid reviewerId, string status, string? notes = null);
    Task<IEnumerable<ComplianceEvidence>> GetDashboardAsync(Guid? productId = null, Guid? tenantId = null, Guid? customerId = null, string? status = null, DateTime? from = null, DateTime? to = null);
}