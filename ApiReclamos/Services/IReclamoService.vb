Imports ApiReclamos.DTOs

Namespace Services

    Public Interface IReclamoService
        Function GetAllAsync() As Task(Of List(Of ReclamoResponseDto))
        Function GetByIdAsync(id As Integer) As Task(Of ReclamoResponseDto)
        Function CreateAsync(dto As ReclamoCreateDto) As Task(Of ReclamoResponseDto)
    End Interface

End Namespace
