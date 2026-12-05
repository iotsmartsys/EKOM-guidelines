# Diagnostic Coverage Matrix e Logging Compliance Gate

**Classe da fonte:** Normativa no escopo experimental habilitado

**Revisão:** EKOM 5.1 Experimental — Logging e Diagnosticabilidade, r1

**Estado:** experimental. A EKOM 5.0 é a versão oficial vigente.

## Diagnostic Coverage Matrix

### DCM-001 — Cobertura e evidência

**Aplicabilidade.** mudança de software em escopo habilitado para esta revisão.

**Regra.** O Implementador identifica o conjunto aplicável de requisitos
[`LOG-001` a `LOG-015`](LOGGING-ENGINEERING-STANDARD.md#requisitos-e-critérios-de-verificação)
e produz evidência para cada obrigação que o recorte aciona. Use a matriz na
seção de conformidade do relatório de implementação já previsto, ou referencie
tabela equivalente pela revisão e localização. Uma linha pode cobrir vários
IDs quando a mesma evidência demonstrar cada critério. Para condições que não
se verificam, registre IDs, recorte e justificativa factual em linha compacta.
Ausência de evidência ou de acesso a uma fronteira exigida deve ficar explícita
como limitação. A indisponibilidade de plataforma externa é irrelevante para
captura ou verificação no produtor.

| ID da norma e critério local | Aplicabilidade e cenário | Resultado observável e consulta | Evidência e resultado observado | Situação |
|---|---|---|---|---|
| `LOG-006`, `AC-07` | pedido em estado fechado | `refused` e `state_closed` na etapa `eligibility`, sem efeito persistente | captura sanitizada e asserção de estado identificadas no relatório | Conforme |
| `LOG-008` | fluxo sem retentativa, fallback ou modo degradado | critério inaplicável no recorte | referência ao contrato do fluxo | Não se aplica |

**Verificação.** Confira os IDs contra o recorte e a baseline, os resultados
esperados contra o padrão e a especificação e as referências contra material
acessível, sanitizado e atribuível à revisão examinada. As evidências de
execução identificam caso, configuração relevante, entrada sintética quando
couber, meio de captura ou consulta, resultado observado e limitações.

Priorize capturas automatizadas no produtor, com asserções de campos, valores,
relações e ausência de dados vedados. Conforme o risco, complemente com teste
de integração ou execução controlada para cruzar fronteiras e verificar falhas
e temporização. A especificação inclui criação ou alteração de testes de forma
explícita, com cenário, critério e resultado. A execução depende das permissões
operacionais vigentes. Quando captura automatizada for inviável, use captura
controlada verificável, com roteiro e oráculo reproduzíveis. Inspeção é
evidência apropriada para definições, mapeamentos, guardas e justificativas.
Build, afirmação de conformidade e checklist isolados não comprovam emissão.

### Procedimentos para as capacidades diagnósticas

As consultas abaixo indicam operações sobre registros estruturados. Substitua
os valores de exemplo pelos definidos no recorte. Um mesmo cenário pode
exercitar várias capacidades.

| Capacidade | Requisitos | Procedimento e condição de sucesso |
|---|---|---|
| Identificar origem | LOG-001, LOG-002 | Filtre por `service.name` e `ekom.component.name`. Selecione os registros esperados e exclua os de outra origem da captura. |
| Reconstruir fluxo | LOG-001, LOG-005, LOG-009 | Intercale duas operações, agrupe pela chave local e ordene no domínio disponível. Recupere os marcos e resultados esperados de cada uma. |
| Correlacionar entre serviços | LOG-009 | Cruze a mesma chave de trace ou correlação, ou siga a relação causal documentada. Identifique as duas origens do mesmo fluxo sem misturar o fluxo concorrente. |
| Agrupar falhas | LOG-003, LOG-007 | Agrupe por `error.type` com entradas diferentes. A categoria reúne ocorrências equivalentes e separa a classe distinta. |
| Distinguir recusa de falha | LOG-004, LOG-006, LOG-007 | Compare `ekom.outcome`, `severity` e presença de `error.type` em uma recusa e uma falha técnica. |
| Identificar dependência | LOG-007 | Injete falha em uma dependência e filtre pelo seu nome lógico. Obtenha o marco ou resultado que a identificou, inclusive quando houver propagação. |
| Localizar etapa e motivo | LOG-003, LOG-006, LOG-007 | Selecione o resultado adverso e obtenha `ekom.operation.stage` e `ekom.reason.code` de acordo com a causa induzida. |
| Explicar não execução | LOG-005, LOG-006 | Induza um impedimento observado, confira `skipped` ou `refused` e confirme por oráculo independente que o efeito não ocorreu. Para gatilho invisível, localize a última evidência disponível e declare o limite diagnóstico. |
| Identificar degradação e recuperação | LOG-008, LOG-009, LOG-013 | Induza a mudança de estado e restaure a condição normal. Pareie transições com motivos e verifique que a política de volume as preserva. |
| Investigar desempenho | LOG-010 | Compare durações estruturadas com intervalos controlados e identifique a etapa responsável, conforme tolerância e limiar do recorte. |
| Consultar sem texto livre | LOG-002, LOG-003, LOG-012 | Remova `message` da representação consultada e repita os filtros e agrupamentos aplicáveis. Preserve os mesmos resultados sem introduzir dados proibidos. |

## Logging Compliance Gate

### LCG-001 — Verificação na Revisão

**Aplicabilidade.** Revisão de mudança governada pelo padrão experimental.

**Regra.** O Engenheiro Revisor confronta de forma independente a
aplicabilidade, o contrato, a implementação e a evidência, checando os trechos
e as consultas que sustentam o resultado. Verificação independente exige
julgamento próprio e acesso às fontes, registrando conflitos de participação
e limites. Quando a participação anterior comprometer a independência exigida,
solicite ao Arquiteto definição da verificação necessária na Revisão existente.
A profundidade e a repetição das execuções são proporcionais ao risco e às
permissões. O relatório de revisão referencia a matriz e registra achados com
ID, cenário, evidência, consequência e classificação.

| Resultado técnico | Condição verificável | Destino no fluxo vigente |
|---|---|---|
| Aderente | todas as obrigações aplicáveis verificadas e não aplicabilidades fundamentadas | registrar evidências confrontadas para decisão do Arquiteto |
| Defeito de implementação | evidência da ausência ou incorreção de cobertura obrigatória ou de violação de construção | registrar não conformidade pelo ID e devolver à Implementação no recorte vigente |
| Defeito normativo | contrato ou critério inconsistente, ambíguo ou insuficiente para decidir a obrigação | devolver à Autoria pela classificação de revisão existente |
| Evidência insuficiente | obrigação aplicável com material ausente, inacessível, parcial ou sem resultado verificável | registrar o que falta e obter evidência autorizada antes de afirmar aderência |

Achados das diferentes classes podem coexistir. Resultado funcional correto
continua compatível com não conformidade diagnóstica. Risco residual, limitação
ou postergação aprovada permanecem registrados sem converter falha ou
evidência insuficiente em aderência. A decisão de aceite e conclusão pertence
ao Arquiteto.

**Verificação.** No relatório de revisão, rastreie todo achado até o requisito
e a evidência confrontada. Se o resultado for aderente, confirme que nenhuma
obrigação aplicável ficou sem evidência. Se for parcial, preserve a revisão,
os casos efetivamente examinados e o motivo.

### LCG-002 — Proporcionalidade na via curta

**Aplicabilidade.** alteração pequena explicitamente ordenada pela via curta
do Consultor, em escopo experimental habilitado.

**Regra.** O Consultor identifica o recorte e registra a evidência aplicável
no registro da atuação previsto na ordem. Use uma linha consolidada ou
referência equivalente quando suficiente. A verificação integra a validação
proporcional que a via curta já prevê. Aplique os critérios de LCG-001 em
Revisão quando esta for acionada. O Consultor declara a própria participação
ao apresentar a evidência ao Arquiteto. Ampliação material segue o retorno
previsto pelo método.

**Verificação.** Confronte a ordem explícita, o impacto observado e a
evidência com os limites da via curta. Se houver Revisão, confira que seus
achados e condições de aderência seguem LCG-001.
