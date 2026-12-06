using System.Threading.Channels;

internal sealed record EventoEntregaFalhou(string Codigo, string Correlacao, string CodigoEntrega, bool PermiteAlternativas);
internal sealed record AvisoDeFalha(string Codigo, string Correlacao, string EventoDeOrigem, long Destinatarios);
internal enum ResultadoConsumo { JaProcessado, SemDestinatarios, AlternativasEsgotadas, AvisoEnfileirado }

internal sealed class ConsumidorDeFalhas(RepositorioDeEntregas repositorio, PublicadorDeAvisos publicador, Narrativa log)
{
    public async Task<ResultadoConsumo> ConsumirAsync(EventoEntregaFalhou evento, CancellationToken cancelamento)
    {
        var contexto = new ContextoOperacao(evento.Correlacao, evento.Codigo);
        var codigoEvento = evento.Codigo;
        log.Informar<ConsumidorDeFalhas>(contexto, "Recebeu o evento de falha de entrega. Consultando se o evento já foi processado.");
        if (repositorio.EventoJaProcessado(codigoEvento))
        {
            log.Informar<ConsumidorDeFalhas>(contexto,
                "O evento tem processamento concluído no repositório. A reentrega foi descartada antes de buscar destinatários ou publicar avisos.");
            return ResultadoConsumo.JaProcessado;
        }

        log.Informar<ConsumidorDeFalhas>(contexto, "Buscando destinatários elegíveis no grupo principal.");
        var quantidade = repositorio.ContarDestinatarios(evento.CodigoEntrega, "Principal");
        if (quantidade == 0 && !evento.PermiteAlternativas)
        {
            log.Informar<ConsumidorDeFalhas>(contexto,
                "Nenhum destinatário principal está elegível. A regra do evento impede consultar alternativas. A publicação foi dispensada.");
            return Concluir(contexto, codigoEvento, ResultadoConsumo.SemDestinatarios);
        }

        if (quantidade == 0)
        {
            log.Informar<ConsumidorDeFalhas>(contexto,
                "Nenhum destinatário principal está elegível. A regra permite buscar no grupo alternativo e a consulta foi iniciada.");
            quantidade = repositorio.ContarDestinatarios(evento.CodigoEntrega, "Alternativo");
            if (quantidade == 0)
            {
                log.Informar<ConsumidorDeFalhas>(contexto,
                    "A consulta ao grupo alternativo também retornou zero elegíveis. A busca foi encerrada sem publicar um aviso.");
                return Concluir(contexto, codigoEvento, ResultadoConsumo.AlternativasEsgotadas);
            }
        }

        log.Informar<ConsumidorDeFalhas>(contexto,
            $"Encontrou destinatários elegíveis para o aviso da falha de entrega (total {quantidade}).");
        await publicador.PublicarAsync(contexto, codigoEvento, quantidade, cancelamento);
        return Concluir(contexto, codigoEvento, ResultadoConsumo.AvisoEnfileirado);
    }

    private ResultadoConsumo Concluir(ContextoOperacao contexto, string codigoEvento, ResultadoConsumo resultado)
    {
        repositorio.MarcarEventoConcluido(codigoEvento, resultado.ToString());
        var mensagem = resultado == ResultadoConsumo.AvisoEnfileirado
            ? "O repositório confirmou o processamento técnico do evento. O aviso foi enfileirado e a entrega segue com registro de falha."
            : "O repositório confirmou o encerramento do processamento do evento sem publicação.";
        log.Informar<ConsumidorDeFalhas>(contexto, mensagem);
        return resultado;
    }
}

internal sealed class PublicadorDeAvisos(ChannelWriter<AvisoDeFalha> fila, Narrativa log)
{
    public async Task PublicarAsync(ContextoOperacao contexto, string codigoEvento, long quantidade, CancellationToken cancelamento)
    {
        var aviso = new AvisoDeFalha(Guid.NewGuid().ToString("N"), contexto.Correlacao, codigoEvento, quantidade);
        log.Informar<PublicadorDeAvisos>(contexto, $"Enviando o aviso {aviso.Codigo} para a fila local.");
        await fila.WriteAsync(aviso, cancelamento);
        log.Informar<PublicadorDeAvisos>(contexto, $"A fila local confirmou a aceitação do aviso {aviso.Codigo}.");
    }
}
