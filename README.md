# EKOM Guidelines

**Modelo EKOM vigente:** 5.0

**Estado:** aprovado e vigente

Para consultar as diretrizes localmente com Ollama, veja o [RAG EKOM](docs/RAG-OLLAMA.md).

Engineering Knowledge Orchestration Model (EKOM) é um modelo experimental de
orquestração de engenharia no qual a especificação governa o workflow
normativo dos agentes de IA, enquanto o Arquiteto mantém autoridade sobre
decisões, riscos, validação e conclusão. Uma via curta explicitamente ordenada
permite ao Consultor implementar alterações pequenas sem especificação.

Seu objetivo operacional é permitir que uma solução seja especificada,
implementada, documentada e entregue sem que o Arquiteto precise executar
diretamente o desenvolvimento. Agentes podem assumir amplamente a execução; o
Arquiteto preserva julgamento, prioridade, responsabilidade e autoridade.

> **Specifications orchestrate. Code implements.**

O EKOM sucede a formulação Engineering Knowledge Model (EKM) 1.x. O nome EKM,
os identificadores `EKM-CHG` e `EKM-GAP` e os registros de experimentos
anteriores são preservados como história e compatibilidade. A mudança de nome
está registrada no [`ADR-0001`](docs/adr/ADR-0001-EKM-TO-EKOM.md); a revisão
operacional 3.0 está no
[`ADR-0002`](docs/adr/ADR-0002-EKOM-3-OPERATIONAL-AUTHORITY.md); o roteamento
documental 3.1, no
[`ADR-0003`](docs/adr/ADR-0003-DOCUMENT-ROUTING-AND-EVIDENCE-SEPARATION.md); as
visões do mapa 3.2, no
[`ADR-0004`](docs/adr/ADR-0004-KNOWLEDGE-MAP-VISUAL-STRUCTURE.md); e o confronto
de autoridade na autoria 3.3, no
[`ADR-0005`](docs/adr/ADR-0005-SPECIFICATION-AUTHORITY-CONFRONTATION.md).
A contenção de escopo funcional e os pré-requisitos arquiteturais 3.4 estão na
[`ADR-0006`](docs/adr/ADR-0006-SPECIFICATION-SCOPE-AND-ARCHITECTURAL-PREREQUISITES.md).
Os gates não implícitos de implementação 3.5 estão na
[`ADR-0007`](docs/adr/ADR-0007-NON-IMPLICIT-IMPLEMENTATION-GATES.md), hoje
substituída.
A obrigação intrínseca de build na implementação 3.6 está na
[`ADR-0008`](docs/adr/ADR-0008-BUILD-INTRINSIC-TO-IMPLEMENTATION.md).
O workflow simplificado em quatro estágios 4.0 está na
[`ADR-0009`](docs/adr/ADR-0009-FOUR-STAGE-WORKFLOW.md).
Os testes dirigidos pela especificação 4.1 estão na
[`ADR-0010`](docs/adr/ADR-0010-SPECIFICATION-DRIVEN-TESTS.md).
A entrega Git intrínseca à atuação material 4.2 está na
[`ADR-0011`](docs/adr/ADR-0011-INTRINSIC-GIT-DELIVERY.md).
A branch previsível derivada da especificação 4.3 está na
[`ADR-0012`](docs/adr/ADR-0012-SPECIFICATION-DERIVED-BRANCH.md).
A normatização de débito técnico 4.4 está na
[`ADR-0013`](docs/adr/ADR-0013-TECHNICAL-DEBT.md).
O limite de prontidão por suficiência, a autoridade normativa limitada e os
controles contra omissão 4.5 estão na
[`ADR-0014`](docs/adr/ADR-0014-IMPLEMENTABILITY-SUFFICIENCY-BOUNDARY.md).
A autoria progressiva orientada pelo conhecimento 4.6 está no perfil do
[`Autor da Especificação`](roles/AUTOR-DA-ESPECIFICACAO.md) e na
[`DD-045`](docs/DESIGN-DECISIONS.md#dd-045--a-autoria-confirma-o-rascunho-antes-do-registro-normativo).
A implementação pequena pelo Consultor na versão 4.7, explicitamente determinada pelo
Arquiteto e sem especificação, está na
[`ADR-0015`](docs/adr/ADR-0015-SMALL-CONSULTANT-IMPLEMENTATION.md).

O EKOM deve começar pequeno. Governança é útil quando acelera decisões, reduz
retrabalho ou aumenta confiança; não quando apenas multiplica documentos,
agentes ou passagens operacionais.

## Princípios da versão 5.0

- A especificação é a fonte da verdade, nasce antes do código e possui ciclo de
  vida próprio.
- Antes do registro normativo, o Autor consulta o conhecimento existente,
  explora o código de forma dirigida, reconcilia dúvidas materiais em um
  rascunho e aguarda ordem explícita de escrita do Arquiteto.
- Antes da prontidão, o Autor confronta a mudança com as autoridades normativas
  dos comportamentos necessariamente alterados e torna relações ou conflitos
  materiais explícitos; proximidade de arquivo ou componente não amplia
  autoridade.
- Prontidão usa suficiência, não exaustão: deve existir ao menos uma
  implementação tecnicamente plausível e conforme no recorte, sem exigir
  escolhas locais nem evidências próprias dos estágios posteriores.
- Análise formal cobre requisitos, critérios e débitos, reconcilia bloqueadores
  anteriores e executa challenge limitado; seu relatório é curto, novo,
  imutável e persistido no destino autorizado.
- Implementabilidade é avaliada dentro da baseline e do recorte; capacidade
  arquitetural ausente, independente e transversal bloqueia a funcionalidade e
  é preparada separadamente.
- O fluxo possui quatro estágios: Autoria, Análise de Implementabilidade,
  Implementação e Revisão.
- Em repositório habilitado por Repository Readiness, análise `Ready` da versão
  corrente e ordem explícita do Arquiteto bastam para
  iniciar a Implementação; não existe promoção ou autorização documental
  intermediária.
- Implementação autorizada de artefato construível inclui seu build canônico e
  proporcional; testes, hardware e operações externas não são inferidos dela.
- Conhecimento, decisões e evidências permanecem persistentes, rastreáveis e
  evolutivos.
- Débito técnico é uma postergação consciente aceita pelo Arquiteto, distinta
  de defeito, desvio, risco residual e lacuna de conhecimento; aceitar não
  altera evidência nem conformidade.
- Agentes de IA podem investigar, implementar, verificar, documentar e produzir
  evidências dentro do recorte autorizado.
- O Arquiteto é a autoridade final sobre arquitetura, risco aceitável,
  relevância das críticas, suficiência das evidências, aprovação e conclusão ou
  reabertura do workflow.
- Análise de implementabilidade é obrigatória; segregação em um Engenheiro
  Analista separado não é.
- Revisão é o quarto estágio; challenge adicional, independência e profundidade
  são proporcionais ao risco.
- Testes automatizados são evidências, não prova absoluta. Sua criação ou
  alteração só integra o recorte quando exigida explicitamente pela
  especificação e vinculada a critérios de aceite; execução exige permissão
  operacional própria.
- Nenhuma informação sensível pode ser versionada, inclusive em repositórios
  privados. A [regra vigente](docs/EKOM-METHOD.md#80-informações-sensíveis-não-são-versionadas)
  exige conteúdo sanitizado e conferência antes de commit e push.
- Toda mudança material autorizada termina versionada, enviada na branch de
  trabalho e com árvore limpa, sem um segundo gate apenas para commit e push.
- Trabalho governado por especificação usa branch `spec/<slug>` derivada do
  nome do documento normativo, sem exigir que o Arquiteto escolha nomes Git.
- O Consultor pode implementar sem especificação somente quando o Arquiteto
  determinar explicitamente que a alteração é pequena e ordenar essa via; se o
  recorte crescer, a implementação para e retorna ao workflow com especificação.
  Na `main`, cria antes uma branch derivada dela e, ao final, atualiza o mapa
  de conhecimento.
- A IA amplia a capacidade do Arquiteto; não o substitui.

Os princípios normativos completos estão em
[`docs/PRINCIPLES.md`](docs/PRINCIPLES.md).

## Workflow governado pela especificação

```mermaid
flowchart LR
    A["1. Autoria"] --> N["2. Análise de Implementabilidade"]
    N -->|"Ready + ordem explícita"| I["3. Implementação"]
    N -->|"não Ready"| A
    I --> R["4. Revisão"]
    R -->|"defeito de implementação"| I
    R -->|"defeito da especificação"| A
    R -->|"Arquiteto aceita"| C["Done"]
    A -->|"pré-requisito arquitetural"| P["Preparação arquitetural"]
    P -->|"baseline validada"| A
    C -->|"Arquiteto reabre"| A
```

A especificação governa o fluxo e pode avançar ou retornar conforme o trabalho
produz conhecimento. Os agentes executam e registram evidências; retornos não
representam necessariamente fracasso, mas aprendizado controlado. O Arquiteto
decide as transições relevantes e é o único que determina conclusão ou
reabertura. A fonte Mermaid reutilizável está em
[`diagrams/ekom-specification-lifecycle.mmd`](diagrams/ekom-specification-lifecycle.mmd).

## Capacidades e responsabilidades

| Participante ou capacidade | Responsabilidade |
|---|---|
| Arquiteto | decidir arquitetura, prioridade, risco aceitável, relevância das críticas, suficiência das evidências, aprovação, conclusão e reabertura |
| Autor da Especificação | investigar repositório e arquitetura, confrontar autoridades afetadas e transformar intenção em contrato implementável e verificável |
| Análise de implementabilidade | registrar evidências, impactos, restrições, incertezas, experimentos e bloqueadores; classificar prontidão, defeito funcional, pré-requisito arquitetural, evidência requerida, conflito de restrição ou impacto não delimitado |
| Implementador | confirmar `Ready` da versão corrente e ordem explícita, registrar `In Progress`, implementar, executar o build canônico proporcional e registrar evidências |
| Crítico ou Revisor | revisar implementação, contrato e evidências; devolver defeitos ao estágio correto, sem autoridade para concluir o workflow |

Uma segunda perspectiva é especialmente valiosa em segurança, autorização,
corrupção de dados, concorrência, operações irreversíveis, falhas recorrentes ou
mudanças de alto risco. Ela não é presumida independente apenas por vir de
outro agente com capacidades, contexto ou vieses semelhantes. O crítico pode
concluir honestamente que não encontrou risco adicional relevante.

O Consultor de Arquitetura é um papel institucional de apoio transversal,
subordinado ao Arquiteto, e não uma autoridade paralela.

Excepcionalmente, ele pode implementar uma alteração pequena sem especificação
quando o Arquiteto assim a determinar e ordenar de modo explícito. A via curta
não cobre ampliação material de arquitetura, contrato, operação, escopo ou
risco. Se estiver na `main`, o Consultor cria antes uma branch derivada dela;
ao final, atualiza o mapa de conhecimento.

## Validação baseada em evidências

Testes são especialmente valiosos para regressões, regras complexas, casos
limítrofes, segurança e contratos estáveis. Não devem ser alterados apenas para
produzir resultado verde, nem usados pelo Implementador como argumento
autorreferente de correção.

A ordem de implementação não autoriza inventar testes. A especificação decide
se cria ou altera cada grupo de testes e o relaciona a cenário, resultado, meio
e critério de aceite. Teste não contratado fica fora do recorte; criar teste
contratado não autoriza executá-lo.

O build canônico dos entregáveis construíveis afetados integra a implementação
e não depende de repetição na especificação. Falha ou ausência permanece
explícita e impede alegar implementação concluída. Essa autorização não inclui
execução de testes, hardware, deploy ou publicação.

Conforme o contexto, a aceitação pode combinar código e diffs, builds, execução
em ambiente real, logs, testes, integração com hardware, APIs, bancos e
infraestrutura, relatórios dos atores, decisões do Arquiteto e defeitos
encontrados posteriormente. Em firmware e integrações, evidência no ambiente
real pode ter precedência funcional sobre testes isolados. O Arquiteto decide
se o conjunto é suficiente e qual risco residual aceita.

## Aprendizado experimental contínuo

**EKOM 5.1 Experimental, r3 — Logging e Diagnosticabilidade.** A revisão
orienta a construção de uma narrativa da execução, a preservação de detalhes
técnicos seguros e o registro de como a operação prosseguiu após uma falha.
A EKOM 5.0 segue oficial.
[Recorte de adoção](docs/EKOM-METHOD.md#logging-e-diagnosticabilidade--ekom-51-experimental),
[padrão](docs/LOGGING-ENGINEERING-STANDARD.md),
[exemplo de ERP](docs/examples/logging-narrativo-erp/README.md),
[exemplos por componente e cenário](docs/examples/logging-narrativo-componentes/README.md) e
[validação da r3](docs/reports/ekom-5.1-logging-diagnosticability/validation/run-003.md).

**Engenharia de Interfaces Orientada por Protótipos.** O experimento avalia
o uso de protótipos interativos aprovados pelo Arquiteto como referência da
especificação, com implementação isolada e homologação antes da integração
funcional. Os casos iniciais do iOS estão em validação experimental, sem
caráter normativo. [Registro do experimento](docs/experiments/PROTOTYPE-DRIVEN-UI-ENGINEERING.md).

As hipóteses da EKOM são continuamente confrontadas com experimentos reais.
Teorias, papéis e mecanismos podem ser confirmados, ajustados ou refutados
conforme evidências materiais produzidas pelos workflows. A EKOM não trata suas
premissas como dogmas: seu próprio modelo faz parte do objeto de aprendizado.

O histórico preserva tanto resultados positivos quanto falhas, custos,
limitações e defeitos posteriores. A evolução do modelo permanece rastreável em
ADRs, decisões de desenho, histórico experimental e Git, sem reinterpretar
retroativamente experimentos executados sob versões anteriores.

## Fluxo de desenvolvimento ponta a ponta

O diagrama abaixo mostra o caminho de uma funcionalidade da User Story até a
integração na referência de produção, com os pontos de decisão e os retornos.
A fonte está em
[`diagrams/flow-ekom-end-to-end.mmd`](diagrams/flow-ekom-end-to-end.mmd).

```mermaid
flowchart LR
    US["Analista de Negócio<br/>User Story com as funcionalidades"] --> ARQ

    subgraph ARQFASE["Arquiteto"]
        ARQ["Analisa a User Story"]
        ARQ --> ARQD{"Há dúvidas ou<br/>pendências?"}
        ARQD -- "Sim" --> ARQN["Trata com o Negócio<br/>esclarecimentos e apoio"]
        ARQN --> ARQ
    end

    ARQD -- "Não" --> AUTOR

    subgraph AUTFASE["Autor da Especificação"]
        AUTOR["Especifica no modelo EKOM<br/>o que implementar no repositório"]
        AUTOR --> AUTFIM["Encerra a autoria<br/>e submete à análise"]
    end

    AUTFIM --> ANALISTA

    subgraph ANAFASE["Engenheiro Analista<br/>agente de IA ou o próprio Arquiteto"]
        ANALISTA["Análise de Implementabilidade"]
        ANALISTA --> ANAD{"Classificação principal?"}
    end

    ANAD -- "Defeito da especificação" --> AUTOR
    ANAD -- "Evidência requerida" --> EVID["Experimento ou evidência<br/>autorizada"]
    EVID --> ANALISTA
    ANAD -- "Pré-requisito arquitetural<br/>ou impacto não delimitado" --> ARQPREP["Arquiteto decide análise,<br/>ADR e preparação"]
    ARQPREP --> PREP["Especificação preparatória<br/>implementada e validada"]
    PREP --> AUTOR
    ANAD -- "Conflito de restrição" --> ARQ
    ANAD -- "Ready" --> ORDER["Arquiteto ordena implementar<br/>a versão analisada"]
    ORDER --> IMPL

    subgraph IMPFASE["Engenheiro Implementador"]
        IMPL["Implementa o código"]
        IMPL --> BUILD["Executa builds"]
        BUILD --> TEST["Executa testes contratados,<br/>quando autorizados"]
        TEST --> IMPFIM["Submete ao<br/>Tech Lead / Revisor"]
    end

    IMPFIM --> REV

    subgraph REVFASE["Tech Lead / Engenheiro Revisor"]
        REV["Revisa toda a implementação"]
        REV --> REVD{"Está de acordo?"}
    end

    REVD -- "Não: ajustes na<br/>implementação" --> IMPL
    REVD -- "Não: defeito da<br/>especificação" --> AUTOR
    REVD -- "Sim" --> DEC["Arquiteto decide conclusão<br/>e integração"]
    DEC --> FIM["Done"]
```

Resultados não prontos não avançam o estado: defeito funcional retorna ao
Autor; evidência requerida volta à análise depois da execução autorizada;
pré-requisito ou impacto não delimitado retorna ao Arquiteto para preparação;
conflito de restrição exige novo desenho ou decisão. Achados de revisão voltam
ao Implementador. A integração na referência de produção permanece autorizada
por decisão humana.

## Responsabilidades das fontes

```text
Especificação → fonte normativa do comportamento, limites, estados e aceite
ADR/RFC       → razão de decisões; referencia a especificação afetada
Diretriz      → regras do método e de preservação
Mapa          → autoridade, hierarquia, relações, lacunas e débitos aceitos
Changelog     → estado resumido da transação, relações e referências
Código/testes → implementação e evidências técnicas
Git           → commits, autoria, diferenças e linhagem
Relatório     → evidência de uma execução; não cria requisitos
```

"Fonte da verdade" não significa "arquivo único". Para cada comportamento,
existe uma autoridade normativa identificável; fontes derivadas não competem
com ela.

O mapa usa tabela para autoridade, árvore para hierarquia e Mermaid para
relações materiais entre alvos. Árvore e diagrama seguem gatilhos proporcionais
e podem ser declarados não aplicáveis com justificativa.

## Estrutura inicial recomendada

```text
AGENTS.md
docs/
├── adr/
├── reports/
├── rfc/
│   ├── REPOSITORY-ENGINEERING-CONTRACT.md
│   ├── REPOSITORY-READINESS.md
│   ├── KNOWLEDGE-MAP.md
│   └── EKOM-CHANGELOG.md
└── specs/
    └── SYSTEM-DOSSIER.md
```

## Conteúdo

- [`docs/EKOM-CONCEPT.md`](docs/EKOM-CONCEPT.md): definição, visão, problema e limites.
- [`docs/EKOM-METHOD.md`](docs/EKOM-METHOD.md): método de referência 5.0.
- [`docs/VISION.md`](docs/VISION.md): estado futuro orientado por especificações.
- [`docs/PRINCIPLES.md`](docs/PRINCIPLES.md): princípios normativos do EKOM.
- [`docs/GLOSSARY.md`](docs/GLOSSARY.md): vocabulário canônico e termos legados.
- [`docs/adr/ADR-0001-EKM-TO-EKOM.md`](docs/adr/ADR-0001-EKM-TO-EKOM.md): decisão de evolução de EKM para EKOM.
- [`docs/adr/ADR-0003-DOCUMENT-ROUTING-AND-EVIDENCE-SEPARATION.md`](docs/adr/ADR-0003-DOCUMENT-ROUTING-AND-EVIDENCE-SEPARATION.md): roteamento e autoridade das fontes.
- [`docs/adr/ADR-0004-KNOWLEDGE-MAP-VISUAL-STRUCTURE.md`](docs/adr/ADR-0004-KNOWLEDGE-MAP-VISUAL-STRUCTURE.md): tabela, árvore e diagrama proporcionais no mapa.
- [`docs/adr/ADR-0005-SPECIFICATION-AUTHORITY-CONFRONTATION.md`](docs/adr/ADR-0005-SPECIFICATION-AUTHORITY-CONFRONTATION.md): confronto proporcional das autoridades afetadas durante a autoria.
- [`docs/adr/ADR-0006-SPECIFICATION-SCOPE-AND-ARCHITECTURAL-PREREQUISITES.md`](docs/adr/ADR-0006-SPECIFICATION-SCOPE-AND-ARCHITECTURAL-PREREQUISITES.md): contenção de escopo funcional e preparação arquitetural separada.
- [`docs/adr/ADR-0007-NON-IMPLICIT-IMPLEMENTATION-GATES.md`](docs/adr/ADR-0007-NON-IMPLICIT-IMPLEMENTATION-GATES.md): decisão histórica dos gates cumulativos, substituída pela ADR-0009.
- [`docs/adr/ADR-0008-BUILD-INTRINSIC-TO-IMPLEMENTATION.md`](docs/adr/ADR-0008-BUILD-INTRINSIC-TO-IMPLEMENTATION.md): build canônico como obrigação da implementação autorizada.
- [`docs/adr/ADR-0009-FOUR-STAGE-WORKFLOW.md`](docs/adr/ADR-0009-FOUR-STAGE-WORKFLOW.md): workflow vigente em quatro estágios.
- [`docs/adr/ADR-0010-SPECIFICATION-DRIVEN-TESTS.md`](docs/adr/ADR-0010-SPECIFICATION-DRIVEN-TESTS.md): criação e alteração de testes somente por exigência da especificação.
- [`docs/adr/ADR-0011-INTRINSIC-GIT-DELIVERY.md`](docs/adr/ADR-0011-INTRINSIC-GIT-DELIVERY.md): commit, push da branch corrente e árvore limpa como entrega intrínseca de mudança material autorizada.
- [`docs/adr/ADR-0012-SPECIFICATION-DERIVED-BRANCH.md`](docs/adr/ADR-0012-SPECIFICATION-DERIVED-BRANCH.md): convenção previsível de branch derivada do nome da especificação.
- [`docs/adr/ADR-0013-TECHNICAL-DEBT.md`](docs/adr/ADR-0013-TECHNICAL-DEBT.md): débito técnico aceito como conhecimento persistente, distinto de lacuna e defeito.
- [`docs/adr/ADR-0014-IMPLEMENTABILITY-SUFFICIENCY-BOUNDARY.md`](docs/adr/ADR-0014-IMPLEMENTABILITY-SUFFICIENCY-BOUNDARY.md): prontidão por suficiência, autoridade limitada e controle contra omissão.
- [`docs/adr/ADR-0015-SMALL-CONSULTANT-IMPLEMENTATION.md`](docs/adr/ADR-0015-SMALL-CONSULTANT-IMPLEMENTATION.md): via curta do Consultor para implementação pequena sem especificação.
- [`docs/ACTOR-EVALUATION.md`](docs/ACTOR-EVALUATION.md): avaliação experimental dos atores.
- [`docs/DESIGN-DECISIONS.md`](docs/DESIGN-DECISIONS.md): razões e evolução das decisões.
- [`docs/LEGACY-ADOPTION.md`](docs/LEGACY-ADOPTION.md): adoção incremental.
- [`docs/EXPERIMENT-HISTORY.md`](docs/EXPERIMENT-HISTORY.md): história EKM 1.x e aprendizados.
- [`docs/case-studies/`](docs/case-studies/): evidências históricas, não regras universais.
- [`diagrams/`](diagrams/): diagramas Mermaid do fluxo e das responsabilidades.
- [`roles/`](roles/): regras comuns e perfis oficiais separados por responsabilidade.
- [`templates/AGENTS.md`](templates/AGENTS.md): roteador oficial para projetos adotantes.
- [`templates/docs/`](templates/docs/): modelos separados de especificação,
  ADR e relatórios.
- [`templates/tools/validate_ekom_documents.py`](templates/tools/validate_ekom_documents.py):
  guarda estrutural opcional para documentos novos ou alterados.
- [`templates/`](templates/): ativos reutilizáveis.

## Qualificação obrigatória para adoção

A EKOM 5.0 exige [Repository Engineering Contract e Repository Readiness](docs/REPOSITORY-READINESS.md).
Regras explícitas de arquitetura, organização e estilo devem ser fornecidas e
aprovadas pelo Arquiteto/responsável técnico humano. A IA pode propor; não aprova.
`Not Ready` bloqueia implementação; `Conditionally Ready` habilita somente
escopos explicitamente Ready; `Ready` torna o alcance elegível ao workflow.
A via curta do Consultor também exige qualificação. Concluir a fundação não
significa estar habilitado a implementar.

A precedência é especificação da tarefa → contrato aprovado → precedentes
oficiais → código existente → preferência do implementador. Exceções normativas
exigem decisão humana explícita. Consulte a [ADR-0016](docs/adr/ADR-0016-REPOSITORY-ENGINEERING-CONTRACT-READINESS.md)
e o [roteiro do experimento, ainda não executado](docs/experiments/REPOSITORY-READINESS-RUN-001.md).
A versão 5.0 é major por introduzir esse pré-requisito; adotantes 4.x migram
deliberadamente, sem certificação retroativa.

## Adoção rápida

1. O Arquiteto delimita repositório, escopo e restrições.
2. O agente confirma branch de trabalho e árvore limpa.
3. O agente aplica
   [`EKOM-LEGACY-ADOPTION-INSTRUCTIONS.md`](templates/EKOM-LEGACY-ADOPTION-INSTRUCTIONS.md).
4. A fundação instala o roteador `AGENTS.md` e aponta para os perfis EKOM.
5. O responsável técnico aprova o contrato e habilita o escopo com avaliação
   de readiness; sem isso, implementação permanece bloqueada. A especificação
   aplicável governa o comportamento da tarefa no repositório habilitado.
6. Cada capacidade registra seu relatório e as evidências correspondentes; o
   Arquiteto incorpora decisões normativas e promove estados.
7. A entrega termina com fontes reconciliadas, commit, push e árvore limpa.

## Limite

O EKOM não substitui testes, revisão, observabilidade, infraestrutura de CI/CD
ou julgamento humano. Orquestração é a coordenação normativa do trabalho pela
especificação, não uma alegação de automação total. Qualidade e aceleração
continuam hipóteses a demonstrar em casos reais.
- [`docs/EKOM-CONCEPT.md`](docs/EKOM-CONCEPT.md): definição, objetivo e limites.
- [`docs/EKOM-METHOD.md`](docs/EKOM-METHOD.md): método de referência 5.0.
- [`docs/VISION.md`](docs/VISION.md): visão e horizonte evolutivo.
- [`docs/PRINCIPLES.md`](docs/PRINCIPLES.md): princípios normativos.
- [`docs/GOVERNANCE.md`](docs/GOVERNANCE.md): evolução e versionamento.
- [`docs/DESIGN-DECISIONS.md`](docs/DESIGN-DECISIONS.md): registro equivalente
  ao changelog de versões e decisões do modelo.
- [`docs/EXPERIMENT-HISTORY.md`](docs/EXPERIMENT-HISTORY.md): experimentos e aprendizados.
- [`docs/adr/`](docs/adr/): decisões arquiteturais do modelo.
- [`roles/`](roles/): perfis acionáveis por responsabilidade.
- [`templates/`](templates/): ativos reutilizáveis para adoção.

## Limite atual e horizonte

O EKOM 5.0 não promete substituição do Arquiteto nem autonomia completa de
julgamento. A interpretação conservadora da pesquisa pública e dos experimentos
registrados é que eles ainda não sustentam engenharia de software amplamente
autônoma, de ponta a ponta, sem supervisão e autoridade humanas. A base pública
dessa inferência está registrada no [`ADR-0002`](docs/adr/ADR-0002-EKOM-3-OPERATIONAL-AUTHORITY.md).
Autonomia completa permanece horizonte evolutivo, condicionado a novas
evidências, e não capacidade comprovada ou promessa atual.

O modelo não substitui testes, revisão, observabilidade, infraestrutura de
CI/CD ou julgamento humano. Ele os coordena de forma proporcional, preservando
a possibilidade de alterar o próprio método quando a evidência contrariar suas
hipóteses.
