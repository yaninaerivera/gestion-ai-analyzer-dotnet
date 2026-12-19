# GestionAiAnalyzer

Web API REST en **.NET 10** integrada con **Google Gemini** para clasificar, resumir y priorizar tickets de gestión empresarial en JSON estructurado, con validación de entrada, timeouts, manejo de errores y defensa básica contra *prompt injection*.

## Demo desplegada

- **URL base:** `https://gestion-ai-analyzer-dotnet.onrender.com`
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

Ejemplo de respuesta (200 OK):

{
  "categoria": "Facturación",
  "urgencia": "Alta",
  "resumen": "El usuario no puede emitir facturas en el sistema debido a un inconveniente urgente relacionado con AFIP.",
  "accionSugerida": "Verificar el estado del certificado digital y la conexión con los servicios web de AFIP.",
  "tokensEstimados": 222
}