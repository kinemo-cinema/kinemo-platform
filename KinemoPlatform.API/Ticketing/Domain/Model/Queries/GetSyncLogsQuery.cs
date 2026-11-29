using KinemoPlatform.API.Ticketing.Domain.Model.ValueObjects;

namespace KinemoPlatform.API.Ticketing.Domain.Model.Queries;

public record GetSyncLogsQuery(int IntegrationId, int? ShowId = null, ESyncStatus? Status = null);