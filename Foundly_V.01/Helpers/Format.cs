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

        // "Saturday, 13 Dec 2026" on the item details page.
        public static string LongDate(DateOnly date) =>
            date.ToString("dddd, d MMM yyyy", CultureInfo.InvariantCulture);

        // "088 000 0142" → "tel:+20880000142" for Call Now links (Egyptian numbers).
        public static string Tel(string phone)
        {
            var digits = new string(phone.Where(char.IsDigit).ToArray());
            return "tel:" + (digits.StartsWith('0') ? "+20" + digits[1..] : digits);
        }

        // "Mohamed Anter" → "MA"
        public static string Initials(string? first, string? last) =>
            $"{first?.FirstOrDefault()}{last?.FirstOrDefault()}".ToUpperInvariant();
    }
}
