// Aula 2. Adapter: o RotaVeloz entra no lugar de
// qualquer IFormaDeEntrega. O Caixa não mudou.
static class B03_Parceiro
{
    public static void Executar()
    {
        IFormaDeEntrega parceiro =
            new EntregaPeloParceiro(new RotaVelozSdk());

        Console.WriteLine(
            $"17h: {parceiro.CalcularTaxa(50m, 17):N2}");
        Console.WriteLine(
            $"18h: {parceiro.CalcularTaxa(50m, 18):N2}");

        decimal total = Caixa.FecharPedido(
            PedidoDaSemana.Criar(), parceiro);
        Console.WriteLine($"Pedido da semana: {total:N2}");
    }
}
