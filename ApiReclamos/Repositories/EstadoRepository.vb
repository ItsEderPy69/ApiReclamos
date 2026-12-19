Imports ApiReclamos.Data
Imports ApiReclamos.Models
Imports Microsoft.EntityFrameworkCore

Namespace Repositories

    Public Class EstadoRepository
        Implements IEstadoRepository

        Private ReadOnly _context As ReclamosDbContext

        Public Sub New(context As ReclamosDbContext)
            _context = context
        End Sub

        Public Async Function GetAllAsync() As Task(Of List(Of EstadoReclamo)) Implements IEstadoRepository.GetAllAsync
            Return Await _context.Estados.AsNoTracking().OrderBy(Function(e) e.EstadoID).ToListAsync()
        End Function

        Public Async Function GetByIdAsync(id As Integer) As Task(Of EstadoReclamo) Implements IEstadoRepository.GetByIdAsync
            Return Await _context.Estados.AsNoTracking().FirstOrDefaultAsync(Function(e) e.EstadoID = id)
        End Function

        Public Async Function GetByDescripcionAsync(descripcion As String) As Task(Of EstadoReclamo) Implements IEstadoRepository.GetByDescripcionAsync
            Return Await _context.Estados.AsNoTracking().FirstOrDefaultAsync(Function(e) e.Descripcion = descripcion)
        End Function

    End Class

End Namespace
