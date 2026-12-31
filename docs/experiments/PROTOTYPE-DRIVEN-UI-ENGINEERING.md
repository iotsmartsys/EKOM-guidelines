# Prototype-Driven UI Engineering — Engenharia de Interfaces Orientada por Protótipos

**Estado** — encerrado sem promoção normativa em 31/12/2026 · **Registro inicial** — 26/12/2026

**Natureza** — experimental, de caráter informativo e sem efeito normativo

## Encerramento por decisão do Arquiteto — 31/12/2026

**Fonte da decisão:** ordem expressa do Arquiteto para encerramento do
experimento do processo de prototipação. Este registro formaliza a decisão
humana; não constitui aprovação autônoma do executor.

O experimento está encerrado. A sequência de prototipação, implementação
isolada, homologação e integração funcional não será incorporada como parte
da metodologia EKOM. A decisão não impede o uso facultativo de protótipos em
projetos ou situações específicas, sob as autoridades já aplicáveis.

### Fundamentação e conhecimento adquirido

O experimento contribuiu para a compreensão do comportamento dos modelos de
inteligência artificial, especialmente quanto à interpretação, aderência e
execução de instruções. Esse aprendizado é um resultado investigativo; não
demonstra eficácia metodológica generalizável nem invalida os resultados
positivos e as limitações registrados nos casos históricos.

O Arquiteto considerou não demonstradas condições suficientes de
governabilidade, reprodutibilidade, adotabilidade, verificabilidade,
proporcionalidade e valor metodológico mensurável. Permanecem indefinidos:

- limites e abrangência da prototipação;
- critérios objetivos de conclusão e conformidade;
- métodos de prototipação admissíveis;
- responsabilidade pela produção dos protótipos;
- participação das áreas de negócio;
- necessidade de profissionais especializados em UX;
- critérios de avaliação pelos gates de engenharia.

Resultados experimentais positivos, isoladamente, não justificam criar
obrigações metodológicas. Os critérios e as questões acima fundamentam esta
decisão específica: não instituem checklist, gate ou obrigação geral da EKOM.
Sua eventual formalização depende de deliberação própria.

### Alcance e preservação

O encerramento alcança exclusivamente o experimento do processo de
prototipação. A decisão de precedentes de interface da ADR-0019, preservada em
`docs/ekom-6.1-interface-precedents`, permanece separada para avaliação
independente; não é rejeitada, promovida ou alterada por este encerramento.
A [ADR-0019 na revisão histórica](https://github.com/iotsmartsys/EKM-guidelines/blob/b25140f1e99536482aa4bc55915b97be2185b100/docs/adr/ADR-0019-INTERFACE-PRECEDENTS.md)
identifica essa decisão sem incorporar a branch à versão oficial.

A EKOM 6.1 e a Logging and Diagnosability Standard v1.0 permanecem vigentes.
O experimento de relatórios evolutivos, as branches e os artefatos históricos
não são alterados. Não há nova obrigação normativa nem mudança dos papéis,
estágios, gates ou contratos de engenharia oficiais.

O impacto documental é classificado como **patch**, conforme a
[Governança, §5](../GOVERNANCE.md#5-versionamento): registro de encerramento e
esclarecimento de estado, sem mudança operacional da metodologia oficial.
Este registro não publica nova versão, release ou tag.

### Leitura do registro histórico

O estado anterior era **em validação**. Todas as seções a partir de
«Hipótese», inclusive evidências, conclusões, pendências e referências, são
preservadas como registro histórico anterior ao encerramento. Suas menções a
continuidade experimental, aplicações futuras ou possível incorporação
normativa descrevem aquele momento; não mantêm o experimento aberto nem
prevalecem sobre a decisão acima. O encerramento não equivale à homologação
das implementações participantes ou à resolução das pendências históricas.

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
