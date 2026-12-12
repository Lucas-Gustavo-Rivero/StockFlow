namespace StockFlow.Api.DTOs.ProductoDTOs
{
    public sealed record FiltrosProductoDto(int Pagina, int TamPagina, string? Buscar, Guid? CategoriaId, bool StockBajo, bool? Activo);
    
}
