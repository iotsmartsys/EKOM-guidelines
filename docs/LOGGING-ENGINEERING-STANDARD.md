# Logging and Diagnosability Standard

**Classe da fonte:** Diretriz transversal normativa de engenharia

**Versão:** 1.0

**Estado:** preparada sob decisões aprovadas do Arquiteto, pendente de revisão independente e aceite final. A versão oficial da EKOM permanece 6.0.

Decisões de promoção em [ADR-0020](adr/ADR-0020-LOGGING-DIAGNOSABILITY-STANDARD.md).

Este padrão governa a relevância, a clareza, a completude, a utilidade
diagnóstica e a segurança das informações que o software produz e entrega à
sua interface de logging. A aplicação e o mecanismo existente podem fornecer
informações complementares. Uma informação já disponível e inequivocamente
associada ao registro dispensa duplicação.

Siga o contrato de engenharia e os precedentes de logging aplicáveis à
aplicação. Use a documentação existente para localizar essas referências e o
catálogo de erros. A precedência das regras específicas do REC está definida abaixo. A aplicação pode complementar a mensagem com atributos
estruturados, conforme seu padrão. A EKOM deixa à aplicação a escolha de
estruturas, nomes de atributos, serialização, formatos e interoperabilidade.

A responsabilidade do Implementador termina na entrega à interface de logging.
O componente responsável pelo processamento posterior governa filtros
internos do mecanismo, buffering, saturação, descarte, coleta, transporte,
persistência e demais operações. Garantias de entrega ou persistência e
mecanismos de detecção de perda estão fora deste padrão. A auditoria segue os
requisitos próprios do projeto. A aplicação no fluxo vigente está descrita no
[método](EKOM-METHOD.md#logging-e-diagnosticabilidade).

## Incidência e contrato

As diretrizes de Logging e Diagnosticabilidade da EKOM aplicam-se integralmente, observadas as limitações técnicas do ambiente, salvo quando o Repository Engineering Contract estabelecer regras específicas para o repositório.

Na ausência de disposição específica no contrato, prevalece a diretriz geral da EKOM.

O REC aprovado especializa as regras conforme a tecnologia e a operação locais.
A aprovação segue a governança existente do REC. Limitações técnicas e regras
específicas são tratadas nos registros existentes, sem catálogo ou autorização
adicional. Os precedentes locais são interpretados conforme essas fontes.

| Mudança | Incidência por comportamento afetado |
|---|---|
| Nova implementação | Integralmente no escopo implementado |
| Evolução | Comportamentos novos e alterados |
| Correção | Fluxo corrigido e insuficiências diagnósticas identificadas |
| Refatoração | Preservar ou melhorar a capacidade diagnóstica |
| Legado não alterado | Sem adequação retroativa obrigatória |
| Alteração exclusivamente documental ou visual sem impacto operacional | Dispensada |

A incidência independe dos arquivos ou componentes modificados. Quando a
investigação de um defeito exigir instrumentação adicional para compreender
sua origem, a insuficiência diagnóstica integra o problema e sua correção,
salvo decisão fundamentada do Arquiteto.

## Identificação e evolução

A versão 1.0 tem ciclo próprio. O REC pode fixar versão, caminho e commit da
fonte adotada. Na ausência de referência especializada, aplica-se a versão
explicitamente referenciada pela revisão EKOM adotada. Alterações futuras
seguem a governança documental existente e avaliam separadamente o impacto
na metodologia. O histórico próprio está ao final deste documento.

## Como construir a narrativa da execução

Software pode falhar. Em produção, quem sustenta o software precisa identificar
o que aconteceu, por que aconteceu e quais foram as consequências. O logging
ajuda a entender o comportamento, explicar decisões de negócio e investigar
falhas com menos dependência de debugging e do código-fonte. A capacidade de
comunicar uma falha com precisão contribui para a confiabilidade do software.

Durante a implementação, comece com cobertura narrativa suficiente para
acompanhar o fluxo e refine-a durante o desenvolvimento e o uso. Considere o
início, as etapas relevantes, validações e resultados, decisões e motivos,
operações com dependências, impedimentos, exceções, desvios, recuperação ou
interrupção e o resultado final. Escolha marcos que mudem o entendimento da
execução. A granularidade depende do cenário e dos limites locais do produtor.

Releia o conjunto de registros da execução com estas perguntas:

1. Quando aconteceu?
2. Em qual parte do software aconteceu?
3. O que estava sendo executado?
4. Qual condição ou decisão determinou o comportamento?
5. Qual foi o erro efetivamente reportado, quando existente?
6. Para onde a execução foi desviada depois da falha?
7. O que aconteceu depois?
8. Qual foi o resultado final?
9. Por que uma operação esperada deixou de ser realizada?

Use as perguntas para orientar a narrativa como um todo. Em cada mensagem,
inclua o contexto que ajude a entender aquele evento e omita campos vazios ou
repetidos sem função diagnóstica. As condições verificáveis a seguir definem as
informações obrigatórias no recorte. Veja o
[exemplo executável de integração com ERP](examples/logging-narrativo-erp/README.md) e os
[exemplos por componente e cenário](examples/logging-narrativo-componentes/README.md).


A narrativa deve permitir localizar operação, causa disponível, decisão de
tratamento e efeito confirmado sem reconstrução ambígua entre mensagens.
Preserve a causa original segura ao acrescentar contexto. Diferencie tentativa,
resultado observado e efeito confirmado. Use correlação para reunir detalhes
estruturados e texto, evitando repetir contexto e pilhas em cada camada.

Na verificação de LOG-001, LOG-007 e LOG-013, confronte uma captura representativa
com o cenário. Verifique se o avaliador consegue associar os fatos à execução,
identificar a causa disponível e distinguir os efeitos confirmados. Redundância,
fragmentação ou excesso de detalhes que prejudiquem substancialmente essas
respostas indicam potencial não conformidade. Registre o trecho, a pergunta
prejudicada e a ambiguidade observada para fundamentar o achado. Completude
isolada não satisfaz o critério de utilidade. Ajuste granularidade e volume aos
limites locais, preservando os fatos que distinguem estados e falhas. Mensagens
curtas podem referenciar detalhes técnicos associados e recuperáveis.

## Requisitos e critérios de verificação

A incidência e a precedência seguem a seção própria acima. A comprovação
proporcional está em [Conformidade](LOGGING-COMPLIANCE.md). Os critérios
técnicos são interpretados conforme o comportamento e as regras aplicáveis
do REC, com o nível de evidência correspondente.

### LOG-001 — Informações diagnósticas mínimas

**Aplicabilidade.** Todo registro de logging produzido dentro do recorte.
As informações condicionais abaixo são obrigatórias quando sua condição se
verifica. LOG-005 a LOG-008 indicam situações em que produzir um registro é
obrigatório, inclusive quando o software continuaria sem registrar a ocorrência.

**Regra.** Produza informações suficientes para que uma pessoa reconheça o
que ocorreu e interprete as condições relevantes. A mensagem deve ser
humanizada, em linguagem natural, clara, completa e relevante para o cenário.
Atributos técnicos isolados, códigos ou o texto bruto de uma exceção não
substituem a mensagem. O registro pode distribuir as informações entre a
mensagem e o contexto associado, preservando a compreensão da mensagem.

| Informação | Condição objetiva | Critério de verificação |
|---|---|---|
| DateTime | Todo registro. Use data e hora quando houver relógio civil confiável ao produzir o registro. Em alvo sem esse relógio, use referência temporal relativa identificável no respectivo domínio, como tempo desde a inicialização com distinção de sessões quando a captura reunir reinícios. | A captura situa a ocorrência em relação à execução observada. Em tempo relativo, distingue a ordem que importa ao cenário e identifica o domínio quando houver risco de confundir reinícios. Data fictícia ou ausência de referência temporal não satisfazem a regra. |
| LogLevel | Todo registro. | O nível é identificável e coerente com o efeito observado conforme LOG-004. |
| Módulo ou classe de origem | Todo registro. | Uma pessoa identifica a origem emissora na captura ou em contexto inequívoco associado pelo mecanismo. Uma origem genérica que possa designar vários emissores do cenário é insuficiente. |
| Contexto | Todo registro. Indique a operação ou atividade e a etapa, condição ou estado quando sua distinção mudar o diagnóstico. | A captura permite dizer em qual atividade o fato ocorreu e distingui-lo de outra etapa ou atividade plausível, quando houver. |
| Mensagem humanizada | Todo registro. | Uma pessoa, usando o vocabulário da aplicação, consegue explicar o que aconteceu pela mensagem, e o registro apresenta os detalhes obrigatórios aplicáveis ao cenário. Texto como “Falhou” ou uma lista de atributos sem enunciado compreensível são insuficientes. |
| Código do erro | A ocorrência corresponde a erro catalogado, inclusive ao erro conhecido que deve ser catalogado conforme LOG-003 no recorte. | O código registrado localiza uma única entrada estável e essa entrada descreve a ocorrência observada. |
| Motivo da falha ou recusa | O software observa uma falha ou recusa e conhece o motivo. Quando conhece apenas a condição observada, registre esse fato e indique que a causa permanece indeterminada. | O motivo coincide com a condição introduzida ou observada no cenário. Quando indeterminado, o registro identifica os fatos conhecidos e evita atribuir causa sem evidência. |
| Consequência operacional | A ocorrência muda o resultado esperado, a disponibilidade, o estado, o efeito produzido ou a continuidade da operação, e o produtor observa a mudança. | Compare o efeito descrito com o resultado observado, por exemplo, operação cancelada, execução parcial ou capacidade restabelecida. |
| Ação subsequente | O fluxo tem resposta prevista conhecida naquele ponto, como retentar, usar alternativa, aguardar ou encerrar. | Compare a informação com a resposta prevista pelo fluxo. Quando conhecidos e relevantes, deve indicar quando ou sob que condição a ação ocorrerá. |
| Identificação do recurso | Um recurso envolvido é necessário para localizar ou distinguir a ocorrência e pode ser identificado com segurança. Use identificação lógica ou redigida quando ela satisfizer as duas condições. | Confronte a referência com o recurso efetivamente envolvido e verifique que a informação obedece a LOG-012. |

**Verificação.** Capture amostras representativas na interface de logging e
confronte cada informação com a execução ou com outro oráculo do cenário.
Considere em conjunto o que a aplicação fornece e o que o mecanismo associa
ao registro. A forma de captura deve permitir atribuir as informações à
mesma ocorrência.

### LOG-003 — Catálogo de erros conhecidos

**Aplicabilidade.** Cada aplicação mantém um catálogo de erros conhecidos.
A manutenção de entradas se aplica aos erros introduzidos ou identificados no
recorte cuja condição seja reconhecível pelo software, pelo contrato ou por
diagnóstico reproduzível. Para exigir o código na emissão, o produtor deve
poder reconhecer a condição correspondente naquele ponto. Uma exceção
inesperada sem condição reconhecida segue LOG-001 e LOG-007.

**Regra.** Use código único no catálogo da aplicação e estável para a mesma
condição. Cada entrada contém descrição, condições conhecidas de ocorrência,
impacto operacional, orientações de diagnóstico e possíveis ações corretivas
quando conhecidas. O Implementador atualiza o catálogo à medida que introduz
ou identifica erros conhecidos em sua atuação. O catálogo pode integrar a
documentação existente. Adoção incremental dispensa inventário retroativo
indiscriminado e código individual para toda exceção inesperada.

**Verificação.** Compare as condições de erro introduzidas ou identificadas
com as entradas correspondentes. Confira os elementos da entrada, a unicidade
e a continuidade do código quando já existia. Provoque uma ocorrência que o
produtor possa reconhecer e localize a entrada a partir da emissão. Verifique
também se cada código de erro emitido na amostra remete à entrada correta.

### LOG-004 — Severidade operacional

**Aplicabilidade.** Todo registro operacional no recorte.

**Regra.** Atribua a severidade pelo efeito operacional observado no ponto de
emissão, usando os níveis existentes na aplicação. Use nível informativo para
ocorrências normais e recusas previstas sem risco operacional adicional,
nível de advertência ou equivalente para desvio recuperável ou degradação e
nível de erro ou equivalente para falha terminal da operação exigida. Use a
severidade correspondente à indisponibilidade quando uma falha impedir o
início ou a continuidade do serviço. Níveis de detalhe podem apoiar
diagnóstico direcionado.

**Verificação.** Compare os níveis usados em casos disponíveis de normalidade,
recusa, recuperação possível e falha terminal com os efeitos conhecidos.
Use o significado dos níveis locais, inclusive quando a aplicação tiver um
único nível para falha terminal e indisponibilidade.

### LOG-005 — Marcos e resultados operacionais

**Aplicabilidade.** Operações e transições afetadas relevantes para o
resultado contratado, a disponibilidade, a segurança, o estado persistente
ou o cumprimento de prazo contratado.

**Regra.** Registre o resultado ou a transição observada. Registre também o
marco anterior observável quando uma espera, bifurcação ou interrupção
anterior ao resultado criar estados que precisam ser distinguidos para
explicar a execução. Uma operação atômica pode ser demonstrada pelo único
resultado que explica a ocorrência. Em processo contínuo, use transições de
estado ou unidades de trabalho com efeito relevante.

**Verificação.** Compare os registros com as etapas, efeitos e resultados
observados em execução representativa. Quando houver caminho de interrupção
ou espera aplicável, exercite-o e localize a última etapa observável.

### LOG-006 — Recusas e impedimentos observados

**Aplicabilidade.** Decisão ou condição observada pelo software que impede,
recusa, adia ou suprime uma operação esperada.

**Regra.** Registre a decisão ou condição no ponto que a observa e diga qual
operação deixou de prosseguir, em que contexto e por qual motivo conhecido.
Quando o gatilho fica fora da fronteira observável, a validação deve
identificar o limite e, quando disponível, o último marco observado.

**Verificação.** Induza a condição, compare o motivo com a causa observada e
confirme por efeito ou estado independente do log que a operação foi recusada,
adiada ou impedida. Para gatilho invisível, demonstre o limite do produtor na
evidência do cenário.

### LOG-007 — Falhas técnicas e dependências

**Aplicabilidade.** Falha técnica observada no recorte, inclusive em uma
tentativa, ou resultado de integração que altere o fluxo abrangido.

**Regra.** Registre a falha ou o resultado no ponto que conhece seu contexto
e sua consequência. Identifique a etapa e, conforme LOG-001, o recurso ou a
dependência envolvida e o motivo conhecido. Quando houver propagação, registre
na outra fronteira se ela acrescentar resultado ou consequência diagnóstica
distinta. Preserve a distinção entre falha técnica e recusa esperada.

Quando a falha lançar uma exceção, preserve as informações diagnósticas
disponíveis, pertinentes e seguras, conforme LOG-012. Inclua, conforme
aplicável, tipo, mensagem original com sanitização quando necessária, stack
trace, exceções internas, códigos nativos, contexto da operação interrompida
e comando ou instrução relevante. Em falha de banco de dados, inclua a
instrução SQL relevante quando disponível, preservando sua estrutura e os
identificadores seguros úteis ao diagnóstico e omitindo valores sensíveis.
Uma instrução parametrizada pode oferecer esse contexto sem os valores
vinculados. Preserve os detalhes seguros da exceção, mesmo quando outro
trecho precise ser removido. Quando uma informação diagnóstica relevante for
inacessível ou precisar ser omitida integralmente por proteção, indique essa
limitação na evidência da verificação.

**Verificação.** Provoque a falha, confira etapa, dependência aplicável,
motivo e consequência contra o comportamento observado e localize o erro
catalogado quando aplicável. Confronte os detalhes técnicos entregues com a
exceção e o comando efetivamente observados. Verifique que a sanitização
preserva os elementos seguros necessários para investigar a causa. Quando a
recusa for um comportamento suportado, compare as duas ocorrências e verifique
se são distinguíveis.

### LOG-008 — Retentativa, alternativa, degradação e recuperação

**Aplicabilidade.** O fluxo decide retentar, aciona uma alternativa, entra
em degradação ou sai desse estado por política ou comportamento afetado. Também
se aplica quando uma falha ou interrupção produz um caminho de tratamento
observável que muda ou explica a continuidade ou o resultado da operação.

**Regra.** Registre a decisão ou transição, o fato conhecido que a provocou e
a resposta prevista. Em retentativa, indique a próxima tentativa e, quando
definidos e conhecidos, o limite ou a condição e o momento para retentar.
Registre o resultado observado da política, como esgotamento, restauração ou
cancelamento. Ocorrências equivalentes podem compartilhar registro se a
informação resultante ainda explicar o comportamento.

Após falha ou interrupção, registre os passos relevantes do caminho percorrido,
como captura ou propagação da exceção, rollback, retentativa, recuperação,
compensação, fallback, continuidade ou encerramento. Identifique o que está
previsto, o que chegou a ser executado e o resultado observado. Se o produtor
desconhece o resultado de uma ação relevante, indique que ele permanece
indeterminado.

**Verificação.** Exercite os caminhos de recuperação, alternativa,
esgotamento ou cancelamento que o fluxo prevê. Reconstitua a decisão e seu
resultado a partir da captura e compare com a política executada. Em
tratamento de falha, confronte a ação anunciada, a ação observada e seu
desfecho com a execução, incluindo um resultado indeterminado quando esse
cenário for alcançável.

### LOG-009 — Vínculo entre ocorrências

**Aplicabilidade.** Dois ou mais registros do mesmo fluxo que precisem ser
associados para explicar uma execução, inclusive entre fronteiras quando as
pontas pertinentes estiverem no alcance e sob controle do recorte.

**Regra.** Preserve contexto suficiente para associar os registros corretos
e separar execuções que possam ser confundidas. Use as convenções existentes
da aplicação. Para pontas externas ao alcance, indique na evidência a
fronteira até a qual o vínculo é demonstrável.

**Verificação.** Reconstitua o fluxo com a evidência disponível. Se execuções
puderem se sobrepor, intercale duas e determine a qual execução pertence cada
marco relevante. Verifique o vínculo entre pontas quando a condição se
aplicar.

### LOG-010 — Informação temporal de desempenho

**Aplicabilidade.** Etapa ou operação afetada com timeout, prazo ou orçamento
de latência definido e observável pelo produtor, quando o intervalo ou a
etapa da espera for necessário para explicar o resultado.

**Regra.** Informe a duração observada ou as referências que permitam
determiná-la no mesmo domínio temporal. Quando duas etapas observáveis
disputarem o mesmo prazo e a distinção mudar o diagnóstico, identifique a
etapa responsável.

**Verificação.** Compare o intervalo ou a etapa revelada com execução de
tempo controlado, considerando a resolução disponível e o comportamento
contratado. Exercite os lados do limiar quando ambos forem alcançáveis.

### LOG-012 — Proteção de informações

**Aplicabilidade.** Toda informação entregue à interface de logging e toda
evidência produzida ou versionada no recorte.

**Regra.** Exclua credenciais, segredos, tokens, chaves, dados pessoais
sensíveis e outras informações vedadas pelo projeto. Selecione ou sanitize
antes da emissão os dados derivados de entradas, recursos e exceções. Use
referências seguras que preservem o diagnóstico aplicável. Proteja também
dados pessoais cuja divulgação seja indevida, inclusive quando aparecerem
em mensagens internas, parâmetros de comandos ou detalhes do mecanismo. As
evidências seguem também a [regra 8.0 da EKOM 6.0](EKOM-METHOD.md#80-informações-sensíveis-não-são-versionadas).

**Verificação.** Inspecione os caminhos dos dados relevantes e exercite
entradas com marcadores sintéticos, inclusive caminhos de falha que possam
repeti-las. Confira a ausência dos marcadores e de representações que os
revelem na captura e na evidência compartilhável. Confirme a presença das
informações diagnósticas obrigatórias após a sanitização.

### LOG-013 — Relevância em emissões repetidas

**Aplicabilidade.** O produtor repete informação equivalente no mesmo
fluxo observável ou pode repetir emissões em laço, retentativa ou conexão
persistente.

**Regra.** Evite duplicação diagnóstica e respeite limites de recursos do
produtor estabelecidos pelo projeto. Ao condensar ou reduzir emissões,
preserve causa, decisões, mudanças distintas, resultados e contexto
necessário para associá-los. Informações que mudam o diagnóstico devem
continuar distinguíveis.

**Verificação.** Capture um fluxo repetido e verifique se as ocorrências
necessárias ainda podem ser explicadas e se duplicações evitáveis foram
eliminadas. Confira limites locais de recursos do produtor se houver.
Examine a produção de informações até a interface de logging.

### LOG-015 — Adoção incremental e preservação

**Aplicabilidade.** Novas implementações e manutenção de componentes em
escopo afetado. A comparação com a baseline se aplica quando a mudança
toca um comportamento com capacidade diagnóstica existente.

**Regra.** Aplique o padrão aos comportamentos novos e afetados. Preserve
capacidades diagnósticas relevantes existentes, inclusive por equivalência
verificável. Alterações deliberadas dessas capacidades seguem a autoridade e o REC
aprovado do projeto. Limite o
levantamento da baseline às capacidades tocadas pela mudança.

**Verificação.** Confronte o recorte e as evidências com os comportamentos
novos e afetados. Onde houver capacidade diagnóstica anterior relevante,
reproduza o diagnóstico antes e depois ou use uma baseline verificável
equivalente. Registre separadamente limitação de evidência e perda constatada.

## Exemplo de mensagem

```text
Falha na conexão MQTT com o broker mqtt_emqx.
Motivo: tempo limite de conexão excedido.
Tentativa 3 de 5.
Próxima tentativa em 30 segundos.
```

O mecanismo existente pode associar data, hora, nível e origem à mensagem.
Se a ocorrência mudar a disponibilidade, indique a consequência observada.
Para erro catalogado, inclua também o código correspondente.

## Referências informativas

OpenTelemetry, Elastic Common Schema e Datadog ilustram o valor diagnóstico
de informação temporal, severidade, origem, contexto e resultado. Suas
convenções são referências informativas de qualidade diagnóstica. A escolha
de integração fica no projeto. [OpenTelemetry Logs Data Model](https://opentelemetry.io/docs/specs/otel/logs/data-model/),
[Elastic Common Schema](https://www.elastic.co/docs/reference/ecs/ecs-event)
e [Datadog — Attributes and Aliasing](https://docs.datadoghq.com/logs/log_configuration/attributes_naming_convention/).

## Histórico de alterações da diretriz

| Versão | Estado da entrega | Evolução |
|---|---|---|
| 1.0 | Preparada para revisão independente | Promoção autorizada do núcleo r3, incidência incremental, precedência do REC, três níveis de comprovação e critérios de legibilidade. ADR-0020. |

A origem é EKOM 5.1 experimental r1–r3, preservada na ADR-0017, nos RUN-001 a
RUN-003 e no Piloto 001. O Piloto 001 foi aceito pelo Arquiteto como evidência
suficiente para esta promoção. O aceite técnico da implementação Smart ID
mantém sua autoridade e seu estado próprios. Experiências futuras dos
participantes orientarão revisões desta diretriz.
