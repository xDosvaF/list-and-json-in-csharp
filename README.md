# Lista de tareas en C# con JSON

Aplicación de línea de comandos (CLI) para gestionar tareas, guardadas en un archivo JSON. Es un proyecto de aprendizaje para practicar listas, serialización y deserialización con `System.Text.Json` y manejo de archivos en C#.

## Funcionalidades

- Agregar tareas
- Listar todas las tareas o filtrarlas por estado
- Actualizar la descripción de una tarea
- Cambiar el estado de una tarea
- Persistencia de los datos en `myJson.json`

## Requisitos

- [SDK de .NET 10](https://dotnet.microsoft.com/download)

## Instalación

```bash
git clone https://github.com/xDosvaF/list-and-json-in-csharp.git
cd list-and-json-in-csharp
dotnet build
```

## Uso

```bash
dotnet run -- <comando> [argumentos]
```

| Comando | Descripción | Ejemplo |
|---|---|---|
| `add <descripción>` | Agrega una tarea nueva | `dotnet run -- add Preparar mi cena` |
| `list` | Muestra todas las tareas | `dotnet run -- list` |
| `list <estado>` | Muestra las tareas con ese estado | `dotnet run -- list por_hacer` |
| `update <id> <descripción>` | Cambia la descripción de una tarea | `dotnet run -- update 2 Preparar el almuerzo` |
| `state <id> <estado>` | Cambia el estado de una tarea | `dotnet run -- state 1 realizado` |

### Estados

| Estado | Valor en el JSON |
|---|---|
| `por_hacer` (inicial) | `0` |
| `en_progreso` | `1` |
| `realizado` | `2` |

## Formato de los datos

```json
[
  {
    "WorkId": 1,
    "Description": "Programar todo el dia",
    "CreatedAt": "2026-12-24T18:01:03.8445716-06:00",
    "UpdateAt": "2026-12-24T18:02:21.8008529-06:00",
    "State": 1
  }
]
```

El archivo `myJson.json` se busca en la carpeta desde la que ejecutas el programa. Si no existe, se crea vacío.

## Estructura del proyecto

| Archivo | Contenido |
|---|---|
| `Program.cs` | Punto de entrada y lectura de los comandos |
| `WorkStorage.cs` | Operaciones sobre la lista, carga y guardado del JSON |
| `Work.cs` | Modelo de una tarea y sus estados |
| `myJson.json` | Datos guardados |

## Posibles mejoras

- Agregar un comando para eliminar tareas
- Validar que `update` y `state` reciban todos sus argumentos
- Evitar que se agreguen tareas con la descripción vacía

## Url del proyecto
- https://github.com/xDosvaF/list-and-json-in-csharp
