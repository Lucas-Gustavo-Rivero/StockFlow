# Copilot Instructions

## Directrices del proyecto
- Reglas de negocio de StockFlow: Dinero/PrecioVenta debe ser estrictamente mayor que cero; CategoriaId de Producto es obligatorio. Mantener los tests del dominio en la misma rama de trabajo del dominio, no en una rama separada solo para tests, salvo que el usuario indique lo contrario.

## Reglas específicas del proyecto
- En StockFlow, las interfaces IProductoRepository, ICategoriaRepository e IMovimientoStockRepository heredan inicialmente del repositorio genérico; agregarán consultas/métodos específicos conforme se implementen los endpoints, evitando anticipar métodos que aún no se necesitan.