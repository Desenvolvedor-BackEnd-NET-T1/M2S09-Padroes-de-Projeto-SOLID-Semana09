// Aula 3. Liskov: uma forma de entrega que compila,
// mas não cumpre o contrato. Quem usa quebra.
static class C01_Liskov
{
    public static void Executar()
    {
        Pedido pedido = PedidoDaSemana.Criar();
        IFormaDeEntrega[] formas =
            { new Retirada(), new RetiradaQueLanca() };

        foreach (IFormaDeEntrega forma in formas)
        {
            try
            {
                decimal total =
                    Caixa.FecharPedido(pedido, forma);
                Console.WriteLine($"{forma.Nome}: {total:N2}");
            }
            catch (NotSupportedException erro)
            {
                Console.WriteLine(
                    $"{forma.Nome}: ERRO {erro.Message}");
            }
        }
    }
}

// Errado: "retirada não tem taxa" virou exceção
class RetiradaQueLanca : IFormaDeEntrega
{
    public string Nome => "Retirada que lança";

    public decimal CalcularTaxa(decimal subtotal,
        int hora)
    {
        throw new NotSupportedException(
            "retirada não tem taxa");
    }
}
