using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Orbit.Trust.Domain;

namespace Orbit.Trust.Application.Services;

/// <summary>
/// Service interface for DataProcessingAgreement operations.
/// </summary>
public interface IDataProcessingAgreementService : IBaseService<DataProcessingAgreement, Guid>
{
    Task<IEnumerable<DataProcessingAgreement>> GetByCustomerAsync(Guid customerId);
    Task<IEnumerable<DataProcessingAgreement>> GetByProductAsync(Guid productId);
    Task<IEnumerable<DataProcessingAgreement>> GetByStatusAsync(string status);
    Task<DataProcessingAgreement?> GetByAgreementIdAsync(string agreementId);
    Task<DataProcessingAgreement> CreateAgreementAsync(DataProcessingAgreement agreement);
    Task<DataProcessingAgreement> UpdateStatusAsync(Guid id, string status);
    Task<DataProcessingAgreement> AddSubprocessorAsync(Guid dpaId, SubprocessorRegistry subprocessor);
    Task<IEnumerable<SubprocessorRegistry>> GetSubprocessorsAsync(Guid dpaId);
}