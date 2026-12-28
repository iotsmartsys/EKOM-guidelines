# Prototype-Driven UI Engineering — Engenharia de Interfaces Orientada por Protótipos

**Estado** — em validação · **Registro inicial** — 26/12/2026

**Natureza** — experimental, de caráter informativo e sem efeito normativo

A [ADR-0019](../adr/ADR-0019-INTERFACE-PRECEDENTS.md) registra a adoção da
diretriz geral de precedentes de interface na EKOM 6.1. A sequência e as
hipóteses específicas deste experimento mantêm seu caráter informativo.

## Hipótese

No aplicativo iOS do IoTSmartSys, a prototipação interativa serviu para
consolidar propostas de interface antes da implementação. A hipótese é que
aprovar o protótipo com o Arquiteto e incorporar suas referências à
especificação pode aumentar a aderência à intenção visual e comportamental,
reduzir ambiguidades na comunicação com agentes de engenharia, diminuir
decisões de apresentação sem autorização e reduzir retrabalho. O recorte
isolado também pode permitir que o Arquiteto valide a experiência antes da
integração funcional. Os dois casos iniciais oferecem observações qualitativas.
A magnitude desses efeitos e sua atribuição à abordagem permanecem em aberto.

## Sequência experimental

1. O Arquiteto e a IA exploram alternativas e iteram sobre um protótipo
   interativo.
2. O Arquiteto consolida e aprova a proposta visual.
3. A especificação incorpora as referências visuais, os comportamentos
   esperados e os contratos de dados que sustentam a experiência.
4. A análise de implementabilidade segue a EKOM e examina as referências
   no contexto das restrições e do escopo da especificação.
5. A interface é implementada de forma isolada na tecnologia de destino
   com dados mockados para percorrer os estados previstos.
6. O Arquiteto homologa a apresentação e o comportamento do recorte.
7. A integração funcional conecta a interface aos dados e serviços reais,
   preservando a experiência homologada.

O protótipo orienta a apresentação e o comportamento. Arquitetura,
organização de código e tecnologia seguem as decisões aplicáveis ao projeto.
Em caso de divergência ou limitação do protótipo, prevalecem as decisões
normativas da especificação.

A sequência pode ser adotada voluntariamente com as ferramentas e tecnologias
do projeto. Aplicam-se os fluxos, papéis, responsabilidades, critérios de
revisão e as regras do contrato de engenharia aprovado. Qualquer incorporação normativa
depende de avaliação posterior e decisão expressa do Arquiteto.

## Experimento 01 — Dashboard iOS

- **Evidência versionada.** A especificação `IOS-DASHBOARD-001` e a
  implementação incremental por agentes de engenharia estão representadas na
  baseline `7e59b6d86c3b39ede7eec88a7816a52536e10931`, presente no histórico
  de `main`. O relatório do incremento documenta a evolução dos separadores
  configuráveis. [Especificação][dashboard-spec] · [Baseline][dashboard-commit] ·
  [Relato do incremento][dashboard-report]
- **Avaliação do Arquiteto.** Segundo a ordem de engenharia, a prototipação
  interativa orientou a consolidação da experiência visual e o resultado
  qualitativo foi satisfatório.
- **Limite da evidência.** A ordem registra o uso do protótipo sem identificar
  um artefato versionado para confronto visual. O roteiro de homologação
  disponível na baseline descreve cenários e registra a situação inicial como
  pendente. Os resultados integrados desses cenários ficam sem confirmação
  neste registro. [Roteiro de homologação][dashboard-validation]

## Experimento 02 — Device Settings iOS

- **Evidência versionada.** A revisão 0.2 de
  `AIOTSMARTHOME-DEVICE-PROVISIONING-SETTINGS-001`, na baseline documental
  `a88522d`, incorpora referências visuais, um protótipo HTML navegável e
  contratos JSON. A branch `docs/ios-device-provisioning-settings` contém a
  implementação visual `997970c`, com uma interface SwiftUI isolada e dados
  mockados. [Especificação 0.2][settings-spec] · [Protótipo HTML][settings-prototype] ·
  [Referências e contratos JSON][settings-references] · [Implementação][settings-commit]
- **Verificação reportada pelo Implementador.** O build canônico do app para
  iOS Simulator terminou com `BUILD SUCCEEDED` e código de saída 0. O
  relatório descreve um confronto visual estático e os caminhos disponíveis
  para inspeção interativa. [Relatório de implementação][settings-report]
- **Avaliação do Arquiteto.** Segundo a ordem de engenharia, a interface ficou
  conforme o protótipo, com aderência visual considerada muito boa.
- **Pendências.** A homologação comportamental e a integração funcional
  permanecem pendentes. A avaliação visual cobre a experiência com mocks.

## Observação em aplicações futuras

- Aderência visual da primeira implementação à proposta aprovada.
- Quantidade e natureza das rodadas de correção.
- Ambiguidades identificadas durante a implementação e seus efeitos.
- Decisões de apresentação tomadas pelo agente sem autorização.
- Preservação da experiência homologada ao integrar dados e serviços reais.
- Esforço total de engenharia, incluindo prototipação, especificação,
  implementação, homologação e integração.
- Limitações e situações em que os resultados esperados deixam de ocorrer,
  incluindo comportamentos que o protótipo ou os mocks representam mal.

Os casos iniciais sustentam observações qualitativas sobre a apresentação.
Ainda faltam comparações de esforço e retrabalho, assim como evidências
sobre a preservação da experiência após a integração de Device Settings.
Os pontos acima orientam observações futuras em caráter facultativo.
Metas quantitativas, coleta obrigatória e critérios de conformidade ficam
fora do escopo desta validação.

[dashboard-spec]: https://github.com/marceloc312/iotsmarthome/blob/7e59b6d86c3b39ede7eec88a7816a52536e10931/docs/specs/IOS-DASHBOARD-001.md
[dashboard-commit]: https://github.com/marceloc312/iotsmarthome/commit/7e59b6d86c3b39ede7eec88a7816a52536e10931
[dashboard-report]: https://github.com/marceloc312/iotsmarthome/blob/7e59b6d86c3b39ede7eec88a7816a52536e10931/docs/reports/IOS-DASHBOARD/2026-12-24T040941Z-experimento-separadores-configuraveis.md
[dashboard-validation]: https://github.com/marceloc312/iotsmarthome/blob/7e59b6d86c3b39ede7eec88a7816a52536e10931/docs/reports/IOS-DASHBOARD/IOS-DASHBOARD-001-0.2-homologacao.md
[settings-spec]: https://github.com/marceloc312/iotsmarthome/blob/a88522d37962fe92f7a07a91fd483cb6a28d8ee0/docs/specs/AIOTSMARTHOME-DEVICE-PROVISIONING-SETTINGS-001.md
[settings-prototype]: https://github.com/marceloc312/iotsmarthome/blob/a88522d37962fe92f7a07a91fd483cb6a28d8ee0/docs/specs/device-settings-reference/prototipo.html
[settings-references]: https://github.com/marceloc312/iotsmarthome/tree/a88522d37962fe92f7a07a91fd483cb6a28d8ee0/docs/specs/device-settings-reference
[settings-commit]: https://github.com/marceloc312/iotsmarthome/commit/997970c810c582d717d16dab00d90a335104586d
[settings-report]: https://github.com/marceloc312/iotsmarthome/blob/997970c810c582d717d16dab00d90a335104586d/docs/reports/DEVICE-PROVISIONING-SETTINGS/2026-12-27T001025Z-0.2-0ebb7dcf-dfdc-498b-917e-c9a16de5c241-implementation.md
