using System.Threading.Channels;
using Microsoft.Data.Sqlite;

if (args is not [var cenario])
{
    Console.Error.WriteLine("Informe um cenário listado na documentação do exemplo.");
    return 64;
}

var cenarioHttp = cenario is "normal" or "validacao" or "regra" or "ausente" or "falha-consulta" or "propagacao";
var cenarioEvento = cenario is "duplicada" or "sem-destinatarios" or "sem-alternativas" or "evento-falha-tratado";
if (!cenarioHttp && !cenarioEvento)
{
    Console.Error.WriteLine("Cenário desconhecido. Consulte a documentação do exemplo.");
    return 64;
}

const string CodigoEntrega = "entrega-ficticia-01";
const string CodigoEvento = "evento-ficticio-01";
const string Conexao = "Data Source=entregas-fixture;Mode=Memory;Cache=Shared;Pooling=False";

using var banco = new SqliteConnection(Conexao);
banco.Open();
using var preparar = banco.CreateCommand();
preparar.CommandText = """
    CREATE TABLE entregas (codigo TEXT PRIMARY KEY, estado TEXT NOT NULL, reprogramada INTEGER NOT NULL);
    CREATE TABLE eventos_processados (codigo TEXT PRIMARY KEY, desfecho TEXT NOT NULL);
    CREATE TABLE destinatarios (entrega TEXT NOT NULL, grupo TEXT NOT NULL, elegivel INTEGER NOT NULL);
    INSERT INTO entregas VALUES ($entrega, $estado, 0);
    INSERT INTO destinatarios VALUES ($entrega, 'Principal', $principal);
    INSERT INTO destinatarios VALUES ($entrega, 'Alternativo', $alternativo);
    """;
preparar.Parameters.AddWithValue("$entrega", CodigoEntrega);
preparar.Parameters.AddWithValue("$estado", cenarioEvento ? "Falhou" : cenario == "regra" ? "Bloqueada" : "Pendente");
preparar.Parameters.AddWithValue("$principal", cenario is "duplicada" or "evento-falha-tratado");
preparar.Parameters.AddWithValue("$alternativo", cenario == "sem-destinatarios");
preparar.ExecuteNonQuery();
preparar.Parameters.Clear();

switch (cenario)
{
    case "ausente":
        preparar.CommandText = "DELETE FROM entregas;";
        preparar.ExecuteNonQuery();
        break;
    case "falha-consulta":
        preparar.CommandText = "ALTER TABLE entregas RENAME COLUMN estado TO situacao;";
        preparar.ExecuteNonQuery();
        break;
    case "propagacao":
        preparar.CommandText = """
            CREATE TRIGGER falha_de_atualizacao BEFORE UPDATE ON entregas
            BEGIN
                SELECT RAISE(ABORT, 'O gatilho interrompeu a reprogramação. Dado: MARCADOR_SINTETICO_NAO_EMITIR');
            END;
            """;
        preparar.ExecuteNonQuery();
        break;
    case "duplicada":
        preparar.CommandText = "INSERT INTO eventos_processados VALUES ($evento, 'RegistroAnterior');";
        preparar.Parameters.AddWithValue("$evento", CodigoEvento);
        preparar.ExecuteNonQuery();
        break;
}

var narrativa = new Narrativa(Console.Out);
var repositorio = new RepositorioDeEntregas(banco, narrativa);
var correlacao = Guid.NewGuid().ToString("N");

// Outra conexão observa somente o estado confirmado da base compartilhada.
using var verificacao = new SqliteConnection(Conexao);
verificacao.Open();
using var conferir = verificacao.CreateCommand();

if (cenarioHttp)
{
    var contexto = new ContextoOperacao(correlacao);
    var servico = new ServicoDeReprogramacao(repositorio, narrativa);
    var controller = new ControllerDeEntregas(servico, narrativa);
    var middleware = new MiddlewareDeExcecoes(narrativa);
    var resposta = middleware.Executar(contexto, () =>
        controller.Reprogramar(contexto, cenario == "validacao" ? null : CodigoEntrega));

    conferir.CommandText = "SELECT count(*) FROM entregas WHERE reprogramada = 1;";
    Console.Error.WriteLine($"HTTP={resposta} | reprogramações confirmadas={conferir.ExecuteScalar()}");
    return 0;
}

var fila = Channel.CreateUnbounded<AvisoDeFalha>();
var publicador = new PublicadorDeAvisos(fila.Writer, narrativa);
var consumidor = new ConsumidorDeFalhas(repositorio, publicador, narrativa);
var evento = new EventoEntregaFalhou(CodigoEvento, correlacao, CodigoEntrega, cenario != "sem-destinatarios");
var resultado = await consumidor.ConsumirAsync(evento, CancellationToken.None);

conferir.CommandText = """
    SELECT (SELECT desfecho FROM eventos_processados WHERE codigo = $evento),
           (SELECT estado FROM entregas WHERE codigo = $entrega);
    """;
conferir.Parameters.AddWithValue("$evento", CodigoEvento);
conferir.Parameters.AddWithValue("$entrega", CodigoEntrega);
using var estado = conferir.ExecuteReader();
estado.Read();

var avisos = 0;
while (fila.Reader.TryRead(out var aviso))
{
    avisos++;
    if (aviso.Correlacao != correlacao || aviso.EventoDeOrigem != CodigoEvento)
    {
        Console.Error.WriteLine("O aviso perdeu o vínculo com seu evento de origem.");
        return 1;
    }
}

Console.Error.WriteLine($"consumo={resultado} | registro={estado.GetString(0)} | entrega={estado.GetString(1)} | avisos na fila={avisos}");
return 0;
