# RAG local da EKOM com Ollama

Este RAG indexa as fontes Markdown e Mermaid deste repositório, recupera trechos
por similaridade semântica e usa o `qwen3-coder-next` para responder com
citações. O índice fica em SQLite local e pode ser recriado a qualquer momento.
O pipeline usa apenas a biblioteca padrão do Python; não requer serviço de
vetores ou envio do conteúdo para fora do Ollama local.

## Requisitos

- Python 3.10 ou posterior;
- Ollama instalado e ativo em `http://localhost:11434`;
- espaço de armazenamento e memória adequados ao modelo de geração escolhido.

O Qwen3-Coder-Next é o modelo de geração, não de embeddings. O padrão para
embeddings é `nomic-embed-text`, modelo separado para busca semântica. Use o
mesmo modelo de embedding para indexar e consultar. Os trechos são limitados a
cerca de 3.500 caracteres como aproximação conservadora do contexto de 2K
tokens do embedding padrão; caracteres não equivalem a uma contagem exata de
tokens. O `top-k` e `num_ctx` da consulta são configuráveis.

## Preparação e uso

Na raiz do repositório:

```sh
ollama pull qwen3-coder-next
ollama pull nomic-embed-text
python3 tools/ekom_rag.py index
python3 tools/ekom_rag.py ask "Quem pode declarar uma especificação concluída?"
```

O índice inclui `README.md`, `docs/`, `roles/`, `templates/` e `diagrams/`.
ADRs, relatórios, experimentos e estudos de caso permanecem pesquisáveis.
Relatórios, experimentos e estudos de caso são evidências históricas; ADRs são
decisões registradas e seu estado deve ser conferido no conteúdo. Respostas
operacionais devem preferir fontes normativas e vigentes. O prompt exige
citação de caminho e seção e orienta o modelo a explicitar quando o contexto
não sustenta uma resposta.

O índice também recupera as fontes de logging da EKOM 5.1 Experimental.
Confira o estado e a revisão no conteúdo antes de aplicar a orientação ao
contrato de um adotante. Para precedentes de interface na EKOM 6.1, a fonte
normativa é o [Método, §3.1.1](EKOM-METHOD.md#311-precedentes-de-interface).
O experimento de prototipação permanece pesquisável como evidência histórica.

Reindexe a base local ao migrar a versão adotada. Desde a EKOM 6.0, o
documento e a decisão originais sobre Repository Readiness são recuperados
como evidência histórica.

## Opções

```sh
python3 tools/ekom_rag.py index --embedding-model embeddinggemma
python3 tools/ekom_rag.py ask "Como funciona a entrada da Implementação?" \
  --embedding-model embeddinggemma --top-k 9 --context-size 32768
python3 tools/ekom_rag.py ask "Pergunta" --ollama http://localhost:11434 \
  --model qwen3-coder-next --db .ekom-rag/index.sqlite3
```

`index` substitui integralmente o banco para refletir o conteúdo atual do
repositório e registra o modelo de embedding usado. A consulta rejeita um
modelo diferente do registrado para evitar comparar vetores incompatíveis. Não
versione `.ekom-rag/`; cada clone cria seu índice local.

## Ajuste ao Qwen3-Coder-Next

O modelo padrão de resposta usa o identificador do Ollama `qwen3-coder-next`,
chamada REST `/api/chat`, saída sem streaming e contexto de 32K. O catálogo do
Ollama informa contexto nativo de 256K, mas o padrão menor reduz a memória de
KV necessária; aumente `--context-size` somente se a máquina comportar. O RAG
envia apenas os trechos recuperados, não o corpus inteiro. O modelo é descrito
no Ollama como modelo de código com foco em fluxos agentivos, então o prompt
mantém instruções de resposta explícitas e não depende de chamadas de
ferramentas.

Referências oficiais: [modelo Qwen3-Coder-Next no Ollama](https://ollama.com/library/qwen3-coder-next),
[embeddings no Ollama](https://docs.ollama.com/capabilities/embeddings) e
[nomic-embed-text no Ollama](https://ollama.com/library/nomic-embed-text).
