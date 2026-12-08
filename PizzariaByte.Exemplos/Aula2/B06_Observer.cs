// Aula 2. Observer com event: o Balcao avisa quem
// se inscreveu, sem saber quem são.
static class B06_Observer
{
    public static void Executar()
    {
        var balcao = new Balcao();
        balcao.PedidoFechado += Cozinha.Preparar;
        balcao.PedidoFechado += Fidelidade.Pontuar;

        balcao.Fechar(PedidoDaSemana.Criar());

        balcao.PedidoFechado -= Fidelidade.Pontuar;
        balcao.Fechar(PedidoDaSemana.Criar());
    }
}

// Quem avisa (o publicador)
class Balcao
{
    public event Action<int, decimal> PedidoFechado;

    int _ultimo;

    public void Fechar(Pedido pedido)
    {
        decimal total = Caixa.FecharPedido(pedido);
        _ultimo++;
        Console.WriteLine(
            $"[balcão] pedido {_ultimo}: R$ {total:N2}");
        PedidoFechado?.Invoke(_ultimo, total);
    }
}

// Quem é avisado (os inscritos)
static class Cozinha
{
    public static void Preparar(int numero, decimal total)
    {
        Console.WriteLine(
            $"[cozinha] preparar o pedido {numero}");
    }
}

static class Fidelidade
{
    public static void Pontuar(int numero, decimal total)
    {
        int pontos = (int)total;
        Console.WriteLine($"[fidelidade] +{pontos} pontos");
    }
}
