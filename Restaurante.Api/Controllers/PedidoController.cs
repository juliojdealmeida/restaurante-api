using System;
using Microsoft.AspNetCore.Mvc;

namespace Restaurante.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidosController : ControllerBase
    {
        [HttpGet("mesa/{numeroMesa:int}")]
        public IActionResult GetPorMesa(int numeroMesa)
        {
            return Ok($"Número da mesa: {numeroMesa}");
        }

        [HttpGet("{id:guid}")]
        public IActionResult GetPorId(Guid id)
        {
            return Ok($"GUID válido recebido com sucesso. ID: {id}");
        }

        // Exemplo refatorado (evitando palavra reservada “action”)
        [HttpGet("teste/{operacao}")]
        public IActionResult TesteComOperacao(string operacao)
        {
            return Ok($"Operação recebida: {operacao}");
        }
    }
}