using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockFlow.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Infraestructura.Persistencia.Configuraciones
{
    public class ProductosConfig : IEntityTypeConfiguration<Producto>
    {
        public void Configure(EntityTypeBuilder<Producto> builder)
        {
            builder.Property(prop => prop.Id).ValueGeneratedNever();
            builder.HasKey(prop => prop.Id);

            builder.Property(prop => prop.Nombre)
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(prop => prop.Descripcion)
                .HasMaxLength(500);

            builder.Property(prop => prop.Marca)
                .HasMaxLength(100);

            builder.OwnsOne(prop => prop.CodigoBarra, acc =>
            {
                acc.Property(e => e.CodigoBarra)
                    .HasColumnName("Codigo_barra")
                    .HasMaxLength(50)
                    .IsRequired();

                acc.HasIndex(e => e.CodigoBarra).IsUnique();
            });

            builder.Navigation(prop => prop.CodigoBarra).IsRequired();

            builder.ComplexProperty(prop => prop.Precio, acc =>
            {
                acc.Property(e => e.Monto).HasColumnName("Precio").HasPrecision(18, 2);
            });

            builder.ComplexProperty(prop => prop.Inventario, acc =>
            {
                acc.Property(e => e.StockActual).HasColumnName("Stock_Actual");
                acc.Property(e => e.StockMinimo).HasColumnName("Stock_minimo");
            });

            builder.HasOne<Categoria>()
                .WithMany()
                .HasForeignKey(prop => prop.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property<byte[]>("RowVersion").IsRowVersion();
        }
    }
}
