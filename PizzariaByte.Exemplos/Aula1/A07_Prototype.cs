// Aula 1. Prototype (GoF): criar um objeto novo
// copiando um que já existe. "Repetir o pedido
// de ontem", só que às 21h e com um refri a mais.
static class A07_Prototype
{
    static Pedido PedidoDeOntem()
    {
        return new PedidoBuilder()
            .Com("calabresa", 2)
            .ParaEntrega(hora: 20)
            .Montar();
    }

    public static void Executar()
    {
        // 1) with: copia o record, mas a lista de
        // itens continua sendo a mesma
        Pedido ontem = PedidoDeOntem();
        Pedido hoje = ontem with { Hora = 21 };
        hoje.Itens.Add("refri");
        Mostrar("with", ontem, hoje);

        // 2) Clonar: o pedido sabe se copiar
        ontem = PedidoDeOntem();
        hoje = ontem.Clonar() with { Hora = 21 };
        hoje.Itens.Add("refri");
        Mostrar("Clonar", ontem, hoje);
    }

    static void Mostrar(string jeito, Pedido ontem,
        Pedido hoje)
    {
        Console.WriteLine($"{jeito,-7}ontem: " +
            $"{ontem.Itens.Count} itens, {ontem.Hora}h");
        Console.WriteLine($"{"",-7}hoje:  " +
            $"{hoje.Itens.Count} itens, {hoje.Hora}h");
    }
}
