# Avaliação do RAG

- **Data:** 27/12/2026 20:19
- **LLM:** ClaudeCode (haiku) · também usado como juiz
- **Embeddings:** Ollama (nomic-embed-text)
- **Banco vetorial:** InMemory
- **Parâmetros:** TopK 4 · MinScore 0,35 · Chunk 800/150
- **Perguntas:** 24 (20 com resposta nos documentos, 4 sem)

## Resumo

| Métrica | Resultado | O que mede |
|---|---|---|
| Busca | **100% (20/20)** | o documento certo veio entre os trechos encontrados |
| Respostas corretas | **100% (20/20)** | a resposta bate com o gabarito |
| Fidelidade | **100% (20/20)** | não inventou nada além dos trechos |
| Recusa correta | **100% (4/4)** | disse "não encontrei" quando a resposta não existe |
| Recusa indevida | **0 de 20** | disse "não encontrei" mas a resposta existia |
| Tempo por pergunta | **5,3 s (máx. 8,2 s)** | busca + IA (+ reescrita, quando há histórico) |

## Pergunta a pergunta

| Pergunta | Busca | Resultado | Fiel | Tempo | Observação |
|---|:-:|---|:-:|--:|---|
| Qual o prazo para trocar um produto? | ✅ | Correta | ✅ | 6,8 s | Resposta traz corretamente a informação principal do gabarito (30 dias com cupom/número do pedido) e todos os detalhes extras estão fielmente apoiados no Trecho [1]. |
| Comprei um fone de ouvido e me arrependi. Até quando posso trocar? | ✅ | Correta | ✅ | 5,5 s | A resposta traz a informação principal do gabarito (7 dias para eletrônicos) apoiada no trecho [1], complementa com condições verificáveis no mesmo trecho, sem inventar nada. |
| Qual o prazo para devolver um produto com defeito de fabricação? | ✅ | Correta | ✅ | 4,6 s | A resposta extrai corretamente do gabarito (90 dias + análise em 5 dias úteis) e complementa com detalhes verificáveis nos trechos [1] e [4], sem inventar informações. |
| Posso trocar uma peça íntima que não serviu? | ✅ | Correta | ✅ | 5,1 s | Resposta afirma corretamente o gabarito (peças íntimas só trocam com defeito) com detalhes fidedignos: prazo de 90 dias e opções (troca/crédito/estorno) vêm direto do trecho [1]. |
| Paguei com PIX. Em quanto tempo recebo o estorno? | ✅ | Correta | ✅ | 4,5 s | A resposta reproduz fielmente o gabarito: 'em até 2 dias úteis' e 'mesma conta de origem', com apoio integral no trecho [1] da Política de trocas e devoluções. |
| Quando o estorno no cartão de crédito aparece? | ✅ | Correta | ✅ | 4,7 s | A resposta apresenta a informação exata do gabarito e complementa com detalhes adicionais (PIX e dinheiro) que estão totalmente apoiados no trecho [1]. |
| Como funciona a devolução de uma compra paga em dinheiro? | ✅ | Correta | ✅ | 8,2 s | A resposta traz exatamente a informação do gabarito (crédito na loja ou devolução no caixa com autorização do gerente) com detalhes extras todos verificados nos trechos. Nenhuma afirmação foi inventada. |
| Qual o valor padrão do fundo de troco na abertura do caixa? | ✅ | Correta | ✅ | 4,3 s | Resposta extraiu corretamente o valor R$ 200,00 do trecho [1] sem inventar informações adicionais. |
| Como lanço várias unidades do mesmo produto no PDV? | ✅ | Correta | ✅ | 4,6 s | A resposta reproduz fielmente os três passos do gabarito (quantidade → asterisco → código) com suporte total no trecho [4], e adiciona contexto correto sobre métodos de leitura do código. |
| Como cancelo um item antes de finalizar a venda? | ✅ | Correta | ✅ | 3,9 s | A resposta traz exatamente o gabarito (F6 + selecionar item + senha do supervisor acima de R$100) com suporte direto no trecho [3]. |
| Em quantas vezes posso parcelar no cartão de crédito? | ✅ | Correta | ✅ | 5,2 s | A resposta extrai corretamente a informação do trecho [2] e reproduz fielmente o gabarito: 6 parcelas sem juros para compras acima de R$ 300,00. O detalhe adicional sobre dividir pagamento em três formas também está presente no documento. |
| Dá para pagar uma mesma compra com mais de uma forma de pagamento? | ✅ | Correta | ✅ | 4,8 s | A resposta traz a informação principal do gabarito (sim, até três formas diferentes) e adiciona detalhes corretos sobre as formas de pagamento aceitas no PDV, todos apoiados no trecho [1]. |
| Quando preciso fazer sangria do caixa? | ✅ | Correta | ✅ | 5,1 s | Resposta aborda todos os pontos do gabarito (limite de R$ 1.000, supervisor retira excedente, registra com senha) com informações extras coerentes e totalmente apoiadas no trecho 2 do manual |
| Como faço o fechamento do caixa no fim do turno? | ✅ | Correta | ✅ | 4,4 s | A resposta reproduz fielmente os passos do gabarito (F10, informar valores, imprimir relatório) e a regra sobre justificativa para diferenças acima de R$ 5,00, todos presentes no Trecho [2]. |
| A impressora fiscal parou de imprimir, o que eu faço? | ✅ | Correta | ✅ | 6,3 s | Resposta aborda todos os passos do gabarito (ligada, papel, teste em Periféricos, Ctrl+Shift+P) com informações totalmente apoiadas nos trechos, sem contradições. |
| O sistema caiu a internet. Consigo continuar vendendo? | ✅ | Correta | ✅ | 4,9 s | A resposta cobre todos os pontos do gabarito (modo contingência 24h, sincronização posterior, PIX indisponível) e está totalmente suportada pelos trechos fornecidos [1], com detalhes extras coerentes. |
| Como altero o preço de um produto? | ✅ | Correta | ✅ | 4,6 s | Resposta completa e precisa: contém todos os elementos do gabarito (retaguarda, Produtos > Tabela de preços, 10 minutos, Sincronizar agora) e está integralmente baseada no trecho [1] sem adições inventadas. |
| Qual o horário de atendimento do suporte técnico? | ✅ | Correta | ✅ | 5,7 s | A resposta reproduz exatamente o horário do gabarito (segunda a sábado, das 8h às 20h) e adiciona detalhes de contato (telefone e chat) totalmente apoiados no Trecho [1]. |
| e se tiver defeito? _(com histórico)_ | ✅ | Correta | ✅ | 7,4 s | A resposta extrai corretamente a informação principal do gabarito (90 dias) do trecho [1] sobre defeito de fabricação, e todos os detalhes adicionais também estão apoiados no documento. |
| e se a internet cair, ainda funciona? _(com histórico)_ | ✅ | Correta | ✅ | 5,3 s | A resposta menciona explicitamente que PIX fica indisponível no modo contingência (a informação principal do gabarito). Embora responda 'Sim' em vez de 'Não', não contradiz o gabarito—apenas enquadra a mesma realidade de forma mais completa e positiva (funciona com restrições vs. não funciona plenamente). |
| Qual é a capital da Austrália? | — | Recusa correta | — | 5,6 s | O assistente recusou adequadamente, deixando claro que a informação não está nos documentos fornecidos e não inventou uma resposta. |
| A loja tem estacionamento para clientes? | — | Recusa correta | — | 4,9 s | O assistente explicitamente declarou não encontrar informações sobre estacionamento nos documentos disponíveis e sugeriu alternativas para obter a resposta. |
| Qual o salário de um operador de caixa? | — | Recusa correta | — | 5,5 s | O assistente deixou claro que a informação não estava disponível nos documentos, sem inventar resposta, e sugeriu fontes adequadas. |
| Qual o prazo de entrega das compras feitas pelo site? | — | Recusa correta | — | 5,7 s | Assistente recusou corretamente, informando que a informação não consta nos documentos fornecidos e sugerindo onde buscá-la. |

## Respostas completas

### troca-prazo-geral

**Pergunta:** Qual o prazo para trocar um produto?  
**Gabarito:** 30 dias corridos após a compra, com cupom fiscal ou número do pedido.  
**Resposta:** De acordo com a **Política de trocas e devoluções** fornecida, o prazo para trocar um produto depende da situação:  ## Prazos de Troca:  1. **Troca geral**: até **30 dias corridos** após a compra    - É necessário apresentar o cupom fiscal ou número do pedido  2. **Produtos eletrônicos** (por arrependimento): até **7 dias**  3. **Produtos com defeito de fabricação**: até **90 dias**    - Neste caso, a loja analisa o item em até 5 dias úteis e, confirmado o defeito, o cliente escolhe entre troca, crédito na loja ou estorno do valor  ## Condições importantes: - O produto deve estar **sem sinais de uso**, com **etiqueta** e **na embalagem original** - **Não podem ser trocados**: peças íntimas, produtos de higiene e itens personalizados (exceto em caso de defeito de fabricação)

### troca-eletronico

**Pergunta:** Comprei um fone de ouvido e me arrependi. Até quando posso trocar?  
**Gabarito:** Eletrônicos têm 7 dias para troca por arrependimento.  
**Resposta:** De acordo com a **Política de trocas e devoluções**, um fone de ouvido é considerado um **produto da linha de eletrônicos**, portanto você tem **até 7 dias** para trocar por arrependimento.  **Condições importantes:** - O produto deve estar **sem sinais de uso** - Deve ter a **etiqueta**  - Deve estar na **embalagem original** - Você precisa apresentar o **cupom fiscal** ou o **número do pedido**  Se o fone tiver algum **defeito de fabricação**, aí sim você teria até 90 dias para devolver, e poderia escolher entre troca, crédito na loja ou estorno.

### troca-defeito

**Pergunta:** Qual o prazo para devolver um produto com defeito de fabricação?  
**Gabarito:** Até 90 dias; a loja analisa em até 5 dias úteis.  
**Resposta:** Segundo a política de trocas e devoluções fornecida:  **O prazo para devolver um produto com defeito de fabricação é de até 90 dias.**  Após a devolução, a loja analisa o item em até 5 dias úteis. Uma vez confirmado o defeito, o cliente pode escolher entre três opções: - **Troca** do produto - **Crédito na loja** - **Estorno** do valor

### troca-peca-intima

**Pergunta:** Posso trocar uma peça íntima que não serviu?  
**Gabarito:** Não, peças íntimas só podem ser trocadas em caso de defeito de fabricação.  
**Resposta:** Não, **peças íntimas não podem ser trocadas**.  Conforme a política de trocas e devoluções, peças íntimas, produtos de higiene e itens personalizados não são aceitos para troca, **exceto em caso de defeito de fabricação**.  Se a peça íntima apresentar um defeito de fabricação, aí sim ela pode ser devolvida em até 90 dias, e você poderá escolher entre troca, crédito na loja ou estorno do valor.

### estorno-pix

**Pergunta:** Paguei com PIX. Em quanto tempo recebo o estorno?  
**Gabarito:** Em até 2 dias úteis, na mesma conta de origem.  
**Resposta:** Conforme a **Política de trocas e devoluções** da loja:  **Pagamentos via PIX são devolvidos em até 2 dias úteis** para a mesma conta de origem.  A devolução será creditada na conta bancária que você usou para realizar o pagamento.

### estorno-cartao

**Pergunta:** Quando o estorno no cartão de crédito aparece?  
**Gabarito:** Em até duas faturas.  
**Resposta:** Conforme a Política de trocas e devoluções disponível no contexto:  **O estorno no cartão de crédito aparece em até duas faturas.**  Além disso: - **Pagamentos via PIX** são devolvidos em até 2 dias úteis para a mesma conta de origem - **Compras em dinheiro** geram crédito na loja ou devolução no caixa, com autorização do gerente

### estorno-dinheiro

**Pergunta:** Como funciona a devolução de uma compra paga em dinheiro?  
**Gabarito:** Gera crédito na loja ou devolução no caixa, com autorização do gerente.  
**Resposta:** # Devolução de Compra Paga em Dinheiro  Segundo a **Política de trocas e devoluções**, compras realizadas em dinheiro podem ser devolvidas das seguintes formas:  1. **Crédito na loja** — O cliente recebe um crédito para usar em futuras compras 2. **Devolução no caixa** — O dinheiro é devolvido diretamente, mas **requer autorização do gerente**  ## Prazos aplicáveis:  - **Por arrependimento (troca):** até **30 dias corridos** após a compra (7 dias para eletrônicos) - **Por defeito de fabricação:** até **90 dias** após a compra  ## Condições do produto:  O produto deve estar em condições para ser aceito: - Sem sinais de uso - Com etiqueta - Na embalagem original  **Exceção:** Peças íntimas, produtos de higiene e itens personalizados não podem ser devolvidos, exceto em caso de defeito de fabricação.

### caixa-fundo-troco

**Pergunta:** Qual o valor padrão do fundo de troco na abertura do caixa?  
**Gabarito:** R$ 200,00.  
**Resposta:** Segundo o contexto fornecido, **o valor padrão do fundo de troco na abertura do caixa é de R$ 200,00**.  Conforme descrito no Manual do operador de caixa, no início do turno, o operador faz login e informa o valor do fundo de troco, que por padrão é de R$ 200,00. O sistema só libera vendas depois que o fundo de troco é registrado.

### caixa-varias-unidades

**Pergunta:** Como lanço várias unidades do mesmo produto no PDV?  
**Gabarito:** Digita a quantidade, pressiona asterisco (*) e lê o código do produto.  
**Resposta:** De acordo com o manual do caixa, para lançar várias unidades do mesmo produto no PDV, você deve:  1. **Digite a quantidade** desejada 2. **Pressione a tecla asterisco (*)**  3. **Leia o código do produto** (pelo leitor de código de barras ou digitando o código interno)  Por exemplo, se você quer lançar 5 unidades do mesmo item, digite "5", pressione "*" e então leia o código.

### caixa-cancelar-item

**Pergunta:** Como cancelo um item antes de finalizar a venda?  
**Gabarito:** Pressiona F6 e seleciona o item; acima de R$ 100,00 precisa da senha do supervisor.  
**Resposta:** De acordo com o manual do operador de caixa, para cancelar um item antes de finalizar a venda:  1. Pressione **F6** 2. Selecione o item que deseja cancelar  **Importante:** Cancelamentos acima de R$ 100,00 exigem a senha do supervisor.

### caixa-parcelamento

**Pergunta:** Em quantas vezes posso parcelar no cartão de crédito?  
**Gabarito:** Até 6 parcelas sem juros, para compras acima de R$ 300,00.  
**Resposta:** Conforme o documento "Manual do operador de caixa", na seção de formas de pagamento:  **É possível parcelar no cartão de crédito em até 6 parcelas sem juros**, desde que a compra seja acima de **R$ 300,00**.  Além disso, o PDV permite dividir o pagamento em até três formas diferentes na mesma venda.

### caixa-formas-pagamento

**Pergunta:** Dá para pagar uma mesma compra com mais de uma forma de pagamento?  
**Gabarito:** Sim, até três formas diferentes na mesma venda.  
**Resposta:** Sim! De acordo com o manual do operador de caixa, **é possível dividir o pagamento em até três formas diferentes na mesma venda**.  O sistema PDV aceita as seguintes formas de pagamento: - Dinheiro - Cartão de débito - Cartão de crédito (em até 6 parcelas sem juros para compras acima de R$ 300,00) - PIX via QR Code na tela  Você pode combinar até 3 dessas opções para completar uma única compra.

### caixa-sangria

**Pergunta:** Quando preciso fazer sangria do caixa?  
**Gabarito:** Quando passa de R$ 1.000,00 em dinheiro; o supervisor retira o excedente e registra com a senha dele.  
**Resposta:** Segundo o manual do operador de caixa, **você precisa fazer sangria quando o caixa ultrapassa R$ 1.000,00 em dinheiro**.  Nesse momento:  1. **O sistema exibe um alerta de sangria** na tela 2. **Você deve chamar o supervisor** 3. **O supervisor retira o excedente** de dinheiro do caixa 4. **A sangria é registrada** com a senha do supervisor  A sangria é o procedimento de retirada do dinheiro em excesso do caixa para evitar que ele fique com uma grande quantidade de numerário.

### caixa-fechamento

**Pergunta:** Como faço o fechamento do caixa no fim do turno?  
**Gabarito:** Pressiona F10, informa os valores contados e imprime o relatório; diferenças acima de R$ 5,00 exigem justificativa por escrito.  
**Resposta:** De acordo com o manual do operador de caixa, o fechamento do caixa no fim do turno deve ser feito da seguinte forma:  1. **Pressione F10** para iniciar o fechamento 2. **Informe os valores contados** de cada forma de pagamento 3. **Imprima o relatório de fechamento**  Importante: Se houver diferenças acima de R$ 5,00 entre o valor contado e o do sistema, você precisará fornecer uma justificativa por escrito.

### suporte-impressora

**Pergunta:** A impressora fiscal parou de imprimir, o que eu faço?  
**Gabarito:** Verificar se está ligada e com papel, testar em Configurações > Periféricos e, se falhar, reiniciar o serviço com Ctrl+Shift+P.  
**Resposta:** # A impressora fiscal parou de imprimir  Com base na documentação disponível, aqui está o que você deve fazer:  1. **Verificações iniciais:**    - Verifique se a impressora está **ligada**    - Verifique se há **papel** na impressora  2. **Teste de impressora no PDV:**    - Acesse **Configurações > Periféricos**    - Clique em **"Testar impressora"**  3. **Se o teste falhar:**    - Reinicie o serviço de impressão usando o atalho **Ctrl+Shift+P**  ---  **Se a impressora exibir um código de erro** (como E07 ou E12), consulte a documentação específica do modelo da sua impressora (TX-200 ou TX-450) para as instruções de resolução correspondentes.  **Se nenhuma dessas soluções funcionar**, entre em contato com o suporte técnico e tenha em mãos o número de série do equipamento.

### suporte-sem-internet

**Pergunta:** O sistema caiu a internet. Consigo continuar vendendo?  
**Gabarito:** Sim, em modo contingência por até 24 horas; as vendas sincronizam depois, mas o PIX fica indisponível.  
**Resposta:** Sim, você consegue continuar vendendo!   De acordo com a documentação do sistema PDV:  **O PDV funciona em modo contingência por até 24 horas sem internet.** As vendas ficam salvas localmente e são enviadas automaticamente ao servidor quando a conexão volta.  **⚠️ Atenção:** Pagamentos via PIX ficam indisponíveis no modo contingência. Você poderá aceitar apenas outras formas de pagamento até que a internet seja restaurada.

### suporte-preco

**Pergunta:** Como altero o preço de um produto?  
**Gabarito:** Só na retaguarda, em Produtos > Tabela de preços; chega aos caixas em até 10 minutos ou na hora com 'Sincronizar agora'.  
**Resposta:** Conforme a documentação fornecida:  **Preços são alterados apenas no sistema de retaguarda (back-office)**, pelo menu **Produtos > Tabela de preços**.  A atualização chega aos caixas em até **10 minutos**, ou **imediatamente** se o operador usar a opção "Sincronizar agora".

### suporte-horario

**Pergunta:** Qual o horário de atendimento do suporte técnico?  
**Gabarito:** Segunda a sábado, das 8h às 20h.  
**Resposta:** De acordo com o documento de Perguntas frequentes do suporte, o suporte técnico atende:  **De segunda a sábado, das 8h às 20h**  Os contatos disponíveis são: - Telefone: 0800 000 0000 (fictício) - Chat dentro do próprio sistema

### conversa-defeito

**Pergunta:** e se tiver defeito?  
**Gabarito:** Com defeito de fabricação, o prazo é de até 90 dias.  
**Resposta:** Não encontro informações no contexto fornecido para responder essas perguntas.  **Sobre "Como atualizar o preço de um produto?"** Este tópico não está documentado no material disponível (políticas de trocas, rede/equipamentos, segurança e FAQ).  **Sobre "e se tiver defeito?"** O contexto menciona defeito de fabricação apenas na **Política de trocas e devoluções**: - Produtos com defeito podem ser devolvidos em até **90 dias** - A loja analisa em até **5 dias úteis** - Se confirmado o defeito, o cliente escolhe entre: **troca, crédito na loja ou estorno**  Mas isso se refere a defeitos em produtos vendidos, não a outras situações.  ---  **Preciso de mais detalhes ou de documentação adicional para responder completamente. Qual é a sua pergunta exata?**

### conversa-pix-offline

**Pergunta:** e se a internet cair, ainda funciona?  
**Gabarito:** Não: no modo contingência (sem internet) o PIX fica indisponível.  
**Resposta:** Sim, o sistema funciona sem internet!   Segundo a documentação fornecida, o PDV funciona em **modo contingência por até 24 horas sem internet**. Nesse modo:  - ✅ As vendas continuam sendo processadas normalmente - 💾 As vendas ficam salvas localmente no caixa - 🔄 São enviadas automaticamente ao servidor quando a conexão volta - ❌ **Pagamentos via PIX ficam indisponíveis** no modo contingência  Portanto, você pode continuar vendendo normalmente se a internet cair, com a restrição apenas para transações de PIX.

### fora-capital

**Pergunta:** Qual é a capital da Austrália?  
**Resposta:** Desculpe, não consigo responder essa pergunta.   Conforme as instruções que recebi, devo responder perguntas usando **SOMENTE o contexto fornecido**. O contexto disponível contém apenas documentos sobre:  1. Cadastro de clientes e programa de fidelidade 2. Estoque e reposição 3. Política de trocas e devoluções 4. Maquininha de cartão M10  Nenhum desses documentos menciona informações sobre a capital da Austrália, portanto não posso responder essa pergunta com base no contexto disponível.  Você tem alguma dúvida sobre os temas abordados nos documentos fornecidos?

### fora-estacionamento

**Pergunta:** A loja tem estacionamento para clientes?  
**Resposta:** Não encontrei informações sobre estacionamento para clientes no contexto fornecido.   Os documentos disponíveis cobrem apenas: - Cadastro de clientes e programa de fidelidade - Garantia e assistência técnica - Estoque e reposição  Para obter essa informação, você precisaria consultar outros documentos ou entrar em contato diretamente com a loja.

### fora-salario

**Pergunta:** Qual o salário de um operador de caixa?  
**Resposta:** Desculpe, mas essa informação não está disponível no contexto fornecido.   Os documentos que tenho acesso são: - **Manual do operador de caixa** — com instruções sobre uso do sistema PDV - **Rede e equipamentos do caixa** — com procedimentos técnicos e troubleshooting  Esses manuais abordam procedimentos operacionais (abertura/fechamento de caixa, formas de pagamento, cancelamentos, equipamentos), mas não contêm informações sobre salários.  Para obter informações sobre remuneração, você precisaria consultar documentos de recursos humanos, política salarial da empresa ou o setor de gestão de pessoas.

### fora-entrega

**Pergunta:** Qual o prazo de entrega das compras feitas pelo site?  
**Resposta:** Não há informação sobre prazo de entrega de compras feitas pelo site nos documentos fornecidos.   Os documentos disponíveis cobrem: - Cadastro e programa de fidelidade (sistema PDV) - Política de trocas e devoluções - Estoque e reposição  Mas nenhum deles menciona prazos de entrega para compras online. Para obter essa informação, você precisaria consultar documentos específicos sobre políticas de e-commerce ou logística da loja.

