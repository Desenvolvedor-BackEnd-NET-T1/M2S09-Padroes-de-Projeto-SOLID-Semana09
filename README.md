# Pizzaria Byte, semana 09 (M2S09): projeto da turma

Padrões de projeto, SOLID e refatoração saudável. É a mesma solução da semana 08
(Regras, Testes e Api), com os exemplos novos no `PizzariaByte.Exemplos`.

```
dotnet build PizzariaByte.slnx
dotnet test PizzariaByte.slnx
cd PizzariaByte.Exemplos
dotnet run -- fabrica
```

Sem nome, `dotnet run` mostra a lista de exemplos.

## Aula 1: padrões de criação

| Exemplo | Arquivo | Padrão |
|---|---|---|
| `escada` | Aula1/A01_EscadaDeIf.cs | O problema: um else if a cada cupom novo |
| `interfaces` | Aula1/A02_Interfaces.cs | Revisão: cada cupom é uma classe com o contrato ICupom |
| `fabrica` | Aula1/A03_SimpleFactory.cs | Simple Factory (CupomFabrica, em Regras) |
| `factory-method` | Aula1/A04_FactoryMethod.cs | Factory Method: cada canal cria o seu comprovante |
| `abstract-factory` | Aula1/A05_AbstractFactory.cs | Abstract Factory: o kit de cada canal |
| `builder` | Aula1/A06_Builder.cs | Builder (PedidoBuilder, em Regras) |
| `prototype` | Aula1/A07_Prototype.cs | Prototype (Pedido.Clonar, em Regras) |
| `singleton` | Aula1/A08_Singleton.cs | Singleton e o objeto compartilhado entre threads |
| `contornar` | Aula1/A09_ContornarBuilder.cs | O builder só confere quem passa por ele |

### Prática 1: o cupom NATAL15

NATAL15 dá 15% de desconto em pedidos a partir de R$ 50.

1. Rode `dotnet test`: os quatro testes de `CupomNatalTestes` aparecem como ignorados.
2. Crie `PizzariaByte.Regras/CupomNatal.cs`, cumprindo o contrato `ICupom`.
3. Ensine a `CupomFabrica` a criar o cupom novo.
4. Apague o `Skip` dos quatro testes e rode `dotnet test` de novo: tudo verde.
5. Rode `dotnet run -- fabrica`: o NATAL15 tem que dar 85,00.

## Aula 2: padrões estruturais e comportamentais

| Exemplo | Arquivo | Padrão |
|---|---|---|
| `entregas` | Aula2/B01_FormasDeEntrega.cs | Strategy: cada forma de entrega atrás do IFormaDeEntrega |
| `func` | Aula2/B02_Func.cs | Strategy sem classe, com Func |
| `parceiro` | Aula2/B03_Parceiro.cs | Adapter: o app parceiro RotaVeloz (simulação, sem internet) |
| `decorator` | Aula2/B04_Decorator.cs | Decorator: a chuva e o registro, um embrulho dentro do outro |
| `fachada` | Aula2/B05_Fachada.cs | Facade: o Caixa como porta de entrada |
| `observer` | Aula2/B06_Observer.cs | Observer com event: inscrever e cancelar |
| `observer-falha` | Aula2/B07_ObserverFalha.cs | O que acontece quando um inscrito falha |

### Prática 2: o decorator do feriado

No feriado, a taxa da entrega vale o dobro. Entrega grátis continua grátis.

1. Crie `PizzariaByte.Regras/ComFeriado.cs`, um embrulho de `IFormaDeEntrega` (modelo: `ComChuva`).
2. No `PizzariaByte.Testes/ComFeriadoTestes.cs`, apague a linha `/*` e a linha `*/`.
3. Troque o `null` do último teste pela composição: o feriado dobra a taxa, a chuva não dobra.
4. Rode `dotnet test`: os 5 testes do `ComFeriadoTestes` passam.

## Aula 3: SOLID, arquitetura e refatoração

| Exemplo | Arquivo | Assunto |
|---|---|---|
| `liskov` | Aula3/C01_Liskov.cs | Uma classe que compila, mas não cumpre o contrato |
| `isp` | Aula3/C02_InterfaceGorda.cs | A interface gorda |
| `dip` | Aula3/C03_Dip.cs | O CaixaService montado com entregas diferentes |
| `contornar-de-novo` | Aula3/C04_ContornarDeNovo.cs | A hora 25, agora recusada pelo domínio |

Na API, o `PedidosController` usa o `CaixaService`, montado pelo `Program.cs`. Fez a
prática 1? Registre o `CupomNatal` no `Program.cs` (há um comentário no lugar).

### Prática 3: o adicional da noite

1. Rode `dotnet test`: os 4 `MotoboyTestes` passam.
2. Refatorar: crie o `AdicionalDeChuva` (20%, modelo: `SemAdicional`) e um
   `CalcularPagamentoDaNoite` que recebe `IAdicionalDaNoite`. O método com bool passa a
   chamar o novo. `dotnet test`: verde.
3. Regra nova: crie o `AdicionalDeJogo` (30%).
4. No `MotoboyAdicionalTestes.cs`, apague a linha `/*` e a linha `*/` e rode `dotnet test`.
