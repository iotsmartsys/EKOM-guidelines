# ADR-0019 — Precedentes de interface

**Estado:** Aceita por ordem de engenharia do Arquiteto

**Modelo:** EKOM 6.1

## Contexto

A ordem do Arquiteto registra que a descrição textual, a mera indicação de
protótipo e a comparação isolada de estilos permitiram resultados
perceptivamente divergentes. A reutilização de composições, a conversão direta
de referências executáveis e o uso de uma implementação homologada reduziram
a variação observada. O
[experimento de interfaces orientadas por protótipos](../experiments/PROTOTYPE-DRIVEN-UI-ENGINEERING.md)
registra evidências qualitativas complementares e seus limites.

## Decisão

Adotar a investigação obrigatória de autoridades e precedentes quando a
atividade afetar interfaces gráficas. A decisão formaliza a continuidade da
experiência e a preferência por reutilização dentro da autoridade e do
recorte vigentes. O [Método, §3.1.1](../EKOM-METHOD.md#311-precedentes-de-interface)
estabelece o alcance e os perfis existentes orientam a execução.

## Consequências

A evolução de 6.0 para 6.1 é minor segundo a
[Governança](../GOVERNANCE.md#5-versionamento). Os quatro estágios, suas
passagens e as autoridades vigentes preservam a compatibilidade. Cada
adotante migra deliberadamente sua referência e seus artefatos locais. A
formalização acompanha o impacto e cabe nos registros existentes.

A hipótese de extensão a backend, APIs, persistência e outras disciplinas
segue experimental. A sequência de prototipação, isolamento e homologação
intermediária continua experimental como prática geral. A eficácia em novos
produtos e a magnitude da redução de retrabalho dependem de evidência futura.
