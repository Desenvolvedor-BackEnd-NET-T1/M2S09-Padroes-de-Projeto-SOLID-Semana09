// Aula 1. Builder (GoF): montar o pedido passo a
// passo, com nomes que se leem, e conferir tudo
// de uma vez no Montar.
static class A06_Builder
{
    public static void Executar()
    {
        // Construtor: o que é true? E o 20?
        var itens = new List<string>
            { "calabresa", "calabresa", "refri" };
        Pedido pedido1 = new Pedido(itens,
            "BYTE10", true, 20);

        // Argumentos nomeados (S08): já melhora
        Pedido pedido2 = new Pedido(Itens: itens,
            Cupom: "BYTE10", EhEntrega: true,
            Hora: 20);

        // Builder: passo a passo
        Pedido pedido3 = new PedidoBuilder()
            .Com("calabresa", 2)
            .Com("refri")
            .ComCupom("BYTE10")
            .ParaEntrega(hora: 20)
            .Montar();

        foreach (Pedido p in new[] {
            pedido1, pedido2, pedido3 })
            Console.WriteLine(
                $"Total: {Caixa.FecharPedido(p):N2}");

        Esqueceu();
    }

    // O builder confere antes de entregar o pedido
    static void Esqueceu()
    {
        Tentar("sem hora", () => new PedidoBuilder()
            .Com("refri").Montar());
        Tentar("hora 25", () => new PedidoBuilder()
            .Com("refri").ParaRetirada(25).Montar());
        Tentar("quantidade 0", () => new PedidoBuilder()
            .Com("refri", 0));
    }

    static void Tentar(string caso, Func<object> montar)
    {
        try
        {
            montar();
            Console.WriteLine($"{caso}: aceito");
        }
        catch (PedidoInvalidoException erro)
        {
            Console.WriteLine($"{caso}: {erro.Message}");
        }
    }
}
