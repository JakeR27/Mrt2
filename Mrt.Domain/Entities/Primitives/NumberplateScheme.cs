using System.Text.RegularExpressions;

namespace Mrt.Domain.Entities.Primitives
{
    public struct NumberplateScheme
    {
        private static readonly Regex HexColorRegex = new Regex(@"^#[0-9A-Fa-f]{6}$", RegexOptions.Compiled);

        private string _numberColour;
        private string _plateColour;

        public string NumberColour => _numberColour;
        public string PlateColour => _plateColour;

        public NumberplateScheme(string numberColour, string plateColour)
        {
            if (!IsValidHexColor(numberColour))
                throw new ArgumentException("Number colour must be a valid hex color in format #rrggbb", nameof(numberColour));

            if (!IsValidHexColor(plateColour))
                throw new ArgumentException("Plate colour must be a valid hex color in format #rrggbb", nameof(plateColour));

            _numberColour = numberColour;
            _plateColour = plateColour;
        }

        public static implicit operator NumberplateScheme((string s1, string s2) colors) => new(colors.s1, colors.s2);

        private static bool IsValidHexColor(string color)
        {
            return !string.IsNullOrWhiteSpace(color) && HexColorRegex.IsMatch(color);
        }

        public override string ToString()
        {
            return $"{_numberColour} on {_plateColour}";
        }
    }
}
