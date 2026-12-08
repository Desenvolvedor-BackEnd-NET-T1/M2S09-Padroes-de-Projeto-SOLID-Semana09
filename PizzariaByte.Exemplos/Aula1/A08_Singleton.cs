// Aula 1. Singleton (GoF): a própria classe
// garante que existe um objeto só e dá um jeito
// de chegar nele de qualquer lugar do programa.
public sealed class Numerador
{
    static readonly Numerador _instancia = new();

    public static Numerador Instancia => _instancia;

    int _ultimo;

    // private: ninguém de fora consegue dar new
    Numerador() { }

    public int Ultimo => _ultimo;

    public int Proximo()
    {
        _ultimo++; // sem lock (de propósito)
        return _ultimo;
    }
}

static class A08_Singleton
{
    public static void Executar()
    {
        Numerador a = Numerador.Instancia;
        Numerador b = Numerador.Instancia;
        // Numerador c = new Numerador(); // não compila

        Console.WriteLine(
            $"Mesmo objeto? {ReferenceEquals(a, b)}");
        Console.WriteLine($"a: {a.Proximo()}, " +
            $"b: {b.Proximo()}, a: {a.Proximo()}");

        Corrida();
    }

    // Objeto compartilhado + duas threads (S04)
    static void Corrida()
    {
        var contador = new ContadorDePedidos(); // lock
        void Atender()
        {
            for (int i = 0; i < 100_000; i++)
            {
                Numerador.Instancia.Proximo();
                contador.Proximo();
            }
        }

        var caixa1 = new Thread(Atender);
        var caixa2 = new Thread(Atender);
        caixa1.Start(); caixa2.Start();
        caixa1.Join(); caixa2.Join();

        Console.WriteLine("Esperado: 200003 e 200001");
        Console.WriteLine(
            $"Numerador: {Numerador.Instancia.Ultimo}");
        Console.WriteLine(
            $"ContadorDePedidos: {contador.Proximo()}");
    }
}
