using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Orbit.Trust.Domain;
using Orbit.Trust.Infrastructure;

namespace Orbit.Trust.Application.Services;

/// <summary>
/// Service implementation for SecurityIncident and PersonalDataBreach operations.
/// </summary>
public class SecurityIncidentService : BaseService<SecurityIncident, Guid>, ISecurityIncidentService
{
    public SecurityIncidentService(OrbitTrustDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<SecurityIncident>> GetByProductAsync(Guid productId)
    {
        return await _dbSet
            .Where(si => si.ProductId == productId)
            .OrderByDescending(si => si.DiscoveryTime)
            .ToListAsync();
    }

    public async Task<IEnumerable<SecurityIncident>> GetByStatusAsync(string status)
    {
        return await _dbSet
            .Where(si => si.Status == status)
            .OrderByDescending(si => si.DiscoveryTime)
            .ToListAsync();
    }

    public async Task<SecurityIncident?> GetByIncidentIdAsync(string incidentId)
    {
        return await _dbSet
            .FirstOrDefaultAsync(si => si.IncidentId == incidentId);
    }

    public async Task<SecurityIncident> ReportIncidentAsync(SecurityIncident incident)
    {
        incident.Id = Guid.NewGuid();
        incident.IncidentId = GenerateIncidentId();
        incident.Status = "PENDING_INVESTIGATION";
        incident.CreatedAt = DateTime.UtcNow;
        incident.UpdatedAt = DateTime.UtcNow;

        _dbSet.Add(incident);
        await _context.SaveChangesAsync();
        return incident;
    }

    public async Task<SecurityIncident> UpdateStatusAsync(Guid id, string status)
    {
        var incident = await GetByIdAsync(id);
        if (incident == null)
        {
            throw new InvalidOperationException($"Security incident with ID {id} not found.");
        }

        incident.Status = status;
        incident.UpdatedAt = DateTime.UtcNow;

        if (status == "CLOSED" || status == "RECOVERING")
        {
            incident.ResolvedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
        return incident;
    }

    public async Task<SecurityIncident> AddContainmentMeasuresAsync(Guid id, string measures)
    {
        var incident = await GetByIdAsync(id);
        if (incident == null)
        {
            throw new InvalidOperationException($"Security incident with ID {id} not found.");
        }

        incident.ContainmentMeasures = measures;
        incident.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return incident;
    }

    public async Task<SecurityIncident> AddRootCauseAsync(Guid id, string rootCause)
    {
        var incident = await GetByIdAsync(id);
        if (incident == null)
        {
            throw new InvalidOperationException($"Security incident with ID {id} not found.");
        }

        incident.RootCauseAnalysis = rootCause;
        incident.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return incident;
    }

    public async Task<SecurityIncident> AddRemediationAsync(Guid id, string remediation)
    {
        var incident = await GetByIdAsync(id);
        if (incident == null)
        {
            throw new InvalidOperationException($"Security incident with ID {id} not found.");
        }

        incident.RemediationActions = remediation;
        incident.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return incident;
    }

    public async Task<SecurityIncident> NotifyBoardAsync(Guid id)
    {
        var incident = await GetByIdAsync(id);
        if (incident == null)
        {
            throw new InvalidOperationException($"Security incident with ID {id} not found.");
        }

        incident.BoardNotificationMade = true;
        incident.BoardNotificationTime = DateTime.UtcNow;
        incident.NotificationStatus = "NOTIFIED_BOARD";
        incident.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return incident;
    }

    public async Task<SecurityIncident> NotifyRegulatoryAuthorityAsync(Guid id, string referenceNumber)
    {
        var incident = await GetByIdAsync(id);
        if (incident == null)
        {
            throw new InvalidOperationException($"Security incident with ID {id} not found.");
        }

        incident.RegulatoryNotificationMade = true;
        incident.RegulatoryNotificationTime = DateTime.UtcNow;
        incident.RegulatoryReferenceNumber = referenceNumber;
        incident.NotificationStatus = "NOTIFIED_REGULATORY";
        incident.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return incident;
    }

    public async Task<PersonalDataBreach> CreateBreachRecordAsync(PersonalDataBreach breach)
    {
        breach.Id = Guid.NewGuid();
        breach.BreachReference = GenerateBreachReference();
        breach.Status = "IDENTIFIED";
        breach.CreatedAt = DateTime.UtcNow;
        breach.UpdatedAt = DateTime.UtcNow;

        _context.PersonalDataBreach.Add(breach);
        await _context.SaveChangesAsync();
        return breach;
    }

    public async Task<PersonalDataBreach?> GetBreachByIncidentAsync(Guid incidentId)
    {
        return await _context.PersonalDataBreach
            .FirstOrDefaultAsync(pdb => pdb.SecurityIncidentId == incidentId);
    }

    public override async Task<SecurityIncident> CreateAsync(SecurityIncident entity)
    {
        return await ReportIncidentAsync(entity);
    }

    public override async Task<SecurityIncident?> UpdateAsync(Guid id, SecurityIncident entity)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        return await base.UpdateAsync(id, entity);
    }

    private static string GenerateIncidentId()
    {
        return $"INC-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
    }

    private static string GenerateBreachReference()
    {
        return $"BRE-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
    }
}