using System.Text.RegularExpressions;
using Althes.Domain;

namespace Althes.Memory;

public sealed record ParsedChapter(int Number, string Title, IReadOnlyList<Turn> Turns);

public static partial class ChapterMarkdownParser
{
    [GeneratedRegex(@"^##\s+Turno\s+(\d+)\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase)]
    private static partial Regex TurnHeaderRegex();

    [GeneratedRegex(@"^#\s+(.+?)\s*$", RegexOptions.Multiline)]
    private static partial Regex TitleRegex();

    [GeneratedRegex(@"^chapter:\s*(\d+)\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase)]
    private static partial Regex FrontmatterChapterRegex();

    public static ParsedChapter Parse(string markdown, string chapterId, int? fallbackChapterNumber = null)
    {
        var numMatch = FrontmatterChapterRegex().Match(markdown);
        int chapterNumber = numMatch.Success
            ? int.Parse(numMatch.Groups[1].Value)
            : fallbackChapterNumber ?? throw new FormatException("Chapter number not found in frontmatter.");

        var titleMatch = TitleRegex().Match(markdown);
        string title = titleMatch.Success ? titleMatch.Groups[1].Value.Trim() : $"Capítulo {chapterNumber}";

        var headers = TurnHeaderRegex().Matches(markdown);
        var turns = new List<Turn>(headers.Count);

        for (int i = 0; i < headers.Count; i++)
        {
            int turnNumber = int.Parse(headers[i].Groups[1].Value);
            int bodyStart = headers[i].Index + headers[i].Length;
            int bodyEnd = (i + 1 < headers.Count) ? headers[i + 1].Index : markdown.Length;
            string body = markdown[bodyStart..bodyEnd].Trim();

            var (playerText, narratorText) = SplitPlayerAndNarrator(body);
            turns.Add(new Turn
            {
                Id = $"{chapterId}-t{turnNumber:D3}",
                ChapterId = chapterId,
                TurnNumber = turnNumber,
                PlayerText = playerText,
                NarratorText = narratorText
            });
        }

        return new ParsedChapter(chapterNumber, title, turns);
    }

    private static (string Player, string Narrator) SplitPlayerAndNarrator(string body)
    {
        const string playerMarker = "**Jugador:**";
        const string narratorMarker = "**Narrador:**";

        int pIdx = body.IndexOf(playerMarker, StringComparison.OrdinalIgnoreCase);
        int nIdx = body.IndexOf(narratorMarker, StringComparison.OrdinalIgnoreCase);

        if (pIdx >= 0 && nIdx > pIdx)
        {
            var player = body[(pIdx + playerMarker.Length)..nIdx].Trim();
            var narrator = body[(nIdx + narratorMarker.Length)..].Trim();
            return (player, narrator);
        }

        if (nIdx >= 0)
        {
            return (string.Empty, body[(nIdx + narratorMarker.Length)..].Trim());
        }

        return (string.Empty, body.Trim());
    }
}
