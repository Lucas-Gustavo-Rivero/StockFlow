using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StockFlow.Api.DTOs.ProductoDTOs;
using StockFlow.Api.Extensiones;
using StockFlow.Aplicacion.CasoDeUso.Productos.Comandos.ActualizarProducto;
using StockFlow.Aplicacion.CasoDeUso.Productos.Comandos.CambiarEstadoProducto;
using StockFlow.Aplicacion.CasoDeUso.Productos.Comandos.CrearProducto;
using StockFlow.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProductoPorCodigoBarra;
using StockFlow.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProductoPorId;
using StockFlow.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProductos;
using StockFlow.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProductosAgotados;
using StockFlow.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProductosConStockBajo;
using StockFlow.Aplicacion.CasoDeUso.Productos.Consultas.Response;
using StockFlow.Aplicacion.Helpers.Mediador;
using StockFlow.Aplicacion.Helpers.Paginacion;

namespace StockFlow.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosController(IMediador mediador) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<PaginacionResponse<ProductoResponseDto>>> ObtenerProductos([FromQuery] FiltrosProductoDto dto, CancellationToken ct)
        {
            var produtos = await mediador.Send(new ConsultaObtenerProductos(dto.Pagina, dto.TamPagina, dto.Buscar, dto.CategoriaId, dto.StockBajo, dto.Activo), ct);
            return Ok(produtos);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ProductoResponseDto>> ObtenerProductoPorId([FromRoute] Guid id, CancellationToken ct)
        {
            var resultado = await mediador.Send(new ConsultaObtenerProductoPorId(id), ct);

            if(resultado.IsFailure)
            {
                return resultado.ToProblemResult();
            }

            return Ok(resultado.Value!);
        }

        [HttpGet("codigo-barras/{codigo}")]
        public async Task<ActionResult<ProductoResponseDto>> ObtenerProductoPorCodigoDeBarra([FromRoute] string codigo, CancellationToken ct)
        {
            var resultado = await mediador.Send(new ConsultaObtenerProductoPorCodigoBarra(codigo), ct);

            if(resultado.IsFailure)
            {
                return resultado.ToProblemResult();
            }

            return Ok(resultado.Value!);
        }

        [HttpGet("stock-bajo")]
        public async Task<ActionResult<IReadOnlyList<ProductoResponseDto>>> ObtenerProductosConStockBajo(CancellationToken ct)
        {
            var productos = await mediador.Send(new ConsultaObtenerProductosConStockBajo(), ct);
            return Ok(productos);
        }

        [HttpGet("agotados")]
        public async Task<ActionResult<IReadOnlyList<ProductoResponseDto>>> ObtenerProductosAgotados(CancellationToken ct)
        {
            var productos = await mediador.Send(new ConsultaObtenerProductosAgotados(), ct);
            return Ok(productos);
        }

        [HttpPost]
        public async Task<ActionResult> CrearProducto([FromBody] CrearProductoDto dto, CancellationToken ct)
        {
            var resultado = await mediador.Send(new ComandoCrearProducto(dto.Nombre, dto.Descripcion, dto.Marca, dto.CodigoBarra, dto.Precio, dto.StockInicial,
                dto.StockMinimo, dto.CategoriaId), ct);

            if(resultado.IsFailure)
            {
                return resultado.ToProblemResult();
            }

            return CreatedAtAction(nameof(ObtenerProductoPorId), new { id = resultado.Value }, resultado.Value);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> ActualizarProducto([FromRoute] Guid id, [FromBody] ModificarProductoDto dto, CancellationToken ct)
        {
            var resultado = await mediador.Send(new ComandoActualizarProducto(id, dto.Nombre, dto.Descripcion, dto.Marca, 
                dto.CodigoBarra, dto.Precio, dto.StockMinimo, dto.CategoriaId), ct);

            if(resultado.IsFailure)
            {
                return resultado.ToProblemResult();
            }

            return NoContent();
        }

        [HttpPatch("{id:guid}/estado")]
        public async Task<ActionResult> CambiarEstadoProducto([FromRoute] Guid id, CancellationToken ct)
        {
            var resultado = await mediador.Send(new ComandoCambiarEstadoProducto(id), ct);

            if(resultado.IsFailure)
            {
                return resultado.ToProblemResult();
            }

            return NoContent();
        }
    }
}
