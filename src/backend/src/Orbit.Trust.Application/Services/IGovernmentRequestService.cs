using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Orbit.Trust.Domain;

namespace Orbit.Trust.Application.Services;

/// <summary>
/// Service interface for GovernmentRequest operations.
/// </summary>
public interface IGovernmentRequestService : IBaseService<GovernmentRequest, Guid>
{
    Task<IEnumerable<GovernmentRequest>> GetByProductAsync(Guid productId);
    Task<IEnumerable<GovernmentRequest>> GetByStatusAsync(string status);
    Task<GovernmentRequest?> GetByRequestIdAsync(string requestId);
    Task<GovernmentRequest> RegisterRequestAsync(GovernmentRequest request);
    Task<GovernmentRequest> UpdateStatusAsync(Guid id, string status);
    Task<GovernmentRequest> ApproveRequestAsync(Guid id, Guid approverId, string legalBasis, string approvalDetails);
    Task<GovernmentRequest> RejectRequestAsync(Guid id, Guid reviewerId, string rejectionReason);
    Task<GovernmentRequest> RecordDisclosureAsync(Guid id, string disclosureMethod, string evidenceManifest, string deliveryAcknowledgement);
    Task<EvidenceExport> CreateEvidenceExportAsync(EvidenceExport export);
    Task<EvidenceExport?> GetEvidenceExportAsync(Guid exportId);
    Task<EvidenceExport> ApproveExportAsync(Guid exportId, Guid approverId);
    Task<EvidenceExport> RecordDownloadAsync(Guid exportId);
}