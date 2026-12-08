using Microsoft.AspNetCore.Mvc;
using PizzariaByte.Regras;

namespace PizzariaByte.Api.Controllers;

// Aula 3. Item que não existe: 404 com uma mensagem clara.
[ApiController]
[Route("api/[controller]")]
public class CardapioController : ControllerBase
{
    // GET api/cardapio/calabresa
    [HttpGet("{item}")]
    public IActionResult BuscarPreco(string item)
    {
        if (!Cardapio.Existe(item))
            return NotFound(new
            {
                erro = $"Item não existe no cardápio: {item}"
            });

        decimal preco = Cardapio.BuscarPreco(item);
        return Ok(new { item, preco });
    }
}
