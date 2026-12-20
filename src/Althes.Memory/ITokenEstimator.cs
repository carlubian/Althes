namespace Althes.Memory;

public interface ITokenEstimator
{
    int EstimateTokens(string? text);
}

/// <summary>
/// Conservative deterministic token estimator for Spanish and English text (~3.5 chars/token).
/// </summary>
public sealed class HeuristicTokenEstimator : ITokenEstimator
{
    private readonly double _charsPerToken;

    public HeuristicTokenEstimator(double charsPerToken = 3.5)
    {
        _charsPerToken = charsPerToken > 0 ? charsPerToken : 3.5;
    }

    public int EstimateTokens(string? text)
    {
        if (string.IsNullOrEmpty(text))
            return 0;
        return (int)Math.Ceiling(text.Length / _charsPerToken);
    }
}
