# Avaliação da busca

- busca Vector · título no trecho: sim · rerank: não
- Embeddings: Ollama (nomic-embed-text)
- TopK 4 · MinScore 0,35 · 17 documentos, 30 trechos

| Conjunto | Perguntas | Certo em 1º | Certo no top 4 | MRR |
|---|--:|--:|--:|--:|
| Difíceis | 22 | 68% (15/22) | 91% (20/22) | 0,77 |
| Originais | 18 | 56% (10/18) | 94% (17/18) | 0,73 |
| Total | 40 | 63% (25/40) | 93% (37/40) | 0,75 |

## Perguntas em que o trecho certo não veio em 1º

- TX-450 mostrando E03, o que faço? (posição 3)
- Deu rejeição 806 na nota, como resolvo? (posição 2)
- Como reimprimo o último cupom? (não veio)
- O VT-60 é de qual voltagem? (posição 2)
- De quanto em quanto tempo descalcifico a CF-30? (posição 3)
- A prateleira mostra um valor e o caixa cobra outro. Qual vale? (posição 4)
- Quanto tempo tenho de almoço? (não veio)
- Posso trocar uma peça íntima que não serviu? (posição 2)
- Como lanço várias unidades do mesmo produto no PDV? (não veio)
- Como cancelo um item antes de finalizar a venda? (posição 2)
- Em quantas vezes posso parcelar no cartão de crédito? (posição 2)
- Quando preciso fazer sangria do caixa? (posição 2)
- Como faço o fechamento do caixa no fim do turno? (posição 3)
- O sistema caiu a internet. Consigo continuar vendendo? (posição 2)
- Como altero o preço de um produto? (posição 4)
