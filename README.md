# GestionAiAnalyzer

Web API REST en **.NET 10** integrada con **Google Gemini** (`gemini-3.5-flash-lite`) para clasificar, resumir y priorizar tickets de gestión empresarial en JSON estructurado, con validación de entrada, timeouts, manejo de errores (`429`, `5xx`, timeouts) y defensa básica contra *prompt injection*.

## Demo desplegada

- **URL base:** `[https://gestion-ai-analyzer-dotnet.onrender.com](https://gestion-ai-analyzer-dotnet.onrender.com)`
- **Health check:** `GET /health`

## Endpoints

### `GET /health`
Verifica que el servicio esté activo.

### `POST /api/tickets/analizar`
Analiza el texto de un ticket y devuelve clasificación, urgencia, resumen, acción sugerida y estimación de tokens.

**Request (`application/json`):**

```json
{
  "texto": "No puedo emitir factura en el sistema, necesito ayuda urgente con AFIP."
}
```

**Ejemplo de respuesta (`200 OK`):**

```json
{
  "categoria": "Facturación",
  "urgencia": "Alta",
  "resumen": "No puede emitir facturas por un problema urgente con AFIP.",
  "accionSugerida": "Revisar certificado digital y conexión con AFIP.",
  "tokensEstimados": 222
}
```

## Estructura principal

- `Program.cs`: registro de servicios y endpoints Minimal API (`/health`, `/api/tickets/analizar`).
- `Models/AnalisisRequest.cs` y `Models/AnalisisResponse.cs`: DTOs y validaciones.
- `Services/IGeminiService.cs` y `Services/GeminiService.cs`: integración vía `HttpClient`, prompt de sistema endurecido, salida JSON (`application/json`), mapeo de errores y conteo de tokens.
- `GestionAiAnalyzer.http`: peticiones de ejemplo para probar desde VS Code.
- `Dockerfile`: compilación y publicación multi-stage para contenedores.

## Ejecución local

1. Configurar la clave de API con User Secrets (nunca en el repositorio):

```powershell
dotnet user-secrets set "Gemini:ApiKey" "TU_API_KEY"
```

2. Levantar el proyecto:

```powershell
dotnet run
```

3. Probar desde `GestionAiAnalyzer.http` o PowerShell (ajustá el puerto si `Properties/launchSettings.json` usa otro):

```powershell
$body = @{ texto = "No puedo emitir factura en el sistema." } | ConvertTo-Json
Invoke-RestMethod -Method Post `
  -Uri "http://localhost:5000/api/tickets/analizar" `
  -ContentType "application/json" `
  -Body $body
```

## Despliegue en Render (Docker)

- **Runtime:** Docker (`Dockerfile` en la raíz, rama `main`).
- **Variable de entorno:** `Gemini__ApiKey` (doble guion bajo para mapear `Gemini:ApiKey`).
- **Nota del plan Free:** tras períodos de inactividad el contenedor puede suspenderse y tardar unos segundos en responder en frío.