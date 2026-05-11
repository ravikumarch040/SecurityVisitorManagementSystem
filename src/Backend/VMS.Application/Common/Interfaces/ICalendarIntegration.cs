using VMS.Domain.Entities;

namespace VMS.Application.Common.Interfaces;

public interface ICalendarIntegration
{
    Task SyncVisitAsync(Visit visit, CancellationToken cancellationToken = default);
}
