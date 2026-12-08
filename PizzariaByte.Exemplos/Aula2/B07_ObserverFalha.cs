// Aula 2. O aviso do event é síncrono, no mesmo
// processo: se um inscrito falha, os seguintes não
// são avisados e o erro volta para quem fechou.
static class B07_ObserverFalha
{
    public static void Executar()
    {
        var balcao = new Balcao();
        balcao.PedidoFechado += Cozinha.Preparar;
        balcao.PedidoFechado += Impressora.Imprimir;
        balcao.PedidoFechado += Fidelidade.Pontuar;

        try
        {
            balcao.Fechar(PedidoDaSemana.Criar());
        }
        catch (InvalidOperationException erro)
        {
            Console.WriteLine($"Erro: {erro.Message}");
        }
    }
}

static class Impressora
{
    public static void Imprimir(int numero, decimal total)
    {
        throw new InvalidOperationException(
            "impressora sem papel");
    }
}
