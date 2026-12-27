# Avaliação da busca

- busca Hybrid · título no trecho: sim · rerank: não
- Embeddings: Ollama (nomic-embed-text)
- TopK 4 · MinScore 0,35 · 17 documentos, 30 trechos

| Conjunto | Perguntas | Certo em 1º | Certo no top 4 | MRR |
|---|--:|--:|--:|--:|
| Difíceis | 22 | 91% (20/22) | 95% (21/22) | 0,93 |
| Originais | 18 | 72% (13/18) | 100% (18/18) | 0,85 |
| Total | 40 | 83% (33/40) | 98% (39/40) | 0,89 |

## Perguntas em que o trecho certo não veio em 1º

- O VT-60 é de qual voltagem? (posição 2)
- Quanto tempo tenho de almoço? (não veio)
- Como lanço várias unidades do mesmo produto no PDV? (posição 4)
- Como cancelo um item antes de finalizar a venda? (posição 2)
- Em quantas vezes posso parcelar no cartão de crédito? (posição 2)
- Quando preciso fazer sangria do caixa? (posição 2)
- Como faço o fechamento do caixa no fim do turno? (posição 2)
