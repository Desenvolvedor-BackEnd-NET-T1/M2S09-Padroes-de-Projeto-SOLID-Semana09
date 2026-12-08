// Aula 1. Factory Method (GoF): o fechamento é o
// mesmo em todo canal de atendimento, mas cada
// subclasse decide qual comprovante criar.
public interface IComprovante
{
    string Gerar(decimal total);
}

public class ComprovanteImpresso : IComprovante
{
    public string Gerar(decimal total)
    {
        return $"[impressora] R$ {total:N2}";
    }
}

public class ComprovanteDigital : IComprovante
{
    public string Gerar(decimal total)
    {
        return $"[app] Pago: R$ {total:N2}";
    }
}

public abstract class Atendimento
{
    // O passo a passo é igual para todo canal
    public void Fechar(decimal total)
    {
        IComprovante comprovante =
            CriarComprovante();
        Console.WriteLine(
            comprovante.Gerar(total));
    }

    // O factory method: cada canal cria o seu
    protected abstract IComprovante
        CriarComprovante();
}

public class AtendimentoBalcao : Atendimento
{
    protected override IComprovante
        CriarComprovante()
    {
        return new ComprovanteImpresso();
    }
}

public class AtendimentoApp : Atendimento
{
    protected override IComprovante
        CriarComprovante()
    {
        return new ComprovanteDigital();
    }
}

static class A04_FactoryMethod
{
    public static void Executar()
    {
        Atendimento[] canais = {
            new AtendimentoBalcao(),
            new AtendimentoApp(),
        };
        foreach (Atendimento canal in canais)
            canal.Fechar(95.20m);
    }
}
