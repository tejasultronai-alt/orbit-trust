using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Orbit.Trust.Domain;

namespace Orbit.Trust.Application.Services;

/// <summary>
/// Service interface for ConsentLedger operations.
/// </summary>
public interface IConsentLedgerService : IBaseService<ConsentLedger, Guid>
{
    Task<IEnumerable<ConsentLedger>> GetByDataPrincipalAsync(string dataPrincipalId, Guid productId);
    Task<IEnumerable<ConsentLedger>> GetByProcessingActivityAsync(Guid processingActivityId);
    Task<ConsentLedger?> GetLatestByDataPrincipalAsync(string dataPrincipalId, Guid processingActivityId);
    Task<ConsentLedger> RecordConsentAsync(ConsentLedger entry);
    Task<ConsentLedger> RecordWithdrawalAsync(string dataPrincipalId, Guid processingActivityId, Guid productId, Guid organizationId, string? correlationId = null);
    Task<bool> VerifyChainIntegrityAsync(Guid productId);
}