namespace StockFlow.Api.DTOs.ProductoDTOs
{
    public sealed record CrearProductoDto(string Nombre, string? Descripcion, string? Marca,
        string CodigoBarra, decimal Precio, int StockInicial, int StockMinimo, Guid CategoriaId);
}
