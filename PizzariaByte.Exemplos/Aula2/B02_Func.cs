// Aula 2. Quando a estratégia é só uma conta, sem
// nome nem estado, um Func (uma função guardada numa
// variável) também resolve.
static class B02_Func
{
    public static void Executar()
    {
        // Func<entra, entra, sai>
        Func<decimal, int, decimal> gratis =
            (subtotal, hora) => 0m;
        Func<decimal, int, decimal> fixa =
            (subtotal, hora) => 5m;

        Console.WriteLine($"grátis: {gratis(80m, 20):N2}");
        Console.WriteLine($"fixa:   {fixa(80m, 20):N2}");
    }
}
