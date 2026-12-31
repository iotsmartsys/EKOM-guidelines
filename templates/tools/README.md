# Guardas estruturais EKOM

`validate_ekom_documents.py` verifica somente regras objetivas do roteamento e
do mapa do EKOM. As regras visuais do mapa foram introduzidas no EKOM 3.2.
As verificações abrangem os seguintes itens.

- campos mínimos dos relatórios e correspondência entre identidade e caminho evolutivo; o agente confirma o repositório informado antes da escrita;
- estrutura mínima das ADRs;
- ausência de headings típicos de relatório em especificações.
- presença do índice, árvore e diagrama no mapa;
- árvore ou justificativa explícita de não aplicabilidade;
- Mermaid ou justificativa explícita de não aplicabilidade;
- ausência de placeholders `<...>` que o Mermaid interpreta como HTML.

Uso sobre todo o projeto:

```sh
python3 tools/validate_ekom_documents.py .
```

Em adoção legada, valide primeiro somente arquivos novos ou alterados:

```sh
python3 tools/validate_ekom_documents.py . docs/specs/nova.md docs/reports/mudanca/analysis/relatorio.md
```

A guarda não decide se uma ADR é necessária, se árvore ou diagrama possuem boa
semântica, se um achado é relevante ou se a evidência é suficiente. Esses
pontos permanecem sob julgamento humano.

O resultado do script se limita às regras estruturais listadas acima.
