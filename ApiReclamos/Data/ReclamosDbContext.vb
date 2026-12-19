Imports ApiReclamos.Models
Imports Microsoft.EntityFrameworkCore

Namespace Data

    Public Class ReclamosDbContext
        Inherits DbContext

        Public Sub New(options As DbContextOptions(Of ReclamosDbContext))
            MyBase.New(options)
        End Sub

        Public Property Categorias As DbSet(Of CategoriaReclamo)
        Public Property Estados As DbSet(Of EstadoReclamo)
        Public Property Reclamos As DbSet(Of Reclamo)

        Protected Overrides Sub OnModelCreating(modelBuilder As ModelBuilder)
            modelBuilder.Entity(Of CategoriaReclamo)(
                Sub(e)
                    e.ToTable("CategoriasReclamos")
                    e.HasKey(Function(c) c.CategoriaID)
                    e.Property(Function(c) c.Nombre).IsRequired().HasMaxLength(100)
                    e.Property(Function(c) c.Descripcion).HasMaxLength(100)
                End Sub)

            modelBuilder.Entity(Of EstadoReclamo)(
                Sub(e)
                    e.ToTable("EstadosReclamos")
                    e.HasKey(Function(s) s.EstadoID)
                    e.Property(Function(s) s.Descripcion).IsRequired().HasMaxLength(100)
                End Sub)

            modelBuilder.Entity(Of Reclamo)(
                Sub(e)
                    e.ToTable("Reclamos")
                    e.HasKey(Function(r) r.ReclamoID)
                    e.Property(Function(r) r.NumeroReclamo).IsRequired().HasMaxLength(30)
                    e.Property(Function(r) r.NombreSolicitante).IsRequired().HasMaxLength(150)
                    e.Property(Function(r) r.Documento).IsRequired().HasMaxLength(30)
                    e.Property(Function(r) r.Asunto).IsRequired().HasMaxLength(150)
                    e.Property(Function(r) r.Descripcion).IsRequired().HasColumnType("nvarchar(max)")
                    e.Property(Function(r) r.FechaRegistro).HasColumnType("datetime")
                    e.HasIndex(Function(r) r.NumeroReclamo).IsUnique()
                    e.HasOne(Function(r) r.Categoria).
                        WithMany(Function(c) c.Reclamos).
                        HasForeignKey(Function(r) r.CategoriaID).
                        OnDelete(DeleteBehavior.Restrict)
                    e.HasOne(Function(r) r.Estado).
                        WithMany(Function(s) s.Reclamos).
                        HasForeignKey(Function(r) r.EstadoID).
                        OnDelete(DeleteBehavior.Restrict)
                End Sub)
        End Sub

    End Class

End Namespace
