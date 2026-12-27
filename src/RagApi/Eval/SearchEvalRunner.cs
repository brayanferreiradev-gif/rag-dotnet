using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using RagApi.Rag;

namespace RagApi.Eval;

/// <summary>
/// Mede só a busca, sem chamar o LLM: o trecho certo veio? Em que posição?
/// Junta o gabarito difícil (eval/busca.json, que exige o trecho exato) com as
/// perguntas sem histórico do gabarito original (que exigem o documento certo).
/// Uso: dotnet run -- eval --busca
/// </summary>
public static class SearchEvalRunner
{
    private sealed record Question(
        [property: JsonPropertyName("id")] string Id,
        [property: JsonPropertyName("pergunta")] string Pergunta,
        [property: JsonPropertyName("fonte")] string? Fonte,
        [property: JsonPropertyName("trecho")] string? Trecho,
        [property: JsonPropertyName("historico")] List<ChatTurn>? Historico);

    /// <param name="Posicao">1 = veio em primeiro; 0 = não veio.</param>
    private sealed record Item(Question Q, bool Dificil, int Posicao);

    public static async Task<int> RunAsync(IServiceProvider services, ServiceRegistration.Providers providers)
    {
        var config = services.GetRequiredService<IConfiguration>();
        var o = services.GetRequiredService<IOptions<RagOptions>>().Value;
        using var scope = services.CreateScope();
        var rag = scope.ServiceProvider.GetRequiredService<RagService>();

        var ingested = await rag.IngestFolderAsync();
        var mode = $"busca {o.Search} · título no trecho: {(o.TitleInChunks ? "sim" : "não")} · rerank: {(o.Rerank ? "sim" : "não")}";
        Console.WriteLine($"{ingested.Count} arquivos, {ingested.Sum(i => i.Chunks)} trechos · {mode}");

        var original = Path.GetFullPath(config["Eval:QuestionsPath"] ?? "eval/perguntas.json");
        var hard = Path.Combine(Path.GetDirectoryName(original)!, "busca.json");

        var items = new List<Item>();
        foreach (var (path, dificil) in new[] { (hard, true), (original, false) })
        {
            var questions = JsonSerializer.Deserialize<List<Question>>(await File.ReadAllTextAsync(path))!;
            foreach (var q in questions.Where(q => q.Fonte is not null && q.Historico is null or { Count: 0 }))
            {
                var hits = await rag.RetrieveAsync(q.Pergunta);
                var index = hits.ToList().FindIndex(h =>
                    h.Source == q.Fonte && (q.Trecho is null || h.Text.Contains(q.Trecho, StringComparison.OrdinalIgnoreCase)));
                items.Add(new Item(q, dificil, index + 1));
            }
        }

        var md = new StringBuilder($"# Avaliação da busca\n\n- {mode}\n- Embeddings: {providers.Embeddings} ({providers.EmbeddingModel})\n");
        md.Append($"- TopK {o.TopK} · MinScore {o.MinScore} · {ingested.Count} documentos, {ingested.Sum(i => i.Chunks)} trechos\n\n");
        md.Append($"| Conjunto | Perguntas | Certo em 1º | Certo no top {o.TopK} | MRR |\n|---|--:|--:|--:|--:|\n");
        foreach (var (name, set) in new[] { ("Difíceis", items.Where(i => i.Dificil).ToList()), ("Originais", items.Where(i => !i.Dificil).ToList()), ("Total", items) })
            md.Append($"| {name} | {set.Count} | {Pct(set.Count(i => i.Posicao == 1), set.Count)} | {Pct(set.Count(i => i.Posicao > 0), set.Count)} | {set.Average(i => i.Posicao > 0 ? 1.0 / i.Posicao : 0):0.00} |\n");

        Console.WriteLine(md.ToString());

        md.Append("\n## Perguntas em que o trecho certo não veio em 1º\n\n");
        foreach (var i in items.Where(i => i.Posicao != 1))
            md.Append($"- {i.Q.Pergunta} ({(i.Posicao == 0 ? "não veio" : $"posição {i.Posicao}")})\n");

        var dir = Path.GetFullPath(config["Eval:ResultsPath"] ?? "eval/resultados");
        Directory.CreateDirectory(dir);
        var suffix = $"{o.Search}{(o.TitleInChunks ? "-titulo" : "")}{(o.Rerank ? "-rerank" : "")}".ToLowerInvariant();
        await File.WriteAllTextAsync(Path.Combine(dir, $"busca_{suffix}.md"), md.ToString());
        return 0;
    }

    private static string Pct(int ok, int total) => $"{100.0 * ok / total:0}% ({ok}/{total})";
}
