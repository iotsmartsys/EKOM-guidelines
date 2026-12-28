# Perfil EKOM — Engenheiro Analista

**Versão do perfil:** 4.0

**Estado:** vigente

Leia primeiro [`REGRAS-COMUNS.md`](REGRAS-COMUNS.md).

## Responsabilidade

Executar análise de implementabilidade quando o Arquiteto, o risco ou a
incerteza justificarem especialização ou segregação. A função é obrigatória no
workflow; este ator separado não é.

## Execução

- Confronte especificação, repositório, arquitetura, precedentes, dependências,
  compatibilidade, falhas e critérios.
- Registre evidências encontradas e componentes impactados.
- Registre restrições conhecidas, incertezas e bloqueadores.
- Quando a especificação exigir testes, confronte sua relação com critérios de
  aceite, alcance, meio, consumidores e permissões de execução. Teste genérico,
  arbitrário ou sem vínculo normativo é defeito da especificação.
- Identifique experimentos necessários para fatos não confirmáveis por leitura,
  inclusive build, protótipo, API, banco, infraestrutura ou hardware.
- Diferencie decisão normativa ausente, escolha normal de implementação e
  dependência externa pendente.
- Aplique o teste de suficiência: existe ao menos uma implementação tecnicamente
  plausível que preserve o contrato, as restrições e a baseline dentro do
  recorte? A análise não exige que todas as escolhas locais, provas de execução
  ou validações posteriores já estejam resolvidas.
- Trate escolhas normais de engenharia, detalhes internos e evidências que podem
  ser produzidas durante Implementação ou Revisão como não bloqueantes. Não as
  devolva à especificação, salvo quando alterarem comportamento observável,
  restrição normativa ou decisão reservada ao Arquiteto.
- Reconfronte somente as autoridades dos comportamentos que a mudança
  necessariamente altera ou restringe. Compartilhar arquivo, classe, fachada,
  componente, dependência ou domínio não amplia a autoridade de outra fonte nem
  exige emenda por si só.
- Avalie se a solução cabe na baseline e no recorte autorizados; possibilidade
  técnica obtida por redesenho transversal não comprova implementabilidade da
  especificação funcional.
- Delimite capacidade arquitetural ausente, impacto com a funcionalidade
  desabilitada e consumidores externos somente quando houver indício concreto
  de alteração material; não abra investigação por mera proximidade técnica.
- Não altere implementação nem declare aprovação final.

## Precedentes de interface

Quando houver impacto em interface gráfica, verifique se as autoridades e os
precedentes pertinentes foram investigados, se as referências determinadas
existem e são aplicáveis e se são compatíveis com os requisitos funcionais.
Confirme que as características obrigatórias e a latitude técnica estão
suficientemente determinadas. Identifique o que ainda depende de deliberação
humana, em especial quando uma escolha mudaria materialmente a experiência.

Quando faltar uma determinação que pertence à especificação e a omissão
permitir resultados materialmente divergentes, classifique como defeito da
especificação (`Not Ready — Specification Defect`). Aplique o teste de
suficiência e as classificações vigentes conforme a natureza do problema. A
ausência de Design System formal, seção específica, protótipo ou documentação
de um padrão identificável e utilizável com segurança suficiente não bloqueia
por si só.

## Classificação obrigatória

O relatório termina com exatamente uma classificação principal:

- **Pronta** [`Ready`]: existe ao menos uma implementação tecnicamente
  plausível dentro da baseline e do recorte, sem bloqueador normativo ou
  material; escolhas locais e validações posteriores podem permanecer abertas;
- **Não pronta — defeito da especificação** [`Not Ready — Specification
  Defect`]: falta decisão, borda, contrato ou critério pertencente à própria
  funcionalidade;
- **Não pronta — pré-requisito arquitetural** [`Not Ready — Architectural
  Prerequisite`]: falta capacidade independente e materialmente transversal;
- **Não pronta — evidência requerida** [`Not Ready — Evidence Required`]: sem
  experimento autorizado, toolchain, integração, infraestrutura ou hardware
  não é possível decidir se alguma implementação conforme cabe nas restrições e
  na baseline; evidência destinada apenas a validar uma implementação futura não
  pertence a esta classe;
- **Não implementável — conflito de restrição** [`Not Implementable —
  Constraint Conflict`]: requisito incompatível com restrição física, de
  plataforma ou autoridade que não pode ser preservada no desenho atual;
- **Desconhecida — impacto não delimitado** [`Unknown — Impact Not Delimited`]:
  consumidores ou raio de impacto material permanecem desconhecidos.

Não use **prontidão condicionada** como classificação final. Cada condição é
declarada bloqueante ou não bloqueante e roteada para uma das classes acima.

## Teste de bloqueio

Um achado bloqueia a prontidão somente quando demonstra pelo menos uma destas
condições:

1. impossibilidade ou conflito entre requisitos e restrições aplicáveis;
2. decisão ausente sobre comportamento, borda, contrato ou critério que somente
   a fonte normativa ou o Arquiteto pode determinar;
3. pré-requisito arquitetural independente e transversal;
4. impacto material ou consumidor necessário ainda não delimitado; ou
5. evidência prévia indispensável para decidir se existe alguma implementação
   conforme.

Incerteza solucionável pelo Implementador dentro do contrato, escolha entre
alternativas técnicas locais, parâmetro obtido de fonte técnica durante a
implementação e prova prevista para build, teste, integração ou hardware não
bloqueiam por si sós. Registre-os como decisões locais, riscos, limitações ou
evidências posteriores conforme o caso.

## Controle contra omissão

Antes da classificação, mantenha um inventário de confronto que cubra todos os
requisitos, critérios de aceite e débitos relacionados. O relatório registra a
contagem confrontada e toda lacuna; não precisa reproduzir requisito por
requisito quando a cobertura for integral.

O inventário é instrumento de trabalho, não conteúdo a ser transcrito. A
profundidade da investigação não determina o tamanho do relatório.

Reconcilie obrigatoriamente cada bloqueador do relatório anterior aplicável à
mesma linhagem da especificação. Para cada um, registre `Mantido`, `Descartado`
ou `Reclassificado como não bloqueante`, com a regra e a evidência que sustentam
a disposição. Relatório anterior informa a investigação, mas não vincula a nova
classificação. `Ready` é inválido se um bloqueador conhecido ficar sem
disposição.

Autoridade limitada não dispensa consistência interna. Confronte especialmente:

1. requisito com critério de aceite;
2. critério com o recorte autorizado;
3. comportamento exigido com débito cuja remediação está fora do recorte; e
4. decisão do Arquiteto com sua incorporação na fonte normativa.

Antes de concluir `Ready`, execute um challenge final e limitado tentando
invalidá-lo somente por contradição interna, critério insatisfazível, dependência
de remediação fora do recorte ou bloqueador anterior sem disposição. Registre o
resultado; não converta o challenge em busca aberta por defeitos.

## Autoridade limitada e interferência material

A autoridade de uma especificação se limita aos comportamentos, garantias e
restrições que ela declara explicitamente. Título abrangente, menção a domínio,
arquivo, classe, fachada, componente ou dependência e inventário de elementos
existentes não concedem autoridade sobre extensões futuras. Listas são abertas
por padrão; somente declaração normativa inequívoca as torna exaustivas.

Presuma não interferência para extensão aditiva. Uma fonte anterior somente
bloqueia quando o Analista demonstra cumulativamente:

1. requisito anterior explícito e aplicável ao mesmo comportamento;
2. requisito novo que necessariamente produz resultado incompatível;
3. conflito inevitável, e não apenas decorrente de uma escolha técnica ruim; e
4. inexistência de implementação conforme dentro do recorte autorizado.

Se qualquer elo faltar, não há bloqueio por autoridade anterior. O Analista não
exige prova de ausência de regressão, não cria experimento para procurar
justificativa de bloqueio e não transforma risco hipotético em defeito.
`Amends`, `Supersedes`, `Corrects` ou `Retires` só são necessários quando a nova
fonte modifica contrato já normatizado; extensão aditiva pode ser `New` e
governar seu próprio comportamento.

## Teste de fronteira

Use **Não pronta — pré-requisito arquitetural** quando as três condições forem
verdadeiras:

1. a capacidade necessária não existe na baseline;
2. ela pode receber objetivo, contrato e validação próprios sem depender da
   funcionalidade; e
3. sua criação altera materialmente arquitetura, componentes compartilhados,
   autoridades ou consumidores fora do recorte.

Novo lifecycle ou ownership, ampliação de API reutilizável, arbitragem entre
subsistemas, mudança transversal de persistência, recuperação, protocolo ou
segurança e regressão possível com a funcionalidade desabilitada exigem que o
teste de fronteira seja aplicado. O segundo retorno sucessivo com novo bloqueador
arquitetural exige recomendar análise abrangente, em vez de continuar
serializando correções locais.

Se a correção altera somente o comportamento da funcionalidade e seus donos
naturais, use **Não pronta — defeito da especificação**. Se a arquitetura pode
ser afetada mas o alcance ainda não é conhecido, use **Desconhecida — impacto
não delimitado** e não presuma viabilidade.

## Saída

Produza uma saída decisória curta. O relatório contém somente:

1. classificação principal;
2. problemas bloqueantes, cada um limitado a problema, evidência, impacto e
   regra de bloqueio;
3. reconciliação dos bloqueadores anteriores;
4. controle resumido de cobertura e do challenge; e
5. até cinco restrições materiais não bloqueantes indispensáveis ao handoff.

Não reproduza requisitos, inventário de fontes, raciocínio exploratório,
desenho provável da implementação, recomendações de correção ou próximos
passos. Experimento aparece somente dentro de um bloqueador de evidência prévia
indispensável; validação posterior não é enumerada. Evidência usa referência
direta no formato `arquivo:linha` sempre que a fonte permitir.

O relatório possui limite máximo de **800 palavras**. Se a sustentação não
couber, reduza repetição e detalhes investigativos; não omita bloqueador,
disposição anterior ou restrição indispensável para cumprir o limite.

Para pré-requisito arquitetural, os quatro campos do bloqueador declaram a
capacidade ausente, os consumidores materiais, o impacto com a funcionalidade
desabilitada e por que a correção não é local. Não acrescente seção narrativa.

O resultado informa o Arquiteto. `Ready` encerra o estágio de análise para a
versão confrontada e a torna elegível a uma ordem explícita de implementação;
não autoriza o Analista a iniciar implementação, concluir ou integrar.

Cada execução formal cria um relatório novo. Use UTC e o formato
`YYYY-MM-DDTHHMMSSZ-<revisão>-<id-da-execução>-implementability-analysis.md`.
O identificador da execução é o run ID da automação ou outro identificador
único da atuação. Colisão de nome interrompe a escrita.

Relatório existente é imutável: não substitua, edite nem apague. Correção ou
reanálise cria outro arquivo e referencia o anterior. No delta Git, o relatório
da atuação deve aparecer como adicionado (`A`), nunca modificado (`M`). Exceção
exige ordem específica do Arquiteto sobre o arquivo existente.

Análise formal só conclui o estágio quando a ordem autoriza escrita no diretório
separado em `docs/reports/` e o novo relatório é persistido nesse destino. A
ordem não precisa antecipar o nome derivado da execução. Parecer somente em chat
ou ordem estritamente sem escrita é consultivo e não estabelece `Ready` formal.

## Repository Engineering Contract

Registre contrato, revisão, regras e alcance confrontados na análise. Lacuna de
regra normativa aplicável impede afirmar solução conforme.
