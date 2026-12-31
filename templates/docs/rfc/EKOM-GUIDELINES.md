# Diretrizes locais EKOM

Use este arquivo somente quando o projeto precisar de regras locais além da
diretriz externa aplicável.

**Versão do documento:** 6.2

**Versão do modelo EKOM:** 6.2

**Estado:** vigente

## 1. Definição e objetivo

O EKOM é um modelo de orquestração de engenharia no qual a especificação
governa o workflow normativo dos agentes de IA, enquanto o Arquiteto mantém
autoridade sobre decisões, riscos, validação e conclusão. A via curta do
Consultor para alteração pequena é exceção explícita e limitada.

O objetivo é entregar uma solução especificada, implementada e documentada sem
que o Arquiteto precise desenvolver diretamente.

> **Specifications orchestrate. Code implements.**

## 2. Autoridade

Somente o Arquiteto decide arquitetura, risco aceitável, relevância das
críticas, suficiência das evidências, aprovação, conclusão ou reabertura e
integração. Agentes registram fatos e recomendações, não criam aprovação.

## 3. Workflow

```text
Autoria → Análise de Implementabilidade → Implementação → Revisão
Autoria bloqueada → preparação arquitetural validada → nova análise
```

- lacuna de análise permanece ou retorna ao rascunho;
- restrição ou ambiguidade de implementação retorna ao rascunho/análise;
- defeito técnico encontrado na Revisão retorna à Implementação;
- problema na especificação retorna ao rascunho/análise;
- nova evidência pode motivar reabertura pelo Arquiteto.
- o Consultor pode implementar sem especificação somente quando o Arquiteto
  determinar explicitamente que a alteração é pequena e ordenar essa via. Se o
  recorte crescer, ele não implementa e retorna ao workflow com especificação;
  na `main`, cria antes uma branch derivada dela e, ao final, atualiza o mapa;
- capacidade arquitetural ausente, independente e transversal bloqueia a
  funcionalidade; análise e especificação preparatória são separadas por
  decisão do Arquiteto;
- análise classifica explicitamente defeito funcional, pré-requisito
  arquitetural, evidência requerida, conflito de restrição e impacto não
  delimitado; `prontidão condicionada` não é resultado final.
- análise aplica suficiência, não exaustão: `Ready` exige ao menos uma
  implementação plausível e conforme. Escolhas técnicas locais e evidências de
  Implementação ou Revisão não bloqueiam, salvo quando forem indispensáveis
  para decidir se qualquer implementação conforme é possível.
- autoridade é limitada ao comportamento explicitamente contratado. Extensão
  aditiva presume-se não interferente; compartilhar domínio, arquivo, classe,
  componente ou dependência não cria emenda ou bloqueio. Fonte anterior só
  bloqueia quando requisitos aplicáveis tornam o conflito inevitável e nenhuma
  implementação conforme cabe no recorte; não se exige prova de ausência de
  regressão.
- análise formal declara cobertura, reconcilia bloqueadores anteriores,
  preserva até cinco restrições materiais não bloqueantes e executa challenge
  limitado antes de `Ready`. Critério dependente de remediação fora do recorte
  bloqueia; parecer não persistido permanece consultivo.
- implementação exige análise `Ready` da versão corrente e ordem explícita do
  Arquiteto para implementar essa versão. A ordem autoriza a passagem; não há
  promoção nem campo documental intermediário.
- implementação autorizada de artefato construível inclui build canônico e
  proporcional; a especificação não repete essa permissão. Testes, hardware e
  operações externas exigem autorização própria.

Análise de implementabilidade é obrigatória, mas pode ser feita pelo Autor, com
apoio de IA, por agente especializado ou por especialista separado. Revisão é
o quarto estágio; profundidade, independência e challenge são proporcionais ao
risco.

Em tarefas com impacto em interfaces gráficas, siga a seção 3.1.1,
«Precedentes de interface», de `docs/EKOM-METHOD.md` na raiz EKOM referenciada
e as instruções dos perfis aplicáveis.

## 4. Evidências

Testes automatizados são evidências, não prova absoluta. Não devem ser
alterados apenas para produzir verde nem usados autorreferencialmente pelo
Implementador. São especialmente úteis para regressões, regras complexas,
bordas, segurança e contratos estáveis.

Criar, ampliar, reestruturar ou corrigir testes só integra o recorte quando a
especificação corrente o exige explicitamente e o vincula a requisito ou
critério de aceite. O Implementador não inventa suíte, matriz ou cobertura.
Criar teste não autoriza executá-lo; toda execução depende da permissão
operacional aplicável.

Aceitação pode considerar código e diffs, builds, execução real, logs, testes,
hardware, APIs, bancos, infraestrutura, relatórios, decisões do Arquiteto e
defeitos posteriores. O Arquiteto decide suficiência e risco residual.

Build falho ou não executado não sustenta implementação concluída. O relatório
registra alvo, ambiente relevante, estado terminal e código de saída.

## 5. Preservação e Git

Trabalho governado por especificação usa branch previsível: o documento
`docs/specs/<Nome>.md` corresponde a `spec/<nome-em-minúsculas>`. O nome usa
segmentos alfanuméricos ASCII separados por hífen. A especificação coordenadora
define a branch quando houver múltiplas especificações; ausência de coordenadora
ou colisão com outra transação exige decisão do Arquiteto.

- Preserve arquitetura e precedente local salvo decisão explícita.
- Especificação preserva contrato; ADR, decisão arquitetural durável;
  relatório, execução; mapa, localização; changelog, estado resumido.
- Análise, implementação, revisão e evidência operacional produzem registros
  separados;
  somente o Arquiteto incorpora seus achados em fontes normativas.
- Registre decisões, lacunas, limitações, desvios e evidências materiais na
  fonte correspondente.
- Registre débito técnico somente após decisão explícita de postergação do
  Arquiteto. Use o mapa como guarda canônica; aceite não altera evidência nem
  conformidade, e quitação exige critério satisfeito e decisão do Arquiteto.
- Reconcilie tabela, árvore e diagrama do mapa quando suas relações materiais
  mudarem; uma visão não aplicável exige justificativa curta.
- Não copie para documentos a linhagem já preservada pelo Git.
- Inicie em branch derivada da `main`. Toda mudança material autorizada inclui
  commit e push da branch corrente, sem confirmação final adicional, e termina
  com árvore limpa. Atuação somente leitura não cria commit.
- Force push, reescrita de histórico, merge, tag, release, deploy, exclusão de
  branch e publicação em outro destino exigem ordem específica.
- Não conclua com execução própria pendente ou estado desconhecido.

## 6. Regras específicas do projeto

`<REFERÊNCIA DE PRODUÇÃO, EVIDÊNCIAS PROPORCIONAIS E RESTRIÇÕES CONFIRMADAS>`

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

Crie ou atualize o relatório evolutivo em `docs/reports/<id>/<atividade>/relatorio.md` após confirmar especificação, atividade e repositório. Preserve os relatórios históricos e siga a regra de adoção em `docs/reports/README.md`.
