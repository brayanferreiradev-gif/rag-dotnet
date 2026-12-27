# Avaliação da busca

- busca Hybrid · título no trecho: não · rerank: não
- Embeddings: Ollama (nomic-embed-text)
- TopK 4 · MinScore 0,35 · 17 documentos, 30 trechos

| Conjunto | Perguntas | Certo em 1º | Certo no top 4 | MRR |
|---|--:|--:|--:|--:|
| Difíceis | 22 | 68% (15/22) | 91% (20/22) | 0,78 |
| Originais | 18 | 94% (17/18) | 100% (18/18) | 0,97 |
| Total | 40 | 80% (32/40) | 95% (38/40) | 0,86 |

## Perguntas em que o trecho certo não veio em 1º

- TX-200 mostrando E07, o que faço? (posição 2)
- TX-450 mostrando E07, o que faço? (não veio)
- M10 mostrando E07, o que faço? (posição 4)
- TX-200 mostrando E12, o que faço? (posição 2)
- TX-450 mostrando E12, o que faço? (posição 3)
- O VT-60 é de qual voltagem? (posição 2)
- Quanto tempo tenho de almoço? (não veio)
- O sistema caiu a internet. Consigo continuar vendendo? (posição 2)
