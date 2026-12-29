using System.Linq;
using System.Text.RegularExpressions;

namespace PM05_v09.Services
{
    internal static class InputValidation
    {
        private static readonly Regex NamePattern =
            new Regex(@"\A\p{L}[\p{L}\p{M}]*(?:(?:[ \u00A0]+|[-'’])\p{L}[\p{L}\p{M}]*)*\z");

        private static readonly Regex LoginPattern = new Regex(@"\A[A-Za-z0-9_]{3,30}\z");

        private static readonly Regex PhonePattern =
            new Regex(@"\A\+?(?:[0-9]+|\([0-9]+\))(?:(?:[ -]?[0-9]+)|(?:[ -]?\([0-9]+\)))*\z");

        public const int MaxNameLength = 100;
        public const int MaxPhoneLength = 40;
        public const int MaxLoginLength = 30;

        public static bool IsFullName(string value) =>
            !string.IsNullOrEmpty(value) && value.Length <= MaxNameLength && NamePattern.IsMatch(value);

        public static bool IsLogin(string value) => value != null && LoginPattern.IsMatch(value);

        public static bool IsPhone(string value)
        {
            if (string.IsNullOrEmpty(value)) return true;
            if (value.Length > MaxPhoneLength) return false;
            var digits = value.Count(c => c >= '0' && c <= '9');
            return digits >= 7 && digits <= 15 && PhonePattern.IsMatch(value);
        }
    }
}
