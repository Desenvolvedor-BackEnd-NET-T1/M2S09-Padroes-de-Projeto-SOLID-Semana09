// Aula 1. O builder só confere quem passa por
// ele. Três jeitos de criar um pedido com hora 25
// (ou sem itens) sem passar pelo Montar.
// Hora 25 com entrega: o Caixa cobra a taxa
// noturna (8 + 12 = 20) e ninguém reclama.
static class A09_ContornarBuilder
{
    public static void Executar()
    {
        var itens = new List<string> { "refri" };

        // 1) O construtor do record é público
        Pedido direto = new Pedido(itens, "",
            true, 25);
        Mostrar("new Pedido", direto);

        // 2) with copia e troca o que quiser
        Pedido certo = new PedidoBuilder()
            .Com("refri").ParaEntrega(20).Montar();
        Mostrar("with", certo with { Hora = 25 });

        // 3) A lista de itens aceita Clear()
        certo.Itens.Clear();
        Mostrar("Itens.Clear()", certo);
    }

    static void Mostrar(string jeito, Pedido p)
    {
        Console.Write($"{jeito,-14}hora {p.Hora,2}, " +
            $"{p.Itens.Count} itens -> ");
        try
        {
            decimal total = Caixa.FecharPedido(p);
            Console.WriteLine($"Caixa: {total:N2}");
        }
        catch (PedidoInvalidoException erro)
        {
            Console.WriteLine($"Caixa: {erro.Message}");
        }
    }
}
