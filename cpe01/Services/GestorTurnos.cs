using cpe01.Models;
using cpe01.Persistence;

namespace cpe01.Services
{
    /// <summary>
    /// Administra el vector de turnos médicos con redimensionamiento manual y persistencia JSON.
    /// </summary>
    public class GestorTurnos
    {
        private TurnoMedico[] _turnos;
        private int _cantidad;
        private int _siguienteId;
        private readonly GestorArchivos _gestorArchivos;

        public int Cantidad => _cantidad;

        public GestorTurnos(GestorArchivos gestorArchivos, int capacidadInicial = 10)
        {
            _gestorArchivos = gestorArchivos;
            TurnoMedico[] cargados = _gestorArchivos.CargarTurnos();

            int capacidad = Math.Max(capacidadInicial, cargados.Length);
            _turnos = new TurnoMedico[capacidad];
            _cantidad = cargados.Length;

            int maxId = 0;
            for (int i = 0; i < cargados.Length; i++)
            {
                _turnos[i] = cargados[i];
                if (cargados[i].IdTurno > maxId)
                    maxId = cargados[i].IdTurno;
            }
            _siguienteId = maxId + 1;
        }

        public TurnoMedico RegistrarTurno(string cedulaPaciente, DateTime fecha, TimeSpan hora, string especialidad, decimal valorConsulta, bool atencionPrioritaria)
        {
            if (fecha.Date < DateTime.Today)
                throw new ArgumentException("No se pueden registrar turnos en fechas pasadas.");

            if (ExisteTurnoActivo(especialidad, fecha, hora))
                throw new InvalidOperationException($"El horario {hora:hh\\:mm} del {fecha:dd/MM/yyyy} en {especialidad} ya está ocupado.");

            if (_cantidad >= _turnos.Length)
                RedimensionarVector();

            var nuevo = new TurnoMedico(_siguienteId++, cedulaPaciente, fecha, hora, especialidad, valorConsulta, atencionPrioritaria, 'R');
            _turnos[_cantidad] = nuevo;
            _cantidad++;

            _gestorArchivos.GuardarTurnos(_turnos, _cantidad);
            return nuevo;
        }

        public bool ExisteTurnoActivo(string especialidad, DateTime fecha, TimeSpan hora, int? excluirId = null)
        {
            for (int i = 0; i < _cantidad; i++)
            {
                TurnoMedico t = _turnos[i];
                if (excluirId.HasValue && t.IdTurno == excluirId.Value)
                    continue;

                if (t.Estado != 'X' &&
                    t.Fecha.Date == fecha.Date &&
                    t.Hora == hora &&
                    t.Especialidad.Equals(especialidad, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        public TurnoMedico? BuscarPorId(int idTurno)
        {
            for (int i = 0; i < _cantidad; i++)
            {
                if (_turnos[i].IdTurno == idTurno)
                    return _turnos[i];
            }
            return null;
        }

        public void ModificarTurno(int idTurno, DateTime nuevaFecha, TimeSpan nuevaHora, string nuevaEspecialidad)
        {
            TurnoMedico turno = BuscarPorId(idTurno) ?? throw new KeyNotFoundException($"No se encontró el turno #{idTurno}.");

            if (turno.Estado == 'X' || turno.Estado == 'A')
                throw new InvalidOperationException("No se puede modificar un turno cancelado o ya atendido.");

            if (nuevaFecha.Date < DateTime.Today)
                throw new ArgumentException("La nueva fecha no puede ser pasada.");

            if (ExisteTurnoActivo(nuevaEspecialidad, nuevaFecha, nuevaHora, idTurno))
                throw new InvalidOperationException("El nuevo horario seleccionado ya está ocupado.");

            turno.Fecha = nuevaFecha;
            turno.Hora = nuevaHora;
            turno.Especialidad = nuevaEspecialidad;

            _gestorArchivos.GuardarTurnos(_turnos, _cantidad);
        }

        public void CancelarTurno(int idTurno)
        {
            TurnoMedico turno = BuscarPorId(idTurno) ?? throw new KeyNotFoundException($"No se encontró el turno #{idTurno}.");

            if (turno.Estado == 'X')
                throw new InvalidOperationException("El turno ya se encuentra cancelado.");
            if (turno.Estado == 'A')
                throw new InvalidOperationException("No se puede cancelar un turno que ya fue atendido.");

            turno.Estado = 'X';
            _gestorArchivos.GuardarTurnos(_turnos, _cantidad);
        }

        public void CambiarEstadoAtencion(int idTurno, char nuevoEstado)
        {
            TurnoMedico turno = BuscarPorId(idTurno) ?? throw new KeyNotFoundException($"No se encontró el turno #{idTurno}.");

            if (turno.Estado == 'X')
                throw new InvalidOperationException("No se puede confirmar o atender un turno cancelado.");

            turno.Estado = nuevoEstado;
            _gestorArchivos.GuardarTurnos(_turnos, _cantidad);
        }

        public TurnoMedico[] ObtenerTodos()
        {
            TurnoMedico[] copia = new TurnoMedico[_cantidad];
            for (int i = 0; i < _cantidad; i++)
            {
                copia[i] = _turnos[i];
            }
            return copia;
        }

        public TurnoMedico[] ConsultarPorCedula(string cedula)
        {
            int count = 0;
            for (int i = 0; i < _cantidad; i++)
                if (_turnos[i].CedulaPaciente == cedula) count++;

            TurnoMedico[] resultado = new TurnoMedico[count];
            int idx = 0;
            for (int i = 0; i < _cantidad; i++)
                if (_turnos[i].CedulaPaciente == cedula) resultado[idx++] = _turnos[i];

            return resultado;
        }

        public TurnoMedico[] ConsultarPorFecha(DateTime fecha)
        {
            int count = 0;
            for (int i = 0; i < _cantidad; i++)
                if (_turnos[i].Fecha.Date == fecha.Date) count++;

            TurnoMedico[] resultado = new TurnoMedico[count];
            int idx = 0;
            for (int i = 0; i < _cantidad; i++)
                if (_turnos[i].Fecha.Date == fecha.Date) resultado[idx++] = _turnos[i];

            return resultado;
        }

        public TurnoMedico[] ConsultarPorEspecialidad(string especialidad)
        {
            int count = 0;
            for (int i = 0; i < _cantidad; i++)
                if (_turnos[i].Especialidad.Equals(especialidad, StringComparison.OrdinalIgnoreCase)) count++;

            TurnoMedico[] resultado = new TurnoMedico[count];
            int idx = 0;
            for (int i = 0; i < _cantidad; i++)
                if (_turnos[i].Especialidad.Equals(especialidad, StringComparison.OrdinalIgnoreCase)) resultado[idx++] = _turnos[i];

            return resultado;
        }

        private void RedimensionarVector()
        {
            int nuevaCapacidad = _turnos.Length * 2;
            TurnoMedico[] nuevoVector = new TurnoMedico[nuevaCapacidad];
            for (int i = 0; i < _cantidad; i++)
            {
                nuevoVector[i] = _turnos[i];
            }
            _turnos = nuevoVector;
        }
    }
}
