# Prompt opcional — Revisão de integridade do EKOM

**Estado:** Experimental

Use somente quando o Arquiteto solicitar uma revisão independente. Esta não é
uma atuação de auditoria do EKOM 6.1 e não possui autoridade de aprovação.

```text
Revise a integridade EKOM da mudança <EKOM-CHG-NNNN> no repositório
<CAMINHO_DO_REPOSITORIO>.

O Arquiteto autoriza somente revisão e atualização do registro de evidência.
Não altere código, testes, especificação ou decisões.

1. Comece em uma branch derivada da `main`, nunca diretamente na `main`.
2. Comece com a árvore de trabalho limpa.
3. Leia AGENTS.md, a especificação e a transação relacionadas.
4. Verifique:
   - aderência da implementação aos requisitos;
   - preservação das fontes normativas;
   - coerência dos estados;
   - presença das evidências materiais exigidas;
   - quando houver impacto gráfico, aderência aos precedentes de interface
     conforme o perfil de Revisão da EKOM referenciada;
   - lacunas, desvios ou débitos aceitos não declarados.
5. Classifique cada achado como Conforme, Não conforme ou Não verificável.
6. Não invente evidência nem transforme risco aceito em validação aprovada.
7. Registre apenas achados materiais.
8. Antes de promover estado, criar o commit final, fazer push ou responder,
   confirme que toda execução iniciada chegou a estado terminal e registre seu
   resultado ou limitação.
9. Termine com commit, push e árvore de trabalho limpa.

Não copie SHA, branch ou histórico de comandos para o documento. O Git já
preserva esses dados.
```

O resultado é uma recomendação ao Arquiteto, que mantém a autoridade sobre
aceite e integração.

## Repository Engineering Contract

Localize a revisão aprovada do contrato e as regras aplicáveis à tarefa.
Auditoria somente leitura pode apontar lacunas e propor regras. A aprovação
do contrato cabe ao Arquiteto ou responsável técnico humano.
