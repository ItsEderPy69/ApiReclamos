
## Endpoints

| # | Verbo | Ruta | Descripcion | Codigos |
|---|---|---|---|---|
| 1 | GET | `/api/categorias` | Categorias activas | 200 |
| 2 | GET | `/api/categorias/{id}` | Categoria por ID | 200, 404 |
| 3 | GET | `/api/estados` | Todos los estados | 200 |
| 4 | GET | `/api/estados/{id}` | Estado por ID | 200, 404 |
| 5 | POST | `/api/reclamos` | Registrar reclamo | 201, 400 |
| 6 | GET | `/api/reclamos` | Listar reclamos con categoria y estado | 200 |
| 7 | GET | `/api/reclamos/{id}` | Detalle de un reclamo | 200, 404 |

Peticion de ejemplo para `POST /api/reclamos` (todo obligatorio):

```json
{
  "nombreSolicitante": "Juan Perez",
  "documento": "4567890",
  "asunto": "Problema con el servicio",
  "categoriaID": 1,
  "descripcion": "No puedo acceder al servicio solicitado."
}
```
