using System.Globalization;
using System.Text;

namespace RagApi.Rag;

/// <summary>
/// Busca por palavra-chave (BM25) e a fusão com a busca vetorial (Reciprocal Rank Fusion).
/// O vetor entende o sentido; a palavra-chave acerta códigos como "E07" ou "TX-450".
/// </summary>
public static class Keyword
{
    private const double K1 = 1.2, B = 0.75;

    public static List<string> Tokenize(string text)
    {
        var sb = new StringBuilder();
        foreach (var c in text.ToLowerInvariant().Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
            // "TX-450" vira "tx450": o hífen não pode separar o código.
            if (c == '-') continue;
            sb.Append(char.IsLetterOrDigit(c) ? c : ' ');
        }
        return sb.ToString().Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Where(t => !StopWords.Contains(t)).ToList();
    }

    private static readonly HashSet<string> StopWords =
        "a o as os um uma de da do das dos em no na nos nas e ou que com por para pra se ao como qual quais quando quanto eu meu minha".Split(' ').ToHashSet();

    /// <summary>Devolve os índices dos textos que têm alguma palavra da pergunta, do melhor para o pior.</summary>
    public static List<int> Rank(string query, IReadOnlyList<string> texts)
    {
        var docs = texts.Select(Tokenize).ToList();
        if (docs.Count == 0) return [];
        var average = Math.Max(1, docs.Average(d => d.Count));
        var terms = Tokenize(query).Distinct().ToList();
        var df = terms.ToDictionary(t => t, t => docs.Count(d => d.Contains(t)));

        return docs
            .Select((d, i) => (i, score: terms.Sum(t =>
            {
                var tf = d.Count(x => x == t);
                if (tf == 0) return 0;
                var idf = Math.Log(1 + (docs.Count - df[t] + 0.5) / (df[t] + 0.5));
                return idf * tf * (K1 + 1) / (tf + K1 * (1 - B + B * d.Count / average));
            })))
            .Where(x => x.score > 0)
            .OrderByDescending(x => x.score)
            .Select(x => x.i)
            .ToList();
    }

    /// <summary>RRF: cada lista dá 1/(60 + posição) pontos; quem vai bem nas duas sobe.</summary>
    public static List<T> Fuse<T>(IReadOnlyList<T> first, IReadOnlyList<T> second) where T : notnull
    {
        var score = new Dictionary<T, double>();
        foreach (var list in new[] { first, second })
            for (var i = 0; i < list.Count; i++)
                score[list[i]] = score.GetValueOrDefault(list[i]) + 1.0 / (60 + i + 1);
        return score.OrderByDescending(x => x.Value).Select(x => x.Key).ToList();
    }
}
