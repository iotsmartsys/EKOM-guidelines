# Repository Engineering Contract

**Modelo EKOM:** 6.0

## 1. Aplicação

O contrato é a fonte normativa local das regras de construção. Antes de
implementar, confirme a revisão aprovada pelo Arquiteto ou responsável técnico
humano e as regras aplicáveis à tarefa, inclusive na via curta do Consultor.
Levantamentos, propostas e documentação podem ocorrer dentro da ordem recebida.

## 2. Conteúdo mínimo do contrato

O contrato deve declarar regras explícitas e imperativas, com alcance e meios
de verificar conformidade. Não basta recomendar boas práticas ou mandar o
Implementador descobrir a arquitetura. Deve conter:

| Área obrigatória | Conteúdo suficiente |
|---|---|
| Arquitetura | padrão adotado, módulos/camadas e seus limites e responsabilidades |
| Organização | destinos de arquivos e responsabilidade de pastas |
| Nomenclatura e estilo | convenções de nomes, formatação e estilo de código |
| Dependências | direções permitidas e proibidas, fronteiras e integrações |
| Implementação | padrões obrigatórios para interfaces, serviços, DTOs e demais elementos aplicáveis |
| Dados | persistência, acesso a dados e ownership das operações |
| Falhas e observabilidade | tratamento de erros, propagação, logging e dados que não podem ser registrados |
| Tecnologias | tecnologias e abstrações autorizadas e proibidas |
| Verificação | estratégia de testes, build canônico e critérios de conformidade |
| Precedentes oficiais | exemplos por tipo de alteração, caminho/símbolo e regra exemplificada |
| Evolução | critérios para novas abstrações, exceções e alterações arquiteturais |

Cada área precisa de conteúdo aplicável ou de `Não se aplica` com justificativa
aprovada. Ausência de exemplo em projeto novo pode ser suprida por exemplo
mínimo aprovado; código ainda não existente não deve ser inventado como
precedente real. Referências a normas locais são permitidas se inequívocas,
acessíveis e vinculadas à versão aprovada. Não se exige documentar todo o legado.
A estratégia de testes não amplia por si só o recorte ou as permissões de uma
tarefa; requisitos de teste aplicáveis devem ser incorporados à especificação.

## 3. Autoridade e precedência

A ordem de aplicação é:

```text
Especificação da tarefa
    ↓
Repository Engineering Contract aprovado
    ↓
Precedentes oficiais indicados
    ↓
Demais código existente
    ↓
Preferência do implementador
```

A especificação governa comportamento e o contrato governa construção.
A precedência resolve escolhas dentro da autoridade de cada fonte; não
permite à tarefa revogar silenciosamente uma regra arquitetural. Uma exceção
na especificação só prevalece quando o Arquiteto/responsável técnico a aprovar
explicitamente, identificando regra, motivo, alcance e duração ou condição de
encerramento. Conflito sem resolução explícita bloqueia a obrigação afetada.

As diretrizes declaradas são imperativas. Precedentes exemplificam e
complementam; não substituem nem contradizem o contrato. Código legado em
conflito é desvio, não padrão a copiar. Preferência local só decide o que as
fontes superiores deixarem livre. Ausência de precedente não bloqueia se a
regra aprovada já for suficiente; lacuna normativa material bloqueia.

## 4. Proposta, aprovação e vigência

A IA pode inspecionar código e sugerir um contrato, distinguindo fatos,
inferências, desvios e decisões pendentes. O resultado começa como `Draft` ou
`Proposed`; frequência de um padrão no código não o torna norma.
Somente um Arquiteto ou responsável técnico humano designado pode aprovar o
contrato e suas revisões. Registre identidade, papel, data, versão/escopo
aprovados e referência à decisão humana. O agente pode transcrever uma decisão
explícita, mas não inventar aprovação nem aprovar sua própria proposta.
A ordem genérica de adoção ou implementação não aprova o contrato inferido.

Revisão proposta não substitui a aprovada. Alterações nas regras aprovadas
seguem o mesmo processo de aprovação. Preserve as revisões anteriores e
confronte as regras vigentes ao analisar, implementar e revisar cada tarefa.

## Logging e Diagnosticabilidade

A especialização pelo REC segue a precedência da seção
[Incidência e contrato](LOGGING-ENGINEERING-STANDARD.md#incidência-e-contrato)
da diretriz v1.0 preparada nesta entrega. Use a aprovação existente do REC
e identifique versão e revisão da fonte quando especializar sua aplicação.
