using System.Text.Json.Serialization;

namespace cpe01.Models
{
    /// <summary>
    /// Representa un turno médico asignado a un paciente.
    /// Estados: 'R' = Reservado, 'C' = Confirmado, 'A' = Atendido, 'X' = Cancelado.
    /// </summary>
    public class TurnoMedico
    {
        private int _idTurno;
        private string _cedulaPaciente = string.Empty;
        private DateTime _fecha;
        private TimeSpan _hora;
        private string _especialidad = string.Empty;
        private decimal _valorConsulta;
        private bool _atencionPrioritaria;
        private char _estado;

        public int IdTurno
        {
            get => _idTurno;
            set => _idTurno = value > 0 ? value : throw new ArgumentException("El ID del turno debe ser positivo.");
        }

        public string CedulaPaciente
        {
            get => _cedulaPaciente;
            set => _cedulaPaciente = !string.IsNullOrWhiteSpace(value) ? value : throw new ArgumentException("La cédula del paciente es obligatoria.");
        }

        public DateTime Fecha
        {
            get => _fecha;
            set => _fecha = value.Date;
        }

        public TimeSpan Hora
        {
            get => _hora;
            set => _hora = value;
        }

        public string Especialidad
        {
            get => _especialidad;
            set => _especialidad = !string.IsNullOrWhiteSpace(value) ? value.Trim() : throw new ArgumentException("La especialidad es obligatoria.");
        }

        public decimal ValorConsulta
        {
            get => _valorConsulta;
            set => _valorConsulta = value >= 0 ? Math.Round(value, 2) : throw new ArgumentException("El valor de la consulta no puede ser negativo.");
        }

        public bool AtencionPrioritaria
        {
            get => _atencionPrioritaria;
            set => _atencionPrioritaria = value;
        }

        public char Estado
        {
            get => _estado;
            set
            {
                char upper = char.ToUpper(value);
                if (upper != 'R' && upper != 'C' && upper != 'A' && upper != 'X')
                    throw new ArgumentException("Estado inválido. Debe ser R (Reservado), C (Confirmado), A (Atendido) o X (Cancelado).");
                _estado = upper;
            }
        }

        [JsonConstructor]
        public TurnoMedico(int idTurno, string cedulaPaciente, DateTime fecha, TimeSpan hora, string especialidad, decimal valorConsulta, bool atencionPrioritaria, char estado = 'R')
        {
            IdTurno = idTurno;
            CedulaPaciente = cedulaPaciente;
            Fecha = fecha;
            Hora = hora;
            Especialidad = especialidad;
            ValorConsulta = valorConsulta;
            AtencionPrioritaria = atencionPrioritaria;
            Estado = estado;
        }

        public string ObtenerDescripcionEstado()
        {
            return _estado switch
            {
                'R' => "Reservado",
                'C' => "Confirmado",
                'A' => "Atendido",
                'X' => "Cancelado",
                _ => "Desconocido"
            };
        }
    }
}
