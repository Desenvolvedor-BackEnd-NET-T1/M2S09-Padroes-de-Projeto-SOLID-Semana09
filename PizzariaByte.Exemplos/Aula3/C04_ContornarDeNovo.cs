// Aula 3. Os mesmos três atalhos da aula 1
// (A09_ContornarBuilder), agora no CaixaService.
// A regra da hora mora no domínio: vale para todos.
static class C04_ContornarDeNovo
{
    public static void Executar()
    {
        var caixa = new CaixaService(
            new CatalogoDeCupons(new ICupom[0]),
            new EntregaPropria());
        var itens = new List<string> { "refri" };

        Pedido direto = new Pedido(itens, "", true, 25);
        Mostrar(caixa, "new Pedido", direto);

        Pedido certo = new PedidoBuilder()
            .Com("refri").ParaEntrega(20).Montar();
        Mostrar(caixa, "with", certo with { Hora = 25 });

        certo.Itens.Clear();
        Mostrar(caixa, "Itens.Clear()", certo);
    }

    static void Mostrar(CaixaService caixa,
        string jeito, Pedido p)
    {
        Console.Write($"{jeito,-14}-> ");
        try
        {
            decimal total = caixa.FecharPedido(p);
            Console.WriteLine($"Caixa: {total:N2}");
        }
        catch (PedidoInvalidoException erro)
        {
            Console.WriteLine($"Caixa: {erro.Message}");
        }
    }
}
