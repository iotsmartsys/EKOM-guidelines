using Microsoft.Data.Sqlite;

internal sealed class FalhaNoRepositorio(
    string mensagem, string sql, SqliteException causa,
    string? codigoConhecido, string? mensagemNativaSegura) : Exception(mensagem, causa)
{
    public string Sql { get; } = sql;
    public SqliteException Causa { get; } = causa;
    public string? CodigoConhecido { get; } = codigoConhecido;
    public string? MensagemNativaSegura { get; } = mensagemNativaSegura;
}

internal sealed class RepositorioDeEntregas(SqliteConnection banco, Narrativa log)
{
    public string? ConsultarEstado(ContextoOperacao contexto, string codigo)
    {
        using var consulta = Preparar("SELECT estado FROM entregas WHERE codigo = $codigo;", codigo);
        log.Informar<RepositorioDeEntregas>(contexto, "Consultando o estado da entrega no SQLite.");
        try
        {
            return (string?)consulta.ExecuteScalar();
        }
        catch (SqliteException erro)
        {
            const string diagnostico = "SQLite Error 1: 'no such column: estado'.";
            // Só esta mensagem conhecida é copiada na íntegra.
            var conhecida = erro.SqliteErrorCode == 1 && erro.Message == diagnostico;
            throw new FalhaNoRepositorio("Falhou ao consultar o estado da entrega. A escrita não foi iniciada.",
                consulta.CommandText, erro, conhecida ? "ENT-DB-001" : null, conhecida ? diagnostico : null);
        }
    }

    public bool Reprogramar(ContextoOperacao contexto, string codigo)
    {
        using var atualizar = Preparar(
            "UPDATE entregas SET reprogramada = 1 WHERE codigo = $codigo AND estado = 'Pendente';", codigo);
        log.Informar<RepositorioDeEntregas>(contexto, "Gravando a reprogramação com a condição de entrega pendente.");
        try
        {
            var afetadas = atualizar.ExecuteNonQuery();
            if (afetadas == 1)
            {
                log.Informar<RepositorioDeEntregas>(contexto,
                    "O SQLite confirmou a atualização de uma entrega na conclusão do comando em autocommit.");
            }
            return afetadas == 1;
        }
        catch (SqliteException erro)
        {
            const string prefixo = "SQLite Error 19: 'O gatilho interrompeu a reprogramação.";
            var conhecida = erro.SqliteExtendedErrorCode == 1811 && erro.Message.StartsWith(prefixo, StringComparison.Ordinal);
            throw new FalhaNoRepositorio("Falhou ao gravar a reprogramação. A atualização não foi confirmada.",
                atualizar.CommandText, erro, conhecida ? "ENT-DB-002" : null,
                conhecida ? $"{prefixo} [valor omitido]'." : null);
        }
    }

    public bool EventoJaProcessado(string codigo)
    {
        using var consulta = Preparar("SELECT 1 FROM eventos_processados WHERE codigo = $codigo;", codigo);
        return consulta.ExecuteScalar() is not null;
    }

    public long ContarDestinatarios(string codigoEntrega, string grupo)
    {
        using var consulta = Preparar("""
            SELECT count(*) FROM destinatarios WHERE entrega = $codigo AND grupo = $grupo AND elegivel = 1;
            """, codigoEntrega);
        consulta.Parameters.AddWithValue("$grupo", grupo);
        return (long)consulta.ExecuteScalar()!;
    }

    public void MarcarEventoConcluido(string codigo, string desfecho)
    {
        using var inserir = Preparar("INSERT INTO eventos_processados VALUES ($codigo, $desfecho);", codigo);
        inserir.Parameters.AddWithValue("$desfecho", desfecho);
        inserir.ExecuteNonQuery();
    }

    private SqliteCommand Preparar(string sql, string codigo)
    {
        var comando = banco.CreateCommand();
        comando.CommandText = sql;
        comando.Parameters.AddWithValue("$codigo", codigo);
        return comando;
    }
}
