using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Orbit.Trust.Domain;

namespace Orbit.Trust.Application.Services;

/// <summary>
/// Service interface for DataPrincipalRequest operations.
/// </summary>
public interface IDataPrincipalRequestService : IBaseService<DataPrincipalRequest, Guid>
{
    Task<IEnumerable<DataPrincipalRequest>> GetByDataPrincipalAsync(string dataPrincipalId);
    Task<IEnumerable<DataPrincipalRequest>> GetByProductAsync(Guid productId);
    Task<IEnumerable<DataPrincipalRequest>> GetByStatusAsync(string status);
    Task<DataPrincipalRequest?> GetByRequestIdAsync(string requestId);
    Task<DataPrincipalRequest> SubmitRequestAsync(DataPrincipalRequest request);
    Task<DataPrincipalRequest> UpdateStatusAsync(Guid id, string status, string? resolutionSummary = null, string? rejectionReason = null);
    Task<DataPrincipalRequest> AssignToAsync(Guid id, Guid operatorId);
}