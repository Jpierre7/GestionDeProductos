# Gestión de Productos (.NET 8.0) 

Este proyecto es para listar y agregar productos. Funciona con mongodb y datos en memoria. 

1. El backend esta en la carpeta Data.
2. El frontend esta en la carpeta Pages.
3. El tests en la carpeta Tests.

## Cómo usar rápido (sin Mongo)
1. Abre terminal en la carpeta del proyecto (contiene BlazorApp/ y Tests/).
2. Ejecuta:
   ```bash
   cd BlazorApp
   dotnet restore
   dotnet run
   ```
3. Abre http://localhost:5000 (o el puerto que muestre la consola).

## Activar MongoDB (si lo instalas o lo corres en Docker)
- En `BlazorApp/appsettings.json` pon "UseMongo": true
- Asegúrate que MongoDB esté en mongodb://localhost:27017
- Ejecuta la app como antes; ahora el servicio usará Mongo.

## Script SQL

El script esta en la carpeta Sql el script trata de crear una tabla y hacer una consulta select a la tabla creada con un filtro que se pide en el examen.

## Ejecutar tests
```bash
cd Tests
dotnet test
```
