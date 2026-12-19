Imports System.Data
Imports ApiReclamos.Data
Imports ApiReclamos.Models
Imports Microsoft.Data.SqlClient
Imports Microsoft.EntityFrameworkCore

Namespace Repositories

    Public Class ReclamoRepository
        Implements IReclamoRepository

        Private ReadOnly _context As ReclamosDbContext

        Public Sub New(context As ReclamosDbContext)
            _context = context
        End Sub

        Public Async Function GetAllAsync() As Task(Of List(Of Reclamo)) Implements IReclamoRepository.GetAllAsync
            Return Await _context.Reclamos.AsNoTracking().
                Include(Function(r) r.Categoria).
                Include(Function(r) r.Estado).
                OrderBy(Function(r) r.ReclamoID).
                ToListAsync()
        End Function

        Public Async Function GetByIdAsync(id As Integer) As Task(Of Reclamo) Implements IReclamoRepository.GetByIdAsync
            Return Await _context.Reclamos.AsNoTracking().
                Include(Function(r) r.Categoria).
                Include(Function(r) r.Estado).
                FirstOrDefaultAsync(Function(r) r.ReclamoID = id)
        End Function

        Public Async Function SiguienteNumeroAsync() As Task(Of Long) Implements IReclamoRepository.SiguienteNumeroAsync
            Dim salida As New SqlParameter("@numero", SqlDbType.BigInt) With {.Direction = ParameterDirection.Output}
            Await _context.Database.ExecuteSqlRawAsync("SET @numero = NEXT VALUE FOR dbo.SeqNumeroReclamo", salida)
            Return CLng(salida.Value)
        End Function

        Public Async Function AddAsync(reclamo As Reclamo) As Task(Of Reclamo) Implements IReclamoRepository.AddAsync
            _context.Reclamos.Add(reclamo)
            Await _context.SaveChangesAsync()
            Return reclamo
        End Function

    End Class

End Namespace
