# Aportes de una asociación de empleados

## Descripción del problema

Aplicación de consola para registrar integrantes de una asociación de empleados y sus aportes mensuales. Permite controlar si cada aporte está al día o pendiente, consultar integrantes y generar un resumen anual con totales y promedios.

Al iniciar se cargan tres empleados de ejemplo con aportes de enero a marzo.

## Estructuras de datos y POO

- `RegistroAporte` es un `struct` que representa el mes, el valor, el código de estado y si el aporte está al día.
- `Empleado` encapsula cédula, nombres, cargo, estado general y condición de al día mediante propiedades con validación.
- `GestorAsociacion` gestiona los datos y las operaciones del sistema.
- El vector `Empleado[]` almacena hasta 30 integrantes y `string[]` contiene los nombres abreviados de los meses.
- Las matrices `decimal[,]` y `RegistroAporte[,]`, de tamaño `[30, 12]`, guardan montos y detalles de cada aporte por empleado y mes.
- `Program` implementa el menú interactivo y el manejo de errores.

El proyecto utiliza arreglos y matrices; no emplea colecciones genéricas.

## Ejecución

Se requiere el SDK de .NET 8. Desde la carpeta del proyecto, ejecutar:

```bash
dotnet run
```

Los valores decimales se ingresan con punto, por ejemplo `25.50`.

## Autor

Octavio Manuel Álvarez Cedeño  
Universidad Estatal Amazónica - Estructura de Datos
