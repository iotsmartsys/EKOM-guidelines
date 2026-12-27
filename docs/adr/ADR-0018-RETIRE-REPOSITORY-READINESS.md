# ADR-0018 — Extinção do Repository Readiness

**Estado:** Aceita por ordem de engenharia do Arquiteto

**Modelo:** EKOM 6.0

**Decisão relacionada:** [ADR-0016](ADR-0016-REPOSITORY-ENGINEERING-CONTRACT-READINESS.md)

## Contexto

A classificação do repositório introduziu impedimentos formais à evolução do
software e exigiu decisões arquiteturais adicionais para liberar atividades.

## Decisão

A EKOM 6.0 extingue Repository Readiness, seus critérios, estados, avaliações,
registros de habilitação e efeitos impeditivos, inclusive na via curta do
Consultor e nas extensões experimentais. A extinção também elimina o processo de
excepcionar ou revogar esses efeitos. A EKOM usa os mecanismos de engenharia
já vigentes para tratar os problemas técnicos da atividade.

O [Repository Engineering Contract](../REPOSITORY-ENGINEERING-CONTRACT.md)
continua a reger a construção no repositório. A análise de implementabilidade
continua a avaliar a versão da especificação e mantém seus critérios, resultados
e efeitos. Os demais mecanismos de engenharia permanecem aplicáveis conforme
suas respectivas fontes.

## Consequências

A versão major registra a alteração incompatível da regra de entrada. A parte
da ADR-0016 relativa ao contrato continua aplicável. A parte relativa à
qualificação, o [documento original](../REPOSITORY-READINESS.md) e as avaliações
já produzidas ficam como histórico limitado à versão sob a qual foram
registrados. O RUN-001 de Repository Readiness permanece registrado como
planejamento histórico encerrado sem execução.

Ao atualizar uma adoção, use os roteadores, perfis e templates da versão 6.0.
Avaliações antigas podem ser mantidas como evidência histórica, sem efeitos
sobre a atividade conduzida sob a nova versão. Cada adoção atualiza seus
artefatos locais em trabalho próprio.
