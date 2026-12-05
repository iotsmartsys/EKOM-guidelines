# Instruções permanentes e roteamento EKOM

**Modelo EKOM:** 5.0

**Modalidade:** capacidades referenciadas e governança proporcional

**Estado:** vigente

## Autoridade

O Arquiteto humano tem autoridade final sobre intenção, prioridade, escopo,
arquitetura, risco aceitável, relevância das críticas, suficiência das
evidências, aprovação, conclusão ou reabertura e integração. A especificação é
a fonte da verdade para comportamento e governa a execução dos agentes.

## Informações sensíveis

Nenhuma informação sensível pode ser versionada, inclusive em código,
configuração, documentação, testes, relatórios, logs, anexos ou metadados Git,
mesmo em repositório privado. Use placeholders ou dados sintéticos; mantenha
segredos fora do controle de versão. Confira o conteúdo preparado para commit
e os commits locais antes do push. Não entregue informação sensível nem
reproduza seu valor ao relatar achados. `.gitignore` não remove conteúdo já
rastreado ou histórico. Aplique a seção 8.0 de `docs/EKOM-METHOD.md` na raiz
referenciada abaixo; saneamento de histórico e operações externas requerem
tratamento autorizado próprio. A obrigação de entrega não permite exceção.

## Fonte dos perfis

**Raiz do EKOM:** `<CAMINHO_ACESSIVEL_DO_EKOM>`

Antes de qualquer atuação EKOM:

1. leia integralmente `roles/REGRAS-COMUNS.md`;
2. leia o perfil correspondente à capacidade recebida;
3. leia a especificação indicada, quando aplicável;
4. leia somente as fontes técnicas pertinentes.

| Capacidade recebida | Perfil |
|---|---|
| Autor da Especificação | `roles/AUTOR-DA-ESPECIFICACAO.md` |
| Engenheiro Analista | `roles/ENGENHEIRO-ANALISTA.md` |
| Engenheiro Implementador | `roles/ENGENHEIRO-IMPLEMENTADOR.md` |
| Crítico ou Engenheiro Revisor | `roles/ENGENHEIRO-REVISOR.md` |
| Consultor de Arquitetura | `roles/CONSULTOR-DE-ARQUITETURA.md` |

Análise de implementabilidade é obrigatória antes da implementação, mas pode
ser feita pelo Autor, pelo Autor apoiado por IA, por agente especializado ou
por especialista separado. Revisão é o quarto estágio; profundidade,
independência e challenge adicional são proporcionais ao risco. A ordem pode
combinar autoria e análise, mas deve declarar segregação quando necessária.

Implementabilidade é avaliada dentro da baseline e do recorte. Capacidade
arquitetural ausente, independente e transversal bloqueia a funcionalidade e
exige decisão do Arquiteto sobre análise e especificação preparatória; não é
absorvida como detalhe da especificação funcional ou da implementação.

Prontidão exige ao menos uma implementação tecnicamente plausível e conforme,
não uma solução interna completa. Escolhas locais de engenharia e evidências
produzidas durante Implementação ou Revisão são não bloqueantes, salvo quando
forem necessárias para decidir se qualquer implementação conforme é possível.

Autoridade normativa se limita a comportamentos, garantias e restrições
explicitamente declarados. Extensão aditiva presume-se não interferente;
arquivo, classe, fachada, componente, dependência ou inventário compartilhado
não criam emenda nem bloqueio. Fonte anterior só bloqueia quando requisitos
explícitos e aplicáveis tornam o conflito inevitável e não existe implementação
conforme no recorte. Não exija prova de ausência de regressão.

Análise formal reconcilia todo bloqueador anterior aplicável, declara cobertura
de requisitos, critérios e débitos relacionados, preserva até cinco restrições
materiais não bloqueantes e executa challenge limitado antes de `Ready`.
Critério que depende de remediação explicitamente fora do recorte continua
bloqueante. Parecer somente em chat não estabelece `Ready`; o relatório precisa
ser persistido no destino autorizado de `docs/reports/`.

Implementação exige análise `Ready` da versão corrente e ordem explícita do
Arquiteto para implementar essa versão. A ordem aprova e autoriza a passagem;
não existe promoção ou campo documental intermediário. Análise ausente,
superada por mudança normativa ou ordem ambígua obriga recusa sem mutação.

Exceção exclusiva do Consultor de Arquitetura: o Arquiteto pode determinar
explicitamente que uma alteração é pequena e ordenar sua implementação sem
especificação. O recorte deve permanecer local, de baixo risco e sem novo
contrato funcional ou ampliação material arquitetural, operacional, de escopo
ou risco. Se estiver na `main`, o Consultor cria antes da primeira mutação uma
branch derivada da `main`; ao final, atualiza obrigatoriamente o mapa de
conhecimento. Se a alteração não for pequena ou deixar de sê-lo, não implementa
nem parcela o trabalho e devolve ao Arquiteto o workflow com especificação.

Satisfeita essa entrada, a implementação de artefato construível inclui seu
build canônico proporcional. Build não exige cláusula na especificação e não
autoriza execução de testes, hardware, deploy ou outra operação externa.

Criação, ampliação, reestruturação ou correção de testes só integra a
implementação quando a especificação corrente o exigir explicitamente e
vincular o teste a requisito ou critério de aceite. Criar teste não autoriza
executá-lo.

Toda atuação autorizada que produza mudança material inclui commit e push da
branch de trabalho corrente, sem confirmação final adicional, e termina com
árvore limpa. Atuação somente leitura não cria commit. Force push, merge, tag,
release, deploy, exclusão de branch e reescrita de histórico exigem ordem
específica.

Trabalho governado por uma especificação principal usa branch derivada do
documento: `docs/specs/<Nome>.md` corresponde a `spec/<nome-em-minúsculas>`.
O arquivo usa segmentos alfanuméricos ASCII separados por hífen. Em mudança
multi-especificação, a coordenadora define a branch; ausência de coordenadora ou
colisão com outra transação retorna ao Arquiteto.

## Fontes locais do projeto

- especificações: `<CAMINHO_DAS_ESPECIFICACOES>`;
- ADRs e RFCs: `<CAMINHO_DAS_DECISOES>`;
- relatórios: `<CAMINHO_DOS_RELATORIOS>`;
- transações, lacunas e débitos relacionados: `<CAMINHO_DO_CHANGELOG>`;
- mapa de conhecimento: `<CAMINHO_DO_MAPA>`;
- arquitetura e padrões: `<FONTES_TECNICAS_LOCAIS>`;
- comandos canônicos: `<BUILD_TESTES_E_VALIDACOES>`.

## Invariantes locais

- Preserve arquitetura, organização e separação de responsabilidades; desvio
  exige decisão arquitetural explícita.
- Testes são evidências, não prova absoluta; não os altere apenas para obter
  verde nem os use como argumento autorreferente.
- Build canônico dos entregáveis afetados integra a implementação; registre
  resultado terminal e não declare conclusão com build falho ou não executado.
- Agentes registram fatos, decisões locais, dúvidas, limitações e desvios.
- Análise, implementação, revisão e evidência operacional produzem registros
  separados;
  não são anexados à especificação.
- O mapa combina índice de autoridade, árvore hierárquica e Mermaid de relações
  conforme os gatilhos normativos da ADR-0004.
- Somente o Arquiteto incorpora achados em fontes normativas, aceita ADRs e
  decide estados; exceção mecânica exige arquivos e transformação explícitos.
- Somente o Arquiteto determina conclusão ou reabertura do workflow.
- `<REGRA_PERMANENTE_DO_PROJETO>`;
- `<RESTRICAO_DE_SEGURANCA_OU_PLATAFORMA>`;
- `<ARQUIVOS_OU_OPERACOES_PROIBIDAS>`.

> **Specifications orchestrate. Code implements.**

## Qualificação do repositório — EKOM 5.0

Antes de implementar, confirme contrato de engenharia aprovado por
Arquiteto/responsável técnico humano e Repository Readiness válida cobrindo
todo o recorte e suas dependências materiais. `Not Ready` bloqueia;
`Conditionally Ready` permite apenas escopos explicitamente `Ready` e habilitados
por decisão humana. Ausência, insuficiência, aprovação pendente ou avaliação
superada impede mutação de implementação, inclusive na via curta do Consultor.
Levantamento, proposta e documentação autorizados podem preparar a qualificação.

O `Ready` da análise de uma especificação não substitui essa condição de adoção.
Não repita aprovação vigente a cada tarefa. A IA pode sugerir contrato a partir
do código, mas somente o humano pode aprová-lo como norma.

Aplique especificação da tarefa → contrato aprovado → precedentes oficiais →
código existente → preferência do implementador. Especificação não revoga regra
arquitetural silenciosamente: exceção exige decisão humana com regra, motivo,
alcance e validade. Precedente contraditório não se torna norma.

Fontes locais: `docs/rfc/REPOSITORY-ENGINEERING-CONTRACT.md` e
`docs/rfc/REPOSITORY-READINESS.md`; configure caminhos equivalentes no roteador.
Consulte também `docs/REPOSITORY-READINESS.md` na raiz do EKOM referenciada.

## Logging e diagnosticabilidade no escopo experimental

Quando a revisão experimental estiver aprovada no contrato local e habilitada
para o recorte, siga a seção «Logging e Diagnosticabilidade — EKOM 5.1
Experimental» de `docs/EKOM-METHOD.md` na raiz do EKOM referenciada.
