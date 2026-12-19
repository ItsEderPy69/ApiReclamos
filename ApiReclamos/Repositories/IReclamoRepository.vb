Imports ApiReclamos.Models

Namespace Repositories

    Public Interface IReclamoRepository
        Function GetAllAsync() As Task(Of List(Of Reclamo))
        Function GetByIdAsync(id As Integer) As Task(Of Reclamo)
        Function SiguienteNumeroAsync() As Task(Of Long)
        Function AddAsync(reclamo As Reclamo) As Task(Of Reclamo)
    End Interface

End Namespace
