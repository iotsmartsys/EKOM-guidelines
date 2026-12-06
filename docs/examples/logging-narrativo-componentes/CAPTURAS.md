# Capturas da referência de logging entre componentes

Cada bloco reproduz a saída de logging (`stdout`) de uma execução do exemplo
em Release com o SDK .NET 10.0.402. A conferência abaixo de cada bloco vem de
`stderr` e combina o resultado devolvido com o estado do SQLite ou da fila.
Os dados de entrada e os identificadores do laboratório são sintéticos. Os
horários estão em UTC. [Cenários, código e execução](README.md).

## Execução normal

```text
2026-12-06T02:35:06.0257110+00:00 [Informação] ControllerDeEntregas correlação=5f51cbabf9cf4577bbdfe96d50b93055 | Recebeu uma solicitação de reprogramação da entrega.
2026-12-06T02:35:06.0280360+00:00 [Informação] RepositorioDeEntregas correlação=5f51cbabf9cf4577bbdfe96d50b93055 | Consultando o estado da entrega no SQLite.
2026-12-06T02:35:06.0298800+00:00 [Informação] ServicoDeReprogramacao correlação=5f51cbabf9cf4577bbdfe96d50b93055 | A entrega está pendente e pode ser reprogramada. Encaminhou a alteração para persistência.
2026-12-06T02:35:06.0300370+00:00 [Informação] RepositorioDeEntregas correlação=5f51cbabf9cf4577bbdfe96d50b93055 | Gravando a reprogramação com a condição de entrega pendente.
2026-12-06T02:35:06.0300730+00:00 [Informação] RepositorioDeEntregas correlação=5f51cbabf9cf4577bbdfe96d50b93055 | O SQLite confirmou a atualização de uma entrega na conclusão do comando em autocommit.
2026-12-06T02:35:06.0301690+00:00 [Informação] ControllerDeEntregas correlação=5f51cbabf9cf4577bbdfe96d50b93055 | Encerrou a solicitação com resposta HTTP 204.
```

Conferência da execução para `normal`.

```text
HTTP=204 | reprogramações confirmadas=1
```

## Validação recusada

```text
2026-12-06T02:35:06.0989740+00:00 [Informação] ControllerDeEntregas correlação=6a25455eb44d4776911e92a8999300fa | Recebeu uma solicitação de reprogramação da entrega.
2026-12-06T02:35:06.0994820+00:00 [Informação] ControllerDeEntregas correlação=6a25455eb44d4776911e92a8999300fa | A validação identificou que falta o código da entrega. A solicitação foi recusada antes da consulta. Resposta HTTP 400.
```

Conferência da execução para `validacao`.

```text
HTTP=400 | reprogramações confirmadas=0
```

## Operação impedida por regra de negócio

```text
2026-12-06T02:35:06.1787330+00:00 [Informação] ControllerDeEntregas correlação=bbee436eb8164735ac8c7a5b43322133 | Recebeu uma solicitação de reprogramação da entrega.
2026-12-06T02:35:06.1796440+00:00 [Informação] RepositorioDeEntregas correlação=bbee436eb8164735ac8c7a5b43322133 | Consultando o estado da entrega no SQLite.
2026-12-06T02:35:06.1812370+00:00 [Informação] ServicoDeReprogramacao correlação=bbee436eb8164735ac8c7a5b43322133 | A entrega está bloqueada. A regra permite reprogramar somente entregas pendentes. A escrita foi dispensada.
2026-12-06T02:35:06.1813390+00:00 [Informação] ControllerDeEntregas correlação=bbee436eb8164735ac8c7a5b43322133 | Encerrou a solicitação com resposta HTTP 409.
```

Conferência da execução para `regra`.

```text
HTTP=409 | reprogramações confirmadas=0
```

## Recurso não encontrado

```text
2026-12-06T02:35:06.2596790+00:00 [Informação] ControllerDeEntregas correlação=c3e086376e4044f5bba9a37eb84a4100 | Recebeu uma solicitação de reprogramação da entrega.
2026-12-06T02:35:06.2605830+00:00 [Informação] RepositorioDeEntregas correlação=c3e086376e4044f5bba9a37eb84a4100 | Consultando o estado da entrega no SQLite.
2026-12-06T02:35:06.2616510+00:00 [Informação] ServicoDeReprogramacao correlação=c3e086376e4044f5bba9a37eb84a4100 | A consulta não encontrou a entrega solicitada. A reprogramação foi encerrada antes da escrita.
2026-12-06T02:35:06.2617850+00:00 [Informação] ControllerDeEntregas correlação=c3e086376e4044f5bba9a37eb84a4100 | Encerrou a solicitação com resposta HTTP 404.
```

Conferência da execução para `ausente`.

```text
HTTP=404 | reprogramações confirmadas=0
```

## Falha durante a consulta

```text
2026-12-06T02:35:06.3399140+00:00 [Informação] ControllerDeEntregas correlação=7cdaec5390c749ff9ceb673b57dd57fc | Recebeu uma solicitação de reprogramação da entrega.
2026-12-06T02:35:06.3418760+00:00 [Informação] RepositorioDeEntregas correlação=7cdaec5390c749ff9ceb673b57dd57fc | Consultando o estado da entrega no SQLite.
2026-12-06T02:35:06.3571520+00:00 [Erro] MiddlewareDeExcecoes correlação=7cdaec5390c749ff9ceb673b57dd57fc | Falhou ao consultar o estado da entrega. A escrita não foi iniciada. O middleware recebeu a exceção propagada e encerrou a solicitação com resposta HTTP 503.
Código do catálogo: ENT-DB-001
SQL: SELECT estado FROM entregas WHERE codigo = $codigo;
Exceção: FalhaNoRepositorio
Pilha da exceção:
  em RepositorioDeEntregas.ConsultarEstado
  em ServicoDeReprogramacao.Reprogramar
  em ControllerDeEntregas.Reprogramar
  em Program+<>c__DisplayClass0_0.<<Main>$>b__0
  em MiddlewareDeExcecoes.Executar
Exceção interna: Microsoft.Data.Sqlite.SqliteException
Códigos nativos (primário/estendido): 1/1
Mensagem nativa: SQLite Error 1: 'no such column: estado'.
Pilha da exceção interna:
  em Microsoft.Data.Sqlite.SqliteException.ThrowExceptionForRC
  em Microsoft.Data.Sqlite.SqliteCommand+<PrepareAndEnumerateStatements>d__64.MoveNext
  em Microsoft.Data.Sqlite.SqliteCommand+<GetStatements>d__54.MoveNext
  em Microsoft.Data.Sqlite.SqliteDataReader.NextResult
  em Microsoft.Data.Sqlite.SqliteCommand.ExecuteReader
  em Microsoft.Data.Sqlite.SqliteCommand.ExecuteReader
  em Microsoft.Data.Sqlite.SqliteCommand.ExecuteScalar
  em RepositorioDeEntregas.ConsultarEstado
```

Conferência da execução para `falha-consulta`.

```text
HTTP=503 | reprogramações confirmadas=0
```

## Falha de persistência com exceção propagada

```text
2026-12-06T02:35:06.4490420+00:00 [Informação] ControllerDeEntregas correlação=60fa33e2ffda4e949a0123de970f8383 | Recebeu uma solicitação de reprogramação da entrega.
2026-12-06T02:35:06.4500510+00:00 [Informação] RepositorioDeEntregas correlação=60fa33e2ffda4e949a0123de970f8383 | Consultando o estado da entrega no SQLite.
2026-12-06T02:35:06.4517810+00:00 [Informação] ServicoDeReprogramacao correlação=60fa33e2ffda4e949a0123de970f8383 | A entrega está pendente e pode ser reprogramada. Encaminhou a alteração para persistência.
2026-12-06T02:35:06.4519120+00:00 [Informação] RepositorioDeEntregas correlação=60fa33e2ffda4e949a0123de970f8383 | Gravando a reprogramação com a condição de entrega pendente.
2026-12-06T02:35:06.4703800+00:00 [Erro] MiddlewareDeExcecoes correlação=60fa33e2ffda4e949a0123de970f8383 | Falhou ao gravar a reprogramação. A atualização não foi confirmada. O middleware recebeu a exceção propagada e encerrou a solicitação com resposta HTTP 503.
Código do catálogo: ENT-DB-002
SQL: UPDATE entregas SET reprogramada = 1 WHERE codigo = $codigo AND estado = 'Pendente';
Exceção: FalhaNoRepositorio
Pilha da exceção:
  em RepositorioDeEntregas.Reprogramar
  em ServicoDeReprogramacao.Reprogramar
  em ControllerDeEntregas.Reprogramar
  em Program+<>c__DisplayClass0_0.<<Main>$>b__0
  em MiddlewareDeExcecoes.Executar
Exceção interna: Microsoft.Data.Sqlite.SqliteException
Códigos nativos (primário/estendido): 19/1811
Mensagem nativa: SQLite Error 19: 'O gatilho interrompeu a reprogramação. [valor omitido]'.
Pilha da exceção interna:
  em Microsoft.Data.Sqlite.SqliteException.ThrowExceptionForRC
  em Microsoft.Data.Sqlite.SqliteDataReader.NextResult
  em Microsoft.Data.Sqlite.SqliteCommand.ExecuteReader
  em Microsoft.Data.Sqlite.SqliteCommand.ExecuteReader
  em Microsoft.Data.Sqlite.SqliteCommand.ExecuteNonQuery
  em RepositorioDeEntregas.Reprogramar
```

Conferência da execução para `propagacao`.

```text
HTTP=503 | reprogramações confirmadas=0
```

## Mensagem já processada

```text
2026-12-06T02:35:06.5666160+00:00 [Informação] ConsumidorDeFalhas correlação=d1311c080c9747ed8fecfcbd5f7f0fe4 evento=evento-ficticio-01 | Recebeu o evento de falha de entrega. Consultando se o evento já foi processado.
2026-12-06T02:35:06.5682090+00:00 [Informação] ConsumidorDeFalhas correlação=d1311c080c9747ed8fecfcbd5f7f0fe4 evento=evento-ficticio-01 | O evento tem processamento concluído no repositório. A reentrega foi descartada antes de buscar destinatários ou publicar avisos.
```

Conferência da execução para `duplicada`.

```text
consumo=JaProcessado | registro=RegistroAnterior | entrega=Falhou | avisos na fila=0
```

## Evento sem destinatários elegíveis

```text
2026-12-06T02:35:06.7077840+00:00 [Informação] ConsumidorDeFalhas correlação=766a5fdaf1514452b5a7de43d403a7d8 evento=evento-ficticio-01 | Recebeu o evento de falha de entrega. Consultando se o evento já foi processado.
2026-12-06T02:35:06.7089770+00:00 [Informação] ConsumidorDeFalhas correlação=766a5fdaf1514452b5a7de43d403a7d8 evento=evento-ficticio-01 | Buscando destinatários elegíveis no grupo principal.
2026-12-06T02:35:06.7106490+00:00 [Informação] ConsumidorDeFalhas correlação=766a5fdaf1514452b5a7de43d403a7d8 evento=evento-ficticio-01 | Nenhum destinatário principal está elegível. A regra do evento impede consultar alternativas. A publicação foi dispensada.
2026-12-06T02:35:06.7108220+00:00 [Informação] ConsumidorDeFalhas correlação=766a5fdaf1514452b5a7de43d403a7d8 evento=evento-ficticio-01 | O repositório confirmou o encerramento do processamento do evento sem publicação.
```

Conferência da execução para `sem-destinatarios`.

```text
consumo=SemDestinatarios | registro=SemDestinatarios | entrega=Falhou | avisos na fila=0
```

## Busca por alternativas sem resultado

```text
2026-12-06T02:35:06.8050800+00:00 [Informação] ConsumidorDeFalhas correlação=02bd59206ab24117833e478e310b2890 evento=evento-ficticio-01 | Recebeu o evento de falha de entrega. Consultando se o evento já foi processado.
2026-12-06T02:35:06.8068590+00:00 [Informação] ConsumidorDeFalhas correlação=02bd59206ab24117833e478e310b2890 evento=evento-ficticio-01 | Buscando destinatários elegíveis no grupo principal.
2026-12-06T02:35:06.8078930+00:00 [Informação] ConsumidorDeFalhas correlação=02bd59206ab24117833e478e310b2890 evento=evento-ficticio-01 | Nenhum destinatário principal está elegível. A regra permite buscar no grupo alternativo e a consulta foi iniciada.
2026-12-06T02:35:06.8079180+00:00 [Informação] ConsumidorDeFalhas correlação=02bd59206ab24117833e478e310b2890 evento=evento-ficticio-01 | A consulta ao grupo alternativo também retornou zero elegíveis. A busca foi encerrada sem publicar um aviso.
2026-12-06T02:35:06.8080210+00:00 [Informação] ConsumidorDeFalhas correlação=02bd59206ab24117833e478e310b2890 evento=evento-ficticio-01 | O repositório confirmou o encerramento do processamento do evento sem publicação.
```

Conferência da execução para `sem-alternativas`.

```text
consumo=AlternativasEsgotadas | registro=AlternativasEsgotadas | entrega=Falhou | avisos na fila=0
```

## Processamento bem-sucedido de uma falha de negócio

```text
2026-12-06T02:35:06.8783460+00:00 [Informação] ConsumidorDeFalhas correlação=cb77dc990b494c56b6b8a7f606f5e1fd evento=evento-ficticio-01 | Recebeu o evento de falha de entrega. Consultando se o evento já foi processado.
2026-12-06T02:35:06.8803990+00:00 [Informação] ConsumidorDeFalhas correlação=cb77dc990b494c56b6b8a7f606f5e1fd evento=evento-ficticio-01 | Buscando destinatários elegíveis no grupo principal.
2026-12-06T02:35:06.8819220+00:00 [Informação] ConsumidorDeFalhas correlação=cb77dc990b494c56b6b8a7f606f5e1fd evento=evento-ficticio-01 | Encontrou destinatários elegíveis para o aviso da falha de entrega (total 1).
2026-12-06T02:35:06.8825730+00:00 [Informação] PublicadorDeAvisos correlação=cb77dc990b494c56b6b8a7f606f5e1fd evento=evento-ficticio-01 | Enviando o aviso 23b94a0224c4496aadbfd5f53defdb73 para a fila local.
2026-12-06T02:35:06.8827380+00:00 [Informação] PublicadorDeAvisos correlação=cb77dc990b494c56b6b8a7f606f5e1fd evento=evento-ficticio-01 | A fila local confirmou a aceitação do aviso 23b94a0224c4496aadbfd5f53defdb73.
2026-12-06T02:35:06.8831050+00:00 [Informação] ConsumidorDeFalhas correlação=cb77dc990b494c56b6b8a7f606f5e1fd evento=evento-ficticio-01 | O repositório confirmou o processamento técnico do evento. O aviso foi enfileirado e a entrega segue com registro de falha.
```

Conferência da execução para `evento-falha-tratado`.

```text
consumo=AvisoEnfileirado | registro=AvisoEnfileirado | entrega=Falhou | avisos na fila=1
```
