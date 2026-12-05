using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductoApi.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoApi.Infraestructura.Persistencia.Configuraciones
{
    public class CategoriaConfig : IEntityTypeConfiguration<Categoria>
    {
        public void Configure(EntityTypeBuilder<Categoria> builder)
        {
            builder.HasKey(prop => prop.Id);
            builder.Property(prop => prop.Id).ValueGeneratedNever();

            builder.Property(prop => prop.Nombre)
                .HasMaxLength(200)
                .IsRequired();

            builder.HasIndex(prop => prop.Nombre)
                .IsUnique();

            builder.Property(prop => prop.Descripcion)
                .HasMaxLength(500);
        }
    }
}
