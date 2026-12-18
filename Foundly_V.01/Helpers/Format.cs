using System.Globalization;

namespace Foundly_V._01.Helpers
{
    // One place for how dates look on the site: "13 Dec 2026".
    public static class Format
    {
        public static string Date(DateOnly date) =>
            date.ToString("d MMM yyyy", CultureInfo.InvariantCulture);

        public static string Date(DateTime date) =>
            date.ToLocalTime().ToString("d MMM yyyy", CultureInfo.InvariantCulture);

        // "Mohamed Anter" → "MA"
        public static string Initials(string? first, string? last) =>
            $"{first?.FirstOrDefault()}{last?.FirstOrDefault()}".ToUpperInvariant();
    }
}
