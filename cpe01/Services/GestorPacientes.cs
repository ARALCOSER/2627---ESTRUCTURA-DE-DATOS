using cpe01.Models;
using cpe01.Persistence;

namespace cpe01.Services
{
    /// <summary>
    /// Administra el vector de pacientes con redimensionamiento dinámico manual y persistencia JSON.
    /// </summary>
    public class GestorPacientes
    {
        private Paciente[] _pacientes;
        private int _cantidad;
        private readonly GestorArchivos _gestorArchivos;

        public int Cantidad => _cantidad;

        public GestorPacientes(GestorArchivos gestorArchivos, int capacidadInicial = 10)
        {
            _gestorArchivos = gestorArchivos;
            Paciente[] cargados = _gestorArchivos.CargarPacientes();

            int capacidad = Math.Max(capacidadInicial, cargados.Length);
            _pacientes = new Paciente[capacidad];
            _cantidad = cargados.Length;

            for (int i = 0; i < cargados.Length; i++)
            {
                _pacientes[i] = cargados[i];
            }
        }

        public void RegistrarPaciente(Paciente nuevo)
        {
            if (BuscarPorCedula(nuevo.Cedula) != null)
                throw new InvalidOperationException($"Ya existe un paciente registrado con la cédula {nuevo.Cedula}.");

            if (_cantidad >= _pacientes.Length)
                RedimensionarVector();

            _pacientes[_cantidad] = nuevo;
            _cantidad++;
            _gestorArchivos.GuardarPacientes(_pacientes, _cantidad);
        }

        public Paciente? BuscarPorCedula(string cedula)
        {
            for (int i = 0; i < _cantidad; i++)
            {
                if (_pacientes[i].Cedula == cedula)
                    return _pacientes[i];
            }
            return null;
        }

        public Paciente[] ObtenerTodos()
        {
            Paciente[] copia = new Paciente[_cantidad];
            for (int i = 0; i < _cantidad; i++)
            {
                copia[i] = _pacientes[i];
            }
            return copia;
        }

        private void RedimensionarVector()
        {
            int nuevaCapacidad = _pacientes.Length * 2;
            Paciente[] nuevoVector = new Paciente[nuevaCapacidad];
            for (int i = 0; i < _cantidad; i++)
            {
                nuevoVector[i] = _pacientes[i];
            }
            _pacientes = nuevoVector;
        }
    }
}
