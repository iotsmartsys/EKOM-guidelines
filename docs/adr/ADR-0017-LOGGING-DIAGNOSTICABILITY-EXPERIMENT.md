# ADR-0017 — Logging e diagnosticabilidade na Revisão

**Estado:** Proposta experimental registrada. Promoção pendente.

**Data:** 2026-12-05

**Revisão resultante:** EKOM 5.1 Experimental — Logging e Diagnosticabilidade, r1

**Autoridade:** ordem de engenharia do Arquiteto para a evolução experimental

**ADRs relacionadas:** ADR-0003, ADR-0006, ADR-0009, ADR-0010, ADR-0015 e ADR-0016

## Contexto

A ordem de engenharia torna a diagnosticabilidade um atributo verificável de
qualidade. A EKOM 5.0 já governa tratamento de falhas, fontes normativas,
evidência e Revisão, e deixa formato e particularidades de logging ao contrato
local. Eventos insuficientes podem deixar uma implementação funcionalmente
correta sem meios de explicar uma falha, recusa, espera ou operação omitida.

## Decisão

A ordem aprovou padrão central de logging, matriz de cobertura diagnóstica e
gate de conformidade na Revisão existente. Esta revisão registra as seguintes
escolhas de engenharia.

- Um contrato lógico tipado, inspirado no OpenTelemetry, admite representações
  locais determinísticas, inclusive códigos compactos e tempo monotônico em
  ambientes restritos. Identificadores de classe, motivo e execução têm
  semânticas distintas. A correlação HTTP usa W3C Trace Context quando
  suportada. [Logging Engineering Standard](../LOGGING-ENGINEERING-STANDARD.md).
- O contrato local aprovado parametriza vocabulário, mapeamentos, limites e
  meios de verificação. A especificação identifica os cenários e os critérios
  da tarefa. A habilitação experimental usa a decisão e a qualificação
  existentes. [Aplicação no método](../EKOM-METHOD.md#logging-e-diagnosticabilidade--ekom-51-experimental).
- A matriz demonstra cobertura no relatório de implementação. A Revisão
  registra o gate no relatório de revisão e usa os retornos existentes.
  A via curta conserva sua validação proporcional conforme a ordem.
  [Matriz e gate](../LOGGING-COMPLIANCE.md).
- O alcance em legado segue as fronteiras diagnósticas afetadas e exige
  preservar a capacidade anterior relevante. A verificação usa evidência
  capturável no produtor. A operação da plataforma permanece sob a arquitetura
  e a governança próprias.

## Consequências

O Implementador passa a demonstrar cobertura diagnóstica no recorte habilitado.
O Revisor pode identificar falta de cobertura mesmo diante de sucesso
funcional. A captura e o exame de evidências adicionam custo proporcional ao
fluxo, com reuso de relatórios e testes contratados. Relógios sem referência
civil preservam a reconstrução local. Diagnóstico distribuído depende de
vínculo comprovável entre origens e deve declarar a fronteira observável.

## Critério de reavaliação

O [RUN-001](../reports/ekom-5.1-logging-diagnosticability/validation/run-001.md)
registra cinco exercícios sintéticos, seus limites e as decisões pendentes.
O Arquiteto decide escopo de eventual piloto, suficiência da evidência e
promoção. Custos em projetos reais e a eficácia da Revisão independente
continuam hipóteses a confrontar.
