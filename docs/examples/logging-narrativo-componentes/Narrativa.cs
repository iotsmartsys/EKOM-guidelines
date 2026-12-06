using System.Diagnostics;

internal sealed record ContextoOperacao(string Correlacao, string? Evento = null);

internal sealed class Narrativa(TextWriter saida)
{
    public void Informar<T>(ContextoOperacao contexto, string mensagem)
        => Registrar<T>(contexto, "Informação", mensagem);

    public void Erro<T>(ContextoOperacao contexto, string mensagem)
        => Registrar<T>(contexto, "Erro", mensagem);

    private void Registrar<T>(ContextoOperacao contexto, string nivel, string mensagem)
    {
        var evento = contexto.Evento is null ? "" : $" evento={contexto.Evento}";
        saida.WriteLine($"{DateTimeOffset.UtcNow:O} [{nivel}] {typeof(T).Name} correlação={contexto.Correlacao}{evento} | {mensagem}");
    }

    public static string Pilha(Exception excecao)
        => string.Join('\n', new StackTrace(excecao, fNeedFileInfo: false).GetFrames().Select(quadro =>
        {
            var metodo = quadro.GetMethod();
            return $"  em {metodo?.DeclaringType?.FullName}.{metodo?.Name}";
        }));
}
