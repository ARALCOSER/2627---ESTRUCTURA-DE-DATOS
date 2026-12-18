using System.Globalization;
using cpe01.Configuration;
using cpe01.Models;
using cpe01.Persistence;
using cpe01.Services;

namespace cpe01.UI
{
    /// <summary>
    /// Interfaz de consola en español con las 14 opciones del Sistema de Gestión de Turnos Médicos.
    /// </summary>
    public class MenuPrincipal
    {
        private readonly ConfiguracionSistema _config;
        private readonly string[] _especialidades;
        private readonly GestorArchivos _gestorArchivos;
        private readonly GestorPacientes _gestorPacientes;
        private readonly GestorTurnos _gestorTurnos;
        private readonly ReporteTurnos _reporteTurnos;

        public MenuPrincipal(
            ConfiguracionSistema config,
            string[] especialidades,
            GestorArchivos gestorArchivos,
            GestorPacientes gestorPacientes,
            GestorTurnos gestorTurnos,
            ReporteTurnos reporteTurnos)
        {
            _config = config;
            _especialidades = especialidades;
            _gestorArchivos = gestorArchivos;
            _gestorPacientes = gestorPacientes;
            _gestorTurnos = gestorTurnos;
            _reporteTurnos = reporteTurnos;
        }

        public void Ejecutar()
        {
            bool salir = false;
            while (!salir)
            {
                MostrarEncabezado();
                Console.WriteLine();
                Console.WriteLine(" 1. Registrar paciente");
                Console.WriteLine(" 2. Listar pacientes");
                Console.WriteLine(" 3. Buscar paciente por cedula");
                Console.WriteLine(" 4. Registrar turno medico");
                Console.WriteLine(" 5. Consultar turnos");
                Console.WriteLine(" 6. Modificar turno");
                Console.WriteLine(" 7. Cancelar turno");
                Console.WriteLine(" 8. Confirmar atencion");
                Console.WriteLine(" 9. Consultar disponibilidad (Matriz semanal)");
                Console.WriteLine("10. Reportes");
                Console.WriteLine("11. Respaldar informacion");
                Console.WriteLine("12. Salir del Sistema");
                Console.WriteLine("============================================================");
                Console.Write("Seleccione una opcion (1-12) ->: ");

                string? opcion = Console.ReadLine()?.Trim();
                Console.WriteLine();

                bool volverDirecto = false;
                try
                {
                    switch (opcion)
                    {
                        case "1": OpcionRegistrarPaciente(); break;
                        case "2": OpcionListarPacientes(); break;
                        case "3": OpcionBuscarPaciente(); break;
                        case "4": OpcionRegistrarTurno(); break;
                        case "5": OpcionConsultarTurnos(); break;
                        case "6": OpcionModificarTurno(); break;
                        case "7": OpcionCancelarTurno(); break;
                        case "8": OpcionConfirmarAtencion(); break;
                        case "9": OpcionConsultarDisponibilidadMatriz(); break;
                        case "10":
                            OpcionSubmenuReportes();
                            volverDirecto = true;
                            break;
                        case "11": OpcionRespaldarInformacion(); break;
                        case "12":
                            salir = true;
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("Datos verificados y guardados. Saliendo del sistema...");
                            Console.ResetColor();
                            break;
                        default:
                            MostrarError("Opción inválida. Ingrese un número del 1 al 12.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    MostrarError(ex.Message);
                }

                if (!salir && !volverDirecto)
                {
                    Console.WriteLine("\nPresione cualquier tecla para volver al menú...");
                    Console.ReadKey(true);
                }
            }
        }

        private void MostrarEncabezado()
        {
            Console.Write("\x1b[3J");
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("============================================================");
            Console.WriteLine("    SISTEMA DE GESTION DE TURNOS MEDICOS - CLINICA SAN JOSE ");
            Console.WriteLine("============================================================");
            Console.ResetColor();
        }

        private void OpcionRegistrarPaciente()
        {
            Console.WriteLine("--- REGISTRAR PACIENTE ---");
            string cedula = LeerTexto("Cedula (10 digitos): ", Paciente.ValidarCedulaEcuatoriana,
                "Cédula inválida. Verifique los 10 dígitos y el dígito verificador.", maxIntentos: 2);
            string nombres = LeerTexto("Nombres completos: ", s => !string.IsNullOrWhiteSpace(s),
                "El nombre no puede estar vacío.");
            int edad = LeerEntero($"Edad (0 - {_config.EdadMaximaPaciente}): ", 0, _config.EdadMaximaPaciente);

            var paciente = new Paciente(cedula, nombres, edad);
            _gestorPacientes.RegistrarPaciente(paciente);
            MostrarExito($"Paciente '{paciente.NombresCompletos}' registrado y guardado.");
        }

        private void OpcionListarPacientes()
        {
            Console.WriteLine("--- LISTADO DE PACIENTES ---");
            Paciente[] pacientes = _gestorPacientes.ObtenerTodos();
            if (pacientes.Length == 0)
            {
                Console.WriteLine("No hay pacientes registrados.");
                return;
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"{"Cédula",-12} | {"Nombres Completos",-30} | {"Edad",-4}");
            Console.ResetColor();
            Console.WriteLine(new string('-', 54));
            foreach (var p in pacientes)
            {
                Console.WriteLine($"{p.Cedula,-12} | {p.NombresCompletos,-30} | {p.Edad,-4}");
            }
        }

        private void OpcionBuscarPaciente()
        {
            Console.WriteLine("--- BUSCAR PACIENTE POR CÉDULA ---");
            string cedula = LeerTexto("Ingrese cédula (10 dígitos): ", s => s.Length == 10, "Debe ingresar 10 dígitos.", maxIntentos: 2);
            Paciente? p = _gestorPacientes.BuscarPorCedula(cedula);

            if (p == null)
            {
                Console.WriteLine("Paciente no encontrado.");
                return;
            }

            Console.WriteLine($"Cédula:  {p.Cedula}");
            Console.WriteLine($"Nombres: {p.NombresCompletos}");
            Console.WriteLine($"Edad:    {p.Edad} años");
        }

        private void OpcionRegistrarTurno()
        {
            Console.WriteLine("--- REGISTRAR TURNO MÉDICO ---");
            string cedula = LeerTexto("Cédula del paciente: ", Paciente.ValidarCedulaEcuatoriana, "Cédula inválida.", maxIntentos: 2);
            Paciente? p = _gestorPacientes.BuscarPorCedula(cedula);
            if (p == null)
                throw new InvalidOperationException("El paciente no está registrado. Regístrelo primero en la opción 1.");

            string especialidad = SeleccionarEspecialidad();
            DateTime fecha = LeerFecha("Fecha del turno (dd/MM/yyyy): ", permitirPasadas: false);
            TimeSpan hora = SeleccionarFranjaHoraria(especialidad, fecha);
            decimal valor = LeerDecimal("Valor de la consulta (USD): ", 0m, 10000m);
            bool prioritaria = LeerSiNo("¿Atención prioritaria? (S/N): ");

            TurnoMedico turno = _gestorTurnos.RegistrarTurno(cedula, fecha, hora, especialidad, valor, prioritaria);
            MostrarExito($"Turno #{turno.IdTurno} reservado para {p.NombresCompletos} el {fecha:dd/MM/yyyy} a las {hora:hh\\:mm}.");
        }

        private void OpcionConsultarTurnos()
        {
            Console.WriteLine("--- CONSULTAR TURNOS ---");
            Console.WriteLine("1. Ver todos");
            Console.WriteLine("2. Buscar por cédula");
            int op = LeerEntero("Opción: ", 1, 2);

            TurnoMedico[] lista = op == 1
                ? _gestorTurnos.ObtenerTodos()
                : _gestorTurnos.ConsultarPorCedula(LeerTexto("Cédula: ", s => s.Length == 10, "Ingrese 10 dígitos.", maxIntentos: 2));

            ImprimirTablaTurnos(lista);
        }

        private void OpcionModificarTurno()
        {
            Console.WriteLine("--- MODIFICAR TURNO ---");
            int id = LeerEntero("ID del turno a modificar: ", 1, int.MaxValue);
            string nuevaEsp = SeleccionarEspecialidad();
            DateTime nuevaFecha = LeerFecha("Nueva fecha (dd/MM/yyyy): ", permitirPasadas: false);
            TimeSpan nuevaHora = SeleccionarFranjaHoraria(nuevaEsp, nuevaFecha, id);

            _gestorTurnos.ModificarTurno(id, nuevaFecha, nuevaHora, nuevaEsp);
            MostrarExito($"Turno #{id} modificado correctamente.");
        }

        private void OpcionCancelarTurno()
        {
            Console.WriteLine("--- CANCELAR TURNO ---");
            int id = LeerEntero("ID del turno a cancelar: ", 1, int.MaxValue);
            if (!LeerSiNo($"¿Confirma que desea cancelar el turno #{id}? (S/N): "))
            {
                Console.WriteLine("Operación cancelada por el usuario.");
                return;
            }

            _gestorTurnos.CancelarTurno(id);
            MostrarExito($"Turno #{id} cancelado. El horario ha sido liberado.");
        }

        private void OpcionConfirmarAtencion()
        {
            Console.WriteLine("--- CONFIRMAR / ATENDER TURNO ---");
            int id = LeerEntero("ID del turno: ", 1, int.MaxValue);
            Console.WriteLine("1. Confirmar turno (C)");
            Console.WriteLine("2. Marcar como Atendido (A)");
            int op = LeerEntero("Seleccione acción: ", 1, 2);

            char nuevoEstado = op == 1 ? 'C' : 'A';
            _gestorTurnos.CambiarEstadoAtencion(id, nuevoEstado);
            MostrarExito($"Turno #{id} actualizado a estado '{nuevoEstado}'.");
        }

        private void OpcionConsultarDisponibilidadMatriz()
        {
            Console.WriteLine("--- MATRIZ DE DISPONIBILIDAD SEMANAL ---");
            int espIdx = SeleccionarIndiceEspecialidad();
            string especialidad = _especialidades[espIdx];
            DateTime fechaRef = LeerFecha("Ingrese cualquier fecha de la semana a consultar (dd/MM/yyyy): ", permitirPasadas: true);

            // Calcular el lunes de esa semana
            int diff = (7 + (fechaRef.DayOfWeek - DayOfWeek.Monday)) % 7;
            DateTime lunes = fechaRef.AddDays(-diff).Date;

            int[,] matriz = _reporteTurnos.ConstruirMatrizSemanal(lunes, especialidad, espIdx, _gestorTurnos.ObtenerTodos(), out _);
            TimeSpan[] franjas = _reporteTurnos.GenerarFranjasHorarias();

            Console.WriteLine($"\nEspecialidad: {especialidad} | Semana del {lunes:dd/MM/yyyy}");
            Console.Write("Hora   | ");
            for (int d = 0; d < _config.DiasLaboralesSemana; d++)
                Console.Write($"{lunes.AddDays(d):ddd dd/MM} | ");
            Console.WriteLine("\n" + new string('-', 72));

            for (int f = 0; f < matriz.GetLength(0); f++)
            {
                Console.Write($"{franjas[f]:hh\\:mm}  | ");
                for (int c = 0; c < matriz.GetLength(1); c++)
                {
                    string texto = matriz[f, c] switch
                    {
                        0 => " 0:Libre  ",
                        1 => " 1:Reserv ",
                        2 => " 2:Confir ",
                        3 => " 3:Atend  ",
                        _ => " ?        "
                    };
                    Console.Write($"{texto} | ");
                }
                Console.WriteLine();
            }
            Console.WriteLine("\nLeyenda: 0=Disponible | 1=Reservado | 2=Confirmado | 3=Atendido");
        }

        private void OpcionSubmenuReportes()
        {
            while (true)
            {
                MostrarEncabezado();
                Console.WriteLine("\n--- SUBMENÚ DE REPORTES ---\n");
                Console.WriteLine("1. Reporte de turnos por fecha");
                Console.WriteLine("2. Reporte por especialidad");
                Console.WriteLine("3. Resumen general");
                Console.WriteLine("4. Volver al menú principal");
                Console.WriteLine("============================================================");
                Console.Write("Seleccione una opción (1-4): ");

                string? op = Console.ReadLine()?.Trim();
                Console.WriteLine();

                try
                {
                    switch (op)
                    {
                        case "1": OpcionReportePorFecha(); break;
                        case "2": OpcionReportePorEspecialidad(); break;
                        case "3": OpcionResumenGeneral(); break;
                        case "4": return;
                        default:
                            MostrarError("Opción inválida. Ingrese un número del 1 al 4.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    MostrarError(ex.Message);
                }

                Console.WriteLine("\nPresione cualquier tecla para continuar...");
                Console.ReadKey(true);
            }
        }

        private void OpcionReportePorFecha()
        {
            Console.WriteLine("--- REPORTE DE TURNOS POR FECHA ---");
            DateTime fecha = LeerFecha("Fecha (dd/MM/yyyy): ", permitirPasadas: true);
            TurnoMedico[] turnos = _gestorTurnos.ConsultarPorFecha(fecha);
            ImprimirTablaTurnos(turnos);
        }

        private void OpcionReportePorEspecialidad()
        {
            Console.WriteLine("--- REPORTE POR ESPECIALIDAD ---");
            string esp = SeleccionarEspecialidad();
            TurnoMedico[] turnos = _gestorTurnos.ConsultarPorEspecialidad(esp);
            ImprimirTablaTurnos(turnos);
        }

        private void OpcionResumenGeneral()
        {
            Console.WriteLine("--- RESUMEN GENERAL DEL SISTEMA ---");
            var res = _reporteTurnos.CalcularResumenGeneral(_gestorPacientes.Cantidad, _gestorTurnos.ObtenerTodos(), _especialidades.Length);

            Console.WriteLine($"Total de pacientes registrados: {res.totalPacientes}");
            Console.WriteLine($"Total de citas históricas:      {res.totalCitas}");
            Console.WriteLine($"  - Reservadas (R):             {res.reservadas}");
            Console.WriteLine($"  - Confirmadas (C):            {res.confirmadas}");
            Console.WriteLine($"  - Atendidas (A):              {res.atendidas}");
            Console.WriteLine($"  - Canceladas (X):             {res.canceladas}");
            Console.WriteLine($"Citas con atención prioritaria: {res.prioritarias}");
            Console.WriteLine($"Horarios libres (capacidad sem):{res.horariosLibresSemana}");
            Console.WriteLine($"Porcentaje de ocupación semanal: {res.porcentajeOcupacion:F2}%");
        }

        private void OpcionRespaldarInformacion()
        {
            Console.WriteLine("--- RESPALDAR INFORMACIÓN ---");
            string ruta = _gestorArchivos.CrearRespaldo();
            MostrarExito($"Respaldo generado exitosamente en: {ruta}");
        }

        private void ImprimirTablaTurnos(TurnoMedico[] turnos)
        {
            if (turnos.Length == 0)
            {
                Console.WriteLine("No se encontraron turnos.");
                return;
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"{"ID",-4} | {"Cédula",-10} | {"Paciente",-25} | {"Fecha",-10} | {"Hora",-5} | {"Especialidad",-17} | {"Valor",-7} | {"Prio",-4} | {"Estado"}");
            Console.ResetColor();
            Console.WriteLine(new string('-', 114));

            foreach (var t in turnos)
            {
                Paciente? p = _gestorPacientes.BuscarPorCedula(t.CedulaPaciente);
                string nombrePaciente = p != null ? p.NombresCompletos : "No registrado";
                if (nombrePaciente.Length > 25)
                    nombrePaciente = nombrePaciente.Substring(0, 22) + "...";

                string prio = t.AtencionPrioritaria ? "Sí" : "No";
                Console.WriteLine($"{t.IdTurno,-4} | {t.CedulaPaciente,-10} | {nombrePaciente,-25} | {t.Fecha:dd/MM/yyyy} | {t.Hora:hh\\:mm} | {t.Especialidad,-17} | ${t.ValorConsulta,-6:F2} | {prio,-4} | {t.Estado} ({t.ObtenerDescripcionEstado()})");
            }
        }

        private int SeleccionarIndiceEspecialidad()
        {
            Console.WriteLine("Especialidades:");
            for (int i = 0; i < _especialidades.Length; i++)
                Console.WriteLine($"  {i + 1}. {_especialidades[i]}");
            return LeerEntero("Seleccione especialidad: ", 1, _especialidades.Length, maxIntentos: 2) - 1;
        }

        private string SeleccionarEspecialidad() => _especialidades[SeleccionarIndiceEspecialidad()];

        private TimeSpan SeleccionarFranjaHoraria(string especialidad, DateTime fecha, int? excluirTurnoId = null)
        {
            TimeSpan[] franjas = _reporteTurnos.GenerarFranjasHorarias();
            Console.WriteLine($"\nHorarios para {especialidad} el {fecha:dd/MM/yyyy}:");
            for (int i = 0; i < franjas.Length; i++)
            {
                bool ocupado = _gestorTurnos.ExisteTurnoActivo(especialidad, fecha, franjas[i], excluirTurnoId);
                if (ocupado)
                {
                    Console.Write($"  {i + 1,2}. {franjas[i]:hh\\:mm} ");
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("[X] OCUPADO");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"  {i + 1,2}. {franjas[i]:hh\\:mm} [Libre]");
                }
            }

            while (true)
            {
                int idx = LeerEntero("Seleccione horario: ", 1, franjas.Length) - 1;
                if (_gestorTurnos.ExisteTurnoActivo(especialidad, fecha, franjas[idx], excluirTurnoId))
                {
                    MostrarError($"El horario {franjas[idx]:hh\\:mm} ya está ocupado por otro paciente. Elija uno [Libre].");
                    continue;
                }
                return franjas[idx];
            }
        }

        private string LeerTexto(string msg, Func<string, bool> validador, string error, int? maxIntentos = null)
        {
            int intentos = 0;
            while (true)
            {
                Console.Write(msg);
                string entrada = Console.ReadLine()?.Trim() ?? string.Empty;
                if (validador(entrada)) return entrada;

                intentos++;
                MostrarError(error);

                if (maxIntentos.HasValue && intentos >= maxIntentos.Value)
                    throw new OperationCanceledException("Intento Fallido. Regresando al menú principal.");
            }
        }

        private int LeerEntero(string msg, int min, int max, int? maxIntentos = null)
        {
            int intentos = 0;
            while (true)
            {
                Console.Write(msg);
                if (int.TryParse(Console.ReadLine(), out int val) && val >= min && val <= max)
                    return val;

                intentos++;
                MostrarError($"Ingrese un número entero entre {min} y {max}.");

                if (maxIntentos.HasValue && intentos >= maxIntentos.Value)
                    throw new OperationCanceledException("Demasiados intentos fallidos. Regresando al menú principal.");
            }
        }

        private decimal LeerDecimal(string msg, decimal min, decimal max)
        {
            while (true)
            {
                Console.Write(msg);
                if (decimal.TryParse(Console.ReadLine(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal val) && val >= min && val <= max)
                    return val;
                MostrarError($"Ingrese un valor numérico válido (use punto decimal, ej. 25.50) entre {min} y {max}.");
            }
        }

        private DateTime LeerFecha(string msg, bool permitirPasadas, int maxIntentos = 2)
        {
            int intentos = 0;
            while (true)
            {
                Console.Write(msg);
                if (DateTime.TryParseExact(Console.ReadLine()?.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fecha))
                {
                    if (!permitirPasadas && fecha.Date < DateTime.Today)
                    {
                        intentos++;
                        MostrarError("La fecha no puede ser anterior a hoy.");
                    }
                    else
                    {
                        return fecha.Date;
                    }
                }
                else
                {
                    intentos++;
                    MostrarError("Formato inválido. Use dd/MM/yyyy (ej. 20/12/2026).");
                }

                if (intentos >= maxIntentos)
                    throw new OperationCanceledException("Demasiados intentos fallidos al ingresar la fecha. Regresando al menú principal.");
            }
        }

        private bool LeerSiNo(string msg)
        {
            while (true)
            {
                Console.Write(msg);
                string? entrada = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(entrada))
                {
                    char c = char.ToUpper(entrada[0]);
                    if (c == 'S') return true;
                    if (c == 'N') return false;
                }
                MostrarError("Responda únicamente con 'S' o 'N'.");
            }
        }

        private void MostrarError(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[Error] {msg}");
            Console.ResetColor();
        }

        private void MostrarExito(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[Éxito] {msg}");
            Console.ResetColor();
        }
    }
}
