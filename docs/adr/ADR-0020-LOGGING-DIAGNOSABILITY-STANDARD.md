# ADR-0020 — Logging and Diagnosability Standard v1.0

**Estado:** aceita pelo Arquiteto em 31/12/2026; diretriz v1.0 vigente na EKOM 6.1.

## Contexto

O experimento EKOM 5.1 r1–r3 demonstrou utilidade diagnóstica no Piloto 001.
A ordem do Arquiteto autoriza promover o núcleo técnico, com seis decisões.
A [ADR-0017](ADR-0017-LOGGING-DIAGNOSTICABILITY-EXPERIMENT.md) preserva a origem
experimental. A ADR-0019 já existe na branch `docs/ekom-6.1-interface-precedents`, portanto este registro usa
0020 para evitar colisão sem incorporar a evolução de interfaces.

## Decisão

| Decisão aprovada | Fonte operacional |
|---|---|
| DA-01 — Diretriz transversal obrigatória, sem habilitação experimental | Padrão v1.0 e integração no Método |
| DA-02 — Incidência incremental por comportamento, incluindo insuficiência diagnóstica no defeito | Padrão, Incidência e contrato e LOG-015 |
| DA-03 — Simplificado, regular e integral, classificação pelo Analista e pelo Consultor na via curta | Conformidade, Níveis de comprovação, DCM-001 e LCG-001/002 |
| DA-04 — Regras específicas do REC prevalecem; regra geral supre ausência, observadas limitações técnicas | Padrão, Incidência e contrato |
| DA-05 — Versão própria 1.0, histórico próprio, caminhos e IDs preservados | Padrão, Identificação e evolução e Histórico de alterações |
| DA-06 — Piloto suficiente, novos pilotos dispensados como pré-requisito | Padrão, Histórico de alterações; aceite Smart ID continua independente |

As obrigações técnicas têm fonte no [padrão](../LOGGING-ENGINEERING-STANDARD.md).
A comprovação tem fonte em [Conformidade](../LOGGING-COMPLIANCE.md).
Os IDs DA desta ADR identificam a ordem atual e são distintos das decisões
DA da ADR-0017. Esta decisão substitui a exigência de habilitação experimental
na revisão vigente, preservando as fronteiras técnicas e o histórico anterior.

## Consequências

A metodologia passa a referenciar explicitamente a diretriz 1.0. A adoção
pelos participantes acompanha a revisão EKOM deliberadamente adotada.
O REC usa a aprovação existente. Não há autorização paralela para especializar
logging. Evidências são incorporadas aos relatórios existentes conforme o nível.

O Arquiteto aprovou o impacto minor conforme Governança §5: a mudança
adiciona regra transversal com incidência incremental e mantém estados e papéis.
A versão oficial resultante é EKOM 6.1, sobre a main 6.0. As numerações
provisórias das branches de interfaces e relatórios evolutivos não reservam
versões oficiais; sua reconciliação permanece para integrações futuras (RR-01).
Seus conteúdos não integram esta promoção. Versões
futuras da diretriz não exigem automaticamente nova versão da metodologia;
alterações em papéis ou fluxo demandam avaliação própria de compatibilidade.

O núcleo diagnóstico é sustentado pelo piloto. Custo em outras tecnologias e
utilidade em diferentes operações continuam hipóteses a observar. A suficiência
para promoção foi decidida pelo Arquiteto, que aceitou RR-02 como risco residual.
DA-01 a DA-06 foram integralmente aprovadas e RI-01 foi encerrado após
reverificação independente em `8b16d9e`. Integração e publicação foram
expressamente autorizadas, sem alteração de repositórios participantes.
O [registro formal do aceite](../reports/logging-diagnosability-standard-001/validation/2026-12-31T180100Z-1.0-8b16d9e-aceite-oficializacao.md)
preserva a decisão humana, as referências e os limites.
