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
/// Service implementation for ConsentLedger operations.
/// Implements append-only ledger with cryptographic chain integrity.
/// </summary>
public class ConsentLedgerService : BaseService<ConsentLedger, Guid>, IConsentLedgerService
{
    public ConsentLedgerService(OrbitTrustDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<ConsentLedger>> GetByDataPrincipalAsync(string dataPrincipalId, Guid productId)
    {
        return await _dbSet
            .Where(cl => cl.DataPrincipalId == dataPrincipalId && cl.ProductId == productId)
            .OrderByDescending(cl => cl.EventTimestamp)
            .ToListAsync();
    }

    public async Task<IEnumerable<ConsentLedger>> GetByProcessingActivityAsync(Guid processingActivityId)
    {
        return await _dbSet
            .Where(cl => cl.ProcessingActivityId == processingActivityId)
            .OrderByDescending(cl => cl.EventTimestamp)
            .ToListAsync();
    }

    public async Task<ConsentLedger?> GetLatestByDataPrincipalAsync(string dataPrincipalId, Guid processingActivityId)
    {
        return await _dbSet
            .Where(cl => cl.DataPrincipalId == dataPrincipalId && cl.ProcessingActivityId == processingActivityId)
            .OrderByDescending(cl => cl.EventTimestamp)
            .FirstOrDefaultAsync();
    }

    public async Task<ConsentLedger> RecordConsentAsync(ConsentLedger entry)
    {
        entry.Id = Guid.NewGuid();
        entry.EntryId = GenerateEntryId();
        entry.RecordedAt = DateTime.UtcNow;
        entry.EventTimestamp = DateTime.UtcNow;

        // Compute record hash
        entry.RecordHash = ComputeRecordHash(entry);

        // Get previous entry hash for chain integrity
        var previousEntry = await _dbSet
            .Where(cl => cl.ProductId == entry.ProductId)
            .OrderByDescending(cl => cl.RecordedAt)
            .FirstOrDefaultAsync();

        entry.PreviousEntryHash = previousEntry?.RecordHash;

        _dbSet.Add(entry);
        await _context.SaveChangesAsync();
        return entry;
    }

    public async Task<ConsentLedger> RecordWithdrawalAsync(
        string dataPrincipalId,
        Guid processingActivityId,
        Guid productId,
        Guid organizationId,
        string? correlationId = null)
    {
        var latestConsent = await GetLatestByDataPrincipalAsync(dataPrincipalId, processingActivityId);
        if (latestConsent == null || latestConsent.ConsentStatus != "ACTIVE")
        {
            throw new InvalidOperationException("No active consent found to withdraw.");
        }

        var withdrawalEntry = new ConsentLedger
        {
            Id = Guid.NewGuid(),
            EntryId = GenerateEntryId(),
            ProductId = productId,
            OrganizationId = organizationId,
            DataPrincipalId = dataPrincipalId,
            ProcessingActivityId = processingActivityId,
            EventType = "WITHDRAWN",
            ConsentStatus = "WITHDRAWN",
            ConsentChoices = latestConsent.ConsentChoices,
            LegalBasis = latestConsent.LegalBasis,
            CollectionMethod = "explicit",
            Source = "api",
            CorrelationId = correlationId,
            EventTimestamp = DateTime.UtcNow,
            RecordedAt = DateTime.UtcNow
        };

        withdrawalEntry.RecordHash = ComputeRecordHash(withdrawalEntry);

        var previousEntry = await _dbSet
            .Where(cl => cl.ProductId == productId)
            .OrderByDescending(cl => cl.RecordedAt)
            .FirstOrDefaultAsync();

        withdrawalEntry.PreviousEntryHash = previousEntry?.RecordHash;

        _dbSet.Add(withdrawalEntry);
        await _context.SaveChangesAsync();
        return withdrawalEntry;
    }

    public async Task<bool> VerifyChainIntegrityAsync(Guid productId)
    {
        var entries = await _dbSet
            .Where(cl => cl.ProductId == productId)
            .OrderBy(cl => cl.RecordedAt)
            .ToListAsync();

        string? previousHash = null;
        foreach (var entry in entries)
        {
            if (entry.PreviousEntryHash != previousHash)
            {
                return false;
            }

            var computedHash = ComputeRecordHash(entry);
            if (entry.RecordHash != computedHash)
            {
                return false;
            }

            previousHash = entry.RecordHash;
        }

        return true;
    }

    public override async Task<ConsentLedger> CreateAsync(ConsentLedger entity)
    {
        entity.Id = Guid.NewGuid();
        entity.EntryId = GenerateEntryId();
        entity.RecordedAt = DateTime.UtcNow;
        entity.RecordHash = ComputeRecordHash(entity);

        var previousEntry = await _dbSet
            .Where(cl => cl.ProductId == entity.ProductId)
            .OrderByDescending(cl => cl.RecordedAt)
            .FirstOrDefaultAsync();

        entity.PreviousEntryHash = previousEntry?.RecordHash;

        return await base.CreateAsync(entity);
    }

    private static string GenerateEntryId()
    {
        return $"CL-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
    }

    private static string ComputeRecordHash(ConsentLedger entry)
    {
        var data = new
        {
            entry.EntryId,
            entry.ProductId,
            entry.DataPrincipalId,
            entry.ProcessingActivityId,
            entry.EventType,
            entry.ConsentStatus,
            entry.ConsentChoices,
            entry.LegalBasis,
            entry.CollectionMethod,
            entry.Source,
            entry.EventTimestamp,
            entry.PreviousEntryHash
        };

        var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        using var sha256 = SHA256.Create();
        var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(json));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}