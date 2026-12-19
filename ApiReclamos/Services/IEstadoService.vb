Imports ApiReclamos.DTOs

Namespace Services

    Public Interface IEstadoService
        Function GetAllAsync() As Task(Of List(Of EstadoResponseDto))
        Function GetByIdAsync(id As Integer) As Task(Of EstadoResponseDto)
    End Interface

End Namespace
