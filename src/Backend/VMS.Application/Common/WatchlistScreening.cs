using VMS.Domain.Entities;

namespace VMS.Application.Common;

public static class WatchlistScreening
{
    public static WatchlistEntry? FindFirstHit(IEnumerable<WatchlistEntry> entries, Visitor visitor)
    {
        foreach (var w in entries)
        {
            if (Matches(w, visitor))
                return w;
        }

        return null;
    }

    public static bool Matches(WatchlistEntry w, Visitor v)
    {
        if (!string.IsNullOrWhiteSpace(w.Email) && !string.IsNullOrWhiteSpace(v.Email) &&
            w.Email.Equals(v.Email.Trim(), StringComparison.OrdinalIgnoreCase))
            return true;

        if (!string.IsNullOrWhiteSpace(w.Phone) && !string.IsNullOrWhiteSpace(v.Phone))
        {
            var wp = NormalizePhone(w.Phone);
            var vp = NormalizePhone(v.Phone);
            if (wp.Length > 0 && wp == vp)
                return true;
        }

        if (!string.IsNullOrWhiteSpace(w.FullName) &&
            w.FullName.Equals($"{v.FirstName} {v.LastName}".Trim(), StringComparison.OrdinalIgnoreCase))
            return true;

        return false;
    }

    private static string NormalizePhone(string phone) =>
        new string(phone.Where(char.IsDigit).ToArray());
}
