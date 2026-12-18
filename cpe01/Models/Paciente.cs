using System.Text.Json.Serialization;

namespace cpe01.Models
{
    /// <summary>
    /// Representa a un paciente de la clínica "SAN JOSE" con atributos encapsulados.
    /// </summary>
    public class Paciente
    {
        private string _cedula = string.Empty;
        private string _nombresCompletos = string.Empty;
        private int _edad;

        public string Cedula
        {
            get => _cedula;
            set
            {
                if (!ValidarCedulaEcuatoriana(value))
                    throw new ArgumentException("Cédula ecuatoriana inválida. Debe tener 10 dígitos y dígito verificador correcto.");
                _cedula = value;
            }
        }

        public string NombresCompletos
        {
            get => _nombresCompletos;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Los nombres completos no pueden estar vacíos.");
                _nombresCompletos = value.Trim();
            }
        }

        public int Edad
        {
            get => _edad;
            set
            {
                if (value < 0 || value > 120)
                    throw new ArgumentException("La edad debe estar entre 0 y 120 años.");
                _edad = value;
            }
        }

        [JsonConstructor]
        public Paciente(string cedula, string nombresCompletos, int edad)
        {
            Cedula = cedula;
            NombresCompletos = nombresCompletos;
            Edad = edad;
        }

        /// <summary>
        /// Valida el formato de 10 dígitos y el dígito verificador (módulo 10) de una cédula ecuatoriana.
        /// </summary>
        public static bool ValidarCedulaEcuatoriana(string? cedula)
        {
            if (string.IsNullOrWhiteSpace(cedula) || cedula.Length != 10)
                return false;

            foreach (char c in cedula)
            {
                if (!char.IsDigit(c))
                    return false;
            }

            int provincia = int.Parse(cedula.Substring(0, 2));
            if (provincia < 1 || (provincia > 24 && provincia != 30))
                return false;

            int tercerDigito = int.Parse(cedula.Substring(2, 1));
            if (tercerDigito >= 6)
                return false;

            int suma = 0;
            for (int i = 0; i < 9; i++)
            {
                int digito = int.Parse(cedula[i].ToString());
                if (i % 2 == 0)
                {
                    digito *= 2;
                    if (digito > 9) digito -= 9;
                }
                suma += digito;
            }

            int verificadorCalculado = (10 - (suma % 10)) % 10;
            int verificadorReal = int.Parse(cedula[9].ToString());

            return verificadorCalculado == verificadorReal;
        }
    }
}
