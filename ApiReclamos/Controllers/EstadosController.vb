Imports ApiReclamos.DTOs
Imports ApiReclamos.Services
Imports Microsoft.AspNetCore.Http
Imports Microsoft.AspNetCore.Mvc

Namespace Controllers

    <ApiController>
    <Route("api/estados")>
    <Produces("application/json")>
    Public Class EstadosController
        Inherits ControllerBase

        Private ReadOnly _service As IEstadoService

        Public Sub New(service As IEstadoService)
            _service = service
        End Sub

        <HttpGet>
        <EndpointSummary("retorna todos los estados")>
        <ProducesResponseType(GetType(List(Of EstadoResponseDto)), StatusCodes.Status200OK)>
        Public Async Function GetAll() As Task(Of IActionResult)
            Return Ok(Await _service.GetAllAsync())
        End Function

        <HttpGet("{id:int}")>
        <EndpointSummary("retorna el estado indicado")>
        <ProducesResponseType(GetType(EstadoResponseDto), StatusCodes.Status200OK)>
        <ProducesResponseType(StatusCodes.Status404NotFound)>
        Public Async Function GetById(id As Integer) As Task(Of IActionResult)
            Return Ok(Await _service.GetByIdAsync(id))
        End Function

    End Class

End Namespace
