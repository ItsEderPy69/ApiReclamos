Imports System.ComponentModel.DataAnnotations
Imports System.Text.Json.Serialization

Namespace DTOs

    <JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)>
    Public Class ReclamoCreateDto
        <Required(ErrorMessage:="El nombre del solicitante es obligatorio")>
        <StringLength(150, ErrorMessage:="El nombre del solicitante no puede superar 150 caracteres")>
        Public Property NombreSolicitante As String

        <Required(ErrorMessage:="El documento es obligatorio")>
        <StringLength(30, ErrorMessage:="El documento no puede superar 30 caracteres")>
        Public Property Documento As String

        <Required(ErrorMessage:="El asunto es obligatorio")>
        <StringLength(150, ErrorMessage:="El asunto no puede superar 150 caracteres")>
        Public Property Asunto As String

        <Range(1, Integer.MaxValue, ErrorMessage:="La categoria es obligatoria")>
        Public Property CategoriaID As Integer

        <Required(ErrorMessage:="La descripcion es obligatoria")>
        Public Property Descripcion As String
    End Class

    Public Class ReclamoResponseDto
        Public Property ReclamoID As Integer
        Public Property NumeroReclamo As String
        Public Property NombreSolicitante As String
        Public Property Documento As String
        Public Property Asunto As String
        Public Property CategoriaID As Integer
        Public Property NombreCategoria As String
        Public Property Descripcion As String
        Public Property EstadoID As Integer
        Public Property NombreEstado As String
        Public Property FechaRegistro As DateTime
    End Class

End Namespace
