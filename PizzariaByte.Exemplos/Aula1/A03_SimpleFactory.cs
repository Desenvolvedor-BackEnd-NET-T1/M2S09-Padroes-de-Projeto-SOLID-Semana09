// Aula 1. Simple Factory: quem usa pede "o cupom
// deste código" e não sabe qual classe veio.
// Os new ficam todos num lugar só: a CupomFabrica.
static class A03_SimpleFactory
{
    public static void Executar()
    {
        string[] digitados = { "BYTE10", "menos5",
            "NATAL15", "PIZZA50" };
        foreach (string codigo in digitados)
        {
            ICupom cupom = CupomFabrica.Criar(codigo);
            string classe = cupom.GetType().Name;
            decimal total = cupom.Aplicar(100m);
            Console.WriteLine(
                $"{codigo,-8}{classe,-17}{total:N2}");
        }
    }
}
