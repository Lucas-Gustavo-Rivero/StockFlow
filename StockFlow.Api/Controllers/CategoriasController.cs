using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StockFlow.Api.DTOs.CategoriaDTOs;
using StockFlow.Api.Extensiones;
using StockFlow.Aplicacion.CasoDeUso.Categorias.Comandos.ActualizarCategoria;
using StockFlow.Aplicacion.CasoDeUso.Categorias.Comandos.CambiarEstadoCategoria;
using StockFlow.Aplicacion.CasoDeUso.Categorias.Comandos.CrearCategoria;
using StockFlow.Aplicacion.CasoDeUso.Categorias.Consultas.ObtenerCategoriaPorId;
using StockFlow.Aplicacion.CasoDeUso.Categorias.Consultas.ObtenerCategorias;
using StockFlow.Aplicacion.CasoDeUso.Categorias.Consultas.Responses;
using StockFlow.Aplicacion.Helpers.Mediador;

namespace StockFlow.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriasController(IMediador mediador) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<CategoriaResponseDto>>> ObtenerCategorias([FromQuery]bool? activo, CancellationToken ct)
        {
            var categorias = await mediador.Send(new ConsultaObtenerCategorias(activo), ct);
            return Ok(categorias);
        }


        [HttpGet("{id:guid}")]
        public async Task<ActionResult<CategoriaResponseDto>> ObtenerCategoriaPorId([FromRoute] Guid id, CancellationToken ct)
        {
            var resultado = await mediador.Send(new ConsultaObtenerCategoriaPorId(id), ct);

            if(resultado.IsFailure)
            {
                return resultado.ToProblemResult();
            }

            return Ok(resultado.Value);
        }

        [HttpPost]
        public async Task<ActionResult> CrearCategoria([FromBody] CrearCategoriaDto dto, CancellationToken ct)
        {
            var resultado = await mediador.Send(new ComandoCrearCategoria(dto.Nombre, dto.Descripcion), ct);

            if(resultado.IsFailure)
            {
                return resultado.ToProblemResult();
            }

            return CreatedAtAction(nameof(ObtenerCategoriaPorId), new { id = resultado.Value }, resultado.Value);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> ActualizarCategoria([FromRoute] Guid id, [FromBody] ModificarCategoriaDto dto, CancellationToken ct)
        {
            var resultado = await mediador.Send(new ComandoActualizarCategoria(id, dto.Nombre, dto.Descripcion), ct);

            if(resultado.IsFailure)
            {
                return resultado.ToProblemResult();
            }

            return NoContent();
        }

        [HttpPatch("{id:guid}/estado")]
        public async Task<ActionResult> CambiarEstadoCategoria([FromRoute] Guid id, CancellationToken ct)
        {
            var resultado = await mediador.Send(new ComandoCambiarEstadoCategoria(id), ct);

            if(resultado.IsFailure)
            {
                return resultado.ToProblemResult();
            }

            return NoContent();
        }

    }
}
