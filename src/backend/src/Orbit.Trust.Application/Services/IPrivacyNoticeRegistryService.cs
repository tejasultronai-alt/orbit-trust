using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Orbit.Trust.Domain;

namespace Orbit.Trust.Application.Services;

/// <summary>
/// Service interface for PrivacyNoticeRegistry operations.
/// </summary>
public interface IPrivacyNoticeRegistryService : IBaseService<PrivacyNoticeRegistry, Guid>
{
    Task<IEnumerable<PrivacyNoticeRegistry>> GetByProductAsync(Guid productId);
    Task<PrivacyNoticeRegistry?> GetActiveVersionAsync(Guid productId, string language = "en");
    Task<PrivacyNoticeRegistry?> GetByVersionAsync(Guid productId, string version, string language = "en");
    Task<IEnumerable<PrivacyNoticeRegistry>> GetPublishedAsync(Guid productId);
    Task<PrivacyNoticeRegistry> PublishAsync(Guid id);
    Task<PrivacyNoticeRegistry> DeprecateAsync(Guid id);
}