# 🏥 Sistema de Gestión de Turnos Médicos — Clínica "SAN JOSE"

Proyecto académico desarrollado en **C# (.NET 11)** para la asignatura **Estructura de Datos (UEA-L-UFB-032)** — Unidad I: Tipos de datos (Guía de Prácticas #01).

> **Nota de privacidad:** Este es un prototipo académico; utilice únicamente datos ficticios para las pruebas.

---

## 🎯 Problema seleccionado
**B. Turnos de pacientes de una clínica**
- **Datos base:** Cédula ecuatoriana (con validación de dígito verificador), nombres completos, edad, especialidad médica, fecha y hora del turno, valor de consulta, atención prioritaria y estado del turno.
- **Matriz y reporte de resumen:** Matriz semanal de disponibilidad por franja horaria y día laboral, además de estadísticas generales.

---

## ✅ Cumplimiento de la rúbrica

1. **Estructuras de datos de la unidad (sin colecciones dinámicas como `List<T>`):**
   - **Vectores (`[]`):** `Paciente[]`, `TurnoMedico[]`, `string[]` (especialidades) y `TimeSpan[]` (franjas horarias), con redimensionamiento manual en `GestorPacientes` y `GestorTurnos`.
   - **Matriz bidimensional (`[,]`):** `int[,]` en `ReporteTurnos` para representar la disponibilidad semanal (filas = franjas horarias, columnas = días laborales) con códigos `0=Disponible`, `1=Reservado`, `2=Confirmado`, `3=Atendido`.
   - **Registro (`struct`):** `HorarioDisponible` agrupa `Fecha`, `Hora`, `CodigoDisponibilidad` y `CodigoEspecialidad`.
2. **Programación Orientada a Objetos (POO):**
   - Clases con atributos privados y encapsulados: `Paciente`, `TurnoMedico`, `GestorPacientes`, `GestorTurnos`, `GestorArchivos`, `ReporteTurnos`, `MenuPrincipal` y `ConfiguracionSistema`.
3. **Tipos de datos primitivos y conversiones:**
   - Uso de `string`, `int`, `decimal`, `bool`, `char` (`'R'`, `'C'`, `'A'`, `'X'`), `DateTime` y `TimeSpan`.
   - Conversión explícita `(double)` para calcular el porcentaje de ocupación semanal, además de `int.TryParse`, `decimal.TryParse` y `DateTime.TryParseExact`.
4. **Validaciones y control de errores:**
   - Validación de cédula ecuatoriana (10 dígitos + módulo 10), fechas no pasadas, horarios ocupados (marcados con `[X] OCUPADO` en rojo), límite de 2 intentos en cédula, fecha y especialidad con retorno automático al menú principal, y manejo de excepciones con `try-catch`.
5. **Persistencia permanente en archivos:**
   - Almacenamiento local en JSON (`System.Text.Json`) dentro de `DatosClinica/` (`pacientes.json`, `turnos.json`, `especialidades.json`, `configuracion.json`) con guardado seguro y respaldos en `Respaldos/`.

---

## ⚙️ Requisitos y ejecución
- [.NET SDK 11.0](https://dotnet.microsoft.com/) (Windows)

1. Abrir una terminal en la carpeta del proyecto (`cpe01`).
2. Ejecutar:
   ```powershell
   dotnet run
   ```

## 📋 Opciones del menú principal (12 opciones)
1. Registrar paciente  
2. Listar pacientes  
3. Buscar paciente por cédula  
4. Registrar turno médico  
5. Consultar turnos  
6. Modificar turno  
7. Cancelar turno  
8. Confirmar atención  
9. Consultar disponibilidad (Matriz semanal)  
10. Reportes (submenú: por fecha, por especialidad y resumen general)  
11. Respaldar información  
12. Salir del Sistema
