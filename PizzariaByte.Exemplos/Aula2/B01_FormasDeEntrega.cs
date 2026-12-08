// Aula 2. Strategy: o mesmo pedido, três formas de
// entrega. O Caixa recebe a forma já escolhida.
static class B01_FormasDeEntrega
{
    public static void Executar()
    {
        Pedido pedido = PedidoDaSemana.Criar();

        IFormaDeEntrega[] formas =
        {
            new EntregaPropria(),
            new Retirada(),
        };
        foreach (IFormaDeEntrega forma in formas)
        {
            decimal total =
                Caixa.FecharPedido(pedido, forma);
            Console.WriteLine(
                $"{forma.Nome,-20}{total,7:N2}");
        }
    }
}

// O pedido da semana: 2 calabresas, refri, BYTE10, 20h
static class PedidoDaSemana
{
    public static Pedido Criar(int hora = 20)
    {
        return new PedidoBuilder()
            .Com("calabresa", 2).Com("refri")
            .ComCupom("BYTE10").ParaEntrega(hora)
            .Montar();
    }
}
