namespace PizzariaByte.Regras;

// Aula 3. Prática final: o pagamento do motoboy, limpo.
// R$ 5 por entrega de até 3 km, mais R$ 1,50 por km a mais.
// Noite com chuva: 20% a mais no total.
public static class Motoboy
{
    const decimal ValorBase = 5m;
    const int KmIncluidos = 3;
    const decimal ValorPorKm = 1.50m;
    const decimal AdicionalDeChuva = 0.20m;

    public static decimal CalcularPagamentoDaNoite(
        List<int> distanciasKm, bool estaChovendo)
    {
        decimal total = 0;
        foreach (int km in distanciasKm)
            total += CalcularValorDaEntrega(km);

        if (estaChovendo)
            total += total * AdicionalDeChuva;
        return total;
    }

    public static decimal CalcularValorDaEntrega(
        int km)
    {
        if (km <= 0)
            throw new ArgumentException(
                $"Distância inválida: {km} km");

        if (km <= KmIncluidos)
            return ValorBase;
        int kmExtras = km - KmIncluidos;
        return ValorBase + kmExtras * ValorPorKm;
    }
}
