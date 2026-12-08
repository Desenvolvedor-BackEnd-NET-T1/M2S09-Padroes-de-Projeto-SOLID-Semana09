// Aula 2. Facade: sem fachada, quem fecha o pedido
// precisa conhecer cada peça e a ordem certa.
static class B05_Fachada
{
    public static void Executar()
    {
        Pedido pedido = PedidoDaSemana.Criar();

        Console.WriteLine(
            $"Sem fachada: {SemFachada(pedido):N2}");
        Console.WriteLine(
            $"Com fachada: {Caixa.FecharPedido(pedido):N2}");
    }

    // Imagine isto copiado em cada tela do sistema
    static decimal SemFachada(Pedido pedido)
    {
        decimal soma = 0;
        foreach (string item in pedido.Itens)
            soma += Cardapio.BuscarPreco(item);
        decimal total = Cupom.Aplicar(soma, pedido.Cupom);
        var entrega = new EntregaPropria();
        return total + entrega.CalcularTaxa(total,
            pedido.Hora);
    }
}
