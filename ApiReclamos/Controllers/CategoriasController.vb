Imports ApiReclamos.DTOs
Imports ApiReclamos.Services
Imports Microsoft.AspNetCore.Http
Imports Microsoft.AspNetCore.Mvc

Namespace Controllers

    <ApiController>
    <Route("api/categorias")>
    <Produces("application/json")>
    Public Class CategoriasController
        Inherits ControllerBase

        Private ReadOnly _service As ICategoriaService

        Public Sub New(service As ICategoriaService)
            _service = service
        End Sub

        <HttpGet>
        <EndpointSummary("retorna todas las categorias activas")>
        <ProducesResponseType(GetType(List(Of CategoriaResponseDto)), StatusCodes.Status200OK)>
        Public Async Function GetActivas() As Task(Of IActionResult)
            Return Ok(Await _service.GetActivasAsync())
        End Function

        <HttpGet("{id:int}")>
        <EndpointSummary("retorna la categoria indicada")>
        <ProducesResponseType(GetType(CategoriaResponseDto), StatusCodes.Status200OK)>
        <ProducesResponseType(StatusCodes.Status404NotFound)>
        Public Async Function GetById(id As Integer) As Task(Of IActionResult)
            Return Ok(Await _service.GetByIdAsync(id))
        End Function

    End Class

End Namespace
