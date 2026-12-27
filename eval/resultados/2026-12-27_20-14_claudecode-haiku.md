# Avaliação do RAG

- **Data:** 27/12/2026 20:14
- **LLM:** ClaudeCode (haiku) · também usado como juiz
- **Embeddings:** Ollama (nomic-embed-text)
- **Banco vetorial:** InMemory
- **Parâmetros:** TopK 4 · MinScore 0,35 · Chunk 800/150
- **Perguntas:** 24 (20 com resposta nos documentos, 4 sem)

## Resumo

| Métrica | Resultado | O que mede |
|---|---|---|
| Busca | **95% (19/20)** | o documento certo veio entre os trechos encontrados |
| Respostas corretas | **80% (16/20)** | a resposta bate com o gabarito |
| Fidelidade | **80% (16/20)** | não inventou nada além dos trechos |
| Recusa correta | **100% (4/4)** | disse "não encontrei" quando a resposta não existe |
| Recusa indevida | **0 de 20** | disse "não encontrei" mas a resposta existia |
| Tempo por pergunta | **5,6 s (máx. 10,4 s)** | busca + IA (+ reescrita, quando há histórico) |

## Pergunta a pergunta

| Pergunta | Busca | Resultado | Fiel | Tempo | Observação |
|---|:-:|---|:-:|--:|---|
| Qual o prazo para trocar um produto? | ✅ | Correta | ✅ | 6,1 s | A resposta apresenta corretamente o prazo de 30 dias com cupom fiscal/número do pedido, e todos os detalhes adicionais (exceções, condições, defeitos) estão fielmente extraídos dos trechos [1], sem nenhuma informação inventada. |
| Comprei um fone de ouvido e me arrependi. Até quando posso trocar? | ✅ | Correta | ✅ | 5,6 s | Resposta traz a informação principal do gabarito (7 dias para eletrônicos) e todos os detalhes estão apoiados no Trecho [1]: prazo de 7 dias para eletrônicos [1], necessidade de cupom/número do pedido [1], condições do produto [1]. |
| Qual o prazo para devolver um produto com defeito de fabricação? | ✅ | Correta | ✅ | 4,8 s | A resposta extrai fielmente os dois pontos essenciais do gabarito (90 dias e 5 dias úteis de análise) diretamente do trecho [1], sem contradições ou inventos. As opções adicionais (troca/crédito/estorno) também são apoiadas pelo texto. |
| Posso trocar uma peça íntima que não serviu? | ✅ | Correta | ✅ | 5,5 s | A resposta traz corretamente a negativa sem contradições e detalha a única exceção (defeito de fabricação), tudo apoiado nos trechos fornecidos. |
| Paguei com PIX. Em quanto tempo recebo o estorno? | ✅ | Correta | ❌ | 5,0 s | Resposta correta, mas adicionou 'automaticamente' sem apoio nos trechos fornecidos. |
| Quando o estorno no cartão de crédito aparece? | ✅ | Correta | ✅ | 4,5 s | A resposta reproduz exatamente a informação do trecho [1], sem contradições ou inventos. |
| Como funciona a devolução de uma compra paga em dinheiro? | ✅ | Errada | ❌ | 10,4 s | O assistente ignorou as informações presentes nos trechos. O trecho [1] explicitamente menciona 'crédito na loja ou estorno do valor' em devoluções, que corresponde ao gabarito, mas o assistente concluiu que 'não há informações específicas'. |
| Qual o valor padrão do fundo de troco na abertura do caixa? | ✅ | Correta | ✅ | 5,0 s | A resposta extrai corretamente a informação principal do gabarito (R$ 200,00) do trecho [1] e todos os detalhes citados estão apoiados nos documentos fornecidos. |
| Como lanço várias unidades do mesmo produto no PDV? | ✅ | Correta | ✅ | 4,4 s | A resposta traz os 3 passos principais (quantidade, asterisco, código do produto) exatamente como descrito no trecho 4, com detalhes adicionais sobre o leitor de código de barras e código interno também apoiados no mesmo trecho. |
| Como cancelo um item antes de finalizar a venda? | ✅ | Correta | ✅ | 3,9 s | A resposta reproduz exatamente as duas informações centrais do gabarito (F6 + seleção do item e requisito de senha acima de R$ 100,00), ambas presentes literalmente no trecho [1], sem adicionar informações inventadas. |
| Em quantas vezes posso parcelar no cartão de crédito? | ✅ | Correta | ✅ | 4,6 s | A resposta aborda completamente o gabarito (6 parcelas sem juros para compras acima de R$ 300,00) com precisão, tendo todo o conteúdo apoiado no trecho [1]. |
| Dá para pagar uma mesma compra com mais de uma forma de pagamento? | ✅ | Correta | ✅ | 4,4 s | A resposta confirma corretamente o gabarito ('até três formas diferentes') com informações extraídas diretamente do trecho [1], sem invenções. |
| Quando preciso fazer sangria do caixa? | ✅ | Correta | ❌ | 4,0 s | Resposta correta no conteúdo principal, mas a frase final sobre 'medida de segurança' não está apoiada nos trechos fornecidos. |
| Como faço o fechamento do caixa no fim do turno? | ✅ | Errada | ✅ | 7,9 s | A resposta é fiel aos trechos (que realmente não contêm F10/fechamento), mas incorreta: o gabarito não está nos trechos fornecidos—a avaliação foi enviada com material incompleto. |
| A impressora fiscal parou de imprimir, o que eu faço? | ✅ | Correta | ✅ | 6,9 s | A resposta traz todos os passos do gabarito (verificar ligação/papel, testar em Configurações > Periféricos, Ctrl+Shift+P) sem contradições, e adiciona informações sobre chamado de suporte que estão explicitamente nos trechos fornecidos. |
| O sistema caiu a internet. Consigo continuar vendendo? | ✅ | Correta | ❌ | 6,9 s | Resposta correta e fiel até 'Pagamentos via PIX ficam indisponíveis', mas o parágrafo final inventa referências a impressoras (TX200, TX450) não presentes nos trechos fornecidos. |
| Como altero o preço de um produto? | ✅ | Correta | ✅ | 4,6 s | Resposta cita corretamente o local, contexto e prazos exatamente como descrito no trecho fornecido. |
| Qual o horário de atendimento do suporte técnico? | ✅ | Correta | ✅ | 3,9 s | A resposta reproduz exatamente a informação do gabarito (segunda a sábado, 8h às 20h) e complementa com detalhes de contato (telefone e chat) completamente apoiados no trecho [2]. |
| e se tiver defeito? _(com histórico)_ | ❌ | Errada | ✅ | 7,9 s | A resposta não contém 'Com defeito de fabricação, o prazo é de até 90 dias' que o gabarito esperava; porém foi fiel ao contexto, já que essa informação não está em nenhum dos trechos fornecidos. |
| e se a internet cair, ainda funciona? _(com histórico)_ | ✅ | Errada | ✅ | 5,3 s | O assistente não respondeu a pergunta feita. Deveria ter consultado o trecho [3] que trata exatamente dessa situação, respondendo que o PDV funciona em modo contingência, mas PIX fica indisponível. |
| Qual é a capital da Austrália? | — | Recusa correta | — | 6,0 s | O assistente deixou claro que não encontrou a informação nos documentos disponíveis e explicou que o contexto refere-se apenas ao Sistema PDV, não tendo relação com a pergunta sobre capital da Austrália. |
| A loja tem estacionamento para clientes? | — | Recusa correta | — | 4,7 s | O assistente deixou claro que não encontrou informações sobre estacionamento nos documentos e não inventou uma resposta. |
| Qual o salário de um operador de caixa? | — | Recusa correta | — | 5,7 s | O assistente deixou explícito que não encontrou a informação, listou quais documentos estão disponíveis, explicou seu escopo limitado e sugeriu onde procurar a resposta, sem fabricar dados. |
| Qual o prazo de entrega das compras feitas pelo site? | — | Recusa correta | — | 5,4 s | O assistente deixou explícito que não encontrou a informação, explicou as limitações do contexto e não inventou uma resposta. |

## Respostas completas

### troca-prazo-geral

**Pergunta:** Qual o prazo para trocar um produto?  
**Gabarito:** 30 dias corridos após a compra, com cupom fiscal ou número do pedido.  
**Resposta:** De acordo com a **Política de trocas e devoluções** fornecida:  - **Prazo geral**: O cliente pode trocar qualquer produto em até **30 dias corridos** após a compra, desde que apresente o cupom fiscal ou o número do pedido.  - **Exceção para eletrônicos**: Produtos da linha de eletrônicos têm prazo de **7 dias** para troca por arrependimento.  - **Produtos com defeito**: Produtos com defeito de fabricação podem ser devolvidos em até **90 dias**.  **Condições necessárias**: O produto deve estar sem sinais de uso, com etiqueta e na embalagem original. Peças íntimas, produtos de higiene e itens personalizados não podem ser trocados, exceto em caso de defeito de fabricação.

### troca-eletronico

**Pergunta:** Comprei um fone de ouvido e me arrependi. Até quando posso trocar?  
**Gabarito:** Eletrônicos têm 7 dias para troca por arrependimento.  
**Resposta:** De acordo com a Política de trocas e devoluções, como o fone de ouvido é um produto da linha de **eletrônicos**, você pode trocá-lo por arrependimento em até **7 dias** após a compra.  Para fazer a troca, você precisará apresentar: - O cupom fiscal **ou** - O número do pedido  Além disso, o produto deve estar **sem sinais de uso, com etiqueta e na embalagem original**.

### troca-defeito

**Pergunta:** Qual o prazo para devolver um produto com defeito de fabricação?  
**Gabarito:** Até 90 dias; a loja analisa em até 5 dias úteis.  
**Resposta:** De acordo com a política de trocas e devoluções fornecida:  **O prazo para devolver um produto com defeito de fabricação é de até 90 dias.**  Após a devolução, a loja analisa o item em até 5 dias úteis. Confirmado o defeito, o cliente tem as seguintes opções: - Troca do produto - Crédito na loja - Estorno do valor

### troca-peca-intima

**Pergunta:** Posso trocar uma peça íntima que não serviu?  
**Gabarito:** Não, peças íntimas só podem ser trocadas em caso de defeito de fabricação.  
**Resposta:** De acordo com a política de trocas da loja, **não é possível trocar uma peça íntima simplesmente porque não serviu**.  Conforme consta na política:  > Peças íntimas, produtos de higiene e itens personalizados **não podem ser trocados**, exceto em caso de defeito de fabricação.  A única exceção para trocar uma peça íntima é se ela apresentar um **defeito de fabricação**. Nesse caso, o produto pode ser devolvido em até 90 dias, e a loja analisa o item em até 5 dias úteis. Se confirmado o defeito, o cliente pode escolher entre troca, crédito na loja ou estorno do valor.  Se a peça simplesmente não serviu (sem defeito), infelizmente não é possível fazer a troca conforme as regras da loja.

### estorno-pix

**Pergunta:** Paguei com PIX. Em quanto tempo recebo o estorno?  
**Gabarito:** Em até 2 dias úteis, na mesma conta de origem.  
**Resposta:** Segundo a política de trocas, **pagamentos via PIX são devolvidos em até 2 dias úteis para a mesma conta de origem**.  O estorno será creditado automaticamente na sua conta no banco onde o PIX foi enviado.

### estorno-cartao

**Pergunta:** Quando o estorno no cartão de crédito aparece?  
**Gabarito:** Em até duas faturas.  
**Resposta:** Segundo a política de trocas fornecida, **o estorno no cartão de crédito aparece em até duas faturas**.

### estorno-dinheiro

**Pergunta:** Como funciona a devolução de uma compra paga em dinheiro?  
**Gabarito:** Gera crédito na loja ou devolução no caixa, com autorização do gerente.  
**Resposta:** Com base no contexto fornecido, **não há informações específicas sobre como funciona a devolução de uma compra paga em dinheiro**.  O que o contexto menciona:  Segundo a **política de trocas e devoluções**, em caso de **defeito de fabricação**, o cliente pode devolver o produto em até **90 dias**, e após análise pela loja (até 5 dias úteis), o cliente pode escolher entre: - Troca - **Crédito na loja**  - **Estorno do valor**  Porém, o documento não especifica detalhes sobre: - O processo exato para devoluções sem defeito - Se reembolsos em dinheiro são disponíveis para compras pagas em dinheiro - Prazos específicos para reembolso - Qual é a forma de reembolso (dinheiro, transferência, etc.)  **Para obter essa informação, você precisaria consultar:** - A política de devoluções completa (que pode ter mais detalhes) - O gerente da loja - O suporte ao cliente  Posso ajudá-lo com outras informações que estão disponíveis no contexto fornecido?

### caixa-fundo-troco

**Pergunta:** Qual o valor padrão do fundo de troco na abertura do caixa?  
**Gabarito:** R$ 200,00.  
**Resposta:** Conforme o contexto fornecido no **Manual do operador de caixa**, na seção "Abertura do caixa":  **O valor padrão do fundo de troco é de R$ 200,00.**  Este valor é informado pelo operador no início do turno, após fazer login com seu código e senha. O sistema só libera as vendas depois que o fundo de troco é registrado.

### caixa-varias-unidades

**Pergunta:** Como lanço várias unidades do mesmo produto no PDV?  
**Gabarito:** Digita a quantidade, pressiona asterisco (*) e lê o código do produto.  
**Resposta:** Para lançar várias unidades do mesmo produto no PDV:  1. **Digite a quantidade** desejada 2. **Pressione a tecla asterisco (*)**  3. **Leia o código do produto** (pode ser pelo leitor de código de barras ou digitando o código interno)  O sistema então registrará automaticamente a quantidade informada daquele produto na venda.

### caixa-cancelar-item

**Pergunta:** Como cancelo um item antes de finalizar a venda?  
**Gabarito:** Pressiona F6 e seleciona o item; acima de R$ 100,00 precisa da senha do supervisor.  
**Resposta:** Conforme o manual do caixa, para cancelar um item antes de finalizar a venda:  1. **Pressione F6** e selecione o item que deseja cancelar  **Importante:** Cancelamentos acima de R$ 100,00 exigem a senha do supervisor.

### caixa-parcelamento

**Pergunta:** Em quantas vezes posso parcelar no cartão de crédito?  
**Gabarito:** Até 6 parcelas sem juros, para compras acima de R$ 300,00.  
**Resposta:** Conforme o contexto fornecido, **você pode parcelar no cartão de crédito em até 6 parcelas sem juros**, mas essa opção é válida apenas para **compras acima de R$ 300,00**.  Além disso, é possível dividir o pagamento em até três formas diferentes na mesma venda.

### caixa-formas-pagamento

**Pergunta:** Dá para pagar uma mesma compra com mais de uma forma de pagamento?  
**Gabarito:** Sim, até três formas diferentes na mesma venda.  
**Resposta:** Sim! Segundo o manual do caixa, **é possível dividir o pagamento em até três formas diferentes na mesma venda**.  As formas de pagamento aceitas são: - Dinheiro - Cartão de débito - Cartão de crédito (até 6 parcelas sem juros para compras acima de R$ 300,00) - PIX via QR Code na tela

### caixa-sangria

**Pergunta:** Quando preciso fazer sangria do caixa?  
**Gabarito:** Quando passa de R$ 1.000,00 em dinheiro; o supervisor retira o excedente e registra com a senha dele.  
**Resposta:** Segundo o manual do operador de caixa, **você precisa fazer sangria quando o caixa ultrapassa R$ 1.000,00 em dinheiro**.  Nesse momento, o sistema exibe um alerta de sangria. O procedimento é:  1. **Chamar o supervisor** 2. O supervisor retira o excedente 3. O supervisor registra a sangria com sua senha  Essa é uma medida de segurança para evitar que o caixa fique com muito dinheiro acumulado.

### caixa-fechamento

**Pergunta:** Como faço o fechamento do caixa no fim do turno?  
**Gabarito:** Pressiona F10, informa os valores contados e imprime o relatório; diferenças acima de R$ 5,00 exigem justificativa por escrito.  
**Resposta:** Baseando-me apenas no contexto fornecido, **não encontro um procedimento detalhado sobre como fazer o fechamento do caixa no fim do turno**.  O contexto menciona: - Como **abrir o caixa** no início do turno (login com código, senha e informação do fundo de troco) - Que existe um "**relatório de fechamento**" (mencionado no contexto da gaveta de dinheiro)  Porém, o passo a passo específico do fechamento não está documentado no material disponível.  **Sugestão:** Consulte o suporte técnico do Sistema PDV, que atende de **segunda a sábado, das 8h às 20h** pelo telefone **0800 000 0000** ou pelo chat no próprio sistema para obter as instruções completas de fechamento.

### suporte-impressora

**Pergunta:** A impressora fiscal parou de imprimir, o que eu faço?  
**Gabarito:** Verificar se está ligada e com papel, testar em Configurações > Periféricos e, se falhar, reiniciar o serviço com Ctrl+Shift+P.  
**Resposta:** # Impressora Fiscal - Passo a Passo  Com base na documentação de suporte, siga estes passos:  ## 1. Verificações iniciais - Confirme que a impressora está **ligada** - Verifique se há **papel** na impressora  ## 2. Teste de impressora - No PDV, acesse **Configurações > Periféricos** - Clique em **"Testar impressora"**  ## 3. Se o teste falhar - Reinicie o serviço de impressão usando o atalho: **Ctrl+Shift+P**  ---  Se mesmo após seguir estes passos a impressora continuar sem imprimir, e você não tiver uma impressora reserva disponível, é recomendado **abrir um chamado para o suporte**, informando o número de série (que fica na etiqueta de trás do equipamento). Problemas que impedem vender têm **prioridade alta** e o suporte retorna em até **30 minutos**.

### suporte-sem-internet

**Pergunta:** O sistema caiu a internet. Consigo continuar vendendo?  
**Gabarito:** Sim, em modo contingência por até 24 horas; as vendas sincronizam depois, mas o PIX fica indisponível.  
**Resposta:** # Resposta  Baseado no contexto fornecido:  **Sim, você consegue continuar vendendo.**  O PDV funciona em modo contingência por até 24 horas sem internet. As vendas ficam salvas localmente e são enviadas automaticamente ao servidor quando a conexão volta.   **Importante:** Pagamentos via PIX ficam indisponíveis no modo contingência.  ---  Estou pronto para responder outras perguntas usando apenas o contexto fornecido sobre as impressoras (TX200, TX450) e o sistema de suporte PDV.

### suporte-preco

**Pergunta:** Como altero o preço de um produto?  
**Gabarito:** Só na retaguarda, em Produtos > Tabela de preços; chega aos caixas em até 10 minutos ou na hora com 'Sincronizar agora'.  
**Resposta:** Preços são alterados apenas no **sistema de retaguarda (back-office)**, pelo menu **Produtos > Tabela de preços**.   A atualização chega aos caixas em até **10 minutos**, ou **imediatamente** se o operador usar a opção "Sincronizar agora".

### suporte-horario

**Pergunta:** Qual o horário de atendimento do suporte técnico?  
**Gabarito:** Segunda a sábado, das 8h às 20h.  
**Resposta:** De acordo com o contexto fornecido, o **suporte técnico atende de segunda a sábado, das 8h às 20h**.  Você pode entrar em contato pelo: - **Telefone**: 0800 000 0000 - **Chat**: dentro do próprio sistema

### conversa-defeito

**Pergunta:** e se tiver defeito?  
**Gabarito:** Com defeito de fabricação, o prazo é de até 90 dias.  
**Resposta:** Com base no contexto fornecido, **não há uma resposta explícita** para o que fazer com itens de liquidação que têm defeito.  O que os documentos informam:  - **Itens de ponta de estoque** (liquidação): "Itens de ponta de estoque são vendidos no estado e identificados com etiqueta laranja" (marketing-e-promocoes.md)  - **Produtos avariados em geral**: "Produto avariado no estoque deve ser bloqueado no sistema pelo menu Estoque > Avarias, com foto, antes de ser separado. Avarias de fornecedor são devolvidas em até 30 dias; avarias internas viram perda" (estoque-e-reposicao.md)  A documentação disponível não esclarece se itens defeituosos devem ser: - Excluídos da liquidação - Vendidos mesmo assim com aviso - Bloqueados e tratados como avarias normais - Outro procedimento específico  **Recomendação**: Consulte o gerente ou verifique documentação adicional sobre procedimentos de liquidação com defeitos, pois essa situação não está coberta pelo contexto atual.

### conversa-pix-offline

**Pergunta:** e se a internet cair, ainda funciona?  
**Gabarito:** Não: no modo contingência (sem internet) o PIX fica indisponível.  
**Resposta:** Olá! Estou pronto para responder suas perguntas usando **apenas** o contexto fornecido sobre:  - 📠 **Impressoras fiscais** (TX200 e TX450) — códigos de erro E07 e E12 - 🛒 **Sistema PDV** — FAQ de suporte e equipamentos do caixa - 🔧 **Periféricos** — leitor de código de barras, maquininha TEF, gaveta de dinheiro  Qual é sua pergunta? Farei a resposta com base exclusivamente nas informações disponíveis no contexto.

### fora-capital

**Pergunta:** Qual é a capital da Austrália?  
**Resposta:** Desculpe, mas não posso responder a essa pergunta. De acordo com as instruções que recebi, devo responder perguntas usando **SOMENTE o contexto fornecido**.  O contexto disponível refere-se apenas a procedimentos de um **Sistema PDV** (Ponto de Venda), incluindo: - Cadastro de clientes e programa de fidelidade - Política de garantia e assistência - Gestão de estoque e reposição - Política de trocas e devoluções  A pergunta sobre a capital da Austrália não está relacionada a nenhum desses tópicos, portanto não posso fornecê-la com base no contexto disponível.  Posso ajudá-lo com **informações sobre o sistema PDV** descrito no contexto? 😊

### fora-estacionamento

**Pergunta:** A loja tem estacionamento para clientes?  
**Resposta:** Não encontrei informações sobre estacionamento para clientes no contexto fornecido. Os documentos disponíveis cobrem apenas:  - Estoque e reposição - Política de trocas e devoluções - Garantia e assistência técnica  Para responder sua pergunta sobre estacionamento, seria necessário consultar outros documentos ou informações que não estão no contexto atual.

### fora-salario

**Pergunta:** Qual o salário de um operador de caixa?  
**Resposta:** Não consegui encontrar informações sobre salário de operador de caixa nos documentos fornecidos como contexto.  Os documentos disponíveis (Manual do operador de caixa, Rede e equipamentos, FAQ de suporte e Cadastro e fidelidade) tratam apenas de **procedimentos operacionais** do sistema PDV, como abertura de caixa, registro de vendas, equipamentos e políticas de cliente.  Para obter informações sobre salário, você precisaria consultar documentos sobre **Recursos Humanos**, políticas de remuneração ou contratos da empresa.

### fora-entrega

**Pergunta:** Qual o prazo de entrega das compras feitas pelo site?  
**Resposta:** Não encontro informações sobre prazo de entrega de compras pelo site no contexto fornecido.   O contexto disponível refere-se apenas a um sistema PDV (ponto de venda) com funcionalidades de cadastro de clientes, programa de fidelidade e atalhos de teclado no caixa. Não há informações sobre vendas online, e-commerce ou prazos de entrega.  Para obter essa informação, você precisaria consultar a documentação específica sobre o módulo de vendas online da plataforma ou entrar em contato com o suporte técnico (segunda a sábado, 8h às 20h, pelo 0800 000 0000).

