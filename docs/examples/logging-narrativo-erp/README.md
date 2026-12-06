# Logging narrativo em uma integração com ERP

**Classe da fonte:** Exemplo informativo da EKOM 5.1 Experimental r3

O exemplo usa C# e um SQLite descartável em memória para mostrar uma operação
desde o recebimento até seu resultado. O código registra os marcos que
explicam a execução. Cada execução recebe uma identificação opaca. Uma recusa
prevista é informativa. Na falha técnica, um único registro de nível erro
reúne a exceção, o código do catálogo e o contexto da escrita. Os registros
seguintes descrevem o tratamento e o resultado observado.
[Código-fonte](Program.cs) e [projeto .NET](LoggingNarrativoErp.csproj).

## Executar

Na raiz do repositório, use um SDK .NET 10. A primeira compilação restaura os
pacotes do projeto. Cada execução abre um banco novo e usa apenas dados
sintéticos. Os comandos abaixo colocam os artefatos e as capturas em um
diretório temporário.

```sh
exemplo_artefatos=$(mktemp -d)
dotnet build docs/examples/logging-narrativo-erp/LoggingNarrativoErp.csproj \
  -c Release --artifacts-path "$exemplo_artefatos"
exemplo_dll="$exemplo_artefatos/bin/LoggingNarrativoErp/release/LoggingNarrativoErp.dll"
dotnet "$exemplo_dll" sucesso > "$exemplo_artefatos/sucesso.log"
dotnet "$exemplo_dll" recusa  > "$exemplo_artefatos/recusa.log"
dotnet "$exemplo_dll" falha   > "$exemplo_artefatos/falha.log"
```

O programa emite os logs em `stdout` e consulta as contagens de reserva e
solicitação para a conferência em `stderr`. Os códigos de saída fazem parte do
exemplo.

| Cenário | Código de saída | Resultado da consulta de conferência |
|---|---:|---|
| Sucesso | 0 | Uma reserva e uma solicitação |
| Recusa de negócio | 2 | Nenhuma reserva ou solicitação |
| Falha técnica | 1 | Nenhuma reserva ou solicitação após o rollback |

## Catálogo de erros conhecidos

| Código | Condição e descrição | Impacto | Diagnóstico e ação corretiva |
|---|---|---|---|
| `ERP-DB-001` | Na gravação de `solicitacoes_erp`, o gatilho da integração rejeitou a referência externa. O produtor reconhece a combinação do comando, do código SQLite estendido `1811` e do trecho seguro da mensagem do gatilho. | A gravação falha e a execução segue para rollback. O estado final depende do resultado observado. | Confira a etapa, o código SQLite e a instrução parametrizada. Em uma integração real, investigue a regra do gatilho e a origem da referência em um ambiente autorizado antes de reenviar. |

## Escolhas do exemplo

- O gatilho de falha devolve texto diagnóstico com um valor sintético
  marcado como vedado. O produtor emite somente o trecho conhecido da mensagem
  original, o tipo, os códigos nativos e os quadros da pilha sem caminhos
  locais. A exceção exercitada não tem exceção interna. O parâmetro permanece
  visível na SQL, e seu valor fica fora do registro.
- A reserva é gravada dentro da transação antes da falha induzida no `INSERT`
  da solicitação. A confirmação do `ROLLBACK` vem do retorno do SQLite. A
  consulta de conferência verifica separadamente que a reserva foi revertida
  e que a solicitação ficou ausente.
- A seleção do trecho seguro conhece o gatilho e o provedor deste exemplo.
  O projeto concentra o tratamento demonstrado nas gravações e no desfecho
  da transação. Uma aplicação real aplica as guardas apropriadas às suas
  dependências, erros, concorrência e dados. A arquitetura, a biblioteca e
  a apresentação em console são escolhas didáticas da implementação.

## Capturas das três execuções

Saídas de logging obtidas em Release no SQLite em memória. Os horários são
UTC e os identificadores mudam a cada execução.

### Execução normal

```text
2026-12-06T02:10:12.3209140+00:00 [Informação] IntegracaoErp (f0b8e2821cd141dca26860d0dff5ff5e) [Recepção] Solicitação de integração com ERP recebida.
2026-12-06T02:10:12.3219300+00:00 [Informação] IntegracaoErp (f0b8e2821cd141dca26860d0dff5ff5e) [Duplicidade] Consultando solicitações correspondentes no banco de dados.
2026-12-06T02:10:12.3227950+00:00 [Informação] IntegracaoErp (f0b8e2821cd141dca26860d0dff5ff5e) [Duplicidade] Nenhuma solicitação correspondente foi encontrada.
2026-12-06T02:10:12.3227990+00:00 [Informação] IntegracaoErp (f0b8e2821cd141dca26860d0dff5ff5e) [Elegibilidade] Buscando a integração com ERP no banco de dados.
2026-12-06T02:10:12.3236280+00:00 [Informação] IntegracaoErp (f0b8e2821cd141dca26860d0dff5ff5e) [Elegibilidade] Integração encontrada e ativa.
2026-12-06T02:10:12.3236420+00:00 [Informação] IntegracaoErp (f0b8e2821cd141dca26860d0dff5ff5e) [Reserva] Criando uma reserva para a nova solicitação dentro da transação.
2026-12-06T02:10:12.3236620+00:00 [Informação] IntegracaoErp (f0b8e2821cd141dca26860d0dff5ff5e) [Gravação da solicitação] Reserva criada dentro da transação. Salvando a solicitação no banco de dados.
2026-12-06T02:10:12.3236780+00:00 [Informação] IntegracaoErp (f0b8e2821cd141dca26860d0dff5ff5e) [Confirmação] Escrita executada. Solicitando a confirmação da transação.
2026-12-06T02:10:12.3236840+00:00 [Informação] IntegracaoErp (f0b8e2821cd141dca26860d0dff5ff5e) [Resultado] Transação confirmada pelo SQLite. Solicitação salva com sucesso.
```

### Recusa de negócio

```text
2026-12-06T02:10:12.3810330+00:00 [Informação] IntegracaoErp (0095300a85384d15b12d107203eb4be6) [Recepção] Solicitação de integração com ERP recebida.
2026-12-06T02:10:12.3815020+00:00 [Informação] IntegracaoErp (0095300a85384d15b12d107203eb4be6) [Duplicidade] Consultando solicitações correspondentes no banco de dados.
2026-12-06T02:10:12.3821960+00:00 [Informação] IntegracaoErp (0095300a85384d15b12d107203eb4be6) [Duplicidade] Nenhuma solicitação correspondente foi encontrada.
2026-12-06T02:10:12.3822000+00:00 [Informação] IntegracaoErp (0095300a85384d15b12d107203eb4be6) [Elegibilidade] Buscando a integração com ERP no banco de dados.
2026-12-06T02:10:12.3828480+00:00 [Informação] IntegracaoErp (0095300a85384d15b12d107203eb4be6) [Elegibilidade] A integração está inativa. A solicitação de integração foi recusada.
```

### Falha técnica

```text
2026-12-06T02:10:12.4298310+00:00 [Informação] IntegracaoErp (2d5fd591f78440bbb1658af850f5bbea) [Recepção] Solicitação de integração com ERP recebida.
2026-12-06T02:10:12.4303240+00:00 [Informação] IntegracaoErp (2d5fd591f78440bbb1658af850f5bbea) [Duplicidade] Consultando solicitações correspondentes no banco de dados.
2026-12-06T02:10:12.4310450+00:00 [Informação] IntegracaoErp (2d5fd591f78440bbb1658af850f5bbea) [Duplicidade] Nenhuma solicitação correspondente foi encontrada.
2026-12-06T02:10:12.4310490+00:00 [Informação] IntegracaoErp (2d5fd591f78440bbb1658af850f5bbea) [Elegibilidade] Buscando a integração com ERP no banco de dados.
2026-12-06T02:10:12.4316400+00:00 [Informação] IntegracaoErp (2d5fd591f78440bbb1658af850f5bbea) [Elegibilidade] Integração encontrada e ativa.
2026-12-06T02:10:12.4316500+00:00 [Informação] IntegracaoErp (2d5fd591f78440bbb1658af850f5bbea) [Reserva] Criando uma reserva para a nova solicitação dentro da transação.
2026-12-06T02:10:12.4316620+00:00 [Informação] IntegracaoErp (2d5fd591f78440bbb1658af850f5bbea) [Gravação da solicitação] Reserva criada dentro da transação. Salvando a solicitação no banco de dados.
2026-12-06T02:10:12.4394010+00:00 [Erro] IntegracaoErp (2d5fd591f78440bbb1658af850f5bbea) [Gravação da solicitação] O SQLite reportou uma falha na etapa indicada. A execução segue para o tratamento transacional.
Exceção: Microsoft.Data.Sqlite.SqliteException
Códigos SQLite: 19 (primário), 1811 (estendido)
Código do catálogo: ERP-DB-001
Mensagem original sanitizada: SQLite Error 19: 'A referência externa foi rejeitada pelo gatilho da integração. [valor omitido]'
SQL: INSERT INTO solicitacoes_erp (referencia) VALUES ($referencia);
Stack trace sem caminhos locais:
  em Microsoft.Data.Sqlite.SqliteException.ThrowExceptionForRC
  em Microsoft.Data.Sqlite.SqliteDataReader.NextResult
  em Microsoft.Data.Sqlite.SqliteCommand.ExecuteReader
  em Microsoft.Data.Sqlite.SqliteCommand.ExecuteReader
  em Microsoft.Data.Sqlite.SqliteCommand.ExecuteNonQuery
  em IntegracaoErp.CriarSolicitacao
2026-12-06T02:10:12.4394490+00:00 [Informação] IntegracaoErp (2d5fd591f78440bbb1658af850f5bbea) [Rollback] Executando rollback da transação.
2026-12-06T02:10:12.4394710+00:00 [Informação] IntegracaoErp (2d5fd591f78440bbb1658af850f5bbea) [Resultado] Rollback confirmado pelo SQLite. A operação falhou e a solicitação não foi salva.
```
