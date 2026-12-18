namespace cpe01.Configuration
{
    /// <summary>
    /// Parámetros configurables del sistema de gestión de turnos médicos.
    /// </summary>
    public class ConfiguracionSistema
    {
        public int CapacidadInicialVectores { get; set; } = 10;
        public int EdadMaximaPaciente { get; set; } = 120;
        public int HoraInicio { get; set; } = 8;      // 08:00
        public int HoraFin { get; set; } = 17;        // 17:00
        public int DuracionTurnoMinutos { get; set; } = 30;
        public int DiasLaboralesSemana { get; set; } = 5; // Lunes a Viernes

        public string[] EspecialidadesPorDefecto { get; set; } = new string[]
        {
            "Medicina general",
            "Pediatría",
            "Cardiología",
            "Dermatología",
            "Ginecología",
            "Traumatología",
            "Neurología"
        };
    }
}
