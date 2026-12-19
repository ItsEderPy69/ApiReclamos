Imports ApiReclamos.DTOs

Namespace Services

    Public Interface ICategoriaService
        Function GetActivasAsync() As Task(Of List(Of CategoriaResponseDto))
        Function GetByIdAsync(id As Integer) As Task(Of CategoriaResponseDto)
    End Interface

End Namespace
