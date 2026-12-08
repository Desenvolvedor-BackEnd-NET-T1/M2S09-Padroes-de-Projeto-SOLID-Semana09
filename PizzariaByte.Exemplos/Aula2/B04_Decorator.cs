// Aula 2. Decorator: embrulhos que somam comportamento
// sem mexer na classe embrulhada. Dá para empilhar.
static class B04_Decorator
{
    public static void Executar()
    {
        var propria = new EntregaPropria();
        var parceiro =
            new EntregaPeloParceiro(new RotaVelozSdk());

        Mostrar(propria);
        Mostrar(new ComChuva(propria));
        Mostrar(new ComChuva(parceiro));
        Mostrar(new ComRegistro(new ComChuva(propria)));
    }

    static void Mostrar(IFormaDeEntrega forma)
    {
        decimal taxa = forma.CalcularTaxa(50m, 20);
        Console.WriteLine($"{forma.Nome,-35}{taxa,6:N2}");
    }
}

// Outro embrulho: anota cada cálculo no terminal.
// Não é regra do negócio: é registro (log).
class ComRegistro : IFormaDeEntrega
{
    readonly IFormaDeEntrega _original;

    public ComRegistro(IFormaDeEntrega original)
    {
        _original = original;
    }

    public string Nome => _original.Nome + " + registro";

    public decimal CalcularTaxa(decimal subtotal,
        int hora)
    {
        decimal taxa =
            _original.CalcularTaxa(subtotal, hora);
        Console.WriteLine(
            $"  [registro] {_original.Nome}: {taxa:N2}");
        return taxa;
    }
}
