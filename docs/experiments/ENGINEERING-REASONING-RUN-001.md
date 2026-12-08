# Registro experimental — raciocínio de engenharia na autoria do Smart ID

**Estado** — em andamento · **Registro inicial** — 07/12/2026

**Projeto** — Smart ID · **Especificação** — `SMART-ID-APISIX-API-KEYS-001` v0.2

**Natureza** — registro experimental, de caráter informativo

## Motivação e hipótese

A experiência com Technical Identity Management para MQTT mostrou que uma especificação qualificada como Ready ainda pode carregar premissas incorretas sobre a instalação existente. A investigação posterior registrou a divergência entre a coluna `created` no cadastro preexistente e `created_at` esperada na escrita, bem como lacunas sobre chaves, tipos e a procedure da instalação. O ERP Middleware serviu de referência prática, segundo a ordem de engenharia, para estudar como o Arquiteto investiga sistemas existentes, delimita responsabilidades e decide com evidência parcial. O [dossiê do ERP][erp] é contexto consultável do projeto. A ordem não identifica quais trechos do ERP foram usados diretamente pelo Especificador. [Investigação MQTT][mqtt] · [Entrega da compatibilidade MQTT][mqtt-entrega]

A hipótese é que orientar o agente por critérios de raciocínio de engenharia, em complemento à governança da EKOM, pode produzir conhecimento suficiente e relevante para a construção, reduzir decisões durante a implementação e diminuir retrabalho. A qualidade da especificação é tratada como consequência da investigação, do julgamento e do projeto técnico. O volume de documentação, por si só, não mede essa qualidade.

## Ambiente e abordagem

A EKOM 5.0 era a base normativa, com o Repository Engineering Contract v0.4 do Smart ID. O Arquiteto autorizou a EKOM 5.1 Experimental — Logging e Diagnosticabilidade r3 para este recorte, fixada em `fd5cc259920a5b2f9fed4c03d42d07318e7a60ad`. O Piloto 001 anterior avaliou a emissão MQTT e fornece evidência de referência para logging. [EKOM 5.0][ekom] · [Contrato local][contrato] · [Padrão r3][r3] · [Compliance r3][compliance] · [Piloto 001][piloto]

O Especificador usou uma referência experimental para compreender a demanda, investigar o sistema, questionar requisitos, avaliar riscos e projetar a construção. A ordem descreve a aplicação dessa orientação. Sua versão original, seu texto integral e a revisão usada na sessão não foram localizados nos históricos consultados. Esse material poderá ser vinculado quando identificado.

O Especificador investigou e consolidou o projeto técnico. O Arquiteto decidiu o escopo, os trade-offs e o encerramento da investigação. A IA Mentora apoiou avaliações arquiteturais. O Implementador confrontou a revisão aprovada com as análises anteriores e registrou bloqueadores antes da construção. Revisão independente da entrega e validação funcional são etapas distintas, ainda sem resultado neste registro.

## Sequência documentada

| Revisão do Smart ID | Evidência |
| --- | --- |
| `6135775` | v0.1, ADR-0013, análise inicial e Repository Readiness 062. [Especificação v0.1][v1] · [Análise v0.1][a1] · [Readiness 062][rr62] |
| `5c3910c` | v0.2 incorpora r3. O parecer da versão anterior não cobria a revisão experimental. Readiness 063 qualifica construção local e validação isolada. [Análise r3][a2] · [Readiness 063][rr63] |
| `f93ec3b` → `42e41f6` | O Implementador percebeu que a análise disponível antecedia a revisão normativa aprovada. A reanálise encontrou conflito entre a redação de segurança e dois requisitos da própria solução. [Revisão aprovada][conflito] · [Parecer com bloqueadores][a3] |
| `830603f` → `8317429` | A redação delimitou a persistência do hash e os canais autorizados para a chave. A reanálise confirmou a resolução dos dois conflitos. [Correção][correcao] · [Reanálise final][a4] |
| `23f4162` → `ff398d0` | A v0.2 passou a In Progress e a migration 018 entrou no histórico. Esse é o ponto observado da implementação. [Especificação em construção][v2] · [Migration 018][migration] |

As datas UTC nos nomes dos pareceres atravessam 08/12. O início da implementação está datado de 07/12 no fuso do projeto.

## Resultados observados

- **Investigação autônoma e reutilização.** A autoria examinou componentes, contratos, dependências, dados, infraestrutura e capacidades do APISIX. Reaproveitou mecanismos existentes de geração e hash, auditoria transacional, lock por identidade, guarda administrativa e exibição única no portal, além da documentação, dos testes anteriores e do conhecimento fornecido pelo Arquiteto. A especificação identifica a imagem de referência na configuração versionada e remete a conectividade, montagem efetiva do Secret e validação produtiva à ordem de infraestrutura. [Especificação v0.2][v2] · [Análise r3][a2]
- **Pensamento crítico e simplificação.** Segundo a ordem, os questionamentos levaram o Arquiteto a reconsiderar requisitos de ciclo de vida. A ADR-0013 registra emissão e revogação com a retirada de rotação específica, coexistência temporizada, expiração automática e suspensão individual. [ADR-0013][adr]
- **Projeto técnico de construção.** A v0.2 explicita responsabilidades entre camadas, modelo físico, contratos externos, guardas de segurança, concorrência, transações, falhas e critérios de validação. O desenho reutiliza `RequestId` local e descreve sua relação com auditoria e conflito em replay. [Especificação v0.2][v2]
- **Reconhecimento e aceitação de riscos.** A autoria explicitou a possibilidade de efeito remoto confirmado com persistência local ausente ou incerta. O Arquiteto aceitou o efeito residual e manteve o recorte sem retomada, compensação ou reconciliação automática. Identificar a inconsistência permitiu decidir conscientemente quais medidas cabiam à construção. [Especificação v0.2][v2] · [Análise inicial][a1]
- **Verificação de coerência.** A reanálise identificou que a proibição ampla de persistência de hash conflituava com `KeyHash` e que a exceção única para revelar o segredo ao administrador conflituava com o trânsito necessário ao APISIX. A correção explicitou a persistência autorizada do hash, o provisionamento remoto antes do commit e a revelação administrativa única após confirmação. [Parecer com bloqueadores][a3] · [Reanálise final][a4]

## Dificuldades e questões de engenharia

- **Investigação excessiva e suficiência.** Segundo a ordem, parte da investigação de infraestrutura ultrapassou as responsabilidades da aplicação. O Arquiteto precisou indicar expressamente quando havia conhecimento suficiente para consolidar a especificação. Resta avaliar em que momento uma investigação adicional poderia mudar uma decisão de construção e em que momento seu ganho marginal já era pequeno.
- **Composição de capacidades.** A ordem relata que o Especificador compreendeu o mecanismo de `RequestId`, mas inicialmente deixou de explorar sua composição com capacidades do APISIX. A v0.2 documenta a decisão final de manter `RequestId` local. Ela não permite reconstruir quais alternativas foram discutidas nem quando surgiram. [Especificação v0.2][v2]
- **Retrabalho documental.** A sequência de versões, ajustes de redação e reanálises mostra esforço adicional antes da construção. O benefício e o custo proporcional de cada passagem ainda precisam de evidência. [Análise inicial][a1] · [Análise r3][a2] · [Parecer com bloqueadores][a3] · [Reanálise final][a4]
- **Autonomia do engenheiro.** A ordem relata que as decisões arquiteturais já sustentavam a correção textual, mas o fluxo voltou ao Arquiteto. O parecer confirma o encaminhamento por afetar a redação dos canais de circulação e persistência de valores sensíveis. Vale investigar, em casos futuros, como distinguir decisão arquitetural ausente, decisões arquiteturais conflitantes, redação incompatível com decisão aprovada e defeito técnico cuja resolução pertence à competência do engenheiro. A questão aberta é quando a governança restringe desnecessariamente a resolução pelo papel competente. [Parecer com bloqueadores][a3] · [Correção][correcao]
- **Revisão arquitetural assistida.** A ordem registra que avaliações anteriores da IA Mentora deixaram passar contradições descobertas pelo Implementador. Os pareceres documentam a descoberta e a resolução, mas não preservam as avaliações da Mentora. A efetividade deve ser examinada para todos os participantes do fluxo.

## Aprendizados preliminares

Compreender a demanda envolve descobrir o resultado pretendido e testar premissas por investigação autônoma. Pensamento crítico e julgamento técnico ajudam a simplificar a arquitetura e transformar decisões em projeto de construção. Reutilizar conhecimento e evidências inclui examinar como capacidades existentes podem ser combinadas, além de entender cada mecanismo em separado.

Reconhecer incertezas e fronteiras de responsabilidade permite avaliar quais riscos precisam ser tratados pela solução e quais podem ser aceitos conscientemente. Reconhecer quando já há conhecimento suficiente para avançar exige julgamento sobre o impacto das lacunas restantes. A autonomia útil é proporcional à competência técnica e à autoridade de cada papel. Esses critérios são aprendizados experimentais, sem efeito sobre checklists, gates, artefatos obrigatórios ou etapas da EKOM.

## Continuidade

A próxima atualização poderá vincular a revisão de entrada, as evidências de cada etapa e os resultados observados, preservando a cronologia deste registro. Permanecem em aberto:

- Suficiência da especificação para um Implementador sem acesso às discussões de autoria e necessidade de novas intervenções do Arquiteto.
- Ocorrência e causas de retrabalho, inclusive por lacuna técnica, revisão desatualizada, contradição textual ou nova decisão.
- Qualidade técnica da implementação, qualidade narrativa e utilidade operacional dos logs, efetividade da revisão independente e resultado da validação funcional.
- Esforço operacional do Arquiteto, tempo e consumo de recursos ao longo do ciclo.

O recorte atual permite relatar decisões e correções observadas. A hipótese de redução de retrabalho e quaisquer benefícios quantitativos permanecem sem demonstração.

[erp]: https://dev.azure.com/TegmaDevOps/Tegma/_git/ERPMiddleware?path=/docs/specs/SYSTEM-DOSSIER.md&version=GCce558fb07f518da9a54600dd78400cc9f78d8940
[ekom]: ../REPOSITORY-READINESS.md
[r3]: https://github.com/iotsmartsys/EKM-guidelines/blob/fd5cc259920a5b2f9fed4c03d42d07318e7a60ad/docs/LOGGING-ENGINEERING-STANDARD.md
[compliance]: https://github.com/iotsmartsys/EKM-guidelines/blob/fd5cc259920a5b2f9fed4c03d42d07318e7a60ad/docs/LOGGING-COMPLIANCE.md
[piloto]: ../reports/ekom-5.1-logging-diagnosticability/validation/pilot-001.md
[mqtt]: https://github.com/iotsmartsys/OAuth2.0/blob/55b49bff15e383edb5ba20be5511930e3c511b0f/docs/reports/smart-id-mqtt-user-compatibility-001/investigation/2026-12-06T235420Z-e564ab3-mqtt-storage-contract.md
[mqtt-entrega]: https://github.com/iotsmartsys/OAuth2.0/blob/c6841b3b09926f648b49d921928a2b860155dbbb/docs/reports/smart-id-mqtt-user-compatibility-001/implementation/2026-12-07T003602Z-v0.2-9d2f968b-implementation.md
[contrato]: https://github.com/iotsmartsys/OAuth2.0/blob/ff398d09393b417b1f1f6f18da5e8b17dbda7b62/docs/rfc/REPOSITORY-ENGINEERING-CONTRACT-v0.4.md#adocao-experimental-delimitada--integracao-apisix-para-api-keys
[v1]: https://github.com/iotsmartsys/OAuth2.0/blob/61357759fc2ff2fc5117ec0ce14e8d89c59c0301/docs/specs/SMART-ID-APISIX-API-KEYS-001.md
[a1]: https://github.com/iotsmartsys/OAuth2.0/blob/61357759fc2ff2fc5117ec0ce14e8d89c59c0301/docs/reports/smart-id-apisix-api-keys-001/analysis/2026-12-08T004554Z-v0.1-codex-4f07f31a-implementability-analysis.md
[rr62]: https://github.com/iotsmartsys/OAuth2.0/blob/61357759fc2ff2fc5117ec0ce14e8d89c59c0301/docs/reports/repository-readiness/2026-12-08T004554Z-v0.1-smart-id-apisix-readiness-062.md
[a2]: https://github.com/iotsmartsys/OAuth2.0/blob/5c3910c04ba5d1b09fb60b6278b91354bd4e1da2/docs/reports/smart-id-apisix-api-keys-001/analysis/2026-12-08T012510Z-v0.2-codex-r3-implementability-analysis.md
[rr63]: https://github.com/iotsmartsys/OAuth2.0/blob/5c3910c04ba5d1b09fb60b6278b91354bd4e1da2/docs/reports/repository-readiness/2026-12-08T012510Z-v0.2-smart-id-apisix-readiness-063.md
[conflito]: https://github.com/iotsmartsys/OAuth2.0/blob/f93ec3b28fff2596fc198e29bfd8a75afadc2e7a/docs/specs/SMART-ID-APISIX-API-KEYS-001.md
[a3]: https://github.com/iotsmartsys/OAuth2.0/blob/42e41f6f2fec1ea3e99983ed0a10cbd9a4440975/docs/reports/smart-id-apisix-api-keys-001/analysis/2026-12-08T015516Z-v0.2-codex-f93ec3b-implementability-analysis.md
[a4]: https://github.com/iotsmartsys/OAuth2.0/blob/83174298b5b7773254ce077dee6c3858409f254b/docs/reports/smart-id-apisix-api-keys-001/analysis/2026-12-08T015940Z-v0.2-codex-830603f-implementability-analysis.md
[v2]: https://github.com/iotsmartsys/OAuth2.0/blob/23f416210d97b9f8ac165ce6ce96dd6c23a227d0/docs/specs/SMART-ID-APISIX-API-KEYS-001.md
[migration]: https://github.com/iotsmartsys/OAuth2.0/blob/ff398d09393b417b1f1f6f18da5e8b17dbda7b62/scripts/migrations/018_apisix_credential_reference.sql
[adr]: https://github.com/iotsmartsys/OAuth2.0/blob/61357759fc2ff2fc5117ec0ce14e8d89c59c0301/docs/adr/ADR-0013-API-KEY-LIFECYCLE-SIMPLIFICATION.md
[correcao]: https://github.com/iotsmartsys/OAuth2.0/commit/830603f058126430766cdae2090b01da16ac8515
