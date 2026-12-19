Imports ApiReclamos.DTOs
Imports ApiReclamos.Services
Imports Microsoft.AspNetCore.Http
Imports Microsoft.AspNetCore.Mvc

Namespace Controllers

    <ApiController>
    <Route("api/reclamos")>
    <Produces("application/json")>
    Public Class ReclamosController
        Inherits ControllerBase

        Private ReadOnly _service As IReclamoService

        Public Sub New(service As IReclamoService)
            _service = service
        End Sub

        <HttpPost>
        <EndpointSummary("retorna el reclamo registrado con numero, estado Pendiente y fecha asignados")>
        <ProducesResponseType(GetType(ReclamoResponseDto), StatusCodes.Status201Created)>
        <ProducesResponseType(StatusCodes.Status400BadRequest)>
        Public Async Function Create(<FromBody> dto As ReclamoCreateDto) As Task(Of IActionResult)
            Dim creado = Await _service.CreateAsync(dto)
            Return CreatedAtAction(NameOf(GetById), New With {.id = creado.ReclamoID}, creado)
        End Function

        <HttpGet>
        <EndpointSummary("retorna todos los reclamos con nombre de categoria y estado")>
        <ProducesResponseType(GetType(List(Of ReclamoResponseDto)), StatusCodes.Status200OK)>
        Public Async Function GetAll() As Task(Of IActionResult)
            Return Ok(Await _service.GetAllAsync())
        End Function

        <HttpGet("{id:int}")>
        <EndpointSummary("retorna el detalle completo del reclamo indicado")>
        <ProducesResponseType(GetType(ReclamoResponseDto), StatusCodes.Status200OK)>
        <ProducesResponseType(StatusCodes.Status404NotFound)>
        Public Async Function GetById(id As Integer) As Task(Of IActionResult)
            Return Ok(Await _service.GetByIdAsync(id))
        End Function

    End Class

End Namespace
