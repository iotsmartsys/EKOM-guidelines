# ADR-0017 — Logging e diagnosticabilidade

**Estado:** Decisões aprovadas para evolução documental experimental. R3 autorizada. Nova aplicação ao Smart ID e promoção dependem de decisão do Arquiteto.

**Data:** 2026-12-05

**Revisões:** EKOM 5.1 Experimental — Logging e Diagnosticabilidade, r2 e r3

**Autoridade:** ordens de engenharia do Arquiteto para as revisões r2 e r3

**ADRs relacionadas:** ADR-0003, ADR-0006, ADR-0009, ADR-0010, ADR-0015 e ADR-0016

## Contexto

A r1 introduziu padrão central, matriz e gate, com um contrato lógico tipado
inspirado em OpenTelemetry e validação por campos normalizados. A ordem da
r2 aprova cinco decisões que delimitam a responsabilidade de engenharia e
priorizam a utilidade das informações para diagnóstico humano. A avaliação
original segue registrada no [RUN-001](../reports/ekom-5.1-logging-diagnosticability/validation/run-001.md).

## Decisão

| ID | Decisão arquitetural | Aplicação na r2 |
|---|---|---|
| DA-01 | A obrigação decorre de condição objetiva do comportamento. O Implementador identifica condições. Exceção exige decisão expressa do Arquiteto. | A matriz e o gate registram conformidade, não aplicabilidade, não conformidade, conformidade não demonstrada e exceção autorizada. |
| DA-02 | A responsabilidade inclui produção das informações e entrega à interface de logging. O processamento posterior cabe à parte responsável pelo mecanismo. Auditoria segue os requisitos do projeto. | O padrão verifica a fronteira do produtor. Garantias de entrega ou persistência, detecção de perda, buffering, saturação, descarte e infraestrutura ficam fora da obrigação. |
| DA-03 | O padrão governa relevância, clareza, completude e utilidade diagnóstica. A mensagem usa linguagem natural. Atributos estruturados podem complementar. | As condições e os critérios incidem nas informações. Estruturas, nomes, tipos, serializações, formatos e interoperabilidade são escolhas locais. OpenTelemetry, ELK e Datadog são referências informativas. |
| DA-04 | Cada aplicação mantém seu padrão de logging conforme contrato de engenharia e precedentes. A aplicação pode usar seus documentos existentes. | As convenções locais devem comportar as informações obrigatórias. Um contrato específico de logging é dispensável. O catálogo de erros conhecidos evolui incrementalmente. |
| DA-05 | Os critérios vigentes de revisão independente continuam valendo integralmente. | O gate integra a validação da via curta ou a Revisão técnica existente, conforme o fluxo que já se aplica. Logging não cria gatilho de revisão independente. |

## Consequências

O Implementador demonstra cobertura no recorte habilitado e mantém o
catálogo quando introduzir ou identificar erros conhecidos dentro da sua
atuação. A verificação examina o que pode ser explicado a partir do registro
e de seu contexto relevante. O método reutiliza evidências, relatórios e
retornos que já existem. Em alvos sem relógio civil confiável, uma
referência temporal relativa utilizável permite localizar ocorrências no
domínio observado. As obrigações diagnósticas de auditoria, quando existirem,
vêm das fontes próprias do projeto.

- [Logging Engineering Standard](../LOGGING-ENGINEERING-STANDARD.md)
- [Diagnostic Coverage Matrix e Logging Compliance Gate](../LOGGING-COMPLIANCE.md)
- [Integração experimental ao método](../EKOM-METHOD.md#logging-e-diagnosticabilidade--ekom-51-experimental)

## Complemento da r3

A ordem da r3 incorpora a construção narrativa durante a implementação. O
Implementador usa os marcos do fluxo para explicar o que o software fez, por
que tomou determinada decisão e como prosseguiu depois de uma falha. A r3
explicita a preservação do diagnóstico técnico seguro e a comunicação do
caminho de tratamento, inclusive quando seu resultado permanecer indeterminado.
As decisões DA-01 a DA-05 e seus complementos continuam aplicáveis.

O [RUN-003](../reports/ekom-5.1-logging-diagnosticability/validation/run-003.md)
rastreia as alterações, o Piloto 001 e o exemplo executável em C#. O exemplo
tem caráter informativo. A autorização da r3 abrange a evolução do
experimento. A reaplicação ao Smart ID depende de ordem posterior.

## Critério de reavaliação

O [RUN-002](../reports/ekom-5.1-logging-diagnosticability/validation/run-002.md)
registra o confronto documental, os controles sintéticos e as limitações.
Em recortes autorizados, observe a facilidade de reconstruir fluxos, identificar
falhas, entender decisões e explicar operações impedidas. Observe também a
necessidade de recorrer a debugging e ao código-fonte, a autonomia da
sustentação, o esforço de implementação e a relevância da informação obtida.
Esses indicadores são experimentais e qualitativos. A utilidade das mensagens,
o custo de produzir e verificar a cobertura e a viabilidade em servidor e
dispositivos embarcados dependem de evidência prática. A autorização de nova
aplicação e eventual promoção são decisões expressas do Arquiteto.
