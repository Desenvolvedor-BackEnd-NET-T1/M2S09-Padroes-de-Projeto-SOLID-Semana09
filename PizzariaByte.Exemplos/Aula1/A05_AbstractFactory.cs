// Aula 1. Abstract Factory (GoF): uma fábrica que
// cria uma família de objetos que combinam entre si.
// Balcão: comprovante impresso e aviso no balcão.
// App: comprovante digital e aviso no celular.
public interface IAviso
{
    string Avisar(string cliente);
}

public class AvisoNoBalcao : IAviso
{
    public string Avisar(string cliente)
    {
        return $"[balcão] {cliente}, está pronto!";
    }
}

public class AvisoNoCelular : IAviso
{
    public string Avisar(string cliente)
    {
        return $"[celular] {cliente}, a caminho!";
    }
}

// A fábrica abstrata: um método para cada
// objeto da família
public interface IKitDoCanal
{
    IComprovante CriarComprovante();
    IAviso CriarAviso();
}

public class KitBalcao : IKitDoCanal
{
    public IComprovante CriarComprovante()
    {
        return new ComprovanteImpresso();
    }

    public IAviso CriarAviso()
    {
        return new AvisoNoBalcao();
    }
}

public class KitApp : IKitDoCanal
{
    public IComprovante CriarComprovante()
    {
        return new ComprovanteDigital();
    }

    public IAviso CriarAviso()
    {
        return new AvisoNoCelular();
    }
}

// Quem usa recebe o kit e nunca dá new: não tem
// como misturar comprovante de um canal com o
// aviso de outro.
public class Expedicao
{
    readonly IKitDoCanal _kit;

    public Expedicao(IKitDoCanal kit)
    {
        _kit = kit;
    }

    public void Concluir(string cliente,
        decimal total)
    {
        IComprovante comprovante =
            _kit.CriarComprovante();
        IAviso aviso = _kit.CriarAviso();
        Console.WriteLine(
            comprovante.Gerar(total));
        Console.WriteLine(
            aviso.Avisar(cliente));
    }
}

static class A05_AbstractFactory
{
    // Sem a fábrica: cada parte escolhe a sua
    // peça. Compila e roda, mas mistura canais.
    static void Misturado()
    {
        IComprovante comprovante =
            new ComprovanteDigital();
        IAviso aviso = new AvisoNoBalcao();

        Console.WriteLine(comprovante.Gerar(49.90m));
        Console.WriteLine(aviso.Avisar("Caio"));
    }

    public static void Executar()
    {
        Console.WriteLine("Sem a fábrica:");
        Misturado();

        Console.WriteLine("Com a fábrica:");
        var balcao = new Expedicao(new KitBalcao());
        var app = new Expedicao(new KitApp());
        balcao.Concluir("Ana", 95.20m);
        app.Concluir("Caio", 49.90m);
    }
}
