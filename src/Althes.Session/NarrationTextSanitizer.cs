namespace Althes.Session;

/// <summary>
/// Cleans up narrator output when the model hits the token ceiling (finish_reason == "length"),
/// trimming any trailing incomplete sentence or word back to the last clean sentence boundary.
/// </summary>
public static class NarrationTextSanitizer
{
    private static readonly char[] SentenceEndChars = ['.', '!', '?', '…'];
    private static readonly char[] TrailingClosers = ['"', '\'', '”', '’', '»', ')', ']', '*', '_', '—'];

    public static string TrimIncompleteEnding(string text, string? finishReason)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        var trimmed = text.Trim();

        // Only trim when generation actually hit the max_tokens limit.
        if (!string.Equals(finishReason, "length", StringComparison.OrdinalIgnoreCase))
            return trimmed;

        if (EndsWithCompleteSentence(trimmed))
            return trimmed;

        // Scan backward for the last valid sentence boundary.
        int bestEnd = FindLastSentenceEnd(trimmed);
        if (bestEnd > 0 && IsAcceptableRetention(trimmed.Length, bestEnd))
            return trimmed[..bestEnd].TrimEnd();

        // Fallback: last paragraph break.
        int lastPara = trimmed.LastIndexOf("\n\n", StringComparison.Ordinal);
        if (lastPara > 0 && IsAcceptableRetention(trimmed.Length, lastPara))
            return trimmed[..lastPara].TrimEnd();

        return trimmed;
    }

    private static bool EndsWithCompleteSentence(string text)
    {
        int i = text.Length - 1;
        while (i >= 0 && Array.IndexOf(TrailingClosers, text[i]) >= 0)
            i--;

        if (i < 0)
            return false;

        return Array.IndexOf(SentenceEndChars, text[i]) >= 0;
    }

    private static int FindLastSentenceEnd(string text)
    {
        for (int i = text.Length - 1; i >= 0; i--)
        {
            char ch = text[i];
            if (Array.IndexOf(SentenceEndChars, ch) < 0)
                continue;

            // Skip decimal numbers like "3.5" or "7.412"
            if (ch == '.' && i > 0 && i + 1 < text.Length && char.IsDigit(text[i - 1]) && char.IsDigit(text[i + 1]))
                continue;

            // Advance past consecutive sentence punctuation (e.g. "...", "?!", "?!")
            int end = i + 1;
            while (end < text.Length && Array.IndexOf(SentenceEndChars, text[end]) >= 0)
                end++;

            // Advance past closing quotes, parentheses, markdown emphasis, or dialogue dashes
            while (end < text.Length && Array.IndexOf(TrailingClosers, text[end]) >= 0)
                end++;

            // Must be followed by whitespace/newline or end of text to be a true sentence boundary
            if (end == text.Length || char.IsWhiteSpace(text[end]))
                return end;
        }

        return -1;
    }

    private static bool IsAcceptableRetention(int originalLength, int keptLength)
        => keptLength >= 80 || (originalLength > 0 && (double)keptLength / originalLength >= 0.35);
}
