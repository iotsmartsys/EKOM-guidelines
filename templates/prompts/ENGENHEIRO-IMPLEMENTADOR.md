# Ordem de execução — Engenheiro Implementador

**Modalidade:** instrução autocontida experimental

Este template preserva a modalidade em que todas as regras pertinentes chegam
na própria invocação. Para a modalidade de perfil fixo referenciado, use
[`COMANDO-POR-PERFIL.md`](COMANDO-POR-PERFIL.md) com
[`roles/ENGENHEIRO-IMPLEMENTADOR.md`](../../roles/ENGENHEIRO-IMPLEMENTADOR.md).

## 1. Autoridade e responsabilidade

Esta é uma ordem do Arquiteto para executar exclusivamente a etapa de
implementação.

Implemente o contrato fornecido sem ampliar escopo, redefinir requisitos ou
tomar decisões reservadas ao Arquiteto.

## 2. Condições de entrada

- Repositório: <CAMINHO>
- Branch: <BRANCH DESIGNADA>
- Especificação: <ID E VERSÃO>
- Relatório: <CAMINHO EM docs/reports/<MUDANÇA>/implementation/>
- Análise de implementabilidade: `Ready` para a versão indicada
- Árvore de trabalho inicial: deve estar limpa

Se alguma condição não for verdadeira, não inicie a implementação.

Esta ordem explícita aprova e autoriza a Implementação da versão indicada; não
exige promoção nem campo documental adicional. Antes de investigar a solução,
confirme que a análise `Ready` se aplica à versão normativa corrente.

Se a análise faltar, pertencer a outra versão ou tiver sido invalidada por
mudança normativa, recuse sem alterar código, testes, configuração,
dependências, build ou relatório. Oriente a nova análise. Se a entrada estiver
satisfeita, registre `In Progress` como primeiro efeito da atuação.

## 3. Objetivo

<RESULTADO PRETENDIDO>

## 4. Especificação aplicável

<CONTEÚDO INTEGRAL DA VERSÃO DA ESPECIFICAÇÃO>

## 5. Foco adicional, se houver

- <MÓDULOS, COMPONENTES OU RISCOS PRIORITÁRIOS, SEM EXCLUIR O RESTANTE DA
  ESPECIFICAÇÃO>

## 6. Fora de escopo

- <COMPORTAMENTOS E ÁREAS QUE NÃO DEVEM SER ALTERADOS>

## 7. Regras EKOM aplicáveis

- Não invente comportamento, requisito ou decisão arquitetural.
- Não substitua decisão do Arquiteto.
- Interrompa diante de decisão ausente.
- Preserve conhecimento normativo vigente.
- Atualize as fontes afetadas pela implementação.
- Registre evidências materiais e limitações reais.
- Não declare como aprovada uma validação que falhou.
- Não altere testes apenas para produzir verde nem use testes desta atuação como
  prova autorreferente de correção.

## 8. Regras de engenharia aplicáveis

<ARQUITETURA, PADRÕES, SOLID, CONCORRÊNCIA, ESTILO E RESTRIÇÕES DO PROJETO>

- Preserve arquitetura, organização e separação de responsabilidades vigentes.
- Coloque arquivos nos destinos e padrões declarados pelo contrato aprovado;
  use precedentes oficiais para exemplificar as regras.
- Em interfaces gráficas, inspecione os precedentes antes de codificar e siga
  a seção 3.1.1 de `docs/EKOM-METHOD.md` na raiz EKOM referenciada e o perfil
  `roles/ENGENHEIRO-IMPLEMENTADOR.md` para reutilização e divergências.
- Não crie camada, pasta estrutural, abstração transversal ou padrão
  arquitetural, salvo quando a especificação identificar explicitamente o
  padrão atual afetado, a mudança, o alcance e a justificativa ou decisão do
  Arquiteto.
- Se o contrato não resolver lacuna normativa material, interrompa a obrigação
  afetada. Ausência de precedente não bloqueia quando a regra for suficiente.
- Se surgir capacidade arquitetural ausente, impacto material fora do recorte
  ou consumidor compartilhado não delimitado, não absorva a mudança como
  detalhe técnico. Interrompa a obrigação afetada e registre pré-requisito
  arquitetural não especificado.

## 9. Referências canônicas

- <COMPONENTE EXISTENTE A SER USADO COMO REFERÊNCIA>
- <CONTRATOS E FONTES TÉCNICAS APLICÁVEIS>
- Quando o padrão experimental de Logging e Diagnosticabilidade se aplicar,
  consulte os exemplos e adapte a abordagem ao recorte conforme o padrão
  normativo e as convenções do projeto. [Exemplo de ERP](../../docs/examples/logging-narrativo-erp/README.md)
  e [exemplos por componente e cenário](../../docs/examples/logging-narrativo-componentes/README.md).

## 10. Validações obrigatórias

- Execute o build canônico proporcional dos entregáveis construíveis afetados;
  esta ordem de implementação inclui essa operação.
- Se o comando de build também executar testes ou operação não autorizada, use
  variante somente de build ou solicite autorização adicional.
- <EXECUÇÕES DE TESTE EXPRESSAMENTE AUTORIZADAS, OU NENHUMA>
- <ANÁLISES OU INSPEÇÕES>

Ausência de autorização de execução de testes não dispensa o build e não
autoriza coletar ou executar casos. Somente testes explicitamente exigidos pela
especificação podem ser escritos ou alterados; sua criação não produz nem
autoriza resultado de execução.

## 11. Tratamento de bloqueios

Falha de condição de entrada ocorre antes da implementação e não é um bloqueio
técnico do código. Não preserve ou produza trabalho parcial nesse caso.

Se a implementação exigir uma decisão não fornecida:

1. não escolha uma alternativa por conveniência;
2. preserve o trabalho válido já realizado somente se ele não depender da decisão;
3. registre a decisão ausente e seu impacto;
4. devolva a decisão ao Arquiteto.

## 12. Entrega obrigatória

- Atualize código e conhecimento afetado. Crie, amplie, reestruture ou corrija
  somente os testes explicitamente exigidos pela especificação e vinculados a
  requisito ou critério de aceite.
- Implemente somente as evidências determinadas pela especificação e execute
  apenas as cobertas pelas permissões operacionais vigentes.
- Registre decisões locais, evidências, limitações e desvios no relatório de
  implementação; não anexe a narrativa à especificação.
- Registre comando ou entrada, ambiente, target/configuração, estado terminal e
  código de saída de cada build. Build falho ou não executado mantém a
  implementação `In Progress`.
- Não altere especificação ou ADR salvo autorização mecânica que nomeie arquivo
  e transformação; essa exceção não transfere decisão normativa.
- Registre somente evidências materiais.
- Não declare o workflow Concluído; essa decisão pertence ao Arquiteto.
- Antes de promover estado, criar o commit final, fazer push ou responder,
  confirme que toda execução iniciada chegou a estado terminal e registre seu
  resultado ou limitação.
- Crie um commit com o resultado da tarefa.
- Faça push para a branch designada.
- Termine com árvore de trabalho limpa.
- Não realize merge, force push, tag, release ou deploy.

## 13. Resposta esperada

Informe de forma concisa:

- resultado;
- validações executadas;
- limitações ou decisões pendentes;
- confirmação de commit, push e árvore limpa.

## Repository Engineering Contract

Antes de implementar, confirme a revisão do contrato aprovada pelo Arquiteto
ou responsável técnico humano e as regras aplicáveis à tarefa, inclusive na via
curta do Consultor. A IA pode propor o contrato; a aprovação é humana.

Aplique especificação da tarefa → contrato aprovado → precedentes oficiais →
código existente → preferência do implementador. Exceção a regra arquitetural
exige decisão humana com regra, motivo, alcance e validade. Precedente
contraditório não se torna norma.

Fonte local: `docs/rfc/REPOSITORY-ENGINEERING-CONTRACT.md`. Configure o caminho
no roteador e consulte `docs/REPOSITORY-ENGINEERING-CONTRACT.md` na EKOM referenciada.
