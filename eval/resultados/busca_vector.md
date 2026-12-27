# Avaliação da busca

- busca Vector · título no trecho: não · rerank: não
- Embeddings: Ollama (nomic-embed-text)
- TopK 4 · MinScore 0,35 · 17 documentos, 30 trechos

| Conjunto | Perguntas | Certo em 1º | Certo no top 4 | MRR |
|---|--:|--:|--:|--:|
| Difíceis | 22 | 41% (9/22) | 68% (15/22) | 0,54 |
| Originais | 18 | 61% (11/18) | 100% (18/18) | 0,77 |
| Total | 40 | 50% (20/40) | 83% (33/40) | 0,64 |

## Perguntas em que o trecho certo não veio em 1º

- TX-200 mostrando E07, o que faço? (não veio)
- TX-450 mostrando E07, o que faço? (não veio)
- M10 mostrando E07, o que faço? (não veio)
- TX-200 mostrando E12, o que faço? (não veio)
- TX-450 mostrando E12, o que faço? (não veio)
- Deu rejeição 778 na nota, como resolvo? (posição 2)
- Deu rejeição 806 na nota, como resolvo? (posição 2)
- Deu rejeição 897 na nota, como resolvo? (posição 3)
- Como reimprimo o último cupom? (não veio)
- O VT-60 é de qual voltagem? (posição 2)
- De quanto em quanto tempo descalcifico a CF-30? (posição 2)
- A prateleira mostra um valor e o caixa cobra outro. Qual vale? (posição 2)
- Quanto tempo tenho de almoço? (não veio)
- Posso trocar uma peça íntima que não serviu? (posição 2)
- Paguei com PIX. Em quanto tempo recebo o estorno? (posição 2)
- Como lanço várias unidades do mesmo produto no PDV? (posição 4)
- Quando preciso fazer sangria do caixa? (posição 3)
- Como faço o fechamento do caixa no fim do turno? (posição 3)
- O sistema caiu a internet. Consigo continuar vendendo? (posição 2)
- Qual o horário de atendimento do suporte técnico? (posição 2)
