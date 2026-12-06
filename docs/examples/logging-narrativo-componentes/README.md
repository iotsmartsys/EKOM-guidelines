# Logging narrativo entre componentes

**Classe da fonte:** Referência prática informativa da EKOM 5.1 Experimental r3

O exemplo implementa dois fluxos de um serviço fictício de entregas. Na
reprogramação, a mesma correlação acompanha o controller, o serviço, o
repository e, em caso de exceção propagada, o middleware. No processamento de
um evento de falha de entrega, a correlação e o identificador de origem ligam
o consumidor ao aviso que o publicador coloca na fila. O projeto usa C#,
SQLite em memória e um `Channel` local. Esses recursos representam fronteiras
que podem existir com outras arquiteturas e tecnologias.
[Exemplo anterior de ERP](../logging-narrativo-erp/README.md).

## Responsabilidade de cada componente

| Componente | O que acrescenta à narrativa | Código |
|---|---|---|
| Controller | Acusa a recepção. Quando a validação impede a execução, explica o dado obrigatório ausente. Quando o serviço responde, informa o resultado HTTP. | [ControllerDeEntregas](Reprogramacao.cs) |
| Serviço de aplicação | Explica se o estado consultado permite executar a operação de negócio e qual escrita deixa de acontecer em caso de impedimento. | [ServicoDeReprogramacao](Reprogramacao.cs) |
| Repository | Localiza a consulta ou comando em execução. Informa a atualização confirmada somente após o retorno do banco. Em falha, transporta a causa e a instrução parametrizada à fronteira que pode explicar o desfecho. | [RepositorioDeEntregas](RepositorioDeEntregas.cs) |
| Middleware de exceções | Registra uma vez a falha propagada, com dados técnicos seguros e a decisão de encerrar a requisição com HTTP 503. | [MiddlewareDeExcecoes](Reprogramacao.cs) |
| Consumidor assíncrono | Explica a decisão de descartar duplicatas, consultar destinatários ou recorrer ao grupo alternativo. Informa o resultado do processamento depois de confirmá-lo no repositório. | [ConsumidorDeFalhas](ProcessamentoDeEventos.cs) |
| Publicador de mensagens | Distingue o envio à fila local da confirmação de aceitação e associa o aviso ao evento de origem. | [PublicadorDeAvisos](ProcessamentoDeEventos.cs) |

## Cenários e capturas

| Cenário | Argumento e captura | Trecho principal |
|---|---|---|
| Execução normal | [`normal`](CAPTURAS.md#execução-normal) | O serviço autoriza pela regra e o repository confirma uma atualização antes de o controller responder HTTP 204. [Código](Reprogramacao.cs) |
| Validação recusada | [`validacao`](CAPTURAS.md#validação-recusada) | O controller retorna HTTP 400 antes de acessar o serviço. [Código](Reprogramacao.cs) |
| Operação impedida por regra de negócio | [`regra`](CAPTURAS.md#operação-impedida-por-regra-de-negócio) | A entrega está bloqueada. O serviço dispensa a escrita e o controller retorna HTTP 409. [Código](Reprogramacao.cs) |
| Recurso não encontrado | [`ausente`](CAPTURAS.md#recurso-não-encontrado) | O repository consulta o estado e o serviço explica por que a operação foi encerrada. [Código](Reprogramacao.cs) |
| Falha durante a consulta | [`falha-consulta`](CAPTURAS.md#falha-durante-a-consulta) | O SQLite identifica a coluna ausente na `SELECT`. A execução termina com HTTP 503 antes da escrita. [Código](RepositorioDeEntregas.cs) |
| Falha de persistência com exceção propagada | [`propagacao`](CAPTURAS.md#falha-de-persistência-com-exceção-propagada) | Um gatilho interrompe o `UPDATE`. A exceção com contexto atravessa o serviço e o controller e chega ao middleware. [Repository](RepositorioDeEntregas.cs) e [middleware](Reprogramacao.cs) |
| Mensagem já processada | [`duplicada`](CAPTURAS.md#mensagem-já-processada) | O registro anterior leva ao descarte da reentrega antes da busca de destinatários. [Código](ProcessamentoDeEventos.cs) |
| Evento sem destinatários elegíveis | [`sem-destinatarios`](CAPTURAS.md#evento-sem-destinatários-elegíveis) | O grupo principal tem zero elegíveis e a regra impede consultar alternativas. [Código](ProcessamentoDeEventos.cs) |
| Busca por alternativas sem resultado | [`sem-alternativas`](CAPTURAS.md#busca-por-alternativas-sem-resultado) | A política autoriza consultar o grupo alternativo, que também retorna zero elegíveis. [Código](ProcessamentoDeEventos.cs) |
| Processamento bem-sucedido de uma falha de negócio | [`evento-falha-tratado`](CAPTURAS.md#processamento-bem-sucedido-de-uma-falha-de-negócio) | A fila aceita um aviso e a conclusão técnica é persistida. O estado da entrega continua `Falhou`. [Código](ProcessamentoDeEventos.cs) |

## Executar

Use um SDK .NET 10. Na raiz do repositório, compile o projeto e passe o nome
do cenário ao binário. O programa monta uma base descartável por processo.

```sh
exemplo_artefatos=$(mktemp -d)
dotnet build docs/examples/logging-narrativo-componentes/LoggingNarrativoComponentes.csproj \
  -c Release --artifacts-path "$exemplo_artefatos"
exemplo_dll="$exemplo_artefatos/bin/LoggingNarrativoComponentes/release/LoggingNarrativoComponentes.dll"
dotnet "$exemplo_dll" propagacao > "$exemplo_artefatos/propagacao.log"
```

A saída padrão contém o logging. A saída de diagnóstico do executável
(`stderr`) mostra o status devolvido ou o desfecho do consumo, além da
conferência do estado por outra conexão SQLite e pela leitura da fila local.
Nos cenários HTTP, o executável chama o controller e o middleware em processo
e confere o código retornado pelo método. O código de saída do executável
registra a conclusão da demonstração.

## Catálogo de erros conhecidos

| Código | Condição e impacto observado | Diagnóstico e ação possível |
|---|---|---|
| `ENT-DB-001` | Na consulta do estado da entrega, o SQLite informa que a coluna `estado` não existe. A solicitação termina antes da escrita. | Compare a coluna nomeada na mensagem original e na SQL com o esquema verificado. Em um sistema real, confira a versão do esquema e as migrações aplicadas. |
| `ENT-DB-002` | Na atualização, o SQLite retorna `1811` com a mensagem reconhecível do gatilho demonstrativo. A atualização fica sem confirmação. | Localize o `UPDATE` pelo registro e verifique a condição do gatilho. Examine o valor vinculado apenas em contexto autorizado, se for necessário para o diagnóstico. |

## Como ler e adaptar os registros

- Procure os marcos que mudam o que se sabe sobre a execução. Compare o
  `normal`, que confirma a escrita antes do HTTP 204, com `propagacao`, que
  registra a tentativa e encerra com 503. Um controlador pode registrar o
  desfecho HTTP, e o repository pode registrar o resultado de uma escrita.
- O mecanismo de logging do exemplo já associa horário, severidade, origem e
  correlação a cada mensagem. O texto usa esse contexto para narrar a decisão
  e seu efeito. Cada registro contribui com a informação que o emissor conhece.
- Validação, recusa de negócio e descarte esperado de reentrega são eventos
  informativos no exemplo. A falha terminal da operação solicitada aparece
  como erro. O evento de falha de entrega tem significado de negócio, e o
  consumo pode terminar normalmente com seu aviso aceito na fila local.
- A SQL parametrizada preserva nomes seguros e omite os valores vinculados.
  O tratamento inclui tipo, códigos nativos, mensagem segura e pilhas da
  exceção e da causa. No gatilho de persistência, a mensagem original contém
  um marcador sintético que é removido antes da emissão. A pilha inclui métodos
  e omite caminhos locais. O payload dos avisos fica fora dos registros.
- A aplicação é um laboratório com um evento por processo. A consulta de
  duplicidade usa um registro já confirmado. A fila observa somente aceitação
  local. Concorrência, durabilidade, entrega externa e consistência entre
  publicação e persistência dependeriam da arquitetura de uma aplicação real.
  Os requisitos e critérios de verificação estão no
  [Logging Engineering Standard](../../LOGGING-ENGINEERING-STANDARD.md).
