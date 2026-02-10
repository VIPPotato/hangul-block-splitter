using System.Text;

namespace HangulBlockSplitter.WinForms;

internal readonly record struct SplitOptions(bool SplitComplexLetters, bool InsertSpacesBetweenLetters);

internal static class HangulSplitter
{
    private const int SBase = 0xAC00;
    private const int SEnd = 0xD7A3;
    private const int LCount = 19;
    private const int VCount = 21;
    private const int TCount = 28;
    private const int NCount = VCount * TCount; // 588

    private static readonly string[] LeadingCompat =
    [
        "ㄱ",
        "ㄲ",
        "ㄴ",
        "ㄷ",
        "ㄸ",
        "ㄹ",
        "ㅁ",
        "ㅂ",
        "ㅃ",
        "ㅅ",
        "ㅆ",
        "ㅇ",
        "ㅈ",
        "ㅉ",
        "ㅊ",
        "ㅋ",
        "ㅌ",
        "ㅍ",
        "ㅎ",
    ];

    private static readonly string[] VowelCompat =
    [
        "ㅏ",
        "ㅐ",
        "ㅑ",
        "ㅒ",
        "ㅓ",
        "ㅔ",
        "ㅕ",
        "ㅖ",
        "ㅗ",
        "ㅘ",
        "ㅙ",
        "ㅚ",
        "ㅛ",
        "ㅜ",
        "ㅝ",
        "ㅞ",
        "ㅟ",
        "ㅠ",
        "ㅡ",
        "ㅢ",
        "ㅣ",
    ];

    private static readonly string[] TrailingCompat =
    [
        "",
        "ㄱ",
        "ㄲ",
        "ㄳ",
        "ㄴ",
        "ㄵ",
        "ㄶ",
        "ㄷ",
        "ㄹ",
        "ㄺ",
        "ㄻ",
        "ㄼ",
        "ㄽ",
        "ㄾ",
        "ㄿ",
        "ㅀ",
        "ㅁ",
        "ㅂ",
        "ㅄ",
        "ㅅ",
        "ㅆ",
        "ㅇ",
        "ㅈ",
        "ㅊ",
        "ㅋ",
        "ㅌ",
        "ㅍ",
        "ㅎ",
    ];

    private static readonly Dictionary<char, string> ComplexCompatMap = new()
    {
        // Double consonants
        ['ㄲ'] = "ㄱㄱ",
        ['ㄸ'] = "ㄷㄷ",
        ['ㅃ'] = "ㅂㅂ",
        ['ㅆ'] = "ㅅㅅ",
        ['ㅉ'] = "ㅈㅈ",

        // Complex vowels
        ['ㅘ'] = "ㅗㅏ",
        ['ㅙ'] = "ㅗㅐ",
        ['ㅚ'] = "ㅗㅣ",
        ['ㅝ'] = "ㅜㅓ",
        ['ㅞ'] = "ㅜㅔ",
        ['ㅟ'] = "ㅜㅣ",
        ['ㅢ'] = "ㅡㅣ",

        // Final consonant clusters
        ['ㄳ'] = "ㄱㅅ",
        ['ㄵ'] = "ㄴㅈ",
        ['ㄶ'] = "ㄴㅎ",
        ['ㄺ'] = "ㄹㄱ",
        ['ㄻ'] = "ㄹㅁ",
        ['ㄼ'] = "ㄹㅂ",
        ['ㄽ'] = "ㄹㅅ",
        ['ㄾ'] = "ㄹㅌ",
        ['ㄿ'] = "ㄹㅍ",
        ['ㅀ'] = "ㄹㅎ",
        ['ㅄ'] = "ㅂㅅ",
    };

    private readonly record struct Unit(string Text, bool IsWhitespace, bool IsHangulLetter);

    private static bool IsHangulSyllable(int scalarValue) => scalarValue >= SBase && scalarValue <= SEnd;

    public static string Split(string input, SplitOptions options)
    {
        if (string.IsNullOrEmpty(input)) return string.Empty;

        var units = new List<Unit>(input.Length);
        foreach (var rune in input.EnumerateRunes())
        {
            var scalarValue = rune.Value;
            if (!IsHangulSyllable(scalarValue))
            {
                units.Add(new Unit(rune.ToString(), Rune.IsWhiteSpace(rune), false));
                continue;
            }

            var sIndex = scalarValue - SBase;
            var lIndex = sIndex / NCount;
            var vIndex = (sIndex % NCount) / TCount;
            var tIndex = sIndex % TCount;

            if (lIndex < 0 || lIndex >= LCount)
            {
                units.Add(new Unit(rune.ToString(), Rune.IsWhiteSpace(rune), false));
                continue;
            }

            units.Add(new Unit(LeadingCompat[lIndex], false, true));
            units.Add(new Unit(VowelCompat[vIndex], false, true));
            if (tIndex != 0) units.Add(new Unit(TrailingCompat[tIndex], false, true));
        }

        if (options.SplitComplexLetters)
        {
            var expanded = new List<Unit>(units.Count);
            foreach (var unit in units)
            {
                if (!unit.IsHangulLetter || unit.Text.Length != 1)
                {
                    expanded.Add(unit);
                    continue;
                }

                var ch = unit.Text[0];
                if (!ComplexCompatMap.TryGetValue(ch, out var mapped))
                {
                    expanded.Add(unit);
                    continue;
                }

                foreach (var mappedCh in mapped)
                {
                    expanded.Add(new Unit(mappedCh.ToString(), false, true));
                }
            }

            units = expanded;
        }

        if (!options.InsertSpacesBetweenLetters)
        {
            var output = new StringBuilder(capacity: input.Length + (input.Length / 2));
            foreach (var unit in units) output.Append(unit.Text);
            return output.ToString();
        }

        var spacedOutput = new StringBuilder(capacity: input.Length + input.Length);
        var previousWasHangulLetter = false;
        foreach (var unit in units)
        {
            if (unit.IsWhitespace)
            {
                spacedOutput.Append(unit.Text);
                previousWasHangulLetter = false;
                continue;
            }

            if (unit.IsHangulLetter && previousWasHangulLetter) spacedOutput.Append(' ');
            spacedOutput.Append(unit.Text);
            previousWasHangulLetter = unit.IsHangulLetter;
        }

        return spacedOutput.ToString();
    }
}
