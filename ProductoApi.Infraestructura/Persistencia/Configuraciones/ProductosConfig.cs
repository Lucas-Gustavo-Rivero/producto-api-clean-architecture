using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductoApi.Dominio.Entidades;
using ProductoApi.Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoApi.Infraestructura.Persistencia.Configuraciones
{
    public class ProductosConfig : IEntityTypeConfiguration<Producto>
    {
        public void Configure(EntityTypeBuilder<Producto> builder)
        {
            builder.Property(prop => prop.Id).ValueGeneratedNever();
            builder.HasKey(prop => prop.Id);

            builder.Property(prop => prop.Nombre)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(prop => prop.Sku)
                .HasConversion(sku => sku.Valor, valor => Sku.Crear(valor))
                .HasMaxLength(20)
                .IsRequired();

            builder.HasIndex(prop => prop.Sku).IsUnique();

            builder.ComplexProperty(prop => prop.Precio, acc =>
            {
                acc.Property(e => e.Monto).HasColumnName("Precio").HasPrecision(18, 2);
                acc.Property(e => e.Moneda).HasColumnName("Moneda").HasMaxLength(3).IsRequired();
            });

            builder.ComplexProperty(prop => prop.Inventario, acc =>
            {
                acc.Property(e => e.StockActual).HasColumnName("StockActual");
                acc.Property(e => e.StockMinimo).HasColumnName("StockMinimo");
            });

            builder.HasOne<Categoria>()
                .WithMany()
                .HasForeignKey(prop => prop.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
