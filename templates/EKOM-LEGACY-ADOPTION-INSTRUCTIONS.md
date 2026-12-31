# Instrução — Adoção inicial do EKOM em repositório legado

Adote o EKOM 6.2 no repositório `<CAMINHO_DO_REPOSITORIO>`.

Ao migrar uma adoção existente, alinhe a referência do EKOM e os artefatos
locais efetivamente usados. Preserve as especificações e evidências históricas
na versão em que foram produzidas. A investigação de precedentes de interface
é dirigida ao recorte gráfico de cada tarefa, conforme o Método, §3.1.1.

O Arquiteto autoriza nesta tarefa somente levantamento e fundação documental.
Não altere código, testes, dependências, build, automações ou configuração.

## Contrato da tarefa

1. Comece somente em uma branch derivada da `main`, nunca diretamente na
   `main`.
2. Comece somente com a árvore de trabalho limpa.
3. Leia as instruções locais e preserve documentação existente.
4. Produza uma fundação pequena e adaptada ao projeto.
5. Não declare como requisito uma intenção que não esteja comprovada.
6. Instale o `AGENTS.md` com roteamento para os perfis oficiais do EKOM.
7. Termine com commit, push e árvore de trabalho limpa.

A análise de implementabilidade é obrigatória, mas não exige Analista separado.
Revisão é o quarto estágio; sua profundidade, independência e evidências são
proporcionais ao risco.
Somente o Arquiteto determina conclusão ou reabertura.

Não copie branch, SHA, comandos de leitura ou mensagem de commit para os
documentos. O Git mantém essa trilha. A ordem não autoriza force push, merge,
tag, release ou deploy.

## Fundação recomendada

```text
AGENTS.md
docs/adr/
docs/reports/
docs/rfc/KNOWLEDGE-MAP.md
docs/rfc/EKOM-CHANGELOG.md
docs/specs/SYSTEM-DOSSIER.md
```

Crie `docs/rfc/EKOM-GUIDELINES.md` somente se o projeto não puder referenciar a
diretriz EKOM aplicável ou precisar de regras locais. Crie especificações
incrementais somente para decisões confirmadas ou domínios que serão tocados.

## Levantamento

Comece por árvore rasa, manifests, configurações e busca de símbolos. Localize:

- entradas, módulos e fronteiras;
- APIs e consumidores;
- fluxos principais;
- persistência e integrações;
- tratamento de falhas e segurança;
- build, testes, distribuição e documentação;
- código legado, obsoleto ou preparatório.

Aprofunde somente o necessário para sustentar conclusões úteis.

Classifique o conhecimento como:

- **fato observado:** comprovado no repositório;
- **decisão confirmada:** declarada pelo Arquiteto ou por fonte normativa;
- **inferência:** explicação provável ainda não confirmada;
- **lacuna:** conhecimento necessário ausente;
- **desvio:** diferença comprovada entre intenção e estado atual.
- **candidato a débito:** condição conhecida cuja postergação ainda depende de
  decisão explícita do Arquiteto; não a registre como aceita por inferência.

Não transforme inferência em decisão. Agrupe perguntas curtas apenas quando a
resposta mudar a interpretação ou o trabalho.

## Ativos

- `AGENTS.md`: porta de entrada curta para agentes.
- `docs/adr/`: decisões arquiteturais duráveis, criadas quando o gatilho da
  ADR-0003 for satisfeito.
- `docs/reports/`: análises, implementações, challenges e validações separados
  das fontes normativas.
- `KNOWLEDGE-MAP.md`: índice de autoridade, árvore de conhecimento, relações
  Mermaid, lacunas e débitos aceitos, sem duplicar especificações; árvore e diagrama seguem
  gatilhos proporcionais e exigem justificativa quando não aplicáveis.
- `EKOM-CHANGELOG.md`: abra `EKOM-CHG-0001` e registre objetivo, estado,
  lacunas, débitos relacionados, resultado e referências para ADRs ou relatórios materiais.
- `SYSTEM-DOSSIER.md`: visão factual do propósito, arquitetura, runtime, APIs,
  dados, integrações, qualidade e operação.
- especificações: somente contratos prioritários, em Rascunho [`Draft`] ou
  Proposta [`Proposed`] até existir decisão humana.

## Informações sensíveis

Nenhuma informação sensível pode ser versionada. No levantamento, não copie
segredos ou dados confidenciais para dossiê, contrato, relatório ou exemplos.
Registre fatos e achados de forma sanitizada. Confira todo o conteúdo preparado
para commit e os commits locais antes do push. Não prossiga com envio de
informação sensível; `.gitignore` não saneia arquivos rastreados nem histórico.
Aplique a seção 8.0 do método, inclusive o tratamento autorizado de exposição
preexistente, sem reproduzir valores encontrados.

## Validação e conclusão

Antes de encerrar:

- confronte afirmações com fontes;
- valide caminhos e links;
- confira estados entre especificações, mapa e changelog;
- execute `git diff --check` ou equivalente;
- execute a guarda estrutural do EKOM sobre os documentos novos ou alterados;
- confirme que toda execução iniciada chegou a estado terminal e registre seu
  resultado ou limitação antes do commit, push e resposta conclusiva;
- declare validações não executadas;
- confirme que não houve mudança funcional.

A fundação está concluída quando o conhecimento necessário para o próximo
experimento é localizável, decisões, lacunas e débitos aceitos estão explícitos,
os arquivos estão consistentes e a entrega foi enviada por commit e push.
Quantidade de documentos não é medida de sucesso.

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

## Contrato na fundação

Produza `docs/rfc/REPOSITORY-ENGINEERING-CONTRACT.md` como Draft/Proposed,
separe observações de inferências e deixe aprovação pendente até decisão humana.
Cadastre o contrato no mapa de conhecimento. Uma norma local existente pode
ser referenciada pelo contrato, com versão e alcance.

A fundação documental pode ser entregue com aprovação pendente. A ordem de
instalação da EKOM não constitui aprovação do contrato inferido.
