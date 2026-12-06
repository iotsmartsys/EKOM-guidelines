internal enum ResultadoReprogramacao { Reprogramada, Ausente, Bloqueada, EstadoAlterado }

internal sealed class ControllerDeEntregas(ServicoDeReprogramacao servico, Narrativa log)
{
    public int Reprogramar(ContextoOperacao contexto, string? codigo)
    {
        log.Informar<ControllerDeEntregas>(contexto, "Recebeu uma solicitação de reprogramação da entrega.");
        if (string.IsNullOrWhiteSpace(codigo))
        {
            log.Informar<ControllerDeEntregas>(contexto,
                "A validação identificou que falta o código da entrega. A solicitação foi recusada antes da consulta. Resposta HTTP 400.");
            return 400;
        }

        return servico.Reprogramar(contexto, codigo) switch
        {
            ResultadoReprogramacao.Reprogramada => Responder(contexto, 204),
            ResultadoReprogramacao.Ausente => Responder(contexto, 404),
            ResultadoReprogramacao.Bloqueada or ResultadoReprogramacao.EstadoAlterado => Responder(contexto, 409),
            _ => throw new InvalidOperationException("Resultado de reprogramação desconhecido.")
        };
    }

    private int Responder(ContextoOperacao contexto, int status)
    {
        log.Informar<ControllerDeEntregas>(contexto, $"Encerrou a solicitação com resposta HTTP {status}.");
        return status;
    }
}

internal sealed class ServicoDeReprogramacao(RepositorioDeEntregas repositorio, Narrativa log)
{
    public ResultadoReprogramacao Reprogramar(ContextoOperacao contexto, string codigo)
    {
        var estado = repositorio.ConsultarEstado(contexto, codigo);
        if (estado is null)
        {
            log.Informar<ServicoDeReprogramacao>(contexto,
                "A consulta não encontrou a entrega solicitada. A reprogramação foi encerrada antes da escrita.");
            return ResultadoReprogramacao.Ausente;
        }
        if (estado != "Pendente")
        {
            var motivo = estado == "Bloqueada" ? "A entrega está bloqueada." : "A entrega está fora do estado pendente.";
            log.Informar<ServicoDeReprogramacao>(contexto,
                $"{motivo} A regra permite reprogramar somente entregas pendentes. A escrita foi dispensada.");
            return ResultadoReprogramacao.Bloqueada;
        }

        log.Informar<ServicoDeReprogramacao>(contexto,
            "A entrega está pendente e pode ser reprogramada. Encaminhou a alteração para persistência.");
        if (!repositorio.Reprogramar(contexto, codigo))
        {
            log.Informar<ServicoDeReprogramacao>(contexto,
                "A entrega deixou de atender à condição de escrita. A reprogramação foi encerrada sem atualização.");
            return ResultadoReprogramacao.EstadoAlterado;
        }

        return ResultadoReprogramacao.Reprogramada;
    }
}

internal sealed class MiddlewareDeExcecoes(Narrativa log)
{
    public int Executar(ContextoOperacao contexto, Func<int> proximo)
    {
        try
        {
            return proximo();
        }
        catch (FalhaNoRepositorio falha)
        {
            // O repository entrega o contexto e a causa. Esta fronteira conhece o efeito HTTP.
            var mensagem = falha.MensagemNativaSegura ?? "Omitida neste exemplo por falta de trecho seguro reconhecido.";
            var codigo = falha.CodigoConhecido is null ? "" : $"\nCódigo do catálogo: {falha.CodigoConhecido}";
            var causa = falha.Causa;
            log.Erro<MiddlewareDeExcecoes>(contexto, $"""
                {falha.Message} O middleware recebeu a exceção propagada e encerrou a solicitação com resposta HTTP 503.{codigo}
                SQL: {falha.Sql}
                Exceção: {falha.GetType().Name}
                Pilha da exceção:
                {Narrativa.Pilha(falha)}
                Exceção interna: {causa.GetType().FullName}
                Códigos nativos (primário/estendido): {causa.SqliteErrorCode}/{causa.SqliteExtendedErrorCode}
                Mensagem nativa: {mensagem}
                Pilha da exceção interna:
                {Narrativa.Pilha(causa)}
                """);
            return 503;
        }
    }
}
