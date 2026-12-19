Imports ApiReclamos.Data
Imports ApiReclamos.Models
Imports Microsoft.EntityFrameworkCore

Namespace Repositories

    Public Class CategoriaRepository
        Implements ICategoriaRepository

        Private ReadOnly _context As ReclamosDbContext

        Public Sub New(context As ReclamosDbContext)
            _context = context
        End Sub

        Public Async Function GetActivasAsync() As Task(Of List(Of CategoriaReclamo)) Implements ICategoriaRepository.GetActivasAsync
            Return Await _context.Categorias.AsNoTracking().
                Where(Function(c) c.Estado).
                OrderBy(Function(c) c.CategoriaID).
                ToListAsync()
        End Function

        Public Async Function GetByIdAsync(id As Integer) As Task(Of CategoriaReclamo) Implements ICategoriaRepository.GetByIdAsync
            Return Await _context.Categorias.AsNoTracking().FirstOrDefaultAsync(Function(c) c.CategoriaID = id)
        End Function

    End Class

End Namespace
