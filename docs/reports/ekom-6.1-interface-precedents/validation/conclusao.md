# Verificação da EKOM 6.1 — Precedentes de interface

**Classe da fonte:** Relatório

**Papel:** Implementação e verificação da ordem do Arquiteto

**Especificação:** Ordem de engenharia para evolução da EKOM em precedentes de interface

**Revisão confrontada:** EKOM 6.0 na `main`, commit `712864c`, e EKOM 6.1 na branch de trabalho

**Estado:** Verificação documental concluída

## Autoridades e distribuição

A versão 6.0 já exigia confronto das autoridades pertinentes, preservação da
arquitetura local, prontidão por suficiência e revisão proporcional. O contrato
de engenharia já definia a precedência entre regras aprovadas, exemplos e
código. Faltava distinguir as fontes de interface e orientar cada estágio sobre
o que investigar, preservar, reutilizar e observar na interface entregue.

A [ADR-0019](../../../adr/ADR-0019-INTERFACE-PRECEDENTS.md) registra a decisão
minor e a [DD-050](../../../DESIGN-DECISIONS.md#dd-050--precedentes-de-interface-na-ekom-61)
a inclui no histórico oficial. A regra comum está no
[Método, §3.1.1](../../../EKOM-METHOD.md#311-precedentes-de-interface), com
referências nos princípios, no glossário e no contrato de engenharia. Os
perfis distribuem as responsabilidades já existentes.

| Capacidade | Aplicação da regra |
|---|---|
| [Autoria](../../../../roles/AUTOR-DA-ESPECIFICACAO.md#precedentes-de-interface) | Investiga as fontes, seleciona referências, determina características materiais e limites de liberdade e identifica decisões em aberto. Usa requisitos, fluxos, critérios ou relações existentes conforme o impacto. |
| [Análise de Implementabilidade](../../../../roles/ENGENHEIRO-ANALISTA.md#precedentes-de-interface) | Confronta a investigação, a aplicabilidade e a suficiência da determinação. Usa as classificações vigentes e distingue omissão normativa material de liberdade técnica. |
| [Implementação](../../../../roles/ENGENHEIRO-IMPLEMENTADOR.md#precedentes-de-interface) | Inspeciona antes de codificar, privilegia reutilização compatível e encaminha divergências materiais pelo mecanismo existente. Mantém sob sua responsabilidade as escolhas técnicas internas. |
| [Revisão](../../../../roles/ENGENHEIRO-REVISOR.md#precedentes-de-interface) | Verifica características preservadas, reutilização e suficiência das evidências. Confronta aparência e comportamento observáveis quando materiais e preserva a homologação humana prevista. |

As regras comuns, o roteador `AGENTS.md` para adotantes, os comandos por
perfil, as instruções de adoção, o prompt experimental de auditoria e a
diretriz local apontam para a regra ou o perfil aplicável. A via curta do
Consultor usa a mesma orientação de investigação e reutilização dentro da
ordem autorizada. Os templates de especificação, implementação e revisão usam
seções existentes. O relatório curto de análise conserva sua estrutura.

O conteúdo versionado em `roles/` e `templates/` é a base do pacote de adoção.
A consulta local via RAG já inclui essas fontes e a nova seção do Método.
O repositório não contém skill própria, empacotador ou workflow de distribuição
a atualizar para esta evolução.

## Confronto dos cenários da ordem

Os cenários foram percorridos por inspeção das fontes com situações
representativas. Os resultados abaixo são decisões deriváveis dos documentos.

| Cenário | Aplicação e resultado do confronto |
|---|---|
| **A. Campo em formulário existente** | O formulário usa um componente compartilhado de campo e um padrão inequívoco de alinhamento e mensagem de erro. O requisito determina o novo dado e suas regras. A Implementação inspeciona e reutiliza a composição e a Revisão confere posição, foco e erro conforme pertinentes. A composição pode ser preservada implicitamente. |
| **B. Novo cadastro em legado** | Um único cadastro equivalente fornece composição e padrões de erro compatíveis. Um requisito pode indicar o cadastro e as características materiais a preservar. A Análise pode concluir `Ready` havendo solução plausível conforme os demais critérios. A falta de Design System e de protótipo, por si só, não bloqueia a versão. |
| **C. Produto com Design System formal** | O Design System adotado determina os padrões no seu alcance e a composição compartilhada os atende. A Implementação reaproveita a composição e faz a adaptação local dentro dos limites. A Revisão verifica a reutilização efetiva, a conformidade com a autoridade e a experiência resultante. Uma composição paralela sem fundamento é um achado de implementação. |
| **D. Precedentes conflitantes** | Dois módulos têm padrões de formulário distintos. Se o contrato vigente ou o contexto funcional determinar qual se aplica, a Engenharia usa esse padrão. Se a escolha material permanecer indeterminada e permitir experiências incompatíveis, a Análise classifica a omissão normativa como `Not Ready — Specification Defect` e a decisão retorna pelos mecanismos existentes. Divergência observada por si só não bloqueia. |
| **E. Interação sem precedente** | A investigação não encontra componentes ou composições compatíveis e os requisitos determinam estados, transições e comportamento observável. A Implementação pode fundamentar uma estrutura nova sob as restrições vigentes. A Análise avalia suficiência e a Revisão confronta o resultado observável com o contrato. A inexistência de precedente não impede `Ready`. |
| **F. Redesign com HTML aprovado e outra tecnologia de frontend** | A Autoria identifica a revisão aprovada e explicita estrutura, estados e interações a preservar e a margem para adaptação. A Implementação transpõe diretamente esses elementos quando tecnicamente adequado e escolhe seus mecanismos internos conforme a tecnologia de destino e os contratos de domínio e segurança. A Revisão confronta a interface renderizada e seus estados, com homologação humana se prevista na fonte aplicável. A coincidência de estilos no código é evidência parcial. |
| **G. Backend sem impacto gráfico** | Uma mudança de persistência interna sem consequência para interfaces mantém o confronto de autoridades de backend, a análise, a implementação e a revisão vigentes. A investigação de precedentes de interface e as evidências de renderização ficam fora desse recorte. |

Os cenários A e B demonstram formalização proporcional. C e D delimitam a
liberdade de interpretação pelas autoridades e pela materialidade da decisão.
E e F preservam autonomia técnica e permitem verificar o resultado por
critérios observáveis. G confirma o recorte exclusivamente gráfico da regra.
Este conjunto de cenários pertence à verificação da versão 6.1.

## Verificações estruturais

- O validador documental passou no repositório e nos caminhos selecionados.
  Em diretório temporário, também aceitou exemplos de formulário legado e de
  backend que usam requisitos existentes sem uma seção de precedentes.
- A comparação com a 6.0 confirmou a preservação das passagens do workflow,
  das classificações de análise, das seções dos templates de especificação e
  de relatórios e das regras de conteúdo mínimo e precedência do contrato.
- A checagem de destinos e âncoras dos links Markdown novos e `git diff --check`
  passaram. A leitura local pelo código do RAG confirmou a classificação
  normativa/operacional do Método e histórica do experimento e deste relatório.

## Adoção e limites

A migração de um consumidor é deliberada e alinha a referência EKOM, o roteador
e os templates ou prompts locais que ele efetivamente use. Especificações e
evidências anteriores preservam a versão de origem. Não foram executados build
de produto, homologação em consumidor ou consulta ao serviço Ollama. A
verificação foi documental e sem revisão independente.

O confronto não identificou decisão material pendente sobre a redação da regra.
Integração, release e atualização de adotantes permanecem atos sujeitos à
ordem expressa do Arquiteto. A eficácia em outros produtos e a eventual
generalização a outras disciplinas continuam hipóteses experimentais.
