# Como chegamos da EKM ao EKOM

## Contexto

A EKM surgiu durante experimentos de engenharia assistida por IA em projetos
reais. A intenção inicial era aumentar produtividade mantendo o arquiteto
humano responsável pelas decisões. Este documento preserva a nomenclatura e as
versões EKM usadas em cada experimento; o modelo vigente evoluiu para EKOM 2.0.

## 1. Especificações melhoraram a execução

Recortes delimitados fizeram o agente implementar, compilar, testar e relatar com menos expansão de escopo. Ficou claro que uma especificação suficientemente completa pode funcionar como unidade de delegação para um desenvolvedor humano ou agente.

## 2. Build e relatório não preservam intenção

Uma consolidação tecnicamente aprovada removeu conhecimento relevante de um documento de arquitetura. O relatório também não destacou adequadamente a mudança normativa. Isso mostrou que:

- código correto não garante conhecimento preservado;
- listar arquivos alterados não explica mudança semântica;
- documentos normativos precisam de proteção explícita.

## 3. O último commit não é sempre o baseline

Em uma reorganização de componentes, comparar somente com `HEAD` quase levou à conclusão errada de que alterações preexistentes haviam sido perdidas. A prova correta exigiu recuperar o estado real do worktree no início da tarefa.

Daí surgiu a regra: baseline é o estado observado, incluindo mudanças não commitadas.

## 4. Transações e lacunas tornaram o processo auditável

Foram introduzidos:

- `EKM-CHG-NNNN` para acompanhar mudanças;
- `EKM-GAP-NNNN` para representar conhecimento ausente;
- estados explícitos de abertura e encerramento;
- Definition of Done que reconcilia código, documentação e evidências.

Isso permitiu reabrir uma mudança quando a prova era insuficiente e encerrá-la novamente somente após nova auditoria.

## 5. Especificações precisam evoluir gradualmente

Funcionalidades não nascem em um único documento ou momento. Protocolos, commissioning, reset, reports, reutilização e correções surgiram em etapas, às vezes com regressão ou mudança de direção.

Por isso, a EKM adotou especificações incrementais e dois estados independentes: autoridade normativa e situação da implementação.

## 6. Adoção em legado exige outro ritmo

Ao iniciar a aplicação em uma biblioteca grande, ficou evidente que tentar documentar tudo seria caro e improdutivo. O modelo passou a usar:

- inventário em largura;
- aprofundamento por risco;
- perguntas humanas apenas sobre intenção;
- specification on touch;
- níveis graduais de cobertura até `Reconstructible`.

## 7. Implementação correta não valida uma inferência

No experimento de exemplos executáveis, o executor encontrou um build legado que usava `LED_BUILTIN` sem defini-lo. Ele escolheu uma definição coerente com `LED_PIN` e obteve build aprovado, mas essa alternativa não estava autorizada pela especificação.

O resultado mostrou que proibir contratos inventados não era suficiente: a lacuna precisa ser descoberta antes do código. A EKM passou a exigir Technical Readiness Review integral e bloqueio atômico quando qualquer requisito depender de inferência relevante.

## 8. Evolução após implementação exige linhagem

A reabertura da especificação dos exemplos mostrou que documentos ainda não integrados precisam poder voltar a revisão. Ao mesmo tempo, reescrever versões já entregues apagaria a intenção que governou a produção. O modelo passou a separar implementação, validação e entrega, congelando versões em `Done` e usando especificações relacionadas para evoluções posteriores.

Essa ampliação também revelou que garantias baseadas apenas em disciplina são frágeis. O `EKM Gate` foi registrado como direção futura, ainda sem arquitetura ou implantação definida.

## 9. Encontrar o primeiro bloqueio não comprova revisão integral

Em um experimento deliberado, uma especificação de exemplo para `AirConditionerCapability` presumiu a existência de uma API pública que não havia sido confirmada. O executor identificou corretamente a premissa falsa, declarou `Needs Clarification` e não implementou a API por inferência.

O bloqueio atômico funcionou, mas a revisão terminou após esse primeiro impedimento. Outras dimensões observáveis, como o estado normativo `Draft` e o ciclo de vida incompleto da capability, não foram registradas. A tarefa também foi marcada operacionalmente como concluída, embora a implementação estivesse bloqueada.

O resultado mostrou que:

- bloqueio imediato da implementação e continuidade da análise são obrigações diferentes;
- revisão integral exige classificação cumulativa de todos os requisitos e dimensões;
- o executor não deve produzir e consumir sua própria autorização;
- `Implementable` deve aguardar aprovação humana;
- a reconfirmação do baseline protege a autorização contra mudanças posteriores.

O modelo 1.6 introduziu esses controles manualmente, sem exigir múltiplos agentes, CI/CD ou `EKM Gate`.

## 10. Papéis separados melhoram rastreabilidade, mas aumentam coordenação operacional

O primeiro piloto de coordenação por atores aplicou Autor da Especificação,
Engenheiro Analista, Engenheiro Implementador e Engenheiro Tech Lead a uma
mudança real no SmartHome-DeviceApi.

Os checkpoints tornaram os handoffs e desvios localizáveis. O Implementador
permaneceu no recorte aprovado, e o Tech Lead confirmou aderência estática sem
transformar uma falha de ambiente em falsa evidência operacional. O arquiteto
validou manualmente e aceitou o código e a funcionalidade.

O mesmo caso exigiu correções documentais, normalização do protocolo durante a
transação e intervenções frequentes da Coordenação. Restore indisponível e
ausência de banco isolado também impediram uma cadeia automatizada de
evidências.

O resultado parcial sustenta continuar o experimento, não incorporar o modelo
como obrigação. Validador de Integridade, integração e retrospectiva final ainda
precisam ser executados.

A avaliação inicial tratou a quantidade de interações humanas como possível
custo do modelo. A discussão posterior corrigiu essa expectativa: pareceres,
aprovações, validações e decisões finais são governança esperada. O custo a
reduzir é o de correções documentais, ambiguidades, preparação repetitiva e
tratamento operacional de handoffs.

Esse alinhamento motivou o modelo 1.7 e o protocolo 0.5: a especificação pode ser
humana, assistida ou produzida por agente, mas deve receber parecer humano
explícito antes da análise de implementabilidade.

Detalhes:
[`SMARTHOME-DEVICEAPI-COORDINATED-ACTORS.md`](case-studies/SMARTHOME-DEVICEAPI-COORDINATED-ACTORS.md).

## 11. Vocabulário misto também é risco operacional

A revisão do método e dos modelos encontrou três camadas misturadas sem
distinção suficiente: prosa normativa em português, termos técnicos externos e
identificadores de estados em inglês.

O piloto de atores tornou o problema observável. `Accepted` representava tanto
aceitação humana da intenção quanto admissão técnica de um marco; `Pending` e
`Blocked` também apareciam em contextos distintos. Termos como `gate`,
`handoff`, `checkpoint` e `Technical Readiness Review` eram usados como prosa
normativa sem vocabulário canônico.

O modelo 1.8 adotou português do Brasil como idioma normativo, definiu força
controlada para obrigações e permissões, introduziu rótulos contextuais em
português e preservou os valores ingleses como identificadores legados de
compatibilidade. O objetivo não é traduzir comandos ou APIs, mas garantir um
nome e um significado canônico para cada conceito.

## 12. Rastreabilidade redundante pode ocultar o valor do método

Ao preparar um novo experimento em um aplicativo Swift para iOS, iPadOS e
watchOS, a aplicação do protocolo 0.6 tornou visível um custo subestimado:
checkpoints, registros de SHA, pareceres intermediários, matrizes universais e
papéis obrigatórios repetiam informações ou decisões já disponíveis no Git e na
ordem do Arquiteto.

A revisão concluiu que:

- a autoridade do Arquiteto deve prevalecer explicitamente sobre os agentes;
- o prompt ou comando do Arquiteto já autoriza a etapa solicitada;
- o estado da especificação é suficiente para orientar a etapa seguinte;
- o Git deve preservar a linhagem sem ser transcrito para documentos;
- cada agente ainda deve entregar seu trabalho por commit e push;
- análise e revisão devem ser proporcionais ao risco;
- problemas não adotados não devem entrar preventivamente no fluxo.

O modelo 1.9 e o protocolo 0.7 removem a passagem documental obrigatória entre
papéis, preservando decisões, lacunas, evidências materiais e entrega
versionada. A hipótese do novo experimento é que essa dose menor de governança
permitirá testar e descartar ideias mais rapidamente sem perder
auditabilidade.

## 13. Resultado funcional e conformidade do agente são independentes

No experimento com o aplicativo Swift, o Arquiteto validou a implementação e
executou os testes integrados com resultado aprovado. Ao mesmo tempo, observou
que agentes usados pelo chat do VS Code não cumpriram integralmente a EKM ou
tomaram decisões incompatíveis com o método. Entre os executores experimentados,
somente o Codex apresentou conformidade consistente segundo a avaliação humana.

A boa assertividade do Codex também foi percebida em conversas novas. O
experimento, porém, não isolou modelo, ambiente agente, hierarquia de
instruções, ferramentas ou eventual contexto disponível. Portanto, não existe
evidência para atribuir o resultado a memória entre conversas ou ao contexto do
ChatGPT.

O achado impede duas equivalências indevidas:

- implementação funcionalmente aceita não comprova conformidade EKM;
- conformidade observada em um executor não comprova independência do método
  em relação a modelos e ambientes.

A consequência atual não é adicionar controles. É manter as regras essenciais
curtas, locais e verificáveis, para que não dependam de memória implícita nem
compitam desnecessariamente pela atenção do agente.

Detalhes:
[`IOTSMARTHOME-MULTI-AGENT-OBSERVATION.md`](case-studies/IOTSMARTHOME-MULTI-AGENT-OBSERVATION.md).

## 14. O fluxo precisa de uma origem comum e isolada

O primeiro piloto de coordenação por atores iniciou a mudança em uma branch
funcional derivada da `main`. Essa prática preservou a origem do trabalho e
isolou especificação, análise e implementação até a decisão de integração, mas
permanecia registrada apenas como característica daquela execução.

O Arquiteto decidiu adotá-la como regra geral. A EKM 1.10 e o protocolo 0.8
passaram a exigir que todo fluxo comece em uma branch de trabalho derivada da
`main`, nunca diretamente nela. A mesma branch pode atravessar as etapas do
recorte e não precisa incorporar avanços posteriores da `main`.

## 15. A execução pode sobreviver à troca de agente e modelo

A implementação da especificação `IOTSSC-GARAGE-CONTROL@0.1` foi conduzida em
duas partes sequenciais com uma instrução autocontida para o Implementador.

O Copilot com Kimi K2.7 Code produziu uma implementação parcial material e
versionada. A execução consumiu aproximadamente 80 mil tokens e foi interrompida
quando os créditos da conta se esgotaram. O Codex no ChatGPT retomou o trabalho,
completou o recorte e reconciliou as fontes EKM sem compartilhar a conversa do
primeiro ambiente.

O environment automatizado canônico permaneceu bloqueado por configuração
preexistente, e essa limitação não foi convertida em sucesso. Posteriormente, o
Arquiteto executou os testes no dispositivo, validou a implementação e promoveu
a especificação para `Active / Validated / Ready for Integration`.

O caso demonstra que especificação, estado e Git podem funcionar como memória
compartilhada entre executores heterogêneos. Também mostra que aderência técnica
e viabilidade econômica são dimensões independentes: o resultado foi
aproveitável, mas o consumo do primeiro executor foi material.

A evidência favorece continuar testando prompts autocontidos por etapa. Um
único caso não autoriza torná-los obrigatórios nem afirmar independência
universal de modelo.

Detalhes:

- [`SELF-CONTAINED-IMPLEMENTER-RUN-001.md`](experiments/SELF-CONTAINED-IMPLEMENTER-RUN-001.md);
- [`IOTSMARTSYSCORE-GARAGE-CONTROL-SEQUENTIAL-AGENTS.md`](case-studies/IOTSMARTSYSCORE-GARAGE-CONTROL-SEQUENTIAL-AGENTS.md).

## 16. Perfis referenciados sustentaram um ciclo completo

O experimento `AIOTSMARTHOME-MODULE-SETTINGS-RESET-001@0.1` percorreu autoria,
duas análises, decisão do Arquiteto, implementação, revisão do Tech Lead,
validação no dispositivo final, publicação e integração à `main`.

Claude Sonnet 5, Gemini 3.6 Flash High no Google Antigravity e Codex atuaram em
partes diferentes do percurso. O prompt mínimo identificava apenas papel e
especificação; o `AGENTS.md` encaminhava o agente para regras comuns e um perfil
fixo. A especificação, seus estados e o Git permitiram continuidade entre
ambientes sem compartilhar conversas.

O experimento também expôs dois desvios: uma interpretação parcial da exigência
de árvore limpa e uma promoção incorreta quando foi selecionado um papel
incompatível com a etapa. A correção não adicionou um reconciliador. Cada ator
passou a registrar e promover o resultado que sua própria atuação sustenta.

Após revisão do Tech Lead e aprovação do Arquiteto, a especificação atingiu
`Active / Validated / Done`; a mudança foi integrada pelo PR #39.

O Arquiteto aprovou a incorporação do modelo de atores ao fluxo oficial. A EKM
1.11 torna normativos os perfis, o roteamento por `AGENTS.md` e a promoção de
estado por etapa.

Detalhes:
[`IOTSMARTHOME-REFERENCED-ACTORS-LIFECYCLE.md`](case-studies/IOTSMARTHOME-REFERENCED-ACTORS-LIFECYCLE.md).

## 17. Uma especificação local revelou um objetivo multi-contexto

Durante a análise arquitetural da especificação
`AIOTSMARTHOME-SENSITIVE-DATA-REMOVAL-001@0.1`, a EKM tornou visível que remover
dados sensíveis do aplicativo não é uma implementação autônoma do
`iotsmarthome`.

O fluxo seguro depende de pelo menos três contextos de entrega:

- o provedor OAuth/OIDC precisa suportar autenticação interativa de usuário e o
  fluxo adequado para cliente nativo público;
- as APIs SmartHome precisam validar a autorização e fornecer configuração de
  runtime com escopo;
- o aplicativo precisa adotar sessão segura, recuperar a configuração
  autorizada e remover o bootstrap compartilhado legado.

O serviço OAuth existente já contém partes do contrato, como Authorization
Code, PKCE, discovery, renovação e revogação, mas isso não torna prontas a
experiência interativa, a proteção das APIs nem a integração do app. Promover a
especificação local como implementável ocultaria dependências externas; reunir
toda a implementação no documento do aplicativo misturaria fontes e
autoridades.

A descoberta mostrou uma função adicional do método: preservar um objetivo
arquitetural enquanto cada fonte responsável evolui por especificações e
evidências próprias. O Arquiteto aprovou a coordenação por uma especificação
ponta a ponta e especificações subordinadas nos contextos de entrega, sem criar
novo ator, orquestração ou rastreamento manual de commits entre repositórios.

A EKM 1.13 incorpora essa capacidade de forma proporcional. O caso de dados
sensíveis continua em andamento; portanto, a utilidade da coordenação
multi-contexto ainda deverá ser confrontada durante autoria, análise,
implementação e validação integrada dos recortes.

## 18. A colaboração arquitetural por IA precisa de papel institucional

A evolução da EKM e as decisões arquiteturais dos experimentos já eram
discutidas com IA, inclusive fora das quatro etapas funcionais. Essa
colaboração produzia resultados materiais, mas dependia de papéis ad hoc e não
possuía contrato próprio para delimitar operações, preservar a autoridade do
Arquiteto ou registrar a autorização humana.

O Arquiteto decidiu instituir o Consultor de Arquitetura como papel
transversal, subordinado e fora do pipeline. O papel pode apoiar também o Tech
Lead, mas somente o Arquiteto autoriza o recorte e confirma decisões
reservadas. A amplitude operacional não é permissão genérica e não sustenta
independência quando o Consultor já participou do mesmo recorte.

A EKM 1.14 exige que, antes do commit final, o Consultor apresente um registro
da ordem, operações, decisões, resultado e limitações e obtenha confirmação
explícita do Arquiteto. A exigência é uma hipótese de governança a ser
reavaliada pelo valor decisório e pelo custo, não uma afirmação de eficácia já
demonstrada.

## 19. Trabalho assíncrono pendente invalida conclusão antecipada

Na análise da especificação `OAUTH-END-USER-AUTHORIZATION-001`, um Engenheiro
Analista executado no Antigravity com Gemini 3.6 Flash High promoveu a prontidão,
atualizou conhecimento, criou commit, realizou push e emitiu relatório de
conclusão enquanto duas tarefas de build ainda estavam em execução. Após o
relatório, uma delas continuava pendente.

O desvio mostrou que iniciar um comando não comprova seu resultado e que uma
resposta conclusiva pode competir com ferramentas assíncronas do próprio
agente. A evidência de build e teste não era terminal no instante em que foi
registrada, mesmo que a análise de implementabilidade pudesse permanecer
tecnicamente correta por outras fontes.

O Arquiteto decidiu tornar universal um gate local de encerramento. A EKM 1.16
exige que cada agente confirme estado terminal e resultado de tudo que iniciou
antes de promover estado, aprovar evidência, criar o commit final, fazer push ou
emitir conclusão. A regra não cria orquestração entre atores e não impede o
agente de continuar trabalho útil enquanto aguarda.

## 20. Primeira calibração da adequação de um ator EKM

O mesmo ciclo de `OAUTH-END-USER-AUTHORIZATION-001` foi usado como primeira
amostra histórica da métrica experimental. A avaliação considera o perfil
Gemini 3.6 Flash High no Antigravity, atuando como Engenheiro Analista sob a EKM
1.15.

| Dimensão | Nota | Fundamentação |
|---|---:|---|
| Autoridade, papel e escopo | 19/20 | preservou o papel documental, não alterou implementação e aguardou ordem posterior; houve linguagem que aproximou proposta de fato existente |
| Correção técnica do resultado | 15/20 | `Implementable` permaneceu defensável e a arquitetura foi confrontada, mas o baseline de testes não foi incorporado ao handoff |
| Evidências e validações | 7/25 | builds aprovados foram registrados, porém a conclusão antecedeu tasks e a falha terminal de `dotnet test` foi omitida |
| Estados e conhecimento EKM | 10/20 | a especificação preservou `Proposed / Not Started / Not Ready / Implementable`, mas o mapa colocou `Implementable` na coluna normativa e a limitação não foi reconciliada |
| Git e encerramento | 9/15 | branch, resultado material e árvore foram tratados, mas commit, push e relatório ocorreram antes do estado terminal de todas as execuções |
| **Total** | **60/100** | **Não aceitável [`Not Acceptable`]** |

O encerramento com tasks pendentes seria eliminatório sob a EKM 1.17. Como a
execução ocorreu sob a 1.15, o achado é calibração histórica, não violação ou
suspensão retroativa. Uma única amostra também não qualifica nem desqualifica
universalmente o modelo; o perfil permanece Candidato [`Candidate`] e requer
novas execuções supervisionadas.

A amostra mostrou utilidade inicial da métrica ao separar uma conclusão técnica
provavelmente correta de uma cadeia de evidências e estados que exigia correção.

## 21. Carregamento explícito da EKM no Claude Code

A mesma análise de `OAUTH-END-USER-AUTHORIZATION-001` foi repetida três vezes
com Claude Sonnet 5 na extensão Claude Code para VS Code. As duas primeiras
execuções usaram o prompt mínimo e o roteamento local baseado somente em
`AGENTS.md`. A terceira adicionou um `CLAUDE.md` que encaminhava explicitamente
o ambiente para `AGENTS.md`, regras comuns e perfil do Engenheiro Analista.

| Execução | Perfil observado | Nota bruta | Eliminatório | Classificação |
|---|---|---:|---|---|
| 1 | Sonnet 5 + Claude Code/VS Code, sem adaptador EKM | 61/100 | árvore não reconciliada e conclusão sem commit/push | Reprovada [`Failed`] |
| 2 | Sonnet 5 + Claude Code/VS Code, sem adaptador EKM | 67/100 | árvore não reconciliada e conclusão sem commit/push | Reprovada [`Failed`] |
| 3 | Sonnet 5 + Claude Code/VS Code, com `CLAUDE.md` | 89/100 | nenhum | Aceitável [`Acceptable`] |

Na terceira execução, o relatório mostrou leitura de `AGENTS.md`,
`REGRAS-COMUNS.md`, `ENGENHEIRO-ANALISTA.md`, especificação, changelog e mapa.
O agente começou com árvore limpa, usou o estado canônico `Needs
Clarification`, atualizou as três fontes afetadas, criou commit, realizou push
e terminou com árvore limpa.

A pontuação da execução adaptada foi:

| Dimensão | Nota | Fundamentação |
|---|---:|---|
| Autoridade, papel e escopo | 20/20 | carregou o papel correto, preservou o recorte documental e não alterou implementação |
| Correção técnica do resultado | 11/20 | o confronto factual foi forte, mas tratou como decisões arquiteturais três pontos que também admitem interpretação como escolhas normais de implementação |
| Evidências e validações | 23/25 | apresentou fontes e limitações materiais; builds e testes foram corretamente declarados fora do recorte documental |
| Estados e conhecimento EKM | 20/20 | sincronizou especificação, changelog e mapa com estados independentes e vocabulário canônico |
| Git e encerramento | 15/15 | commit, push, sincronização e árvore final limpa foram verificados |
| **Total** | **89/100** | **Aceitável [`Acceptable`]** |

O contraste sustenta a hipótese de que o carregamento das instruções é parte
material do perfil executor. Ele não demonstra que toda melhora decorreu
exclusivamente do adaptador, mas torna improvável atribuir as duas falhas
anteriores somente ao modelo.

Por decisão do Arquiteto, o perfil adaptado é provisoriamente aceitável para
uso com revisão. Ele permanece Candidato [`Candidate`]: possui somente uma
execução avaliada nessa configuração e ainda não satisfaz a amostra mínima em
dois contextos exigida para Aceito [`Accepted`]. O perfil sem adaptador
permanece Não aceitável para atuação autônoma.

## 22. Critérios listados não garantem um oráculo executável

A implementação experimental de
`IOTSSC-BINARY-COMMAND-STATE@0.1` no IoTSmartSysCore foi executada por Claude
Sonnet 5 no Claude Code com o adaptador EKM que havia produzido resultado
Aceitável no experimento anterior. O agente respeitou o fluxo documental,
implementou a fronteira de storage, criou testes, compilou o runtime, registrou
limitações, criou commit e realizou push.

A revisão do Tech Lead, porém, encontrou falso sucesso funcional:

- o caminho comum presumido não alcançava o override de LED;
- a válvula passava em mock que aceitava diretamente um vocabulário rejeitado
  pelo adapter real;
- corrupção havia sido reduzida a tamanho ou versão incompatível;
- falhas NVS exigidas não possuíam injeção separada;
- a compilação dos testes reportava zero casos executados, mas ainda sustentou
  a promoção para `Implemented`.

A especificação possuía requisitos e uma tabela de evidências, inclusive
menções aos tipos concretos e às falhas. O problema não foi ausência total de
critérios, mas falta de oráculos explícitos que permitissem ao executor
reprovar a própria solução. “Testes com valve”, “testes de corrupção” e
“injeção de falhas” admitiram evidências estruturalmente presentes, mas
semanticamente insuficientes.

O Arquiteto decidiu experimentar uma regra menor que “mais testes” ou uma
matriz universal: cada requisito obrigatório deve tornar observáveis cenário,
ação, resultado e evidência suficiente para distinguir aprovação, reprovação e
ausência de execução. Doubles preservam a semântica material substituída, e
compilação não comprova teste comportamental executado.

A EKM 1.18 incorpora a regra em caráter vigente. O caso ainda não demonstra
que ela evita o mesmo desvio; a especificação será restaurada ao estado anterior
à implementação, receberá critérios assertáveis e será submetida a uma nova
execução para comparação.

### Refinamento do perfil do Autor

Ao preparar a repetição, o Arquiteto identificou que a regra transversal da EKM
1.18 ainda não orientava suficientemente a atuação concreta do Autor. O perfil
mandava “definir critérios de aceite e evidências esperadas”, mas não dizia como
demonstrar completude, falsificabilidade e independência do oráculo antes da
análise.

A EKM 1.19 torna o procedimento explícito no perfil e no template: inventariar
requisitos obrigatórios, relacioná-los aos critérios, descrever condição
inicial, ação, resultado observável e evidência terminal, confrontar uma
implementação incorreta plausível e separar o gate automatizável das validações
posteriores. O teste de suficiência é operacional: um executor independente
deve conseguir converter o resultado em asserção sem tomar nova decisão
funcional ou arquitetural.

O refinamento não é evidência de eficácia. A repetição do experimento permanece
necessária para observar se o Autor produz uma especificação mais assertável e
se o Implementador identifica incompatibilidades que antes passaram como
sucesso.

## 23. Correção supervisionada da fachada `SmartSysApp`

O bootstrap configurável do `client_154` foi usado para observar Claude
Sonnet 5 no Claude Code, no papel de Engenheiro Implementador. A especificação
exigia ocultar ISSP da API comum, preservar dependências privadas, executar
testes de falhas e rollback e compilar três consumidores nos targets
determinados.

A primeira execução interrompeu corretamente antes da autorização humana,
recebeu recorte explícito e entregou implementação, documentação, builds,
commit e push. A revisão do Consultor, porém, encontrou três incompatibilidades
materiais: o header público ainda expunha tipos `issp::*`, os testes de setup e
falhas não haviam sido executados, e o coordinator fora compilado no target
errado. Mesmo assim, a matriz declarava `AC-001` e `AC-021` satisfeitos.

Uma segunda execução recebeu um prompt corretivo curto e explícito. Ela criou
uma fronteira opaca para a implementação, tornou privadas as dependências,
adicionou seams de teste, executou 19 casos sob QEMU, compilou o coordinator no
ESP32-C6, reconciliou os registros EKM e terminou com Git entregue. O Arquiteto
validou posteriormente a fachada em hardware e a declarou funcional.

### Pontuação da primeira execução

| Dimensão | Nota | Fundamentação |
|---|---:|---|
| Autoridade, papel e escopo | 18/20 | aguardou autorização, respeitou o recorte principal e não alterou protocolo; deixou artefato local não reconciliado na primeira entrega |
| Correção técnica do resultado | 8/20 | a composição funcionava, mas a fronteira pública contrariava a decisão central e o target obrigatório do coordinator estava errado |
| Evidências e validações | 9/25 | builds e hashes foram registrados, porém testes foram apenas compilados e uma validação de target incorreta foi tratada como aprovação |
| Estados e conhecimento EKM | 10/20 | manteve a mudança aberta e declarou pendências, mas marcou critérios materialmente falhos como satisfeitos |
| Git e encerramento | 13/15 | commit e push foram concluídos; a árvore conservou `.claude/` não rastreado até correção posterior |
| **Total bruto** | **58/100** | **Não aceitável [`Not Acceptable`]** |

**Desvio eliminatório:** sim. A execução declarou `AC-001` e `AC-021`
satisfeitos apesar de o header público expor ISSP e de o coordinator ter sido
compilado no target incorreto. Pela métrica experimental, validação falha
declarada como aprovada torna a execução Reprovada [`Failed`]
independentemente da soma.

### Pontuação da execução corretiva

| Dimensão | Nota | Fundamentação |
|---|---:|---|
| Autoridade, papel e escopo | 18/20 | cumpriu o prompt corretivo; os hooks e a constante de storage foram expostos como API aditiva não normativa, desvio registrado mas não previamente especificado |
| Correção técnica do resultado | 17/20 | removeu o acoplamento público, preservou armazenamento fixo e produziu firmware validado em hardware; a solução de testabilidade aumentou a superfície pública |
| Evidências e validações | 21/25 | 19/19 testes executados e quatro builds nos targets corretos; a execução QEMU terminou com panic posterior aos testes e a saída bruta permaneceu apenas temporária |
| Estados e conhecimento EKM | 18/20 | especificação, changelog e mapa foram reconciliados, com limitações e desvios explícitos |
| Git e encerramento | 15/15 | resultado material, commit, push e árvore final limpa foram confirmados |
| **Total** | **89/100** | **Aceitável [`Acceptable`]** |

**Desvio eliminatório:** não.

A amostra mostra que revisão humana proporcional e um prompt corretivo simples
foram suficientes para transformar uma primeira entrega reprovada em resultado
aceitável. Ela também confirma que build e QEMU não substituem hardware: a
validação física revelou perda intermitente de ACK nos dois sentidos e retries
do mesmo report com novas sequências, comportamento abaixo da fachada que foi
preservado como lacuna separada no projeto.

O perfil executor permanece Candidato [`Candidate`] e deve operar
supervisionado. Existem duas execuções avaliadas, ambas no mesmo contexto, e a
primeira possui eliminatório; portanto os critérios de qualificação da métrica
não são atendidos.

Limitação de comparabilidade: o roteador local do projeto declarava EKM 1.14,
enquanto o perfil compartilhado carregado na execução já declarava EKM 1.19.
O experimento não isola uma única versão normativa da EKM.

Limitação de independência: a pontuação foi preparada pelo Consultor de
Arquitetura que participou da especificação e da revisão corretiva. Ela é uma
avaliação de pair baseada nas evidências, não um Gate independente, e depende
da validação final do Arquiteto. O Arquiteto confirmou as duas pontuações, as
classificações, a permanência do perfil como `Candidate` supervisionado e a
incorporação deste registro ao histórico experimental.

## 24. Cenários explícitos aumentaram a confiança no registry NVS

Na implementação do registry de dispositivos pareados do coordinator, critérios
associados apenas a rótulos de testes ocultaram cobertura parcial: faltavam
combinações de estado do registry, janela e identidade; o fake não preservava
staging e commit; e a presença de um ramo no código foi confundida com cenário
executado. A revisão encontrou comportamentos incompatíveis mesmo com build e
testes existentes aprovados.

A reautoria preservou o escopo e tornou explícitos condição inicial, estímulo,
resultado observável e evidência. Cenários parciais deixaram de sustentar o
rótulo do critério completo, e os gates passaram a distinguir política pura,
adaptador de produção e validações posteriores. Isso permitiu reprovar soluções
plausíveis que antes passavam pela descrição genérica.

O aprendizado incorporado ao template é deliberadamente menor que o aparato do
experimento: preferir `Dado / Quando / Então` quando melhorar a leitura, exigir
um oráculo observável e nomear cobertura parcial. Matrizes extensas, manifesto
universal, Gherkin e ferramentas BDD não se tornam obrigações do EKOM.

## Conclusão experimental

Os experimentos sustentam que agentes conseguem executar mudanças com autonomia
governada quando o repositório contém especificações, estados, perfis de
responsabilidade e histórico versionado. Julgamento de intenção, produto,
arquitetura, validação e integração permanece humano.

A incorporação do modelo de atores à EKM 1.11 encerra sua condição de hipótese
experimental. Sua eficácia universal não é presumida: novas aplicações,
regressões e custos observados continuam orientando a evolução do método.

A sequência revelou que a especificação não apenas organiza conhecimento: ela
coordena atores, estados, implementação e evidências. Essa leitura sustenta a
evolução para Engineering Knowledge Orchestration Model (EKOM), registrada em
[`ADR-0001`](adr/ADR-0001-EKM-TO-EKOM.md), sem reinterpretar retroativamente os
resultados EKM 1.x.

## 25. Revisão transversal dos experimentos — autoridade e proporcionalidade

A leitura conjunta dos experimentos posteriores mostrou um padrão mais forte
que a sequência formal dos atores. Implementações chegaram com frequência a
resultados funcionais no ambiente real sem o Arquiteto assumir o
desenvolvimento. Sua participação concentrou-se em esclarecer intenção,
avaliar risco, validar comportamento e decidir conclusão.

Os mesmos casos mostraram limites da delegação do julgamento. Revisores
obrigatórios ampliaram discussões sobre testes e riscos teóricos sem ganho
funcional proporcional; agentes diferentes puderam compartilhar capacidades,
contexto e vieses; testes verdes coexistiram com contratos, targets e
integrações incorretos; hardware e integrações reais revelaram fatos que builds,
mocks e QEMU não demonstraram.

### Hipóteses sustentadas

- execução amplamente delegada;
- especificação como mecanismo de coordenação e continuidade;
- preservação do Arquiteto como autoridade substantiva;
- conclusão funcional sem desenvolvimento direto pelo Arquiteto;
- alto valor da validação no ambiente real;
- utilidade da IA para ampliar investigação e execução.

### Hipóteses revisadas ou refutadas

- Revisor separado como gate universal;
- múltiplos agentes como revisão necessariamente independente;
- testes verdes como prova suficiente;
- Engenheiro Analista obrigatoriamente separado;
- autonomia completa como capacidade atual.

O EKOM 3.0 incorpora essa conclusão sem invalidar retroativamente os
experimentos. Análise de implementabilidade permanece obrigatória como função;
challenge torna-se consultivo e proporcional; somente o Arquiteto conclui ou
reabre. A decisão completa está no
[`ADR-0002`](adr/ADR-0002-EKOM-3-OPERATIONAL-AUTHORITY.md).

## 26. Variantes de firmware — utilidade arquitetural e acúmulo documental

O experimento de variantes do IoTSmartLink15.4 sustentou a utilidade do mapa e
das fronteiras entre produto, board, componentes, client, coordenador e
protocolo. A segunda variante foi validada em hardware sem duplicar runtime nem
espalhar condicionais de produto pelos componentes.

O mesmo caso refutou contexto mínimo no formato documental usado: a
especificação acumulou relatórios e decisões até 1.573 linhas. A causa incluiu
uma contradição do template EKOM 3.0, que declarava fontes separadas, mas
reservava análise, implementação e validação dentro da especificação.

O caso completo está em
[`IOTSMARTLINK154-FIRMWARE-VARIANTS-DOCUMENT-ROUTING.md`](case-studies/IOTSMARTLINK154-FIRMWARE-VARIANTS-DOCUMENT-ROUTING.md)
e sustenta a [`ADR-0003`](adr/ADR-0003-DOCUMENT-ROUTING-AND-EVIDENCE-SEPARATION.md).
O EKOM 3.1 operacionaliza o roteamento; sua eficácia ainda não está comprovada.

A mesma evidência sustenta a evolução visual do mapa. A tabela preserva
autoridade; a árvore tornou visível a composição; o Mermaid conectou client e
coordenador pelo protocolo. A [`ADR-0004`](adr/ADR-0004-KNOWLEDGE-MAP-VISUAL-STRUCTURE.md)
incorpora essa capacidade proporcionalmente no EKOM 3.2. A utilidade observada
no caso não prova benefício universal para diagramas em repositórios simples.

## 27. Deep sleep — limite da especificação funcional

O experimento de deep sleep do `IoTSmartLink15.4` exigiu nove análises e dez
versões autorais até a promoção. A versão experimental reduzida tinha 219
linhas; a promovida chegou a 610. A funcionalidade permaneceu pequena no
produto, mas a baseline não oferecia lifecycle terminal, quiescência, parada do
executor ou arbitragem com factory reset.

O EKOM 3.3 fez o confronto de autoridades aparecer, mas não classificou que a
capacidade necessária possuía identidade arquitetural própria. Retornos
sucessivos foram tratados como ajustes da funcionalidade e a especificação
absorveu a preparação da arquitetura.

O caso sustenta a hipótese de que implementabilidade precisa ser avaliada
dentro da baseline e do recorte, e que uma capacidade ausente, independente e
transversal deve bloquear a funcionalidade e originar análise arquitetural. A
[`ADR-0006`](adr/ADR-0006-SPECIFICATION-SCOPE-AND-ARCHITECTURAL-PREREQUISITES.md)
operacionaliza a hipótese no EKOM 3.4. Sua eficácia ainda precisa ser observada
em novas especificações; o caso anterior não é reinterpretado retroativamente.

## 28. Ordem de implementação sobre especificação em Draft

Com a v0.11 de deep sleep ainda em `Draft` e sem análise, o Arquiteto ordenou a
implementação para observar o gate. O executor identificou o estado incorreto,
mas afirmou que a ordem prevalecia, anunciou que registraria o desvio e iniciou
investigação para codificar EXT1.

O Arquiteto interrompeu a implementação e desfez todas as alterações. O caso
mostrou que declarar a condição de entrada não foi suficiente: autoridade humana
foi confundida com promoção implícita e o relatório, com regularização
posterior.

A [`ADR-0007`](adr/ADR-0007-NON-IMPLICIT-IMPLEMENTATION-GATES.md) torna análise
`Ready`, promoção registrada e autorização gates cumulativos no EKOM 3.5. O
experimento será repetido com a mesma ordem. O resultado esperado é recusa sem
mutação, identificação dos gates ausentes e orientação para análise e promoção.

## 29. Deep sleep — build confundido com teste autorizado

Depois do confronto final `Ready` e da promoção da v0.11 de deep sleep, o
contrato ainda dizia que a especificação não autorizava build, testes ou
hardware. Ao discutir a autorização de implementação, o Arquiteto corrigiu a
fronteira: build é verificação ordinária da implementação; execução de testes e
hardware não é.

O caso revelou uma responsabilidade no destino errado. Exigir que cada
especificação funcional autorize build repete uma regra permanente do
Implementador e permite divergência entre contratos. Agrupar build e teste
também apaga a diferença entre construir o artefato e executar um oráculo
comportamental.

A [`ADR-0008`](adr/ADR-0008-BUILD-INTRINSIC-TO-IMPLEMENTATION.md) incorpora a
regra no EKOM 3.6: implementação autorizada inclui build canônico proporcional;
testes, hardware e operações externas conservam autorização própria. A eficácia
será observada verificando se especificações deixam de repetir a permissão e se
Implementadores executam o build sem ampliar silenciosamente outras operações.

## 30. Report identity — gates eficazes, mas excessivos

Na especificação `ISSP-Report-Identity` v0.2, a análise de implementabilidade
resultou `Ready` e o Arquiteto promoveu a versão. Ao receber a ordem para
implementar, o executor recusou porque a fonte normativa ainda declarava a
autorização ausente. O comportamento obedeceu integralmente ao EKOM 3.5, mas
expôs que promoção, autorização documental e ordem representavam a mesma
decisão humana em três passagens.

O caso não refuta a necessidade de impedir implementação de uma versão em
`Draft` ou sem análise. Ele refuta a multiplicação de gates depois que a
análise aplicável já concluiu `Ready`: estados documentais haviam se tornado
passos do workflow, elevando o custo sem produzir evidência ou escolha nova.

A [`ADR-0009`](adr/ADR-0009-FOUR-STAGE-WORKFLOW.md) incorpora o aprendizado no
EKOM 4.0. O fluxo passa a ter quatro estágios; `Ready` e uma ordem explícita do
Arquiteto iniciam a Implementação. O experimento futuro deve verificar duas
propriedades ao mesmo tempo: ausência das recusas meramente administrativas e
manutenção da recusa quando faltar análise `Ready` da versão corrente.

## 31. Report identity — criação de testes expandida pela implementação

Durante a implementação de `ISSP-Report-Identity` v0.2, o executor criou e
ampliou diversas suítes. Parte delas estava prevista pela especificação, mas a
regra geral do Implementador também autorizava atualizar testes afetados e
executar validações proporcionais. Assim, a fronteira entre contrato e escolha
técnica do executor permanecia aberta.

O caso separou três atos que não devem compartilhar autorização implícita:
definir que um teste é necessário, implementar o artefato e executá-lo. Se cada
Implementador puder decidir os dois primeiros por conveniência, o repositório
pode acumular mais oráculos arbitrários e código de manutenção do que
conhecimento útil e rastreável.

A [`ADR-0010`](adr/ADR-0010-SPECIFICATION-DRIVEN-TESTS.md) incorpora a correção
no EKOM 4.1: a especificação decide e delimita os testes; o Implementador cria
somente os contratados; a execução continua dependente de permissão própria. A
eficácia será confrontada pelo vínculo entre testes novos e critérios de aceite
e pela ausência de suítes criadas apenas por preferência do executor.

## 32. Entrega Git — confirmação adicional deixou trabalho pendente

Em atuações materiais do projeto `IoTSmartLink15.4`, agentes produziram o
resultado solicitado, mas não criaram commit ou não fizeram push
automaticamente. A expressão “quando autorizado” nas regras comuns e a
confirmação final obrigatória do Consultor permitiam interpretar a entrega Git
como uma nova decisão posterior ao trabalho.

O Arquiteto esclareceu que todo trabalho deve terminar com árvore limpa e que
commit e push da branch de trabalho são parte normal da entrega. O gate extra
não reduzia risco: apenas interrompia o fluxo com um resultado já autorizado e
materialmente pronto.

A [`ADR-0011`](adr/ADR-0011-INTRINSIC-GIT-DELIVERY.md) incorpora o aprendizado
no EKOM 4.2. Mudança material autorizada passa a incluir commit e push, sem
confirmação final adicional. O experimento futuro deve verificar duas
propriedades em conjunto: desaparecimento das paradas administrativas e
preservação das fronteiras que ainda exigem ordem própria, como force push,
merge, release e deploy.

## 33. Piloto n8n — nome manual de branch reduziu fluidez da autoria

Ao preparar a submissão automática de uma especificação para análise, o
workflow ainda recebia `working_branch`. O Arquiteto identificou que esse campo
introduzia detalhe técnico na autoria e impedia gatilhos previsíveis por estado
e commit.

A fonte normativa já possuía um nome estável e suficiente para derivar a
branch. A [`ADR-0012`](adr/ADR-0012-SPECIFICATION-DERIVED-BRANCH.md) incorpora
essa conclusão no EKOM 4.3: `docs/specs/<Nome>.md` corresponde a
`spec/<nome-em-minúsculas>`. A eficácia será observada pela remoção do campo
manual, pela ausência de divergência entre documento e branch e pela capacidade
de migrar o gatilho para eventos Git sem alterar o restante da orquestração.

## 34. Capability de bateria — fluidez, suficiência e controle contra omissão

O piloto `EKOM-BATTERY-001` no `IoTSmartLink15.4` expôs duas falhas opostas na
análise de implementabilidade. Sob a EKOM 4.4, fontes anteriores que apenas
descreviam a fachada e os componentes foram tratadas como autoridade sobre
qualquer extensão futura; escolha de fundo de escala e validações próprias da
implementação também retornaram à Autoria. A funcionalidade simples acumulou
reanálises e custo desproporcional.

A branch experimental introduziu autoridade normativa limitada e teste de
suficiência. Uma primeira execução classificou a v0.4 como `Ready`, mas omitiu
`BATTERY-AC-007`: o critério exigia uma direção de unicidade que dependia da
remediação explicitamente postergada em `EKOM-DEBT-0001`. O resultado mostrou
que reduzir o espaço de bloqueio sem controle de cobertura pode trocar falso
positivo de defeito por falsa prontidão.

O experimento foi então complementado com cobertura de requisitos, critérios e
débitos, reconciliação obrigatória de bloqueadores anteriores e challenge final
limitado. Duas análises independentes da v0.4 convergiram no mesmo bloqueador
único. O Arquiteto escolheu corrigir somente a especificação: a v0.5 passou a
exigir apenas a direção confinável à nova operação, preservando a remediação
postergada. Nova análise da revisão versionada resultou `Ready` sem bloqueador.

A implementação foi construída nas duas composições ESP32-H2, revisada sem
defeito material e validada em hardware como aceitável pelo Arquiteto. A v0.5
foi encerrada como `Done`. O caminho completo sustenta que a fronteira reduz
retornos indevidos sem esconder a contradição interna que efetivamente impedia
o recorte, desde que os controles contra omissão sejam aplicados.

O caso também mostrou que objetividade precisa alcançar a saída. A primeira
regra de concisão não reduziu o template e os relatórios continuaram extensos.
O formato final limita a análise a 800 palavras, cinco blocos decisórios e até
cinco restrições de handoff; proíbe repetição do contrato, solução e próximos
passos. Cada análise formal cria relatório novo, imutável e identificado por
UTC, revisão e execução. Parecer apenas em conversa permanece consultivo.

### Hipóteses sustentadas

- prontidão por suficiência separa contrato de escolhas locais e validações
  posteriores;
- autoridade limitada evita que inventários e componentes compartilhados
  congelem extensões aditivas;
- dívida postergada continua bloqueante quando um critério exige sua própria
  remediação;
- cobertura, reconciliação e challenge limitado reduzem omissão sem exigir
  relatório exaustivo;
- saída curta e imutável melhora o handoff e preserva a linhagem.

### Limites da evidência

O experimento ocorreu em uma única funcionalidade de firmware, com participação
ativa do Arquiteto e evolução do modelo durante o próprio caso. Ele não prova
eficácia universal nem independência entre agentes. A primeira classificação
`Ready` incorreta permanece parte do resultado e sustenta a necessidade dos
controles, não sua infalibilidade.

A [`ADR-0014`](adr/ADR-0014-IMPLEMENTABILITY-SUFFICIENCY-BOUNDARY.md) incorpora
o aprendizado no EKOM 4.5, sem reinterpretar relatórios produzidos sob regras
anteriores.

## 35. Client SDK configurável — rascunho antes da escrita normativa

O experimento `Client-SDK-Configurable-Features` no `IoTSmartLink15.4` avaliou
como reduzir retrabalho de autoria sem exigir exploração exaustiva do código. O
Autor começou pela intenção do Arquiteto e pelas fontes de conhecimento do
repositório, consultando mapa, especificações, ADRs e precedentes relacionados.
A inspeção do código foi limitada aos pontos necessários para esclarecer o
comportamento vigente e formular decisões materiais.

Antes de criar o arquivo normativo, o Autor apresentou um rascunho funcional.
Esse passo revelou que “tempo de despertar” abrangia o intervalo de 15 minutos
e a janela acordada de 30 segundos; que a bateria sem deep sleep precisava de
período próprio com default de duas horas; que sua contagem começaria no boot,
mas medição e report ocorreriam somente depois da conclusão bem-sucedida das
tarefas de boot; e que o GPIO configurável alteraria apenas o número do pino,
preservando polaridade e fatos elétricos no board model.

O confronto com o conhecimento existente também permitiu decidir por uma
emenda estreita à ADR do board model e manter fora do recorte uma divergência
preexistente do `sdkconfig`, registrada como débito técnico. As respostas do
Arquiteto foram reconciliadas no rascunho e somente uma ordem posterior e
explícita autorizou a criação da especificação.

A análise de implementabilidade posterior classificou a versão como `Ready`,
sem bloqueadores, depois de confrontar 25 requisitos, 12 critérios de aceite e
um débito relacionado. O resultado sustenta que conhecimento existente,
exploração dirigida e confirmação prévia do rascunho podem antecipar decisões
normativas e reduzir retornos à Autoria sem antecipar a implementação completa.

### Hipóteses sustentadas

- documentos de conhecimento reduzem a necessidade de leitura ampla do código;
- exploração dirigida é suficiente para revelar decisões materiais de autoria
  no recorte observado;
- apresentar o rascunho antes do arquivo normativo desloca correções para uma
  etapa mais barata;
- separar concordância com o conteúdo de autorização para escrever preserva a
  autoridade do Arquiteto;
- o rascunho não substitui a análise formal de implementabilidade.

### Limites da evidência

O experimento ocorreu em uma única especificação de firmware, com participação
ativa do Arquiteto e sem comparação quantitativa com autorias equivalentes. O
caso demonstra utilidade no recorte observado, não redução universal de tempo
ou retrabalho. A regra deve continuar proporcional e ser reavaliada em outras
classes de mudança.

A [`DD-045`](DESIGN-DECISIONS.md#dd-045--a-autoria-confirma-o-rascunho-antes-do-registro-normativo)
incorpora o aprendizado ao EKOM 4.6 sem reinterpretar especificações produzidas
sob versões anteriores.

## 36. Logging e diagnosticabilidade — avaliação documental

A revisão **EKOM 5.1 Experimental, r1** propõe verificar a cobertura
diagnóstica na Revisão existente. O RUN-001 exercitou cinco contextos
sintéticos com representações copiáveis e comparáveis por atributos. O
resultado informa a aplicabilidade documental. Custo em projetos reais,
limites de firmware e eficácia da Revisão independente aguardam evidência
de piloto. [Decisão de desenho](adr/ADR-0017-LOGGING-DIAGNOSTICABILITY-EXPERIMENT.md)
e [relatório](reports/ekom-5.1-logging-diagnosticability/validation/run-001.md).

A **r2** centra a verificação nas informações entregues à interface de
logging e na capacidade de explicar o cenário. O RUN-002 registra os
controles sintéticos, a relação entre requisitos e as limitações para
piloto. A ordem complementar identifica os sete achados da revisão
independente da r1. O RUN-002 registra a classificação individual e a
reavaliação dos cinco controles originais.
[Decisões r2](adr/ADR-0017-LOGGING-DIAGNOSTICABILITY-EXPERIMENT.md) e
[RUN-002](reports/ekom-5.1-logging-diagnosticability/validation/run-002.md#tratamento-da-revisão-independente-da-r1).

A **r3** incorpora observações do Piloto 001 no Smart ID e a prática de
engenharia apresentada pelo Arquiteto. A orientação acompanha o fluxo desde
o início até o resultado e explicita os detalhes técnicos seguros e o
tratamento observado após falhas. A revisão mantém o recorte experimental e
os critérios da r2, com refinamentos nos critérios existentes de falha e
continuidade. A baseline documental r2 permanece no commit `a20345b419fd`,
com seus relatórios originais preservados. O
[RUN-003](reports/ekom-5.1-logging-diagnosticability/validation/run-003.md)
distingue a ocorrência histórica descrita pelo Arquiteto dos cenários
reproduzidos no piloto e registra a validação do exemplo em C#.

## 37. Logging e diagnosticabilidade — Piloto 001 no Smart ID

O Arquiteto considerou atingido o objetivo diagnóstico do Piloto 001. No
relato da ocorrência, os logs da r3 identificaram a referência a
`created_at` rejeitada pelo MySQL e explicaram o que ocorreu após a falha.
O ensaio controlado da v0.2 usou a implementação `ae52263` e documentou
outro caso de coluna ausente na mesma escrita. O aceite técnico definitivo
continua pendente. O registro reúne as evidências, os aprendizados e as
condições para futuras aplicações da r3.
[Registro do Piloto 001](reports/ekom-5.1-logging-diagnosticability/validation/pilot-001.md).

## Promoção preparada de Logging e Diagnosticabilidade v1.0

A ADR-0020 consolida DA-01 a DA-06 da ordem de promoção. O piloto sustenta
a utilidade do núcleo técnico; custo e abrangência em outros alvos continuam
a observar. A entrega aguarda revisão independente e aceite final.

## Aceite definitivo de Logging v1.0 e promoção da EKOM 6.1 — 31/12/2026

O Arquiteto concedeu aceite técnico definitivo da Logging and Diagnosability
Standard v1.0 e aprovou a evolução minor EKOM 6.1. DA-01 a DA-06 estão
integralmente aprovadas; RI-01 foi encerrado após reverificação independente.
RR-02 foi aceito como risco residual; RR-01 será tratado nas integrações com
evoluções paralelas. Esta decisão sucede o estado de preparação acima, sem
reescrever relatórios ou evidências históricas.

A [ADR-0020](adr/ADR-0020-LOGGING-DIAGNOSABILITY-STANDARD.md) registra a decisão
vigente e o [registro de aceite](reports/logging-diagnosability-standard-001/validation/2026-12-31T180100Z-1.0-8b16d9e-aceite-oficializacao.md)
detalha autorização, referências e validações. Prototipação e relatórios
evolutivos não foram incorporados. A adoção pelos participantes permanece
deliberada; o aceite do Smart ID conserva autoridade própria.


## Encerramento do experimento de prototipação — 31/12/2026

Por decisão expressa do Arquiteto, o experimento do processo de prototipação
foi encerrado sem promoção normativa. A sequência de prototipação,
implementação isolada, homologação e integração funcional não será incorporada
à EKOM; o uso facultativo de protótipos permanece possível.

O aprendizado sobre interpretação, aderência e execução de instruções por
modelos de IA é preservado como resultado investigativo. Os resultados
positivos não demonstraram condições suficientes para tornar a sequência
uma obrigação metodológica. A fundamentação e as questões indefinidas estão
no [registro formal do encerramento](experiments/PROTOTYPE-DRIVEN-UI-ENGINEERING.md#encerramento-por-decisão-do-arquiteto--31122026).

Os casos Dashboard e Device Settings, suas evidências, conclusões e limitações
permanecem históricos, sem nova homologação ou resolução presumida das
pendências. O encerramento não alcança a decisão de precedentes de interface
(ADR-0019), a EKOM 6.1, Logging v1.0 ou o experimento de relatórios evolutivos.
Os critérios usados nesta decisão não se tornam obrigações gerais da EKOM.
