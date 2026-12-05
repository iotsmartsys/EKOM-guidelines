# Repository Engineering Contract

**Classe da fonte:** Normativa
**Estado:** Draft
**Versão:** <VERSAO>
**Repositório e escopo:** <IDENTIDADE E LIMITES>
**Responsável técnico:** <HUMANO DESIGNADO>
**Aprovação:** Pendente
**Decisão humana:** <REFERENCIA, IDENTIDADE, PAPEL, DATA, VERSAO E ESCOPO>

Este template não constitui aprovação. Preencha regras imperativas por área,
ou `Não se aplica` com justificativa submetida ao responsável técnico. Referencie
normas existentes com versão; não copie conteúdo apenas para preencher campos.

## Arquitetura e limites

<PADRAO, CAMADAS, MODULOS, RESPONSABILIDADES E FRONTEIRAS>

## Organização de arquivos

<DESTINOS E RESPONSABILIDADES DAS PASTAS>

## Nomenclatura e estilo

<CONVENCOES OBRIGATORIAS, FORMATACAO E ESTILO>

## Dependências

<DIRECOES PERMITIDAS E PROIBIDAS>

## Padrões de implementação

<INTERFACES, SERVICOS, DTOS E OUTROS ELEMENTOS APLICAVEIS>

## Persistência e dados

<ACESSO, OWNERSHIP E RESTRICOES>

## Informações sensíveis e versionamento

Nenhuma informação sensível pode ser versionada. Declare os destinos locais
ignorados ou mecanismos externos de configuração/segredos do projeto, exemplos
sanitizados e a conferência antes de commit e push. Cubra documentação, testes,
logs, anexos e metadados além do código. Não inclua valores reais neste contrato.
Aplique a seção 8.0 do método EKOM: `.gitignore` não elimina histórico e a entrega
ordinária não autoriza reescrita nem operações externas de remediação.

## Erros e logging

<TRATAMENTO, PROPAGACAO, OBSERVABILIDADE E DADOS PROIBIDOS>

Se o Arquiteto decidir adotar EKOM 5.1 Experimental nesse escopo, referencie
o `docs/LOGGING-ENGINEERING-STANDARD.md` da raiz EKOM e a revisão fixada.
Declare o alcance e a decisão humana, os catálogos ou precedentes autorizados,
o mapa tipado para o contrato lógico, os limites de tempo, volume e recursos
aplicáveis, as regras locais de correlação e a política de dados permitidos e
proibidos. Declare perfis de nível e meios de captura e verificação
independentes de fornecedor. Indique a norma e o discriminador de auditoria
quando aplicáveis. Use referências para regras já aprovadas.

## Tecnologias e abstrações

<AUTORIZADAS E PROIBIDAS>

## Build, testes e conformidade

<BUILD CANONICO, ESTRATEGIA DE TESTES E COMO VERIFICAR REGRAS>

A especificação incorpora os testes exigidos para a tarefa; permissões de
execução continuam próprias.

## Precedentes oficiais

| Tipo de alteração | Caminho e símbolo ou exemplo aprovado | Regra exemplificada | Limites |
|---|---|---|---|
| <TIPO> | <FONTE> | <REGRA> | <LIMITES> |

## Evolução e exceções

<CRITERIOS PARA NOVAS ABSTRACOES E MUDANCAS ARQUITETURAIS>

Exceção exige decisão humana com regra afetada, justificativa, alcance e
validade. A IA não aprova contrato, revisão ou exceção. A precedência é
especificação da tarefa → contrato aprovado → precedentes oficiais → código
existente → preferência do implementador, sem revogação normativa silenciosa.

## Lacunas e propostas pendentes

<FATOS, INFERENCIAS, DESVIOS E DECISOES AINDA NECESSARIAS>
