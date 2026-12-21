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
        public const int DefaultYear = 2000;
        public const string DefaultFormat = "dd-MMM";

        public static bool TryNormalize(string day, string monthAbbreviation, out string normalized,
            int year = DefaultYear, string format = DefaultFormat)
        {
            bool ok = DateOnly.TryParseExact($"{day}-{monthAbbreviation}-{year:0000}", "d-MMM-yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly date);
            normalized = ok ? date.ToString(format, CultureInfo.InvariantCulture) : "";
            return ok;
        }

        public static bool IsValidFormat(string format)
        {
            if (string.IsNullOrWhiteSpace(format)) return false;
            try
            {
                new DateOnly(DefaultYear, 1, 1).ToString(format, CultureInfo.InvariantCulture);
                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }

    public sealed record DateRecord(string Source, string Day, string Month, string Normalized, string Status, string Result);

    public static class DateNormalizer
    {
        public const string Recognized = "розпізнано";
        public const string InvalidDate = "некоректна дата";
        public const string NotRecognized = "не розпізнано";
        public const string UnknownMonth = "невідомий місяць";

        private const string Separator = @"(?:[.,] ?|[ _-])";

        private static readonly Regex Pattern = new(
            $@"(?<![\p{{L}}\d])(?:(?<day>[0-9]{{1,2}}){Separator}(?<month>{MonthCatalog.Alternation})" +
            $@"|(?<month>{MonthCatalog.Alternation}){Separator}(?<day>[0-9]{{1,2}}))(?![\p{{L}}\d])",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled,
            TimeSpan.FromSeconds(1));

        private static readonly Regex LooseDayFirst = new(
            $@"(?<![\p{{L}}\d])(?<day>[0-9]{{1,2}})(?<sep>{Separator})(?<word>\p{{L}}{{2,}})(?![\p{{L}}\d])",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled,
            TimeSpan.FromSeconds(1));

        private static readonly Regex LooseWordFirst = new(
            $@"(?<![\p{{L}}\d])(?<word>\p{{L}}{{2,}})(?<sep>{Separator})(?<day>[0-9]{{1,2}})(?![\p{{L}}\d])",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled,
            TimeSpan.FromSeconds(1));

        public static DateRecord Process(string line, int year = DateValidator.DefaultYear, string format = DateValidator.DefaultFormat)
        {
            Match match = Pattern.Match(line);
            if (!match.Success) return ProcessUnknown(line);

            string result = Pattern.Replace(line, m => Evaluate(m, year, format));
            string day = match.Groups["day"].Value, month = match.Groups["month"].Value;
            bool ok = DateValidator.TryNormalize(day, MonthCatalog.Abbreviation(month), out string normalized, year, format);
            return new DateRecord(line, day, month, normalized, ok ? Recognized : InvalidDate, result);
        }

        private static DateRecord ProcessUnknown(string line)
        {
            Match? loose = new[] { LooseDayFirst.Match(line), LooseWordFirst.Match(line) }
                .Where(m => m.Success)
                .OrderBy(m => m.Groups["sep"].Value == " " ? 1 : 0)
                .ThenBy(m => m.Index)
                .FirstOrDefault();
            return loose != null
                ? new DateRecord(line, loose.Groups["day"].Value, loose.Groups["word"].Value, "", UnknownMonth, line)
                : new DateRecord(line, "", "", "", NotRecognized, line);
        }

        private static string Evaluate(Match match, int year, string format) =>
            DateValidator.TryNormalize(match.Groups["day"].Value,
                MonthCatalog.Abbreviation(match.Groups["month"].Value), out string normalized, year, format)
                ? normalized
                : match.Value;
    }
}
