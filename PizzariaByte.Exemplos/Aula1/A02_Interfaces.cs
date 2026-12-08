// Aula 1. Revisão de interface: cada cupom é uma
// classe, e todas cumprem o mesmo contrato (ICupom).
// Quem usa só conhece o contrato.
static class A02_Interfaces
{
    public static void Executar()
    {
        List<ICupom> cupons = new()
        {
            new CupomDezPorCento(),
            new CupomMenosCinco(),
            new SemCupom(),
        };

        foreach (ICupom cupom in cupons)
        {
            decimal total = cupom.Aplicar(100m);
            Console.WriteLine(
                $"{cupom.Codigo,-9}{total:N2}");
        }
    }
}
