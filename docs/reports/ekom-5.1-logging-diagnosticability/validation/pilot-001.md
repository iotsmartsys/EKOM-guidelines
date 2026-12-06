# Piloto 001 — Logging e diagnosticabilidade no Smart ID

**Classe da fonte:** Relatório

**Papel:** Consolidação de resultados experimentais

**Especificação:** Ordem de engenharia do Arquiteto para o registro do Piloto 001 e `SMART-ID-MQTT-ISSUANCE-DIAGNOSTICABILITY-001`

**Revisão confrontada:** EKOM 5.1 Experimental — Logging e Diagnosticabilidade, r3, com comparação à r2 e ao logging original

**Estado:** Objetivo diagnóstico atingido, conforme avaliação do Arquiteto. Aceite técnico definitivo da implementação pendente.

**Data:** 2026-12-06

## Contexto e referências

A emissão de uma credencial MQTT para uma identidade técnica existente
resultava em HTTP 503. A causa funcional foi deliberadamente preservada
durante o experimento para avaliar o diagnóstico sobre o mesmo problema.
O objetivo era identificar a causa imediata pelos logs, dispensando
debugging, inspeção do código-fonte e execução manual de SQL para o diagnóstico.

A EKOM 5.0 é a versão oficial. O experimento está na branch
`experiment/ekom-5.1-logging-diagnosticability`. O RUN-003 registra a
validação documental da r3, seus exemplos e o relato que motivou a revisão.
[RUN-003](run-003.md), [ADR-0017](../../../adr/ADR-0017-LOGGING-DIAGNOSTICABILITY-EXPERIMENT.md),
[padrão de logging](../../../LOGGING-ENGINEERING-STANDARD.md) e
[matriz e gate](../../../LOGGING-COMPLIANCE.md).

| Repositório | Commit | Papel na linhagem |
|---|---|---|
| EKOM | `a20345b419fd68962f8c42e5c3b4db8200a76561` | Referência normativa r2. [Snapshot do padrão](https://github.com/iotsmartsys/EKM-guidelines/blob/a20345b419fd68962f8c42e5c3b4db8200a76561/docs/LOGGING-ENGINEERING-STANDARD.md). |
| EKOM | `fd5cc259920a5b2f9fed4c03d42d07318e7a60ad` | Referência normativa r3, incluindo os exemplos complementares. [Snapshot do padrão](https://github.com/iotsmartsys/EKM-guidelines/blob/fd5cc259920a5b2f9fed4c03d42d07318e7a60ad/docs/LOGGING-ENGINEERING-STANDARD.md). |
| Smart ID | `5866df9212b05f1934880fb1db3a7f78e39d3270` | Implementação baseada na r2. [Commit](https://github.com/iotsmartsys/OAuth2.0/commit/5866df9212b05f1934880fb1db3a7f78e39d3270). |
| Smart ID | `740b8dcda367d2803e783f356ef58f7a2b924f6a` | Adoção da r3 e registro da especificação v0.2. [Especificação](https://github.com/iotsmartsys/OAuth2.0/blob/740b8dcda367d2803e783f356ef58f7a2b924f6a/docs/specs/SMART-ID-MQTT-ISSUANCE-DIAGNOSTICABILITY-001.md). |
| Smart ID | `4107df1e72cd93e0b55250afe31a6faf60295791` | Registra a análise `Ready` da v0.2. É a baseline da implementação. [Commit](https://github.com/iotsmartsys/OAuth2.0/commit/4107df1e72cd93e0b55250afe31a6faf60295791). |
| Smart ID | `ae522637ee3369e5b1ecb90dd09cc6ad97775658` | Implementação r3 usada na execução final documentada da v0.2. [Commit](https://github.com/iotsmartsys/OAuth2.0/commit/ae522637ee3369e5b1ecb90dd09cc6ad97775658). |
| Smart ID | `e564ab399e3fe22c96bc4c9058736cee38e70cc2` | Publicação dos relatórios que identificam a revisão executada e, no comparativo, os hashes dos binários. [Implementação](https://github.com/iotsmartsys/OAuth2.0/blob/e564ab399e3fe22c96bc4c9058736cee38e70cc2/docs/reports/smart-id-mqtt-issuance-diagnosticability-001/implementation/2026-12-06T030250Z-v0.2-ae52263-pilot001-implementation.md) e [comparação](https://github.com/iotsmartsys/OAuth2.0/blob/e564ab399e3fe22c96bc4c9058736cee38e70cc2/docs/reports/smart-id-mqtt-issuance-diagnosticability-001/validation/2026-12-06T025932Z-v0.2-ae52263-pilot001-comparison.md). |

## Evolução na ocorrência relatada pelo Arquiteto

### Logging original

Trecho simplificado da informação disponível, conforme a ordem de engenharia.

```text
Technical identity write failed.
Database code 1054.
```

O texto indicava uma falha de banco de dados. A instrução que falhou e a
referência exata de coluna permaneciam indeterminadas.

### EKOM 5.1 r2

A instrumentação mostrou a abertura da conexão, o início da transação,
as validações e a escrita em `mqtt_user`, onde ocorreu o erro MySQL `1054`.
Também mostrou o registro posterior na trilha administrativa e a seleção da
resposta HTTP 503. O objetivo diagnóstico foi parcialmente atingido.
A mensagem original, a instrução SQL e a pilha estavam ausentes dos logs
disponíveis para o diagnóstico.

### EKOM 5.1 r3

A ordem de engenharia descreve a instrução parametrizada abaixo. O trecho
foi formatado para leitura e preserva os parâmetros sem seus valores.

```sql
INSERT INTO mqtt_user (
    username,
    password_hash,
    salt,
    is_superuser,
    created_at
)
VALUES (@username, @hash, @salt, 0, @now)
```

Resumo sanitizado dos detalhes técnicos relatados.

```text
MySqlConnector.MySqlException
SQLSTATE 42S22
MySQL 1054
Unknown column 'created_at' in 'field list'
MQTT-DB-MISSING-COLUMN
```

Caminho de chamadas da aplicação simplificado a partir da pilha descrita
na ordem.

```text
MqttCredentialAdapter.WriteAsync
TechnicalIdentityStore.MutateAsync
TechnicalIdentityStore.ApplyAsync
```

Os logs explicaram a escolha automática do username e localizaram a falha
na escrita. Depois da falha, mostraram que o commit ficou sem solicitação,
os recursos foram liberados, o desfecho do rollback ficou sem confirmação
explícita, a trilha administrativa recebeu um registro posterior e a API
selecionou HTTP 503 sem retornar credencial.

A leitura dos logs identificou o erro imediato. O MySQL rejeitou a
referência a `created_at` no `INSERT`. A estrutura atual do banco de dados,
a origem da divergência e a correção funcional ainda exigem um recorte
separado. A captura bruta dessa ocorrência ficou indisponível para este
registro. A ordem do Arquiteto fundamenta os trechos acima e a conclusão
sobre o diagnóstico da ocorrência.

## Capturas do ensaio controlado da v0.2

O comparativo do Smart ID registra a execução dos três binários em 27
cenários equivalentes por versão, com MySQL isolado, dados sintéticos e
falhas induzidas. As amostras foram emitidas pelo produtor real. No cenário
controlado de coluna ausente na escrita de `mqtt_user`, o registro r3
preservou o mesmo `INSERT` parametrizado, a exceção
`MySqlConnector.MySqlException`, SQLSTATE `42S22`, MySQL `1054` e o código
de catálogo `MQTT-DB-MISSING-COLUMN`. Uma linha da captura publicada
identifica a coluna rejeitada naquele cenário.

```text
Mensagem original segura: Unknown column 'salt' in 'field list'
```

A escrita controlada terminou em HTTP 503 e a trilha registrou
indisponibilidade. A captura do cenário de emissão automática atribuiu
a escolha à ausência de um username informado. Nos casos de falha antes
do commit, a conferência do estado do banco, feita à parte da leitura dos
logs, encontrou ausência de escrita residual.
A captura registra separadamente a liberação dos recursos e a falta de
confirmação do resultado do rollback pelo produtor. Esses ensaios sustentam
a capacidade de diagnóstico em laboratório. A ocorrência com `created_at`
tem como fonte a ordem de engenharia. [Comparação da v0.2](https://github.com/iotsmartsys/OAuth2.0/blob/e564ab399e3fe22c96bc4c9058736cee38e70cc2/docs/reports/smart-id-mqtt-issuance-diagnosticability-001/validation/2026-12-06T025932Z-v0.2-ae52263-pilot001-comparison.md).

## Resultado e limites

O Arquiteto considerou **atingido o objetivo diagnóstico do Piloto 001**.
Neste cenário, a r3 orientou logs suficientes para identificar concretamente
uma falha real e compreender como o software prosseguiu após a falha.

O aceite técnico definitivo e a conformidade integral dos requisitos
continuam pendentes. A evidência é específica do cenário e do produtor
exercitado. A eficácia em outras classes de software e a validação em
produção seguem por demonstrar. A revisão normativa e os exemplos
práticos foram introduzidos em conjunto, o que impede atribuir uma
contribuição isolada a cada um.

## Conhecimentos adquiridos

1. Localizar a etapa da falha pode ser insuficiente para identificar a causa.
2. Detalhes técnicos nativos têm valor diagnóstico e merecem ser preservados quando disponíveis e seguros.
3. Mensagens em linguagem natural e detalhes técnicos cumprem funções complementares.
4. A SQL parametrizada pode esclarecer a falha sem expor os valores associados.
5. A continuidade da execução após a falha ajuda a entender suas consequências.
6. O software deve indicar explicitamente quando o resultado de uma operação é indeterminado.
7. Exemplos concretos complementam os requisitos normativos ao orientar os agentes de IA.
8. Problemas reais revelam deficiências que podem passar despercebidas em avaliações documentais ou sintéticas.
9. A evolução incremental entrega valor diagnóstico antes do refinamento completo da implementação.

## Observações para futuras avaliações

Houve repetição de contexto, mensagens pouco naturais e registros extensos.
A pilha assíncrona do .NET dificultou a leitura. A distribuição de informações
entre mensagem e metadados, a granularidade e a severidade também oferecem
oportunidades de refinamento. Essas observações orientam avaliações
práticas futuras. O Arquiteto decidiu que essas observações, por si sós,
ainda são insuficientes para iniciar uma revisão normativa.

## Fundamento e continuidade

A EKOM busca software confiável, inclusive na comunicação de que uma
operação falhou. A primeira implementação pode evoluir de forma incremental.
Logs de qualidade ajudam a localizar problemas rapidamente, entender decisões
e sustentar o software com menor dependência do desenvolvedor original. As
dificuldades reais de engenharia orientam o momento e o conteúdo das
melhorias metodológicas.

A r3 segue como referência experimental para futuras utilizações controladas,
mediante autorização específica. A prioridade é obter novas experiências
práticas antes de acrescentar requisitos. A r4 fica fora desta ordem e
eventual promoção da EKOM 5.1 depende de autorização expressa.
