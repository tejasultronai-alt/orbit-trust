using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Orbit.Trust.Domain;
using Orbit.Trust.Infrastructure;

namespace Orbit.Trust.Application.Services;

/// <summary>
/// Service implementation for GovernmentRequest and EvidenceExport operations.
/// </summary>
public class GovernmentRequestService : BaseService<GovernmentRequest, Guid>, IGovernmentRequestService
{
    public GovernmentRequestService(OrbitTrustDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<GovernmentRequest>> GetByProductAsync(Guid productId)
    {
        return await _dbSet
            .Where(gr => gr.ProductId == productId)
            .OrderByDescending(gr => gr.ReceivingDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<GovernmentRequest>> GetByStatusAsync(string status)
    {
        return await _dbSet
            .Where(gr => gr.Status == status)
            .OrderByDescending(gr => gr.ReceivingDate)
            .ToListAsync();
    }

    public async Task<GovernmentRequest?> GetByRequestIdAsync(string requestId)
    {
        return await _dbSet
            .FirstOrDefaultAsync(gr => gr.RequestId == requestId);
    }

    public async Task<GovernmentRequest> RegisterRequestAsync(GovernmentRequest request)
    {
        request.Id = Guid.NewGuid();
        request.RequestId = GenerateRequestId();
        request.Status = "PENDING_REVIEW";
        request.CreatedAt = DateTime.UtcNow;
        request.UpdatedAt = DateTime.UtcNow;

        _dbSet.Add(request);
        await _context.SaveChangesAsync();
        return request;
    }

    public async Task<GovernmentRequest> UpdateStatusAsync(Guid id, string status)
    {
        var request = await GetByIdAsync(id);
        if (request == null)
        {
            throw new InvalidOperationException($"Government request with ID {id} not found.");
        }

        request.Status = status;
        request.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return request;
    }

    public async Task<GovernmentRequest> ApproveRequestAsync(Guid id, Guid approverId, string legalBasis, string approvalDetails)
    {
        var request = await GetByIdAsync(id);
        if (request == null)
        {
            throw new InvalidOperationException($"Government request with ID {id} not found.");
        }

        request.Status = "APPROVED";
        request.ApprovedBy = approverId;
        request.ApprovedAt = DateTime.UtcNow;
        request.LegalBasisForDecision = legalBasis;
        request.ApprovalDetails = approvalDetails;
        request.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return request;
    }

    public async Task<GovernmentRequest> RejectRequestAsync(Guid id, Guid reviewerId, string rejectionReason)
    {
        var request = await GetByIdAsync(id);
        if (request == null)
        {
            throw new InvalidOperationException($"Government request with ID {id} not found.");
        }

        request.Status = "REJECTED";
        request.Reviewer = reviewerId.ToString();
        request.RejectionReason = rejectionReason;
        request.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return request;
    }

    public async Task<GovernmentRequest> RecordDisclosureAsync(Guid id, string disclosureMethod, string evidenceManifest, string deliveryAcknowledgement)
    {
        var request = await GetByIdAsync(id);
        if (request == null)
        {
            throw new InvalidOperationException($"Government request with ID {id} not found.");
        }

        request.DisclosureMethod = disclosureMethod;
        request.EvidenceManifest = evidenceManifest;
        request.DeliveryAcknowledgement = deliveryAcknowledgement;
        request.DisclosureTime = DateTime.UtcNow;
        request.Status = "FULLY_DISCLOSED";
        request.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return request;
    }

    public async Task<EvidenceExport> CreateEvidenceExportAsync(EvidenceExport export)
    {
        export.Id = Guid.NewGuid();
        export.ExportId = GenerateExportId();
        export.ApprovalStatus = "PENDING";
        export.CreatedAt = DateTime.UtcNow;
        export.ExpiresAt = DateTime.UtcNow.AddDays(30); // Default 30-day expiry
        export.DownloadCount = 0;
        export.IsPurged = false;

        // Compute manifest hash if not provided
        if (string.IsNullOrEmpty(export.Manifest))
        {
            export.Manifest = "[]";
        }

        _context.EvidenceExport.Add(export);
        await _context.SaveChangesAsync();
        return export;
    }

    public async Task<EvidenceExport?> GetEvidenceExportAsync(Guid exportId)
    {
        return await _context.EvidenceExport
            .FirstOrDefaultAsync(ee => ee.Id == exportId);
    }

    public async Task<EvidenceExport> ApproveExportAsync(Guid exportId, Guid approverId)
    {
        var export = await _context.EvidenceExport.FindAsync(exportId);
        if (export == null)
        {
            throw new InvalidOperationException($"Evidence export with ID {exportId} not found.");
        }

        export.ApprovalStatus = "APPROVED";
        export.ApprovedBy = approverId;
        export.ApprovedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return export;
    }

    public async Task<EvidenceExport> RecordDownloadAsync(Guid exportId)
    {
        var export = await _context.EvidenceExport.FindAsync(exportId);
        if (export == null)
        {
            throw new InvalidOperationException($"Evidence export with ID {exportId} not found.");
        }

        export.DownloadCount++;
        export.LastDownloadedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return export;
    }

    public override async Task<GovernmentRequest> CreateAsync(GovernmentRequest entity)
    {
        return await RegisterRequestAsync(entity);
    }

    public override async Task<GovernmentRequest?> UpdateAsync(Guid id, GovernmentRequest entity)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        return await base.UpdateAsync(id, entity);
    }

    private static string GenerateRequestId()
    {
        return $"GOV-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
    }

    private static string GenerateExportId()
    {
        return $"EXP-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
    }
}