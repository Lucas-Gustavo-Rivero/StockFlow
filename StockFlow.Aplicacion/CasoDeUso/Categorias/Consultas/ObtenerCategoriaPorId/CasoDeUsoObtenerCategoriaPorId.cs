using StockFlow.Aplicacion.CasoDeUso.Categorias.Consultas.Responses;
using StockFlow.Aplicacion.Helpers.Mediador;
using StockFlow.Aplicacion.Interfaces;
using StockFlow.Dominio.Comun;
using StockFlow.Dominio.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Aplicacion.CasoDeUso.Categorias.Consultas.ObtenerCategoriaPorId
{
    public class CasoDeUsoObtenerCategoriaPorId(IUnitOfWork uok) : IRequestHandler<ConsultaObtenerCategoriaPorId, Result<CategoriaResponseDto>>
    {
        public async Task<Result<CategoriaResponseDto>> Handle(ConsultaObtenerCategoriaPorId request, CancellationToken ct = default)
        {
            var categoria = await uok.Categorias.GetByIdAsync(request.Id, ct);

            if(categoria is null)
            {
                return Result<CategoriaResponseDto>.Failure($"No existe una categoria con el id: {request.Id}", ErrorType.NotFound);
            }

            return Result<CategoriaResponseDto>.Success(categoria.ToDto());
        }
    }
}
