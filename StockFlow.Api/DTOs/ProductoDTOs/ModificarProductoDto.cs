namespace StockFlow.Api.DTOs.ProductoDTOs
{
    public sealed record ModificarProductoDto(string Nombre, string? Descripcion, string? Marca,
        string CodigoBarra, decimal Precio, int StockMinimo, Guid CategoriaId);
}
