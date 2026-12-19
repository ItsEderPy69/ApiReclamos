Imports System.Net
Imports ApiReclamos.DTOs
Imports ApiReclamos.Exceptions
Imports ApiReclamos.Models
Imports ApiReclamos.Repositories

Namespace Services

    Public Class ReclamoService
        Implements IReclamoService

        Private Const EstadoInicial As String = "Pendiente"

        Private ReadOnly _reclamos As IReclamoRepository
        Private ReadOnly _categorias As ICategoriaRepository
        Private ReadOnly _estados As IEstadoRepository

        Public Sub New(reclamos As IReclamoRepository, categorias As ICategoriaRepository, estados As IEstadoRepository)
            _reclamos = reclamos
            _categorias = categorias
            _estados = estados
        End Sub

        Public Async Function GetAllAsync() As Task(Of List(Of ReclamoResponseDto)) Implements IReclamoService.GetAllAsync
            Dim lista = Await _reclamos.GetAllAsync()
            Return lista.Select(Function(r) Mapper.ToDto(r)).ToList()
        End Function

        Public Async Function GetByIdAsync(id As Integer) As Task(Of ReclamoResponseDto) Implements IReclamoService.GetByIdAsync
            Dim reclamo = Await _reclamos.GetByIdAsync(id)
            If reclamo Is Nothing Then
                Throw New ApiException(HttpStatusCode.NotFound, "Reclamo no encontrado")
            End If
            Return Mapper.ToDto(reclamo)
        End Function

        Public Async Function CreateAsync(dto As ReclamoCreateDto) As Task(Of ReclamoResponseDto) Implements IReclamoService.CreateAsync
            Dim categoria = Await _categorias.GetByIdAsync(dto.CategoriaID)
            If categoria Is Nothing Then
                Throw New ApiException(HttpStatusCode.BadRequest, "La categoria indicada no existe")
            End If
            If Not categoria.Estado Then
                Throw New ApiException(HttpStatusCode.BadRequest, "La categoria indicada no esta activa")
            End If

            Dim estado = Await _estados.GetByDescripcionAsync(EstadoInicial)
            If estado Is Nothing Then
                Throw New ApiException(HttpStatusCode.InternalServerError, "Estado inicial no configurado")
            End If

            Dim fecha = DateTime.Now
            Dim numero = Await _reclamos.SiguienteNumeroAsync()

            Dim reclamo As New Reclamo With {
                .NumeroReclamo = $"REC-{fecha.Year}-{numero:D6}",
                .NombreSolicitante = dto.NombreSolicitante.Trim(),
                .Documento = dto.Documento.Trim(),
                .Asunto = dto.Asunto.Trim(),
                .CategoriaID = categoria.CategoriaID,
                .Descripcion = dto.Descripcion.Trim(),
                .EstadoID = estado.EstadoID,
                .FechaRegistro = fecha}

            Await _reclamos.AddAsync(reclamo)
            Return Await GetByIdAsync(reclamo.ReclamoID)
        End Function

    End Class

End Namespace
