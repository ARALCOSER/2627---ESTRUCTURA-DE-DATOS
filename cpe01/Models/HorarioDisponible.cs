namespace cpe01.Models
{
    /// <summary>
    /// Estructura (struct) que representa una franja horaria y su estado de disponibilidad.
    /// </summary>
    public struct HorarioDisponible
    {
        public DateTime Fecha;
        public TimeSpan Hora;
        public int CodigoDisponibilidad; // 0: Disponible, 1: Reservado, 2: Confirmado, 3: Atendido
        public int CodigoEspecialidad;   // Índice de la especialidad en el vector de especialidades

        public HorarioDisponible(DateTime fecha, TimeSpan hora, int codigoDisponibilidad, int codigoEspecialidad)
        {
            Fecha = fecha.Date;
            Hora = hora;
            CodigoDisponibilidad = codigoDisponibilidad;
            CodigoEspecialidad = codigoEspecialidad;
        }
    }
}
