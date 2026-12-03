using System.Globalization;
using System.Text.RegularExpressions;

namespace DateNormalizerApp
{
    public static class MonthCatalog
    {
        private static readonly Dictionary<string, string> Months = new(StringComparer.OrdinalIgnoreCase)
        {
            ["january"] = "Jan", ["jan"] = "Jan",
            ["february"] = "Feb", ["feb"] = "Feb",
            ["march"] = "Mar", ["mar"] = "Mar",
            ["april"] = "Apr", ["apr"] = "Apr",
            ["may"] = "May",
            ["june"] = "Jun", ["jun"] = "Jun",
            ["july"] = "Jul", ["jul"] = "Jul",
            ["august"] = "Aug", ["aug"] = "Aug",
            ["september"] = "Sep", ["sept"] = "Sep", ["sep"] = "Sep",
            ["october"] = "Oct", ["oct"] = "Oct",
            ["november"] = "Nov", ["nov"] = "Nov",
            ["december"] = "Dec", ["dec"] = "Dec",
        };

        public static string Alternation { get; } = string.Join("|", Months.Keys.OrderByDescending(k => k.Length));

        public static string Abbreviation(string name) => Months[name];
    }

    public static class DateValidator
    {
        private const int LeapYear = 2000;

        public static bool TryNormalize(string day, string monthAbbreviation, out string normalized)
        {
            bool ok = DateOnly.TryParseExact($"{day}-{monthAbbreviation}-{LeapYear}", "d-MMM-yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly date);
            normalized = ok ? date.ToString("dd-MMM", CultureInfo.InvariantCulture) : "";
            return ok;
        }
    }

    public sealed record DateRecord(string Source, string Day, string Month, string Normalized, string Status, string Result);

    public static class DateNormalizer
    {
        public const string Recognized = "розпізнано";
        public const string InvalidDate = "некоректна дата";
        public const string NotRecognized = "не розпізнано";

        private const string Separator = @"(?:[.,] ?|[ _-])";

        private static readonly Regex Pattern = new(
            $@"(?<![\p{{L}}\d])(?:(?<day>[0-9]{{1,2}}){Separator}(?<month>{MonthCatalog.Alternation})" +
            $@"|(?<month>{MonthCatalog.Alternation}){Separator}(?<day>[0-9]{{1,2}}))(?![\p{{L}}\d])",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled,
            TimeSpan.FromSeconds(1));

        public static DateRecord Process(string line)
        {
            Match match = Pattern.Match(line);
            if (!match.Success) return new DateRecord(line, "", "", "", NotRecognized, line);

            string result = Pattern.Replace(line, Evaluate);
            string day = match.Groups["day"].Value, month = match.Groups["month"].Value;
            bool ok = DateValidator.TryNormalize(day, MonthCatalog.Abbreviation(month), out string normalized);
            return new DateRecord(line, day, month, normalized, ok ? Recognized : InvalidDate, result);
        }

        private static string Evaluate(Match match) =>
            DateValidator.TryNormalize(match.Groups["day"].Value,
                MonthCatalog.Abbreviation(match.Groups["month"].Value), out string normalized)
                ? normalized
                : match.Value;
    }
}
