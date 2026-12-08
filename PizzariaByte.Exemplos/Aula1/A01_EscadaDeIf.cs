// Aula 1. O pedido do marketing: um cupom novo
// toda semana. Com if, cada cupom novo é mais um
// else if neste método, mexendo no que já funciona.
static class A01_EscadaDeIf
{
    static decimal AplicarCupom(decimal subtotal,
        string cupom)
    {
        if (cupom == "BYTE10")
            return subtotal * 0.90m;
        else if (cupom == "MENOS5")
        {
            if (subtotal >= 30m)
                return subtotal - 5m;
            return subtotal;
        }
        else if (cupom == "NATAL15")
        {
            if (subtotal >= 50m)
                return subtotal * 0.85m;
            return subtotal;
        }
        // próximo cupom: mais um else if aqui...
        return subtotal;
    }

    public static void Executar()
    {
        string[] cupons = { "BYTE10", "MENOS5",
            "NATAL15", "PIZZA50" };
        foreach (string cupom in cupons)
        {
            decimal total = AplicarCupom(100m, cupom);
            Console.WriteLine($"{cupom,-8}{total:N2}");
        }
    }
}
