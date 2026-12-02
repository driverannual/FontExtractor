<p align="center">
  <a href="README.md">Português (Brasil)</a> ·
  <a href="README.en.md">English</a> ·
  <strong>Español</strong> ·
  <a href="README.zh-CN.md">简体中文</a>
</p>

# FontExtractor

> [!IMPORTANT]
> **Aviso sobre el uso de Inteligencia Artificial:** Este proyecto fue desarrollado con la ayuda de Inteligencia Artificial (específicamente Gemini 4 Neon) en la escritura y estructuración del código. Todo el código fuente es abierto para auditoría, revisión y mejoras de la comunidad.

**FontExtractor** es una aplicación de escritorio nativa para Windows (WinUI 3 / .NET 8) creada para previsualizar, seleccionar y organizar localmente fuentes sincronizadas mediante Adobe Creative Cloud.

![image](fontExtractor.png)

---

## Características

- **Interfaz nativa de Windows 11:** Construida en WinUI 3 con efecto Mica, barra de título integrada y diseño dividido (lista de familias a la izquierda y vista previa ampliada a la derecha).
- **Vista previa en tiempo real:** Prueba cualquier peso, estilo (Italic/Oblique) y ancho (Condensed/Extended) con texto personalizable, control de tamaño y mapa de caracteres completo.
- **Organización automática:** Exporta solo las fuentes seleccionadas, agrupadas automáticamente en subcarpetas por familia.
- **Detección inteligente:** Escanea todas las unidades del equipo para localizar instalaciones de Adobe Fonts (`CoreSync\plugins\livetype`) o permite seleccionar la carpeta manualmente.
- **Multilingüe:** Interfaz disponible en Portugués (Brasil), Inglés, Español y Chino Simplificado, con cambio instantáneo.
- **Ejecutable único portátil:** Disponible en un `.exe` independiente para `x64`, `ARM64` y `x86`. Los archivos de ejecución se extraen en `%TEMP%` durante el uso y se eliminan automáticamente al cerrar la aplicación.

---

## Descarga

Descarga el ejecutable correspondiente a la arquitectura de tu Windows desde la pestaña **[Releases](https://github.com/driverannual/FontExtractor/releases)**:

- `FontExtractor-v1.0.0-win-x64.exe` (PCs con Windows de 64 bits estándar)
- `FontExtractor-v1.0.0-win-arm64.exe` (PCs con Windows ARM64 / Snapdragon)
- `FontExtractor-v1.0.0-win-x86.exe` (Windows de 32 bits)

---

## Cómo compilar desde el código fuente

### Requisitos previos
- Windows 10 (1809+) o Windows 11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (`8.0.402` o superior)

### Ejecutar en modo de desarrollo
```powershell
dotnet run .\FontExtractor.csproj -p:Platform=x64
```

### Generar el paquete de releases (ejecutables independientes para x64, ARM64 y x86)
```powershell
.\build-releases.ps1 -Version "1.0.0"
```

Los ejecutables finales y el archivo `SHA256SUMS.txt` se generarán en la carpeta `Releases\v1.0.0\`. Para guardarlos en otro directorio:

```powershell
.\build-releases.ps1 -Version "1.0.0" -OutputRoot "C:\Ruta\De\Salida"
```

---

## Información Legal

**FontExtractor** es un proyecto independiente de código abierto, sin ningún vínculo, patrocinio ni respaldo de Adobe Inc. Adobe, Creative Cloud y Adobe Fonts son marcas registradas de Adobe Inc. en Estados Unidos y otros países.

Los archivos de fuentes accedidos localmente siguen sujetos a los términos de licencia de sus respectivas fundiciones tipográficas y plataformas de origen. El uso, respaldo o redistribución de estos archivos es responsabilidad exclusiva del usuario.

---

## Licencia

Distribuido bajo la licencia **MIT**. Consulta el archivo [LICENSE](LICENSE) para más detalles.

Creado por **[driverannual](https://github.com/driverannual)**.