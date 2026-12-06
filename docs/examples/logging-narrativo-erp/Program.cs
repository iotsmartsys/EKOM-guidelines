using System.Diagnostics;
using Microsoft.Data.Sqlite;

if (args is not ["sucesso" or "recusa" or "falha"])
{
    Console.Error.WriteLine("Informe um cenário (sucesso, recusa ou falha).");
    return 64;
}

using var banco = new SqliteConnection("Data Source=:memory:");
banco.Open();
using var preparar = banco.CreateCommand();
preparar.CommandText = """
    CREATE TABLE integracoes (ativa INTEGER NOT NULL);
    CREATE TABLE reservas_erp (referencia TEXT PRIMARY KEY);
    CREATE TABLE solicitacoes_erp (referencia TEXT PRIMARY KEY);
    INSERT INTO integracoes VALUES ($ativa);
    """;
preparar.Parameters.AddWithValue("$ativa", args[0] != "recusa");
preparar.ExecuteNonQuery();

if (args[0] == "falha")
{
    // O gatilho sintético insere um valor vedado no texto original do provedor.
    preparar.CommandText = """
        CREATE TRIGGER falha_de_gravacao BEFORE INSERT ON solicitacoes_erp
        BEGIN
            SELECT RAISE(ABORT, 'A referência externa foi rejeitada pelo gatilho da integração. Valor: MARCADOR_SINTETICO_NAO_PUBLICAR');
        END;
        """;
    preparar.Parameters.Clear();
    preparar.ExecuteNonQuery();
}

var implementacao = new IntegracaoErp(banco, Console.Out);
var resultado = implementacao.CriarSolicitacao("pedido-sintetico-001");
if (resultado == Resultado.EstadoIndeterminado)
{
    Console.Error.WriteLine($"Resultado={resultado} | Estado persistido não confirmado");
    return (int)resultado;
}

// Observação independente dos registros emitidos pelo produtor.
using var verificar = banco.CreateCommand();
verificar.CommandText = """
    SELECT (SELECT count(*) FROM reservas_erp), (SELECT count(*) FROM solicitacoes_erp);
    """;
using var estado = verificar.ExecuteReader();
estado.Read();
Console.Error.WriteLine($"Resultado={resultado} | Reservas={estado.GetInt64(0)} | Solicitações={estado.GetInt64(1)}");
return (int)resultado;

internal enum Resultado
{
    Salva = 0,
    Falha = 1,
    Recusada = 2,
    EstadoIndeterminado = 3
}

internal sealed class IntegracaoErp(SqliteConnection banco, TextWriter logging)
{
    private const string SqlReserva = "INSERT INTO reservas_erp (referencia) VALUES ($referencia);";
    private const string SqlSolicitacao = "INSERT INTO solicitacoes_erp (referencia) VALUES ($referencia);";
    private const string CodigoRejeicaoNaEscrita = "ERP-DB-001";
    private const int SqliteConstraintTrigger = 1811;
    private const string PrefixoSeguroDoErro =
        "SQLite Error 19: 'A referência externa foi rejeitada pelo gatilho da integração.";

    public Resultado CriarSolicitacao(string referencia)
    {
        var operacao = Guid.NewGuid().ToString("N");
        Registrar(operacao, "Recepção", "Solicitação de integração com ERP recebida.");
        Registrar(operacao, "Duplicidade", "Consultando solicitações correspondentes no banco de dados.");

        using var consulta = banco.CreateCommand();
        consulta.CommandText = "SELECT 1 FROM solicitacoes_erp WHERE referencia = $referencia;";
        consulta.Parameters.AddWithValue("$referencia", referencia);
        if (consulta.ExecuteScalar() is not null)
        {
            Registrar(operacao, "Duplicidade", "Já existe uma solicitação correspondente. A nova solicitação foi recusada.");
            return Resultado.Recusada;
        }
        Registrar(operacao, "Duplicidade", "Nenhuma solicitação correspondente foi encontrada.");

        Registrar(operacao, "Elegibilidade", "Buscando a integração com ERP no banco de dados.");
        consulta.Parameters.Clear();
        consulta.CommandText = "SELECT ativa FROM integracoes;";
        var ativa = consulta.ExecuteScalar();
        if (ativa is not 1L)
        {
            var motivo = ativa is null ? "A integração não foi encontrada." : "A integração está inativa.";
            Registrar(operacao, "Elegibilidade", $"{motivo} A solicitação de integração foi recusada.");
            return Resultado.Recusada;
        }
        Registrar(operacao, "Elegibilidade", "Integração encontrada e ativa.");

        using var transacao = banco.CreateCommand();
        transacao.CommandText = "BEGIN;";
        transacao.ExecuteNonQuery();

        using var gravacao = banco.CreateCommand();
        gravacao.Parameters.AddWithValue("$referencia", referencia);

        var etapa = "Reserva";
        var sqlEmExecucao = SqlReserva;
        try
        {
            Registrar(operacao, etapa, "Criando uma reserva para a nova solicitação dentro da transação.");
            gravacao.CommandText = SqlReserva;
            gravacao.ExecuteNonQuery();

            etapa = "Gravação da solicitação";
            sqlEmExecucao = SqlSolicitacao;
            Registrar(operacao, etapa, "Reserva criada dentro da transação. Salvando a solicitação no banco de dados.");
            gravacao.CommandText = SqlSolicitacao;
            gravacao.ExecuteNonQuery();

            etapa = "Confirmação";
            sqlEmExecucao = "COMMIT;";
            Registrar(operacao, etapa, "Escrita executada. Solicitando a confirmação da transação.");
            transacao.CommandText = sqlEmExecucao;
            transacao.ExecuteNonQuery();
        }
        catch (SqliteException falha)
        {
            Registrar(operacao, etapa,
                $"O SQLite reportou uma falha na etapa indicada. A execução segue para o tratamento transacional.\n{Detalhes(falha, sqlEmExecucao)}",
                "Erro");
            Registrar(operacao, "Rollback", "Executando rollback da transação.");
            transacao.CommandText = "ROLLBACK;";
            try
            {
                transacao.ExecuteNonQuery();
            }
            catch (SqliteException erro)
            {
                Registrar(operacao, "Rollback",
                    $"O rollback terminou com erro. A operação foi encerrada e o estado da transação permanece indeterminado.\n{Detalhes(erro, transacao.CommandText)}",
                    "Erro");
                return Resultado.EstadoIndeterminado;
            }

            Registrar(operacao, "Resultado", "Rollback confirmado pelo SQLite. A operação falhou e a solicitação não foi salva.");
            return Resultado.Falha;
        }

        Registrar(operacao, "Resultado", "Transação confirmada pelo SQLite. Solicitação salva com sucesso.");
        return Resultado.Salva;
    }

    private static string Detalhes(SqliteException erro, string sql)
    {
        var detalhes = new List<string>
        {
            $"Exceção: {erro.GetType().FullName}",
            $"Códigos SQLite: {erro.SqliteErrorCode} (primário), {erro.SqliteExtendedErrorCode} (estendido)"
        };

        // Emita apenas o prefixo original conhecido. O restante pode conter dados da entrada.
        if (sql == SqlSolicitacao && erro.SqliteExtendedErrorCode == SqliteConstraintTrigger &&
            erro.Message.StartsWith(PrefixoSeguroDoErro, StringComparison.Ordinal))
        {
            detalhes.Add($"Código do catálogo: {CodigoRejeicaoNaEscrita}");
            detalhes.Add($"Mensagem original sanitizada: {PrefixoSeguroDoErro} [valor omitido]'");
        }
        else
        {
            detalhes.Add("Mensagem original omitida: este exemplo não reconhece um trecho seguro.");
        }
        detalhes.Add($"SQL: {sql}");

        detalhes.Add("Stack trace sem caminhos locais:");
        foreach (var quadro in new StackTrace(erro, fNeedFileInfo: false).GetFrames())
        {
            var metodo = quadro.GetMethod();
            detalhes.Add($"  em {metodo?.DeclaringType?.FullName}.{metodo?.Name}");
        }
        return string.Join('\n', detalhes);
    }

    private void Registrar(string operacao, string etapa, string mensagem, string nivel = "Informação")
        => logging.WriteLine($"{DateTimeOffset.UtcNow:O} [{nivel}] {nameof(IntegracaoErp)} ({operacao}) [{etapa}] {mensagem}");
}
