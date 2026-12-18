using cpe01.Configuration;
using cpe01.Models;

namespace cpe01.Services
{
    /// <summary>
    /// Procesa la matriz bidimensional de disponibilidad y genera reportes estadísticos.
    /// </summary>
    public class ReporteTurnos
    {
        private readonly ConfiguracionSistema _config;

        public ReporteTurnos(ConfiguracionSistema config)
        {
            _config = config;
        }

        public TimeSpan[] GenerarFranjasHorarias()
        {
            TimeSpan inicio = TimeSpan.FromHours(_config.HoraInicio);
            TimeSpan fin = TimeSpan.FromHours(_config.HoraFin);
            TimeSpan paso = TimeSpan.FromMinutes(_config.DuracionTurnoMinutos);

            int cantidad = 0;
            for (TimeSpan h = inicio; h + paso <= fin; h += paso)
                cantidad++;

            TimeSpan[] franjas = new TimeSpan[cantidad];
            int idx = 0;
            for (TimeSpan h = inicio; h + paso <= fin; h += paso)
            {
                franjas[idx++] = h;
            }
            return franjas;
        }

        /// <summary>
        /// Construye la matriz bidimensional [franjas, días] para una especialidad y semana dada.
        /// Códigos: 0 Disponible, 1 Reservado, 2 Confirmado, 3 Atendido.
        /// </summary>
        public int[,] ConstruirMatrizSemanal(DateTime lunesSemana, string especialidad, int codigoEspecialidad, TurnoMedico[] turnos, out HorarioDisponible[] celdas)
        {
            TimeSpan[] franjas = GenerarFranjasHorarias();
            int filas = franjas.Length;
            int columnas = _config.DiasLaboralesSemana;

            int[,] matriz = new int[filas, columnas];
            celdas = new HorarioDisponible[filas * columnas];
            int celdaIdx = 0;

            for (int f = 0; f < filas; f++)
            {
                for (int c = 0; c < columnas; c++)
                {
                    DateTime fechaDia = lunesSemana.Date.AddDays(c);
                    TimeSpan hora = franjas[f];
                    int codigo = 0; // Disponible

                    for (int t = 0; t < turnos.Length; t++)
                    {
                        TurnoMedico turno = turnos[t];
                        if (turno.Estado != 'X' &&
                            turno.Fecha.Date == fechaDia &&
                            turno.Hora == hora &&
                            turno.Especialidad.Equals(especialidad, StringComparison.OrdinalIgnoreCase))
                        {
                            codigo = turno.Estado switch
                            {
                                'R' => 1,
                                'C' => 2,
                                'A' => 3,
                                _ => 0
                            };
                            break;
                        }
                    }

                    matriz[f, c] = codigo;
                    celdas[celdaIdx++] = new HorarioDisponible(fechaDia, hora, codigo, codigoEspecialidad);
                }
            }

            return matriz;
        }

        public (int totalPacientes, int totalCitas, int reservadas, int confirmadas, int atendidas, int canceladas, int prioritarias, int horariosLibresSemana, double porcentajeOcupacion)
            CalcularResumenGeneral(int totalPacientes, TurnoMedico[] turnos, int totalEspecialidades)
        {
            int reservadas = 0, confirmadas = 0, atendidas = 0, canceladas = 0, prioritarias = 0;

            for (int i = 0; i < turnos.Length; i++)
            {
                switch (turnos[i].Estado)
                {
                    case 'R': reservadas++; break;
                    case 'C': confirmadas++; break;
                    case 'A': atendidas++; break;
                    case 'X': canceladas++; break;
                }
                if (turnos[i].AtencionPrioritaria && turnos[i].Estado != 'X')
                    prioritarias++;
            }

            int franjasPorDia = GenerarFranjasHorarias().Length;
            int capacidadSemanalTotal = franjasPorDia * _config.DiasLaboralesSemana * totalEspecialidades;
            int activas = reservadas + confirmadas + atendidas;
            int libres = Math.Max(0, capacidadSemanalTotal - activas);

            // Conversión explícita de int a double para obtener el porcentaje exacto
            double porcentajeOcupacion = capacidadSemanalTotal > 0
                ? ((double)activas / capacidadSemanalTotal) * 100.0
                : 0.0;

            return (totalPacientes, turnos.Length, reservadas, confirmadas, atendidas, canceladas, prioritarias, libres, porcentajeOcupacion);
        }
    }
}
