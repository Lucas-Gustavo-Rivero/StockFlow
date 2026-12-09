using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockFlow.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Infraestructura.Persistencia.Configuraciones
{
    public class MovimientosStock : IEntityTypeConfiguration<MovimientoStock>
    {
        public void Configure(EntityTypeBuilder<MovimientoStock> builder)
        {
            builder.Property(prop => prop.Id).ValueGeneratedNever();
            builder.HasKey(prop => prop.Id);

            builder.HasOne<Producto>()
                .WithMany()
                .HasForeignKey(prop => prop.ProductoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(prop => prop.Tipo)
                .HasConversion<string>()
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(prop => prop.Motivo)
                .HasConversion<string>()
                .HasMaxLength(50);

            builder.ComplexProperty(prop => prop.Cantidad, acc =>
            {
                acc.Property(e => e.Cantidad).HasColumnName("Cantidad");
            });

            builder.ComplexProperty(prop => prop.Stock, acc =>
            {
                acc.Property(e => e.StockAnterior).HasColumnName("Stock_anterior");
                acc.Property(e => e.StockResultante).HasColumnName("Stock_resultante");
            });

            builder.HasIndex(m => new { m.ProductoId, m.Fecha })
                .IsDescending(false, true);
        }
    }
}
