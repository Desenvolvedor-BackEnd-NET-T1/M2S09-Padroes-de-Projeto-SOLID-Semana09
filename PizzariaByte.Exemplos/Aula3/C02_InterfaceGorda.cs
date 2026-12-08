// Aula 3. Segregação de interfaces: uma interface
// gorda obriga a Retirada a prometer o que não faz.
interface IEntregaCompleta
{
    decimal CalcularTaxa(decimal subtotal, int hora);
    string Rastrear(string codigo);
    void ChamarMotoboy();
}

class RetiradaGorda : IEntregaCompleta
{
    public decimal CalcularTaxa(decimal subtotal,
        int hora) => 0;

    public string Rastrear(string codigo) =>
        throw new NotSupportedException();

    public void ChamarMotoboy() =>
        throw new NotSupportedException();
}

// Separadas: cada classe assina só o que cumpre
interface IRastreavel
{
    string Rastrear(string codigo);
}

static class C02_InterfaceGorda
{
    public static void Executar()
    {
        IEntregaCompleta retirada = new RetiradaGorda();
        Console.WriteLine(
            $"Taxa: {retirada.CalcularTaxa(50m, 20):N2}");
        try
        {
            retirada.Rastrear("A1");
        }
        catch (NotSupportedException)
        {
            Console.WriteLine("Rastrear: NotSupportedException");
        }
    }
}
