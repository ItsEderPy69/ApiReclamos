Imports ApiReclamos.Data
Imports ApiReclamos.Middleware
Imports ApiReclamos.Repositories
Imports ApiReclamos.Services
Imports Microsoft.AspNetCore.Builder
Imports Microsoft.AspNetCore.Mvc
Imports Microsoft.EntityFrameworkCore
Imports Microsoft.Extensions.Configuration
Imports Microsoft.Extensions.DependencyInjection
Imports Microsoft.Extensions.Hosting

Public Module Program

    Public Sub Main(args As String())
        Dim builder = WebApplication.CreateBuilder(args)

        Dim connectionString = builder.Configuration.GetConnectionString("ReclamosDB")
        builder.Services.AddDbContext(Of ReclamosDbContext)(
            Sub(options As DbContextOptionsBuilder)
                options.UseSqlServer(connectionString)
            End Sub)

        builder.Services.AddScoped(Of ICategoriaRepository, CategoriaRepository)()
        builder.Services.AddScoped(Of IEstadoRepository, EstadoRepository)()
        builder.Services.AddScoped(Of IReclamoRepository, ReclamoRepository)()
        builder.Services.AddScoped(Of ICategoriaService, CategoriaService)()
        builder.Services.AddScoped(Of IEstadoService, EstadoService)()
        builder.Services.AddScoped(Of IReclamoService, ReclamoService)()

        builder.Services.AddControllers().ConfigureApiBehaviorOptions(
            Sub(options As ApiBehaviorOptions)
                options.InvalidModelStateResponseFactory =
                    Function(contexto As ActionContext) As IActionResult
                        Dim mensajes = contexto.ModelState.Values.
                            SelectMany(Function(v) v.Errors).
                            Select(Function(e) Traducir(e.ErrorMessage))
                        Return New BadRequestObjectResult(New With {.statusCode = 400, .message = String.Join(". ", mensajes)})
                    End Function
            End Sub)
        builder.Services.AddEndpointsApiExplorer()
        builder.Services.AddSwaggerGen()

        Dim app = builder.Build()

        app.UseMiddleware(Of ExceptionMiddleware)()

        app.UseSwagger()
        app.UseSwaggerUI()
        app.MapControllers()

        app.Run()
    End Sub

    Private Function Traducir(mensaje As String) As String
        If String.IsNullOrWhiteSpace(mensaje) Then
            Return "Solicitud invalida"
        End If
        If mensaje.Contains("could not be mapped") Then
            Return "La solicitud contiene campos no permitidos, como estado o fecha de registro"
        End If
        Return mensaje
    End Function

End Module
