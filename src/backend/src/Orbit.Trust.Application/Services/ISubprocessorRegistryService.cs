using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Orbit.Trust.Domain;

namespace Orbit.Trust.Application.Services;

/// <summary>
/// Service interface for SubprocessorRegistry operations.
/// </summary>
public interface ISubprocessorRegistryService : IBaseService<SubprocessorRegistry, Guid>
{
    Task<IEnumerable<SubprocessorRegistry>> GetByDpaAsync(Guid dpaId);
    Task<SubprocessorRegistry?> GetByNameAsync(Guid dpaId, string name);
    Task<SubprocessorRegistry> RegisterSubprocessorAsync(SubprocessorRegistry subprocessor);
    Task<SubprocessorRegistry> UpdateStatusAsync(Guid id, string status);
    Task<SubprocessorRegistry> MarkDpaSignedAsync(Guid id, DateTime signedDate);
    Task<SubprocessorRegistry> NotifyDataPrincipalsAsync(Guid id);
}