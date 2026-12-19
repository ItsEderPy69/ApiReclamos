Imports ApiReclamos.DTOs
Imports ApiReclamos.Models

Namespace Services

    Friend Module Mapper

        Public Function ToDto(c As CategoriaReclamo) As CategoriaResponseDto
            Return New CategoriaResponseDto With {
                .CategoriaID = c.CategoriaID, .Nombre = c.Nombre, .Descripcion = c.Descripcion, .Estado = c.Estado}
        End Function

        Public Function ToDto(e As EstadoReclamo) As EstadoResponseDto
            Return New EstadoResponseDto With {.EstadoID = e.EstadoID, .Descripcion = e.Descripcion}
        End Function

        Public Function ToDto(r As Reclamo) As ReclamoResponseDto
            Return New ReclamoResponseDto With {
                .ReclamoID = r.ReclamoID,
                .NumeroReclamo = r.NumeroReclamo,
                .NombreSolicitante = r.NombreSolicitante,
                .Documento = r.Documento,
                .Asunto = r.Asunto,
                .CategoriaID = r.CategoriaID,
                .NombreCategoria = r.Categoria.Nombre,
                .Descripcion = r.Descripcion,
                .EstadoID = r.EstadoID,
                .NombreEstado = r.Estado.Descripcion,
                .FechaRegistro = r.FechaRegistro}
        End Function

    End Module

End Namespace
