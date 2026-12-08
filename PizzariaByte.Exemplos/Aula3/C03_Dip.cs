// Aula 3. Inversão de dependência: o CaixaService
// recebe as peças pelo construtor. Trocar a entrega
// não muda nenhuma linha do CaixaService.
static class C03_Dip
{
    public static void Executar()
    {
        var cupons = new CatalogoDeCupons(new ICupom[]
            { new CupomDezPorCento(), new CupomMenosCinco() });

        IFormaDeEntrega[] entregas =
        {
            new EntregaPropria(),
            new EntregaPeloParceiro(new RotaVelozSdk()),
            new ComChuva(new EntregaPropria()),
        };
        foreach (IFormaDeEntrega entrega in entregas)
        {
            var caixa = new CaixaService(cupons, entrega);
            decimal total =
                caixa.FecharPedido(PedidoDaSemana.Criar());
            Console.WriteLine($"{entrega.Nome,-24}{total,7:N2}");
        }
    }
}
