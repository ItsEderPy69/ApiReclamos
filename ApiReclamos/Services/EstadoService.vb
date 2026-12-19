Imports System.Net
Imports ApiReclamos.DTOs
Imports ApiReclamos.Exceptions
Imports ApiReclamos.Repositories

Namespace Services

    Public Class EstadoService
        Implements IEstadoService

        Private ReadOnly _repository As IEstadoRepository

        Public Sub New(repository As IEstadoRepository)
            _repository = repository
        End Sub

        Public Async Function GetAllAsync() As Task(Of List(Of EstadoResponseDto)) Implements IEstadoService.GetAllAsync
            Dim estados = Await _repository.GetAllAsync()
            Return estados.Select(Function(e) Mapper.ToDto(e)).ToList()
        End Function

        Public Async Function GetByIdAsync(id As Integer) As Task(Of EstadoResponseDto) Implements IEstadoService.GetByIdAsync
            Dim estado = Await _repository.GetByIdAsync(id)
            If estado Is Nothing Then
                Throw New ApiException(HttpStatusCode.NotFound, "Estado no encontrado")
            End If
            Return Mapper.ToDto(estado)
        End Function

    End Class

End Namespace
