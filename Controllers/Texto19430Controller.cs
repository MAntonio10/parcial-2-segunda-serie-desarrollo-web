using Microsoft.AspNetCore.Mvc;
using MessageApi.Models.DTOs;
using System.Linq;

namespace MessageApi.Controllers
{
    [ApiController]
    [Route("api/texto")]
    public class Texto19430Controller : ControllerBase
    {
        [HttpPost("ordenar-por-longitud")]
        public IActionResult OrdenarPorLongitud([FromBody] TextoInputDto19430 input)
        {
            if (input == null || string.IsNullOrWhiteSpace(input.Texto))
            {
                return BadRequest("El texto no puede estar vacío.");
            }

            var palabras = input.Texto.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);

            var palabrasOrdenadas = palabras
                .Select((palabra, indice) => new { Palabra = palabra, Indice = indice })
                .OrderByDescending(x => x.Palabra.Length)
                .ThenBy(x => x.Indice)
                .Select(x => x.Palabra);

            var resultado = new TextoOutputDto19430
            {
                Orden = palabrasOrdenadas.ToList()
            };

            return Ok(resultado);
        }
    }
}
