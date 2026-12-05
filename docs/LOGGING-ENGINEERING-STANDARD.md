# Logging Engineering Standard

**Classe da fonte:** Normativa no escopo experimental habilitado

**Revisão:** EKOM 5.1 Experimental — Logging e Diagnosticabilidade, r1

**Estado:** experimental. A EKOM 5.0 é a versão oficial vigente.

A diagnosticabilidade é um atributo de qualidade sujeito à Revisão e ao aceite
técnico. Este padrão governa a produção, estrutura, semântica, segurança e
qualidade diagnóstica dos eventos produzidos pelo software. A
[integração experimental ao método](EKOM-METHOD.md#logging-e-diagnosticabilidade--ekom-51-experimental)
define sua adoção por escopo.

Ficam fora da fronteira a infraestrutura de observabilidade, a escolha de
fornecedores ou bibliotecas, agentes e coletores, envio e transporte dos logs,
armazenamento e indexação, retenção e expurgo, dashboards, alertas e
configuração operacional de ELK, Datadog, Grafana e equivalentes. A
verificação usa a saída do produtor ou sua representação decodificada com
contexto de origem. Ela deve ser executável sem plataforma externa.

## Contrato dos eventos

As chaves abaixo são os nomes lógicos usados nas evidências da EKOM. O
produtor pode usar campos nativos, contexto fixo inequívoco ou códigos
compactos com mapeamento documentado, tipado e determinístico para esses nomes.
Omita campos inaplicáveis. Campo obrigatório ausente, vazio ou nulo é falha.
Os tipos de identificadores e classificações são strings, salvo quando a
tabela indicar outra representação. A unicidade de uma operação local pode
resultar de uma chave composta documentada e capturada junto aos registros.

| Aplicabilidade | Campos e semântica |
|---|---|
| Obrigatórios em cada evento | `service.name` identifica a aplicação ou o serviço lógico. `ekom.component.name` identifica o componente emissor. `event.name` é o identificador estável do tipo de ocorrência. `severity` é um nível canônico. O instante usa uma das representações de tempo abaixo. |
| Tempo com relógio civil confiável | `timestamp` é o instante da ocorrência em UTC, representado como RFC 3339 em UTC ou inteiro desde a época Unix com unidade declarada. A resolução e a ordenação aplicadas a eventos simultâneos devem permitir a reconstrução exigida no recorte. |
| Tempo sem relógio civil confiável | `ekom.time.monotonic_ms` é inteiro não negativo desde a origem monotônica, `ekom.time.session_id` identifica inequivocamente o domínio do relógio capturado e `ekom.time.sequence` é inteiro crescente por domínio para desempate. O contrato declara origem, reinício e tratamento de estouro. O tempo relativo permite ordem e duração no próprio domínio. |
| Evento de operação identificável | `ekom.operation.id` identifica a execução local e `ekom.operation.name` identifica seu tipo. `ekom.operation.stage` identifica a etapa nos marcos de fluxo, decisões, falhas, retentativas e resultados. |
| Decisão, resultado ou transição | `ekom.outcome` tipifica a ocorrência. `ekom.reason.code` é obrigatório em falha, recusa, impedimento observado, retentativa, degradação e recuperação. |
| Contexto de trace ativo ou causalidade entre fronteiras | `trace_id` é obrigatório para o trace ativo e `span_id` o acompanha quando houver span ativo. Na forma lógica, use respectivamente 32 e 16 dígitos hexadecimais minúsculos, com valor diferente de zero. `ekom.correlation.id` identifica o vínculo preservado entre origens quando o trace não for suficiente, conforme LOG-009. |
| Falha e dependência material | `error.type` é a categoria técnica estável em falhas técnicas, inclusive nas tentativas. `ekom.dependency.name` identifica a dependência lógica em sua fronteira registrada ou quando ela determinar decisão, falha ou degradação. |
| Retentativa, duração ou condensação | `ekom.retry.attempt` é inteiro a partir de 1 e identifica a tentativa anunciada ou executada. `ekom.retry.limit` é inteiro com o total máximo de tentativas quando houver limite por contagem. `ekom.duration.ms` é número não negativo. `ekom.repeat.count` é inteiro positivo com o número de ocorrências condensadas que não foram emitidas individualmente. `ekom.repeat.window_ms` é inteiro positivo com a duração da janela. |
| Auditoria coexistente | `ekom.record.kind` distingue `operational` e `audit` no esquema comum. Esquemas distintos podem usar um discriminador equivalente verificável na saída do produtor. |
| Opcionais | `message` (texto sanitizado, apenas para leitura humana), `observed_timestamp` (instante civil em que o evento foi observado, com a mesma representação de `timestamp`), `service.version`, `service.namespace`, `service.instance.id`, códigos seguros do protocolo e `exception.type`. Detalhes opcionais também obedecem a LOG-002 e LOG-012. |

`ekom.outcome` usa `success` para o resultado atingido, `failure` para falha
técnica, `refused` para recusa esperada, `skipped` para operação prevista cujo
impedimento foi observado pelo software, `retrying` para retentativa decidida,
`degraded` para estado degradado e `recovered` para capacidade restabelecida.
Marcos intermediários sem decisão ou resultado podem omitir o campo. A mesma
operação pode ter uma tentativa `failure`, uma decisão `retrying` e
resultado final `success`.

## Requisitos e critérios de verificação

### LOG-001 — Campos, origem e tempo

**Aplicabilidade.** todo evento emitido pelo software no recorte.

**Regra.** Cumpra o contrato de campos e tipos, inclusive o modo de tempo e os
campos condicionais. Contexto fixo só supre campos quando o vínculo com o
registro é inequívoco. Tempo de observação posterior, quando registrado,
permanece distinto do instante da ocorrência.

**Verificação.** Decodifique amostras de todas as famílias aplicáveis e valide
nomes, tipos, valores e condicionais. Consulte por serviço e componente. Em
tempo relativo, inclua amostras de dois reinícios com tempos sobrepostos e
confirme separação dos domínios e ordem de eventos simultâneos no mesmo domínio.

### LOG-002 — Estrutura e nomes

**Aplicabilidade.** todo formato de emissão no recorte.

**Regra.** Preserve fronteiras de registro, identidade dos campos e tipos.
Para novas chaves lógicas, use segmentos minúsculos separados por ponto e
`snake_case` dentro de cada segmento. Reuse convenções OpenTelemetry quando
o significado for o mesmo e use o namespace registrado no contrato local
para extensões. Em cada mapa, documente chaves, tipos e conversões de unidade
ou enumeração, incluindo o decodificador e sua versão se necessários.

**Verificação.** Parse a saída sem ler `message`, consulte igualdade e
agrupamento por campos de diagnóstico e verifique o tipo após decodificação.
Entrada com quebra de linha ou delimitador deve manter uma única fronteira
de evento.

### LOG-003 — Identificadores de evento e motivo

**Aplicabilidade.** todo `event.name` e, quando presente, `ekom.reason.code`.

**Regra.** Defina no código, esquema ou fonte referenciada no contrato conjuntos
enumeráveis com significado de cada valor. Use nomes de evento em segmentos
minúsculos separados por ponto, com `snake_case` nos segmentos, e motivos
`snake_case`. Preserve o significado de identificadores em evolução
compatível e use novo identificador para mudança semântica incompatível,
mantendo referência à mudança. IDs de execução, valores de entrada, mensagens
e detalhes dinâmicos ficam em campos distintos quando autorizados.

**Verificação.** Confronte a definição versionada e amostras da mesma categoria
com entradas diferentes. Os códigos coincidem para a mesma semântica e
distinguem causas materiais diferentes descritas pela definição.

### LOG-004 — Severidade operacional

**Aplicabilidade.** todo evento operacional no recorte.

**Regra.** Classifique a ocorrência pela consequência observada naquele
momento e mapeie níveis nativos aos níveis abaixo. Falha recuperável de uma
tentativa, enquanto a política ainda tem caminho de recuperação, pode gerar
`WARN`. Falha terminal de uma operação exigida gera `ERROR` ou `FATAL`
conforme o alcance. A recusa esperada usa `INFO` por padrão e pode usar
`WARN` quando o contrato identificar o risco operacional que a distingue.

| Nível | Critério | Faixa OpenTelemetry |
|---|---|---|
| `TRACE` | detalhe de sequência interna para investigação de alta granularidade | 1–4 |
| `DEBUG` | contexto técnico adicional para diagnóstico direcionado | 5–8 |
| `INFO` | marco normal, decisão esperada, resultado bem-sucedido ou recuperação | 9–12 |
| `WARN` | desvio recuperável, degradação ou situação esperada com risco operacional declarado | 13–16 |
| `ERROR` | falha técnica terminal de uma operação exigida com o processo ainda operacional | 17–20 |
| `FATAL` | falha técnica que impede o início ou a continuidade do serviço no processo atingido | 21–24 |

**Verificação.** Provoque casos disponíveis de normalidade, recusa, tentativa
recuperável e falha terminal. Compare `severity` ao impacto observado e ao
mapeamento declarado. Quando houver numeração OpenTelemetry, confira a faixa.

### LOG-005 — Marcos e resultados

**Aplicabilidade.** operações e transições de ciclo de vida introduzidas ou
afetadas com impacto em resultado contratado, disponibilidade, segurança,
estado persistente ou latência contratada.

**Regra.** Registre resultado terminal e a etapa correspondente. Registre
entrada ou checkpoint anterior quando houver espera assíncrona, bifurcação,
transição de ciclo de vida ou possibilidade de interrupção antes do resultado
terminal que precise ser distinguida. Uma única ocorrência terminal basta em
operações atômicas de uma única etapa se o resultado e eventual duração
reconstroem todo o fluxo exigido. Para operação contínua, use unidade de
trabalho ou transições observáveis de estado. Declare os marcos verificáveis
e sua ordem esperada no critério aplicável.

**Verificação.** Execute uma operação representativa e localize o resultado
e os marcos declarados por atributos. Compare a ordem local e os resultados
com o roteiro. Verifique inicialização, término controlado ou transições de
conexão quando forem comportamentos do recorte.

### LOG-006 — Decisões, recusas e impedimentos observados

**Aplicabilidade.** decisões do software que mudam a execução esperada no
recorte, incluindo recusa, supressão por política ou condição que impede
agendamento ou processamento.

**Regra.** No ponto que observa a decisão ou a condição, registre etapa,
resultado discriminável e código do motivo. Preserve o vínculo com a
operação esperada quando sua identidade estiver disponível e for segura.
Quando o gatilho já não chega ao software ou o produtor está indisponível,
declare o limite e a última etapa observável. A ausência de um registro
isolado não estabelece a causa de uma não execução.

**Verificação.** Provoque recusa ou impedimento observável, confirme a ausência
do efeito esperado com um oráculo independente do registro e recupere a
causa e a etapa por campos estruturados. Para gatilho invisível, confronte
a fronteira documentada, a última etapa demonstrável e a evidência adicional
de que o diagnóstico dependeria.

### LOG-007 — Falhas e dependências

**Aplicabilidade.** falhas técnicas dos fluxos abrangidos e fronteiras de
integração cujo resultado afete esses fluxos.

**Regra.** Registre `failure`, `error.type`, motivo e etapa no ponto que
classifica a ocorrência. Identifique a dependência por nome lógico quando
participar da falha ou quando sua fronteira for marco necessário. Use categoria
de erro de cardinalidade limitada e motivo estável com a causa conhecida.
Reserve `error.type` para falha técnica e mantenha a recusa esperada
consultável por resultado e motivo.
Se a causa raiz for desconhecida, use código catalogado para essa condição,
preservando a etapa e os fatos conhecidos. Uma propagação pode registrar
o resultado de outra operação ou de outra fronteira diagnóstica com correlação.

**Verificação.** Injete duas ocorrências de uma classe de falha com valores de
entrada diferentes e uma de classe distinta, quando o recorte a comportar.
Agrupe por `error.type` e filtre por etapa, motivo e dependência aplicáveis.
Confira que uma recusa esperada, quando existente, fica fora do grupo técnico.

### LOG-008 — Retentativas, degradação e recuperação

**Aplicabilidade.** políticas de retentativa, fallback, degradação ou
recuperação introduzidas ou afetadas.

**Regra.** Registre a decisão de retentar com motivo e número da próxima
tentativa, o limite quando definido por contagem e o resultado final da
operação. Falhas das tentativas seguem LOG-007. Registre entrada em degradação
e recuperação com etapa, motivo e correlação suficiente para parear os
estados. Use LOG-013 para repetição equivalente sem perder informação exigida.

**Verificação.** Provoque falha com recuperação e, se a política admitir,
esgotamento ou cancelamento. Recupere a sequência, o motivo e o resultado por
campos, inclusive a transição de volta a um estado operacional.

### LOG-009 — Correlação local e distribuída

**Aplicabilidade.** múltiplos marcos da mesma operação, eventos ligados a
trace ativo ou fluxo que atravesse processo, serviço ou entrega assíncrona
dentro do alcance autorizado.

**Regra.** Correlacione a execução local por identidade inequívoca no conjunto
capturado. Em fronteiras, preserve trace ou ID de correlação comum, ou
registre vínculo causal explícito por identidade nas duas pontas. Declare
escopo de unicidade, propagação, fan-out e mudança de identidade quando
aplicáveis. Em HTTP com contexto de trace suportado pelo contrato, use W3C
Trace Context. Valide contexto recebido e trate ausência, formato inválido
e fronteiras de confiança sem incorporar entradas brutas nem usar o
identificador para autenticar. Declare limites quando uma ponta não aceita
propagação e demonstre o nível de correlação ainda disponível. Uma fronteira
sem vínculo comprovável permanece sem cobertura distribuída naquele trecho.

**Verificação.** Intercale duas execuções e reconstrua cada uma pela chave
local, trace ou vínculos explícitos. Cruze eventos nas duas pontas quando
sob controle e verifique preservação do vínculo quando ambas forem observáveis.
Quando houver entrada de contexto, exercite contexto válido, ausente e
inválido. O contexto inválido deve ser descartado e a operação deve manter
identidade diagnóstica local.

### LOG-010 — Duração e desempenho

**Aplicabilidade.** operações e etapas afetadas com prazo, timeout,
orçamento de latência ou critério de desempenho no contrato do recorte.

**Regra.** Registre duração monotônica em milissegundos nos resultados do
intervalo contratado. Declare limites de medição, unidade, resolução e
tolerância verificável. Quando resultado final e espera competirem pelo
mesmo orçamento e a espera for observável e relevante ao diagnóstico,
identifique separadamente a espera e a execução por etapa ou evento.

**Verificação.** Execute com duração controlada e confira o intervalo no
campo estruturado, dentro da tolerância. Quando houver limiar, exercite os
dois lados e isole a etapa responsável. Não subtraia relógios de domínios
diferentes para estimar duração.

### LOG-011 — Configurabilidade

**Aplicabilidade.** todo produtor operacional no recorte.

**Regra.** Declare configuração suportada para limiar ou habilitação de
níveis, seu valor padrão, alcance, reversão e efeito. Em ambiente restrito,
configuração no build é admissível quando a mudança for verificável.
Eventos obrigatórios e seus atributos permanecem demonstráveis em todos os
perfis suportados. A implementação pode protegê-los do filtro ou restringir
perfis incompatíveis.

**Verificação.** Confronte o conjunto de perfis suportados com a política de
filtro. Capture um cenário no padrão e em outro perfil válido, demonstrando
a mudança em eventos opcionais e a preservação dos obrigatórios. Exercite o
valor mais restritivo quando houver mais de dois perfis.

### LOG-012 — Proteção de informações

**Aplicabilidade.** campos, texto, exceções, contexto e evidências em todo o
recorte.

**Regra.** Exclua da emissão segredos, credenciais, tokens, chaves, strings de
conexão com segredo, dados pessoais sensíveis e dados confidenciais. Use
seleção explícita de campos permitidos e tratamento de valores antes da
emissão. Cabeçalhos, payloads, URLs, tópicos e exceções brutas podem conter
dados vedados. Prefira código de erro, nome lógico, rota parametrizada e
identidade opaca sem conteúdo sensível. Relatórios versionáveis usam
somente evidência sanitizada conforme o [método 5.0](EKOM-METHOD.md#80-informações-sensíveis-não-são-versionadas).

**Verificação.** Inspecione fontes e caminhos de dados, incluindo mensagens de
erro, e capture sucesso e falha com marcadores sintéticos em entradas
vedadas. A saída completa deve conter zero ocorrências dos marcadores ou de
representações que os revelem, mantendo os campos diagnósticos exigidos.
Aplique o mesmo exame à evidência que será versionada.

### LOG-013 — Frequência, redundância e volume

**Aplicabilidade.** todo fluxo no recorte para redundância. Limites
mensuráveis se aplicam adicionalmente a laços, retentativas, conexões
persistentes, eventos opcionais de alta frequência ou caminhos em que a
taxa ou o tamanho possam exceder o orçamento de recursos declarado.

**Regra.** Dê a cada ocorrência diagnóstica um local de emissão por
responsabilidade. Declare, nos caminhos sujeitos a limite, a janela, as chaves
de agregação, o teto de registros ou bytes e o tamanho máximo por evento
quando relevante. Aplique o teto no produtor e descreva o comportamento
quando os limites de emissão ou de agregação forem alcançados. Condensação de
ocorrências obrigatórias equivalentes preserva primeira ocorrência por grupo,
contagem e janela em resumo consultável, mudanças distintas de estado e
resultados terminais. A chave deve manter motivo, etapa e dependência
aplicáveis e preservar as fronteiras de operação exigidas por LOG-009.
Amostragem de eventos opcionais deve ser distinguível de condensação. Sempre
que o produtor puder detectar perda de evidência obrigatória, exponha um
indicador estruturado dessa perda. Perda demonstrada prejudica a cobertura
do cenário correspondente.

**Verificação.** Confronte as camadas que podem registrar a mesma ocorrência
e exercite uma rajada conhecida no caminho limitado. Compare quantidade ou
bytes com o teto, reconcilie ocorrências individuais e condensadas por grupo
e verifique preservação dos eventos de transição, resultados e correlação.
Se o produtor reconhecer perda, provoque essa condição e confira o indicador
no registro capturado.

### LOG-014 — Logging operacional e auditoria

**Aplicabilidade.** software que também produza eventos sujeitos a contrato de
auditoria no recorte.

**Regra.** Distinga as duas finalidades por classificação estruturada ou
esquema inequivocamente identificável. Operacional explica execução e falhas.
Auditoria demonstra os fatos exigidos pelo contrato de auditoria aplicável.
Controles de nível, agregação ou amostragem operacional não podem descartar
ou modificar registros exigidos pela auditoria. A regra de proteção de
informações continua aplicável.

**Verificação.** Provoque uma operação que gere ambos. Identifique cada
registro por estrutura e demonstre que o perfil operacional mais restritivo
mantém as propriedades de auditoria exigidas pela fonte normativa respectiva.

### LOG-015 — Adoção incremental e preservação

**Aplicabilidade.** manutenção de implementação existente dentro de escopo
experimental habilitado.

**Regra.** Aplique o padrão ao comportamento novo e às fronteiras diagnósticas
afetadas pela manutenção. Registre a capacidade anterior relevante
(eventos, consultas, correlação e consumidores conhecidos) e preserve-a,
inclusive por equivalência comprovada. Se houver alteração deliberada de
contrato diagnóstico, explicite impactos e decisão humana aplicável.
Componentes legados fora do recorte ficam sob a baseline própria.

**Verificação.** Confronte o recorte com o inventário dirigido do contrato
afetado e compare a evidência anterior e a posterior, ou uma representação
verificável da anterior. Identifique capacidade preservada, perda ou alteração
expressamente governada. A ausência de baseline verificável é limitação de
evidência para a preservação alegada.

## Exemplos

Este evento operacional representa uma recusa esperada em uma operação HTTP
sem trace ativo. As chaves já estão normalizadas.

```json
{
  "timestamp": "2026-12-05T12:00:00Z",
  "service.name": "orders",
  "ekom.component.name": "api",
  "event.name": "orders.submit.refused",
  "severity": "INFO",
  "ekom.operation.id": "op-41",
  "ekom.operation.name": "submit_order",
  "ekom.operation.stage": "eligibility",
  "ekom.outcome": "refused",
  "ekom.reason.code": "state_closed"
}
```

O registro abaixo é não conforme para uma falha de dependência. O código de
evento varia por execução, a severidade terminal é inadequada e as
propriedades para consultar etapa, dependência, motivo e erro aparecem
somente no texto ou faltam (LOG-001, LOG-002, LOG-003, LOG-004 e LOG-007).

```json
{
  "message": "op-41: timeout na etapa reserve ao consultar inventory",
  "severity": "DEBUG",
  "event.name": "orders.submit.op-41"
}
```

## Evidência e revisão

A [Diagnostic Coverage Matrix e o Logging Compliance Gate](LOGGING-COMPLIANCE.md)
definem como comprovar e revisar os requisitos.

## Referências e interoperabilidade

O OpenTelemetry orienta a semântica de origem, instante, evento nomeado,
correlação e severidade, além da separação entre corpo, recurso e atributos.
O perfil EKOM estabelece seu próprio mínimo e qualifica a aplicação de
convenções de eventos em desenvolvimento. SDK, OTLP e infraestrutura são
escolhas locais. [Logs Data Model](https://opentelemetry.io/docs/specs/otel/logs/data-model/),
[Semantic Conventions para eventos](https://opentelemetry.io/docs/specs/semconv/general/events/),
[serviços](https://opentelemetry.io/docs/specs/semconv/resource/service/),
[`error.type`](https://opentelemetry.io/docs/specs/semconv/registry/attributes/error/)
e [exceções em logs](https://opentelemetry.io/docs/specs/semconv/exceptions/exceptions-logs/).

ECS e Datadog confirmam a utilidade de origem, tempo, nível e correlação como
campos consultáveis. ECS separa ação, motivo, resultado e duração. Datadog
documenta atributos reservados e o uso de convenções de nome, tipo e aliases.
W3C Trace Context define propagação HTTP, formatos de IDs e limites de
privacidade para contexto distribuído. [ECS Event](https://www.elastic.co/docs/reference/ecs/ecs-event),
[ECS Log](https://www.elastic.co/docs/reference/ecs/ecs-log),
[ECS Tracing](https://www.elastic.co/docs/reference/ecs/ecs-tracing),
[ECS Base](https://www.elastic.co/docs/reference/ecs/ecs-base),
[ECS Service](https://www.elastic.co/docs/reference/ecs/ecs-service),
[Datadog Attributes and Naming](https://docs.datadoghq.com/logs/log_configuration/attributes_naming_convention/)
e [W3C Trace Context](https://www.w3.org/TR/trace-context/).

| Conceito EKOM | OpenTelemetry | ECS | Datadog |
|---|---|---|---|
| Instante civil | `Timestamp` | `@timestamp` | data do evento conforme mapeamento do produtor |
| Severidade | `SeverityText` e, se presente, `SeverityNumber` | `log.level` | `status`, com mapeamento de níveis |
| Origem | recurso `service.name` e componente em atributo próprio | `service.name` e componente em campo documentado | `service` e componente em atributo próprio |
| Classe do evento | `EventName` | mapeamento explícito, por exemplo `event.code` | atributo próprio |
| Correlação de trace | `TraceId` e `SpanId` | `trace.id` e `span.id` | `trace_id` com codificação aceita pelo destino |
| Resultado, motivo e duração | atributos, com `error.type` para categoria técnica | `event.outcome` nos valores aceitos, `event.reason`, `event.duration` em nanossegundos | atributos tipados, com unidade explícita no mapeamento |

O mapeamento preserva os valores EKOM sem equivalente direto, como `refused`
e `skipped`, em atributo próprio. A representação monotônica permanece
relativa quando não houver ancoragem civil confiável. O produtor deve
preservar essas distinções mesmo quando a exportação for acrescentada depois.
