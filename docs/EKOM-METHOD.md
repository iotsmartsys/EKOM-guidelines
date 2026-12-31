# Método EKOM

**Versão do documento:** 6.2

**Modelo EKOM:** 6.2

**Estado:** aprovado por ordem do Arquiteto

## 1. Objetivo operacional

O EKOM permite que uma solução seja especificada, implementada, documentada e
entregue sem que o Arquiteto precise executar diretamente o desenvolvimento.
A especificação governa o workflow normativo dos agentes de IA; o Arquiteto
mantém autoridade sobre decisões, riscos, validação e conclusão. A via curta do
Consultor para alteração pequena é uma exceção explícita e limitada.

> **Specifications orchestrate. Code implements.**

O método usa a menor dose de governança capaz de manter conhecimento vigente,
decisões relevantes registradas, execução auditável e resultados verificáveis.
Um controle sem ganho proporcional não é universalizado.

## 2. Autoridade do Arquiteto

O Arquiteto humano é a autoridade final sobre:

- intenção, prioridade e escopo;
- decisões arquiteturais;
- risco aceitável;
- relevância das críticas;
- suficiência das evidências;
- aprovação da solução;
- conclusão ou reabertura do workflow;
- integração, publicação e operação quando aplicável.

O Arquiteto não é um aprovador formal de decisões da IA. Ele confronta
recomendações e fatos, decide e assume responsabilidade pelo risco. Agentes
podem apontar conflitos, consequências e alternativas, mas não substituem essa
decisão nem expandem silenciosamente o escopo.

Autoridade humana não modifica evidência. Uma validação falha continua
registrada como falha. O Arquiteto pode aceitar risco residual, pedir nova
evidência, corrigir a implementação ou evoluir a especificação.

## 3. Especificação e fontes relacionadas

| Fonte | Responsabilidade |
|---|---|
| Especificação | comportamento, limites, estados e critérios de aceite |
| ADR ou RFC | razão de decisão e relação com a especificação afetada |
| Diretriz | regras do método e preservação local |
| Mapa de conhecimento | localização de fontes, lacunas e débitos técnicos aceitos |
| Changelog EKOM | estado resumido da transação, relações e ponteiros para fontes materiais |
| Dossiê | visão factual e navegação do sistema |
| Código e testes | implementação e evidências técnicas |
| Relatório | evidência de uma execução; não cria requisito |

Para cada comportamento existe uma autoridade normativa identificável.
"Fonte da verdade" não exige arquivo monolítico: especificações podem se
relacionar sem duplicar contratos.

A autoridade é limitada ao comportamento, garantia e restrição explicitamente
declarados. Título abrangente, menção a domínio, arquivo, classe, fachada,
componente ou dependência e inventário de elementos existentes não concedem
autoridade sobre extensões futuras. Listas são abertas por padrão, salvo
declaração normativa inequívoca de exaustividade.

Git registra autoria, branches, diferenças e linhagem. Esses dados não são
copiados manualmente para documentos, salvo quando necessários para explicar
decisão ou desvio material.

### 3.1 Preservação arquitetural local

O `AGENTS.md` do projeto localiza arquitetura, padrões e restrições. Por padrão,
toda implementação preserva organização e separação de responsabilidades,
segue o contrato aprovado e seus precedentes oficiais compatíveis e não cria nova camada, estrutura
ou abstração transversal por preferência do agente.

Uma evolução arquitetural identifica o padrão atual, a mudança, o alcance e a
decisão do Arquiteto. Ausência ou conflito de precedentes é incerteza a
registrar, não autorização implícita nem bloqueio automático.

### 3.1.1 Precedentes de interface

Em atividades com impacto em interfaces gráficas, a Engenharia deve investigar
as autoridades e os precedentes aplicáveis. Deve preservar a continuidade
visual, estrutural, semântica e comportamental do produto conforme o recorte
autorizado e privilegiar a reutilização de implementações compatíveis. Um
precedente de interface é uma implementação existente que evidencia um padrão
aplicável à funcionalidade em pelo menos uma dessas dimensões.

- **Autoridades normativas formalmente estabelecidas** determinam os requisitos
  e as restrições em seu alcance. Incluem a especificação, o contrato de
  engenharia aprovado e um Design System quando formalmente adotado com essa
  autoridade.
- **Referências executáveis expressamente aprovadas** demonstram as
  características cuja preservação foi determinada. Sua autoridade se limita
  ao alcance aprovado. A aprovação visual de um protótipo não governa por
  si só regras funcionais, de domínio ou de segurança.
- **Implementações compartilhadas existentes** oferecem componentes e
  composições para reutilização quando compatíveis com o contexto funcional e
  as regras vigentes.
- **Precedentes observados no produto** evidenciam padrões aplicáveis. A
  observação por si só não lhes confere autoridade normativa. Defeitos,
  inconsistências e soluções circunstanciais não são herdados automaticamente.

Selecione precedentes pelo contexto funcional e pelo alcance da especificação,
observando a [precedência do contrato de engenharia](REPOSITORY-ENGINEERING-CONTRACT.md#3-autoridade-e-precedência).
Um precedente inequívoco e compatível deve ser respeitado mesmo quando a
Autoria não o indicar expressamente. Se houver padrões conflitantes, primeiro
confronte as autoridades e o contexto. Use o mecanismo vigente de divergência
e deliberação quando restar uma decisão material sem resposta.

Na implementação, inspecione os precedentes antes de codificar. A ordem de
preferência é reutilizar diretamente estruturas existentes, estendê-las de
forma compatível, converter diretamente uma referência executável aprovada e,
por fim, construir uma nova estrutura com fundamento nos requisitos e nas
regras aplicáveis. A ordem orienta a escolha técnica conforme a aderência ao
recorte e não exige refatoração fora dele. Preserve a estrutura e o comportamento
que a referência executável demonstra no alcance aprovado. Privilegie a
transformação direta quando tecnicamente adequada, inclusive entre tecnologias
distintas.

A formalização acompanha o impacto. Um campo novo pode seguir implicitamente
a composição do formulário que o recebe. Um cadastro com precedente inequívoco
pode precisar de um único requisito. Um módulo pode referenciar composições
existentes, e um redesign deliberado pode prever referências executáveis e
homologações específicas. A regra vale também em projetos novos, em legados e
em produtos com padrões informais. Quando a investigação não identificar
precedente aplicável, uma solução nova pode ser implementável sob os requisitos
e as autoridades vigentes. Design System, protótipo, seção ou matriz própria e
homologação intermediária não são exigências gerais.

A [Autoria](../roles/AUTOR-DA-ESPECIFICACAO.md#precedentes-de-interface), a
[Análise de Implementabilidade](../roles/ENGENHEIRO-ANALISTA.md#precedentes-de-interface),
a [Implementação](../roles/ENGENHEIRO-IMPLEMENTADOR.md#precedentes-de-interface)
e a [Revisão](../roles/ENGENHEIRO-REVISOR.md#precedentes-de-interface) aplicam
esta diretriz nas responsabilidades e nos registros já previstos.

### 3.2 Unidade de trabalho

A especificação incremental é a unidade de comportamento, delegação e
orquestração. Ela contém o necessário para executar e avaliar o recorte:

- objetivo, contexto, escopo e fora de escopo;
- requisitos, contratos, estados e falhas relevantes;
- critérios de aceite e evidências esperadas;
- impactos, restrições, incertezas e experimentos necessários;
- referência ao relatório de análise e estado vigente dos bloqueadores.

Versões concluídas são preservadas. Mudança posterior de comportamento já
normatizado usa nova versão relacionada por `Amends`, `Supersedes`, `Corrects`
ou `Retires`, ou reabertura explícita pelo Arquiteto quando a convenção local
assim determinar. Extensão aditiva pode ser `New` e governar seu próprio
contrato.

### 3.2.1 Confronto de autoridade durante a autoria

Antes de recomendar prontidão, o Autor confronta a proposta com as fontes que
já governam os comportamentos necessariamente alterados ou restringidos. O
recorte considera estado, ciclo de vida, persistência, compatibilidade,
nomenclatura e fronteiras materiais, e não é ampliado pela simples coincidência
de API, arquivo, componente ou dependência.

O confronto mínimo:

1. localiza autoridades pelo mapa, dossiê, especificações e ADRs pertinentes;
2. classifica a relação como preservação, `New`, `Amends`, `Supersedes`,
   `Corrects` ou `Retires`;
3. identifica conflito, exceção, decisão transversal e fonte que precisa
   mudar;
4. registra a relação vigente na especificação e a matriz detalhada no
   relatório de análise;
5. devolve ao Arquiteto relação ambígua somente quando houver sobreposição
   material de contratos, e todo conflito normativo real, antes da prontidão.

Esse confronto é orientado por impacto, não uma leitura universal do acervo.
Uma especificação exploratória pode nascer com lacunas, mas não pode ser
recomendada como pronta enquanto outra autoridade aplicável ao mesmo
comportamento estiver omitida ou contraditória. Fonte adjacente, inventário
aberto e extensão aditiva não criam emenda ou bloqueio por si sós.

### 3.2.2 Contenção de escopo e preparação arquitetural

Uma especificação funcional governa seu comportamento e as mudanças locais
necessárias; ela não absorve por acúmulo uma nova baseline arquitetural.
Implementabilidade é avaliada contra a arquitetura e o recorte vigentes.

Existe pré-requisito arquitetural quando uma capacidade necessária não existe,
pode receber objetivo e validação independentes da funcionalidade e altera
materialmente lifecycle, ownership, concorrência, persistência, recuperação,
protocolo, segurança, API reutilizável, autoridades ou consumidores fora do
recorte. Impacto material ainda não delimitado impede prontidão somente quando
requisito ou evidência concreta indicar alteração fora do recorte; compartilhar
um componente não demonstra esse impacto.

O Autor mantém a funcionalidade em `Draft` e registra a dependência. O relatório
de análise delimita a capacidade ausente e recomenda análise arquitetural. O
Arquiteto decide se muda o desenho, aceita alteração local, cria ADR ou autoriza
especificação preparatória. A funcionalidade usa `Depends On`; a preparação,
`Enables`, sem duplicação de contrato.

A implementação funcional só é retomada depois que a preparação tiver sido
implementada e validada e a especificação for reconfrontada com a nova
baseline. A regra completa está na
[`ADR-0006`](adr/ADR-0006-SPECIFICATION-SCOPE-AND-ARCHITECTURAL-PREREQUISITES.md).

### 3.3 Critérios assertáveis sem fetichizar testes

Cada requisito obrigatório deve permitir distinguir sucesso, falha e ausência
de evidência. Na forma mínima adequada ao risco, o critério identifica cenário,
ação, resultado observável e meio de validação. `Dado / Quando / Então` é uma
linguagem útil, não obrigação de Gherkin ou ferramenta BDD.

Critérios como "adicionar testes", "validar o fluxo" ou "build aprovado" são
insuficientes quando não declaram o comportamento observado. Doubles preservam
a semântica material da integração substituída. Compilação comprova
compilabilidade, não execução; zero casos não comprova comportamento.

Isso não transforma teste em prova absoluta nem exige um teste por requisito.
Teste só integra o recorte quando a especificação o exige explicitamente,
vinculando cenário, resultado e meio ao requisito ou critério sustentado. Uma
menção genérica a qualidade, cobertura ou regressão não delega ao Implementador
o desenho de uma suíte. O Arquiteto decide se o conjunto exigido é suficiente
para aceitar o risco.

### 3.4 Objetivos multi-contexto

Quando um objetivo atravessa repositórios, serviços, aplicativos ou
infraestrutura, uma especificação coordenadora preserva o objetivo ponta a
ponta e cada contexto mantém seu contrato local. A conclusão coordenada exige
evidências materiais dos recortes e da integração; estados locais não a
comprovam automaticamente.

### 3.5 Roteamento documental

Responsabilidade conceitual exige destino operacional. Projetos EKOM 3.1
declaram no `AGENTS.md` e no mapa caminhos distintos para especificações,
ADRs/RFCs, relatórios, changelog e mapa.

```text
Especificação → contrato vigente e evidências exigidas
ADR/RFC       → decisão arquitetural durável e suas consequências
Relatório     → fatos, achados e evidências de uma atuação
Mapa          → localização, autoridade, relações, lacunas e débitos aceitos
Changelog     → estado resumido da transação, relações e referências
Git           → autoria, diferenças e linhagem técnica
```

Análise, implementação, challenge e validação produzem relatórios separados.
Esses relatórios podem recomendar mudança normativa, mas somente o Arquiteto a
incorpora à especificação ou aceita uma ADR.

Use um relatório por especificação, atividade e repositório participante em
`docs/reports/<id>/<atividade>/relatorio.md`. Use o identificador estável da
especificação em minúsculas e a atividade `analysis`, `implementation`,
`review` ou `validation`. Cada repositório mantém sua própria cópia local
referente ao seu recorte. Versão, data, autor e execução não compõem o caminho.

Na primeira atuação autorizada, crie o arquivo. Antes de atualizar, confronte
o ID, a atividade e o identificador canônico do repositório no cabeçalho com a
ordem, o caminho e o repositório de trabalho. Se houver colisão, identidade
ambígua ou alterações concorrentes sem reconciliação, suspenda a escrita.
Preserve no Git a versão integral anterior antes de substituí-la.

Consolide o resultado vigente. Para cada achado material, conserve disposição,
pendência, autoria e referência à revisão examinada. Atualize o item existente
e referencie evidências sem copiar transcrições ou acumular diários por rodada.
Cada papel escreve somente na atividade autorizada e referencia os resultados
dos demais. Revisão independente exige autor independente da implementação.

Em especificações em andamento, adote o caminho na próxima atuação de cada
atividade. Referencie os relatórios históricos pertinentes e reconcilie suas
pendências. Preserve os originais em seus caminhos, sem renomeação ou migração
em massa.

ADR é obrigatória quando a decisão cruza especificações ou componentes,
estabelece fronteira ou direção de dependência, impõe restrição durável,
envolve trade-offs relevantes ou substitui decisão arquitetural anterior.
Comportamento local permanece na especificação; escolha local de execução,
no relatório.

O roteamento, os ciclos de vida e a migração estão definidos na
[`ADR-0003`](adr/ADR-0003-DOCUMENT-ROUTING-AND-EVIDENCE-SEPARATION.md).

### 3.6 Visões do mapa de conhecimento

O mapa combina três perguntas sem duplicar contratos:

| Visão | Pergunta |
|---|---|
| Índice tabular | Onde está a fonte e qual sua autoridade? |
| Árvore | Como alvos, domínios e responsabilidades se organizam? |
| Diagrama | Como elementos separados se conectam ou dependem entre si? |

O índice de autoridade é obrigatório. A árvore é obrigatória quando contenção,
composição ou responsabilidade for material, especialmente com múltiplos
runtime targets ou três ou mais domínios relacionados. Mermaid é obrigatório
quando alvos implantáveis separadamente se conectarem por protocolo, API,
eventos ou dados, ou quando um fluxo cruzar três ou mais fronteiras.

Uma visão não aplicável permanece declarada com justificativa curta. Visuais
devem ser pequenos, estáveis e navegacionais; comportamento detalhado continua
na especificação ou ADR apontada pelo mapa. A regra completa está na
[`ADR-0004`](adr/ADR-0004-KNOWLEDGE-MAP-VISUAL-STRUCTURE.md).

## 4. Ciclo de vida e workflow

O workflow possui quatro estágios de engenharia:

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

- **Autoria:** transforma intenção em contrato, confronta autoridades e deixa a
  versão em `Draft` para análise.
- **Análise de Implementabilidade:** confronta a versão com baseline, código,
  consumidores e restrições. `Ready` torna a versão elegível à ordem de
  implementação.
- **Implementação:** depois de `Ready` e ordem explícita, agentes registram
  `In Progress`, executam e verificam tecnicamente. Ambiguidade normativa
  retorna à Autoria.
- **Revisão:** confronta implementação, contrato e evidências. Defeito técnico
  retorna à Implementação; defeito normativo retorna à Autoria.

Somente o Arquiteto determina `Done`, integração ou reabertura. Esses são atos
de decisão, não estágios extras de engenharia.

Retornos não são necessariamente fracasso. São aprendizado e evolução
controlada da especificação. Projetos que precisem de estados técnicos mais
granulares podem mantê-los, desde que não transfiram a autoridade de conclusão.

### 4.1 Entrada da implementação

A passagem exige análise `Ready` aplicável à versão normativa corrente e ordem
explícita do Arquiteto para implementar essa versão. A ordem é a aprovação e a
autorização; não existe promoção intermediária nem campo documental obrigatório
de autorização.

O Implementador registra `In Progress` como primeiro efeito da atuação. Se
faltar `Ready`, se a fonte normativa mudou depois da análise ou se a ordem for
ambígua, recusa sem mutação e orienta análise ou ordem inequívoca.

Correção devolvida pela Revisão não exige nova autorização enquanto versão,
recorte, arquitetura e risco não mudarem. Diagnóstico e experimento sobre
`Draft` exigem ordem própria e não produzem implementação normativa. A regra
completa está na [`ADR-0009`](adr/ADR-0009-FOUR-STAGE-WORKFLOW.md).

### 4.2 Via curta do Consultor

O Arquiteto pode dispensar especificação e análise `Ready` exclusivamente para
o Consultor de Arquitetura quando determinar explicitamente que a alteração é
pequena, ordenar a implementação sem especificação e delimitar objetivo,
recorte e operações.

A alteração permanece local, de baixo risco e compreensível sem novo contrato
funcional. Se exigir ou revelar ampliação material de arquitetura, contrato,
dados, segurança, protocolo, concorrência, operação, componentes, consumidores,
escopo ou risco, o Consultor não implementa o recorte ampliado nem divide o
trabalho para contornar o limite. Ele devolve ao Arquiteto o workflow governado
por especificação.

Se estiver na `main`, cria uma branch derivada dela antes da primeira mutação.
Ao final, atualiza obrigatoriamente o mapa de conhecimento com o elemento ou a
relação afetada e a fonte vigente. Permanecem aplicáveis validação proporcional,
entrega Git e permissões operacionais próprias. A regra completa está na
[`ADR-0015`](adr/ADR-0015-SMALL-CONSULTANT-IMPLEMENTATION.md).

## 5. Funções e papéis

Função necessária não implica pessoa, sessão ou agente separado. A segregação
é uma decisão proporcional a risco, incerteza, especialização e valor da
independência real.

### 5.1 Autor da Especificação

O Autor transforma a intenção em solução proposta, implementável e verificável.
Consulta repositório, arquitetura, conhecimento e precedentes. Pode usar IA
para localizar impactos, restrições e incertezas.

Ele diferencia fatos observados, decisões confirmadas, recomendações e
pendências. Não transforma comportamento legado em requisito nem preferência
técnica em decisão.

Antes de recomendar prontidão, identifica os elementos normativos afetados,
localiza suas autoridades e declara se a proposta preserva, altera, substitui,
corrige ou descontinua cada contrato pertinente. A matriz detalhada permanece
instrumento da investigação; o relatório registra somente conflito material
que sustente bloqueio. A especificação conserva as relações e decisões
normativas vigentes.

### 5.2 Análise de implementabilidade

A análise é obrigatória antes da implementação governada por especificação.
Pode ser executada:

- pelo próprio Autor;
- pelo Autor apoiado por IA;
- por agente especializado;
- por especialista separado quando risco ou incerteza justificarem segregação.

Seu relatório registra somente a classificação, os bloqueadores objetivos, a
reconciliação anterior, o controle resumido e as restrições indispensáveis ao
handoff. Evidências, impactos, incertezas ou experimentos aparecem apenas quando
sustentam diretamente um desses campos.

A análise aplica um teste de suficiência, não de exaustão: pergunta se existe
ao menos uma implementação tecnicamente plausível que satisfaça contrato e
restrições dentro da baseline e do recorte. Não exige solução interna completa,
escolha antecipada entre alternativas locais nem prova que somente poderá ser
produzida durante Implementação ou Revisão.

Para invocar fonte anterior como bloqueio, a análise demonstra cumulativamente
um requisito anterior explícito e aplicável, requisito novo necessariamente
incompatível, inevitabilidade do conflito independentemente da escolha técnica e
ausência de implementação conforme no recorte. Não exige prova negativa de
regressão nem cria experimento para procurar conflito hipotético.

O resultado usa exatamente uma classificação principal:

- Pronta [`Ready`];
- Não pronta — defeito da especificação [`Not Ready — Specification Defect`];
- Não pronta — pré-requisito arquitetural [`Not Ready — Architectural
  Prerequisite`];
- Não pronta — evidência requerida [`Not Ready — Evidence Required`];
- Não implementável — conflito de restrição [`Not Implementable — Constraint
  Conflict`];
- Desconhecida — impacto não delimitado [`Unknown — Impact Not Delimited`].

`Prontidão condicionada` não é resultado final. Condições são classificadas
como bloqueantes ou não bloqueantes. A análise distingue correção pertencente à
funcionalidade de capacidade arquitetural independente e recomenda análise
abrangente quando retornos sucessivos continuarem revelando novos bloqueadores
transversais.

Leitura de código não certifica comportamento que só pode ser confirmado por
build, protótipo, API, banco, infraestrutura ou hardware. Esses pontos são
registrados como experimentos necessários e separados em bloqueantes prévios ou
evidências posteriores. Só bloqueiam quando, sem o experimento, não for possível
determinar se alguma implementação conforme cabe nas restrições e na baseline.
Escolhas normais de engenharia e validações posteriores não retornam à
especificação por si sós. O resultado `Ready` torna a versão elegível à ordem
explícita de implementação.

### 5.2.1 Controle contra omissão

Objetividade limita a redação, não o confronto. Antes de classificar, o Analista:

1. cobre requisitos, critérios de aceite e débitos relacionados;
2. dispõe cada bloqueador do relatório anterior aplicável como mantido,
   descartado ou não bloqueante, sempre com regra e evidência;
3. confronta critérios com recorte e com remediações postergadas;
4. preserva no relatório até cinco restrições materiais para o handoff; e
5. antes de `Ready`, executa challenge limitado a contradição interna, critério
   insatisfazível, remediação fora do recorte e achado anterior omitido.

`Ready` é inválido se cobertura, reconciliação ou challenge estiverem ausentes.
O challenge não autoriza investigação aberta nem prova negativa de regressão.

Análise formal termina com relatório separado persistido no destino autorizado
do projeto. Parecer somente em conversa ou produzido sob proibição de escrita é
consultivo: pode informar o experimento, mas não estabelece `Ready` formal.

O relatório é síntese decisória, não transcrição da investigação. Possui no
máximo 800 palavras e somente classificação, bloqueadores com evidência e regra,
reconciliação anterior, controle resumido e até cinco restrições indispensáveis.
Não repete requisitos, propõe correções, antecipa implementação ou enumera
validações posteriores.

Crie ou atualize o relatório evolutivo em `docs/reports/<id>/<atividade>/relatorio.md` após confirmar especificação, atividade e repositório.

### 5.3 Implementador

O Implementador:

- verifica análise `Ready` da versão corrente e ordem explícita antes de
  investigar a solução;
- recusa sem mutação quando faltar análise aplicável ou ordem inequívoca;
- registra `In Progress` como primeiro efeito da atuação;
- implementa conforme a especificação autorizada;
- executa o build canônico proporcional dos entregáveis construíveis afetados,
  sem exigir autorização repetida na especificação;
- cria ou altera somente os testes explicitamente contratados pela
  especificação;
- implementa somente as evidências e verificações determinadas pela
  especificação e executa apenas as cobertas pelas permissões vigentes;
- registra decisões locais no relatório de implementação;
- produz relatório e evidências sem anexá-los à especificação;
- declara dúvidas, limitações e desvios;
- devolve ambiguidade normativa ao rascunho/análise.

Ele não inventa suíte, matriz ou cobertura. Teste existente fora do recorte não
é alterado para reconciliar uma API; incompatibilidade é registrada e devolvida
ao Arquiteto. Testes contratados compõem a evidência disponível, mas não são
argumento autorreferente de correção.

### 5.3.1 Build como obrigação da implementação

A autorização de implementação inclui o build não operacional dos artefatos
construíveis afetados. Projeto e delta determinam proporcionalmente comandos,
targets, configurações e consumidores; a especificação funcional não repete a
regra ordinária.

Build comprova construção — configuração, compilação, link, empacotamento ou
verificação equivalente — e não comportamento. Não autoriza execução de testes, hardware,
deploy, release, publicação, integração nem alteração externa. Comando híbrido
usa variante somente de build ou retorna ao Arquiteto para ampliar a operação.

Resultado falho ou não executado permanece explícito e impede declarar a
implementação concluída. Mudança exclusivamente documental ou ambiente sem
artefato construível não recebe build artificial. A regra completa está na
[`ADR-0008`](adr/ADR-0008-BUILD-INTRINSIC-TO-IMPLEMENTATION.md).

### 5.4 Revisor e challenge

Revisão é o quarto estágio. Sua profundidade, independência e challenge
adicional são proporcionais ao risco. Uma segunda perspectiva é especialmente
útil:

- pelo Arquiteto;
- pelo risco da mudança;
- por falha recorrente;
- por segurança, autorização, corrupção de dados, concorrência ou operação
  irreversível;
- quando uma segunda perspectiva tiver valor justificável.

O Revisor confronta implementação, contrato e evidências; levanta riscos,
inconsistências e pontos cegos e pode concluir que
não encontrou risco adicional relevante. Não substitui o Arquiteto, não aprova
ou reprova o workflow, não redefine critérios unilateralmente, não obriga o
Implementador a satisfazer narrativa de testes e não reabre decisão registrada
sem nova evidência.

Múltiplos agentes com capacidades, contexto e vieses semelhantes não equivalem
necessariamente a revisão independente. Quando independência for material, o
Arquiteto define como obtê-la e quais conflitos de participação invalidam a
alegação.

### 5.5 Consultor de Arquitetura

O Consultor apoia investigação, desenho, governança, especificação, análise,
implementação, revisão e coordenação dentro do recorte autorizado. Não recebe
autoridade humana e não alega independência no trabalho de que participou.

Sob determinação e ordem explícitas do Arquiteto, pode usar a via curta para
implementação pequena sem especificação. Ele recusa trabalho materialmente
maior, cria branch derivada da `main` quando estiver nela e atualiza o mapa de
conhecimento ao final.

## 6. Validação proporcional

Testes automatizados são evidências, não prova absoluta. Não são descartados:
são particularmente valiosos para regressões, regras complexas, casos
limítrofes, segurança e contratos estáveis.

Aplicam-se as regras:

1. somente a especificação inclui criação ou alteração de testes no recorte;
2. teste exigido vincula cenário, resultado, meio e critério sustentado;
3. testes não são alterados apenas para produzir resultado verde;
4. teste verde não comprova sozinho correção funcional ou arquitetural;
5. criar teste não autoriza executá-lo;
6. falha, ausência de execução e limitação de ambiente permanecem explícitas;
7. execução em dispositivo, API, banco ou infraestrutura real pode ter
   precedência para aceitação funcional;
8. evidência real não elimina automaticamente uma exigência normativa de
   regressão,
   segurança ou observabilidade;
9. o Arquiteto decide a suficiência do conjunto de evidências.

Evidências materiais podem incluir código e diffs, builds, execução real, logs,
testes, integrações, relatórios, decisões humanas e defeitos posteriores.

## 7. Ordem e execução dos agentes

Cada atuação começa por ordem do Arquiteto, diretamente ou por automação
autorizada. A ordem seleciona objetivo, especificação, função, recorte e
operações; não cria requisito concorrente.

Antes de agir, o agente lê o `AGENTS.md`, as regras comuns, o perfil aplicável,
a especificação e somente as fontes pertinentes. Uma mesma atuação pode
combinar autoria e análise quando isso estiver autorizado. Segregação de papéis
é registrada quando exigida por risco.

O Arquiteto decide transições relevantes. Agentes atualizam fatos, estados e
evidências sustentados por sua execução, mas não declaram aprovação ou
conclusão em nome próprio.

## 8. Contrato Git

Cada tarefa material deve:

1. começar em branch de trabalho derivada da `main`, nunca diretamente nela;
2. preservar alterações preexistentes e começar com árvore limpa;
3. produzir resultado material e versionável;
4. criar commit ao fim da etapa autorizada;
5. realizar push da branch de trabalho corrente;
6. terminar com árvore limpa.

A ordem que autoriza produzir mudança material inclui commit e push sem
confirmação final adicional. A especificação não precisa repetir essa
autorização. Atuação somente leitura não cria commit; proibição explícita do
Arquiteto prevalece. Falha de remoto é registrada sem apresentar a branch como
sincronizada, e alteração preexistente nunca é absorvida para obter limpeza.

A entrega Git intrínseca não autoriza force push, reescrita, merge, tag,
release, deploy, exclusão de branch nem publicação em outro destino. Git é a
evidência desses atos; documentos não repetem hashes sem motivo material.

### 8.0 Informações sensíveis não são versionadas

**Estado:** vigente por determinação do Arquiteto em 17/09/2026; aplica-se
imediatamente a todas as atuações EKOM, inclusive em repositórios privados.

Nenhuma informação sensível pode ser versionada. A proibição abrange código,
configurações, especificações, ADRs, relatórios, fixtures, logs, dumps, imagens,
anexos, artefatos gerados e metadados Git, incluindo mensagens de commit.
Inclui senhas, tokens, chaves privadas, credenciais, strings de conexão com
segredos, dados pessoais sensíveis e informações confidenciais do usuário,
cliente ou organização. A lista exemplifica, não limita a regra.

Mantenha valores sensíveis fora do controle de versão, em configuração local
ignorada, variáveis de ambiente ou armazenamento de segredos adequado ao projeto.
Versione somente exemplos com placeholders inequívocos ou dados sintéticos sem
vínculo com valores reais. Não copie valores sensíveis para evidenciar um achado;
registre apenas sua categoria, localização segura e disposição, sem reproduzi-los.

Antes de cada commit, confira os arquivos e o conteúdo efetivamente preparados,
inclusive documentos e artefatos, e retire ou sanitize qualquer informação
sensível. Antes do push, confira também os commits locais que serão enviados.
Não prossiga com commit ou push que contenha informação sensível. Ferramentas
de detecção podem complementar a conferência, mas resultado limpo não comprova
ausência de dados sensíveis. Não imponha uma ferramenta específica ao adotante.

`.gitignore` não protege arquivos já rastreados nem apaga histórico. Se houver
informação sensível previamente versionada, não a reproduza, preserve o trabalho
alheio e informe a exposição sem revelar o valor. Não envie commits que ainda a
contenham. A remoção do conteúdo atual não resolve a presença no histórico;
revogação/rotação de credenciais e saneamento do histórico exigem tratamento
explícito, com autorização própria para operações externas, reescrita ou force
push. A ordem ordinária de entrega não autoriza essas operações automaticamente.

A exigência de entrega e rastreabilidade nunca autoriza versionar informação
sensível. Preserve evidências apenas em forma sanitizada.

### 8.1 Branch derivada da especificação

Trabalho governado por uma especificação principal usa branch previsível
derivada do nome do documento normativo:

```text
docs/specs/<NomeDaEspecificacao>.md
             ↓
spec/<nome-da-especificacao>
```

O slug é o nome do arquivo sem `.md`, convertido para minúsculas. O nome do
arquivo deve usar segmentos alfanuméricos ASCII separados por hífen; automação
não inventa tradução, abreviação ou sufixo. Exemplo:
`docs/specs/ISSP-Battery-Level-Capability.md` usa
`spec/issp-battery-level-capability`.

Quando uma mudança afeta múltiplas especificações, a especificação coordenadora
define a branch. Se não houver coordenadora ou se a branch já representar outra
transação ativa, a criação é bloqueada e retorna ao Arquiteto; colisão não é
resolvida silenciosamente.

Essa convenção remove do Arquiteto a escolha operacional do nome Git e permite
gatilhos determinísticos. Ela não autoriza criar branch, commit, push ou iniciar
análise antes da ordem ou transição aplicável.

### 8.2 Encerramento de execuções iniciadas

Antes de promover estado, registrar validação como aprovada, criar commit,
realizar push ou responder conclusivamente, o agente confirma o estado terminal
de toda tarefa, build, teste, upload ou execução delegada que iniciou. Estado
pendente ou desconhecido bloqueia conclusão; cancelamento não fabrica sucesso.

## 9. Transações, lacunas e débitos técnicos

`EKOM-CHG-NNNN` identifica mudança; `EKOM-GAP-NNNN`, conhecimento ausente que
precisa sobreviver; `EKOM-DEBT-NNNN`, condição técnica conhecida cuja correção
foi conscientemente postergada pelo Arquiteto. Projetos migrados podem manter
namespaces EKM históricos para transações e lacunas.

Uma transação registra objetivo, especificação relacionada, estado, lacunas,
resultado e referências para ADRs ou relatórios materiais. Não é relatório,
diário de comandos ou espelho do Git.
Fechamento documental não substitui a decisão do Arquiteto de concluir a
especificação.

Débito técnico não é sinônimo de defeito, desvio, risco residual ou lacuna. Um
achado só se torna débito quando o Arquiteto aceita explicitamente a
postergação. A aceitação não altera evidência nem torna conforme uma violação
da especificação vigente.

O mapa de conhecimento mantém o registro canônico do débito com identidade,
estado, condição atual, alcance, evidência, consequência, decisão de
postergação, gatilho de reavaliação ou critério de quitação e relações com as
fontes e transações pertinentes. Os estados são `Accepted`, `In Remediation`,
`Repaid` e `Superseded`. Somente o Arquiteto aceita a postergação e determina a
quitação ou substituição; agentes registram fatos e o estado operacional
`In Remediation` quando sustentado.

Remediação usa uma `EKOM-CHG` e, quando aplicável, especificação ou ADR. Ela
percorre o workflow proporcional e só quita o débito com evidência compatível
com o critério registrado. Prazo, prioridade e estimativa são opcionais; um
gatilho material pode governar melhor a reavaliação. A regra completa está na
[`ADR-0013`](adr/ADR-0013-TECHNICAL-DEBT.md).

O limite de prontidão por suficiência, a autoridade normativa limitada, o
controle contra omissão e o formato curto e evolutivo do relatório estão
consolidados na
[`ADR-0014`](adr/ADR-0014-IMPLEMENTABILITY-SUFFICIENCY-BOUNDARY.md).

## 10. Adoção em legado

A adoção começa pequena:

1. inventariar sistema e fontes existentes;
2. criar fundação mínima;
3. registrar lacunas que afetam decisões reais;
4. especificar em profundidade somente o que será tocado;
5. aumentar controles apenas quando a experiência demonstrar valor.

Fundação recomendada:

```text
AGENTS.md
docs/
├── adr/
├── reports/
├── rfc/
│   ├── KNOWLEDGE-MAP.md
│   └── EKOM-CHANGELOG.md
└── specs/
    └── SYSTEM-DOSSIER.md
```

## 11. Aprendizado experimental

O EKOM registra código, diffs, builds, execução real, logs, testes, integrações,
relatórios, decisões e defeitos posteriores para confrontar tanto a solução
quanto o próprio método. Hipóteses podem ser sustentadas, revisadas ou
refutadas. Mudanças do modelo recebem versionamento e decisão rastreável.

Avaliação de perfil executor permanece instrumento experimental opcional. Ela
não é gate universal nem substitui avaliação da solução e decisão do Arquiteto.

## 12. Limites atuais

O EKOM 6.2 não define infraestrutura distribuída de agentes e não promete
autonomia completa de julgamento. O modelo atual não substitui Arquiteto,
testes, revisão, observabilidade ou CI/CD. Autonomia completa permanece
horizonte evolutivo condicionado a evidências futuras.

## Repository Engineering Contract

Antes de implementar, confirme a revisão do contrato aprovada pelo Arquiteto
ou responsável técnico humano e as regras aplicáveis à tarefa, inclusive na via
curta do Consultor. A IA pode propor o contrato; a aprovação é humana.

Aplique especificação da tarefa → contrato aprovado → precedentes oficiais →
código existente → preferência do implementador. Exceção a regra arquitetural
exige decisão humana com regra, motivo, alcance e validade. Precedente
contraditório não se torna norma.

Norma: [Repository Engineering Contract](REPOSITORY-ENGINEERING-CONTRACT.md).

## Logging e Diagnosticabilidade — EKOM 5.1 Experimental

**Estado:** experimental, r3. A versão do método está identificada no início
deste documento.

**EXP-LOG-001 — Aplicação.** O Arquiteto pode habilitar esta revisão para
software novo e manutenção de software em escopo delimitado, com decisão
rastreável, referência versionada ao
[Logging Engineering Standard](LOGGING-ENGINEERING-STANDARD.md) no contrato
de engenharia aprovado que registre a revisão experimental e seu alcance.
O padrão de logging da aplicação decorre do contrato e dos precedentes
existentes.
Para verificar a aplicabilidade, confronte essas fontes com a ordem, o
comportamento no recorte e a baseline diagnóstica afetada. Exceções a
obrigações aplicáveis exigem decisão expressa do Arquiteto. A promoção geral
para versão oficial é decisão distinta e expressa do Arquiteto.

| Estágio existente | Aplicação no recorte habilitado |
|---|---|
| Autoria | O Autor referencia o padrão e o contrato de engenharia, relaciona cenários e critérios aplicáveis e explicita testes a criar ou alterar quando necessários. |
| Análise de Implementabilidade | O Analista verifica suficiência e plausibilidade da implementação e da verificação previstas. Evidência de emissão fica para os estágios que a produzem e confrontam, salvo quando imprescindível à decisão de implementabilidade. |
| Implementação | O Implementador identifica as condições presentes, constrói a narrativa das etapas, decisões, falhas e resultados, entrega as informações à interface de logging, mantém o catálogo de erros conhecidos no recorte e registra a Diagnostic Coverage Matrix no relatório existente. |
| Revisão | O Revisor aplica o Logging Compliance Gate no relatório existente e encaminha não conformidades e limitações pelos retornos do quarto estágio. |

Na via curta, o Consultor aplica o Logging Compliance Gate na validação da
ordem e registra evidência proporcional no registro existente. Os critérios de
revisão independente, as permissões para criar e executar testes, o limite
de escopo e a autoridade sobre o aceite seguem o método vigente.
[Matriz e gate](LOGGING-COMPLIANCE.md),
[exemplo de ERP](examples/logging-narrativo-erp/README.md) e
[exemplos por componente e cenário](examples/logging-narrativo-componentes/README.md).
