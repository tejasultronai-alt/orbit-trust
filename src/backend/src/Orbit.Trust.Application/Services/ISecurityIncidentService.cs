using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Orbit.Trust.Domain;

namespace Orbit.Trust.Application.Services;

/// <summary>
/// Service interface for SecurityIncident operations.
/// </summary>
public interface ISecurityIncidentService : IBaseService<SecurityIncident, Guid>
{
    Task<IEnumerable<SecurityIncident>> GetByProductAsync(Guid productId);
    Task<IEnumerable<SecurityIncident>> GetByStatusAsync(string status);
    Task<SecurityIncident?> GetByIncidentIdAsync(string incidentId);
    Task<SecurityIncident> ReportIncidentAsync(SecurityIncident incident);
    Task<SecurityIncident> UpdateStatusAsync(Guid id, string status);
    Task<SecurityIncident> AddContainmentMeasuresAsync(Guid id, string measures);
    Task<SecurityIncident> AddRootCauseAsync(Guid id, string rootCause);
    Task<SecurityIncident> AddRemediationAsync(Guid id, string remediation);
    Task<SecurityIncident> NotifyBoardAsync(Guid id);
    Task<SecurityIncident> NotifyRegulatoryAuthorityAsync(Guid id, string referenceNumber);
    Task<PersonalDataBreach> CreateBreachRecordAsync(PersonalDataBreach breach);
    Task<PersonalDataBreach?> GetBreachByIncidentAsync(Guid incidentId);
}