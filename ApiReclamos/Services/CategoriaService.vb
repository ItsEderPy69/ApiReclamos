Imports System.Net
Imports ApiReclamos.DTOs
Imports ApiReclamos.Exceptions
Imports ApiReclamos.Repositories

Namespace Services

    Public Class CategoriaService
        Implements ICategoriaService

        Private ReadOnly _repository As ICategoriaRepository

        Public Sub New(repository As ICategoriaRepository)
            _repository = repository
        End Sub

        Public Async Function GetActivasAsync() As Task(Of List(Of CategoriaResponseDto)) Implements ICategoriaService.GetActivasAsync
            Dim categorias = Await _repository.GetActivasAsync()
            Return categorias.Select(Function(c) Mapper.ToDto(c)).ToList()
        End Function

        Public Async Function GetByIdAsync(id As Integer) As Task(Of CategoriaResponseDto) Implements ICategoriaService.GetByIdAsync
            Dim categoria = Await _repository.GetByIdAsync(id)
            If categoria Is Nothing Then
                Throw New ApiException(HttpStatusCode.NotFound, "Categoria no encontrada")
            End If
            Return Mapper.ToDto(categoria)
        End Function

    End Class

End Namespace
