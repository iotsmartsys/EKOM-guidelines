# Diagnostic Coverage Matrix e Logging Compliance Gate

**Classe da fonte:** Critérios normativos da Logging and Diagnosability Standard

**Versão:** 1.0, vinculada à versão do padrão técnico

**Estado:** aceita pelo Arquiteto em 31/12/2026 e vigente na EKOM 6.1, conforme ADR-0020.

## Níveis de comprovação

A incidência e a precedência do REC são definidas exclusivamente no
[padrão técnico](LOGGING-ENGINEERING-STANDARD.md#incidência-e-contrato).
A qualidade diagnóstica permanece obrigatória em todos os níveis aplicáveis.
O nível determina o esforço de comprovação.

| Nível | Condição | Evidência no registro existente |
|---|---|---|
| Simplificado | Baixo risco operacional | Verificação registrada, com recorte, resultado observado e limitações relevantes |
| Regular | Implementações e evoluções convencionais | Evidências dos cenários relevantes, incluindo falhas previsíveis |
| Integral | Fluxos críticos ou de elevada complexidade operacional | DCM-001 e LCG-001 completos |

O Analista determina o nível durante a análise de implementabilidade com
justificativa objetiva de risco, sujeita à Revisão e à decisão final do
Arquiteto. Autenticação, autorização, emissão e revogação de credenciais,
transações com risco de inconsistência, integrações distribuídas com retentativas
ou compensações e efeitos irreversíveis são candidatos ao integral. O risco
efetivo fundamenta a classificação. Na via curta, o Consultor classifica e
justifica no registro existente sob a mesma autoridade final. Mudança de risco
exige reavaliação pelo fluxo vigente.

Simplificado e regular usam evidência proporcional e as situações de conclusão
abaixo, dispensando preenchimento integral de matriz e gate. Todos os níveis
preservam a distinção entre captura sintética, emissão real, evidência ausente
e defeito demonstrado. A permissão para executar ensaios segue o método.
Reutilize relatórios e evidências existentes, sem relatório adicional de logging.

## Diagnostic Coverage Matrix

### DCM-001 — Cobertura e evidência

**Aplicabilidade.** Mudança classificada no nível integral.

**Regra.** O Implementador confronta as condições do
[Logging Engineering Standard](LOGGING-ENGINEERING-STANDARD.md#requisitos-e-critérios-de-verificação)
com o comportamento novo ou afetado, inclusive caminhos adversos observáveis,
configuração sob controle do produtor e capacidades diagnósticas existentes
tocadas pela mudança. O Implementador identifica as condições presentes e
registra a evidência correspondente. A obrigação aplicável considera as disposições específicas do REC conforme
a precedência do padrão técnico. Decisões humanas seguem os mecanismos existentes.

Inclua a matriz na seção de conformidade do relatório de implementação
existente ou referencie evidência equivalente. Na via curta, use o registro
de atuação já previsto. Consolide cenários ou IDs quando a mesma evidência
sustentar cada critério. Registre também as condições ausentes com
fundamentação factual. A matriz pode usar as evidências já produzidas para
testar comportamento funcional.

| ID e critério local | Condição e cenário | Resultado esperado | Evidência e resultado obtido | Situação |
|---|---|---|---|---|
| LOG-006 | Rotina de exportação adiada porque a unidade está ocupada | O registro informa a operação, o motivo e o adiamento. O arquivo ainda não foi criado. | Captura sanitizada e verificação do estado do arquivo na mesma execução. | Conforme |
| LOG-007 e LOG-008 | Falha de gravação desvia a execução para rollback | A captura identifica a falha e os detalhes técnicos seguros, mostra a tentativa de rollback e informa o resultado que pôde ser confirmado. | Captura sanitizada e confronto com o comando executado, o retorno do rollback e o estado observável. | Conforme |

**Verificação.** Confronte o inventário de obrigações com o comportamento e
as fontes aplicáveis, independentemente do que já consta na matriz. Um ID ou
cenário ausente deve ser avaliado pelo comportamento. Registre não
conformidade quando a omissão obrigatória estiver demonstrada ou quando se
comprovar dispensa unilateral de obrigação aplicável. Quando faltar prova da
emissão, classifique-a como conformidade não demonstrada e explicite a
evidência faltante.

Use captura na interface de logging do produtor ou evidência controlada e
atribuível à entrega nessa fronteira. Para informações fornecidas pelo
mecanismo, observe-as no mesmo registro ou use evidência verificável de sua
associação ao registro. Use o ambiente, o roteiro, o resultado esperado, o
resultado observado e a versão ou configuração que forem necessários para
reproduzir a avaliação. Combine a captura, conforme o risco, com evidência
do efeito da operação, catálogo, estado, relógio, código ou outra fonte
pertinente. Inspeção sustenta condições, guardas, catálogo e baseline.
Build, declaração e checklist isolados são insuficientes para demonstrar
produção e entrega de informações diagnósticas.

Emissão verificada num simulador ou fixture permanece evidência sintética.
Evidência de produtor real deve identificar o software e o ambiente
exercitados, inclusive se usar entradas controladas. Acrescente testes ou
execuções de acordo com as permissões e as regras de testes do método
vigente. A captura pode aproveitar recursos locais e independe de uma
plataforma externa.

## Logging Compliance Gate

### LCG-001 — Verificação no fluxo aplicável

**Aplicabilidade.** Validação da via curta ou Revisão técnica existente de
mudança classificada no nível integral.

**Regra.** Confronte as condições, a implementação e as evidências da matriz.
Avalie a capacidade de uma pessoa identificar o fato, o contexto, a origem
e a severidade e, quando aplicável, explicar motivo, consequência, próxima
ação e recurso. Confira também os cenários obrigatórios, o catálogo, a
preservação da capacidade existente e a segurança da informação. Quando os
cenários aplicáveis incluírem falha técnica, confira os detalhes seguros da
exceção e do comando e reconstrua o tratamento observado até o desfecho ou
até o ponto em que ele se torna indeterminado. Use a mesma evidência para
verificar a distinção entre ação prevista, execução e resultado. Registre
achados por ID, cenário, fonte, efeito e situação, com profundidade proporcional
ao risco.

| Situação | Condição verificável | Registro no fluxo vigente |
|---|---|---|
| Conforme | Evidência suficiente demonstra cumprimento da obrigação aplicável. | Referencie o cenário e a evidência avaliada. |
| Não aplicável | A condição objetiva está ausente, conforme confronto com comportamento e fontes do recorte. | Registre a justificativa factual. |
| Não conformidade | A evidência demonstra omissão, incorreção ou violação de obrigação aplicável, inclusive ausência de informação obrigatória ou dispensa unilateral. | Registre o defeito por ID e use o retorno vigente para correção. |
| Conformidade não demonstrada | A condição se aplica ou continua indeterminada e a evidência para decidir é ausente, parcial, inacessível ou inconclusiva. | Indique o que falta e encaminhe pelo fluxo vigente. |
| Exceção autorizada | Decisão expressa do Arquiteto cobre o desvio no cenário, na validade e no alcance examinados. | Registre a decisão, o desvio coberto e as obrigações que continuam aplicáveis. |

Situações podem coexistir em cenários ou obrigações distintos. Um defeito
normativo que impeça decidir a obrigação segue o retorno à Autoria previsto
no fluxo. Êxito funcional é compatível com não conformidade diagnóstica.
A especialização aprovada no REC define a obrigação aplicável. Uma exceção
a essa obrigação não comprova conformidade. Aceite e conclusão pertencem
ao Arquiteto.

**Verificação.** Confira se cada obrigação no recorte tem situação
fundamentada. Uma conclusão de conformidade exige evidência de todas as
obrigações aplicáveis. Se houver exceções, informe seus limites no resultado.
Na Revisão, aplique a profundidade, a independência e o challenge definidos
pelos critérios vigentes do [método](EKOM-METHOD.md#54-revisor-e-challenge).

### LCG-002 — Validação proporcional na via curta

**Aplicabilidade.** Alteração pequena explicitamente ordenada pela via curta
do Consultor no recorte afetado.

**Regra.** O Consultor determina o nível e aplica a comprovação correspondente na validação prevista pela ordem e
registra evidência proporcional no registro da atuação. Uma linha
consolidada ou referência equivalente é suficiente quando sustenta os
critérios aplicáveis. O Consultor explicita a própria participação. Se a
mudança exigir retorno ao fluxo governado por especificação, siga a
[regra vigente da via curta](EKOM-METHOD.md#42-via-curta-do-consultor).

**Verificação.** Confronte a ordem, o impacto e as evidências com os
limites da via curta. Quando houver Revisão, aplique a comprovação do nível na Revisão
existente. A presença de logging não cria gatilho de revisão independente.
