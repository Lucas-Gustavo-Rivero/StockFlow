using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockFlow.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Infraestructura.Persistencia.Configuraciones
{
    public class CategoriasConfig : IEntityTypeConfiguration<Categoria>
    {
        public void Configure(EntityTypeBuilder<Categoria> builder)
        {
            builder.Property(prop => prop.Id).ValueGeneratedNever();

            builder.HasKey(prop => prop.Id);


            builder.Property(prop => prop.Nombre)
                .HasMaxLength(100)
                .IsRequired();

            builder.HasIndex(prop => prop.Nombre)
                .IsUnique();

            builder.Property(prop => prop.Descripcion)
                .HasMaxLength(250);
        }
    }
}
