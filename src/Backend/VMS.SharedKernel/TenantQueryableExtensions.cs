using System.Linq;

namespace VMS.SharedKernel;

/// <summary>
/// Explicit tenant scoping for queries when global filters are bypassed (<see cref="Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.IgnoreQueryFilters{TEntity}"/>).
/// </summary>
public static class TenantQueryableExtensions
{
    public static IQueryable<T> WhereTenant<T>(this IQueryable<T> source, Guid tenantId) where T : TenantEntity =>
        source.Where(e => e.TenantId == tenantId);
}