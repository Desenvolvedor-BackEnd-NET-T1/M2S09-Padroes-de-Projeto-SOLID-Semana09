// Escolha o exemplo pelo nome: dotnet run -- fabrica
// Sem nome, mostra a lista.
using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8; // acentos no terminal
CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("pt-BR"); // 95,20
CultureInfo.CurrentCulture = new CultureInfo("pt-BR");

var exemplos = new Dictionary<string, Action>
{
    // Aula 1: padrões de criação
    ["escada"] = A01_EscadaDeIf.Executar,
    ["interfaces"] = A02_Interfaces.Executar,
    ["fabrica"] = A03_SimpleFactory.Executar,
    ["factory-method"] = A04_FactoryMethod.Executar,
    ["abstract-factory"] = A05_AbstractFactory.Executar,
    ["builder"] = A06_Builder.Executar,
    ["prototype"] = A07_Prototype.Executar,
    ["singleton"] = A08_Singleton.Executar,
    ["contornar"] = A09_ContornarBuilder.Executar,

    // Aula 2: estruturais e comportamentais
    ["entregas"] = B01_FormasDeEntrega.Executar,
    ["func"] = B02_Func.Executar,
    ["parceiro"] = B03_Parceiro.Executar,
    ["decorator"] = B04_Decorator.Executar,
    ["fachada"] = B05_Fachada.Executar,
    ["observer"] = B06_Observer.Executar,
    ["observer-falha"] = B07_ObserverFalha.Executar,

    // Aula 3: SOLID
    ["liskov"] = C01_Liskov.Executar,
    ["isp"] = C02_InterfaceGorda.Executar,
    ["dip"] = C03_Dip.Executar,
    ["contornar-de-novo"] = C04_ContornarDeNovo.Executar,
};

if (args.Length == 0 || !exemplos.ContainsKey(args[0]))
{
    Console.WriteLine("Use: dotnet run -- <exemplo>");
    foreach (string nome in exemplos.Keys)
        Console.WriteLine("  " + nome);
    return;
}

exemplos[args[0]]();
