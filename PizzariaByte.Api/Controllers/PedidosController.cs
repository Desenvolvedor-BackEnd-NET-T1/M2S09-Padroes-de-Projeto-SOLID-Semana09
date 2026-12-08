using Microsoft.AspNetCore.Mvc;
using PizzariaByte.Regras;

namespace PizzariaByte.Api.Controllers;

// Aula 3. Pedido que quebra uma regra do negócio: 400,
// com a mensagem (escrita para o cliente ler).
// Qualquer outra exceção é falha nossa: 500, sem detalhes.
[ApiController]
[Route("api/[controller]")]
public class PedidosController : ControllerBase
{
    readonly ContadorDePedidos _contador;
    readonly CaixaService _caixa;

    // S09, aula 1. O contêiner entrega o contador
    // registrado com AddSingleton (sempre o mesmo).
    // Só para a aula: em produção, o banco numera.
    // S09, aula 3. E entrega o CaixaService, já
    // montado com o catálogo e a forma de entrega.
    public PedidosController(
        ContadorDePedidos contador, CaixaService caixa)
    {
        _contador = contador;
        _caixa = caixa;
    }

    // POST api/pedidos/sem-tratamento
    // Antes: a exceção escapa e a API responde 500
    [HttpPost("sem-tratamento")]
    public IActionResult FecharSemTratamento(Pedido pedido)
    {
        decimal total = _caixa.FecharPedido(pedido);
        return Ok(new { total });
    }

    // POST api/pedidos
    [HttpPost]
    public IActionResult Fechar(Pedido pedido)
    {
        try
        {
            decimal total = _caixa.FecharPedido(pedido);
            int numero = _contador.Proximo();
            return Ok(new { numero, total });
        }
        catch (PedidoInvalidoException erro)
        {
            return BadRequest(new { erro = erro.Message });
        }
    }
}
