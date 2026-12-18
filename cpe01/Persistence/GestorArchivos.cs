using System.Text.Json;
using cpe01.Configuration;
using cpe01.Models;

namespace cpe01.Persistence
{
    /// <summary>
    /// Administra la persistencia permanente en archivos JSON locales dentro de DatosClinica y Respaldos.
    /// </summary>
    public class GestorArchivos
    {
        private readonly string _carpetaDatos = "DatosClinica";
        private readonly string _carpetaRespaldos = "Respaldos";

        private readonly string _rutaPacientes;
        private readonly string _rutaTurnos;
        private readonly string _rutaEspecialidades;
        private readonly string _rutaConfiguracion;

        private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        public GestorArchivos()
        {
            _rutaPacientes = Path.Combine(_carpetaDatos, "pacientes.json");
            _rutaTurnos = Path.Combine(_carpetaDatos, "turnos.json");
            _rutaEspecialidades = Path.Combine(_carpetaDatos, "especialidades.json");
            _rutaConfiguracion = Path.Combine(_carpetaDatos, "configuracion.json");
        }

        public void InicializarEntorno()
        {
            Directory.CreateDirectory(_carpetaDatos);
            Directory.CreateDirectory(_carpetaRespaldos);

            if (!File.Exists(_rutaConfiguracion))
                GuardarSeguro(_rutaConfiguracion, new ConfiguracionSistema());

            if (!File.Exists(_rutaEspecialidades))
            {
                var config = CargarConfiguracion();
                GuardarSeguro(_rutaEspecialidades, config.EspecialidadesPorDefecto);
            }

            if (!File.Exists(_rutaPacientes))
                GuardarSeguro(_rutaPacientes, Array.Empty<Paciente>());

            if (!File.Exists(_rutaTurnos))
                GuardarSeguro(_rutaTurnos, Array.Empty<TurnoMedico>());
        }

        public ConfiguracionSistema CargarConfiguracion()
        {
            return CargarSeguro<ConfiguracionSistema>(_rutaConfiguracion) ?? new ConfiguracionSistema();
        }

        public string[] CargarEspecialidades()
        {
            return CargarSeguro<string[]>(_rutaEspecialidades) ?? new ConfiguracionSistema().EspecialidadesPorDefecto;
        }

        public Paciente[] CargarPacientes()
        {
            return CargarSeguro<Paciente[]>(_rutaPacientes) ?? Array.Empty<Paciente>();
        }

        public TurnoMedico[] CargarTurnos()
        {
            return CargarSeguro<TurnoMedico[]>(_rutaTurnos) ?? Array.Empty<TurnoMedico>();
        }

        public void GuardarPacientes(Paciente[] pacientes, int cantidad)
        {
            Paciente[] datos = new Paciente[cantidad];
            Array.Copy(pacientes, datos, cantidad);
            GuardarSeguro(_rutaPacientes, datos);
        }

        public void GuardarTurnos(TurnoMedico[] turnos, int cantidad)
        {
            TurnoMedico[] datos = new TurnoMedico[cantidad];
            Array.Copy(turnos, datos, cantidad);
            GuardarSeguro(_rutaTurnos, datos);
        }

        public string CrearRespaldo()
        {
            string marcaTiempo = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string carpetaDestino = Path.Combine(_carpetaRespaldos, $"Respaldo_{marcaTiempo}");
            Directory.CreateDirectory(carpetaDestino);

            string[] archivos = { _rutaPacientes, _rutaTurnos, _rutaEspecialidades, _rutaConfiguracion };
            foreach (string archivo in archivos)
            {
                if (File.Exists(archivo))
                {
                    string nombre = Path.GetFileName(archivo);
                    File.Copy(archivo, Path.Combine(carpetaDestino, nombre), true);
                }
            }

            return carpetaDestino;
        }

        private void GuardarSeguro<T>(string rutaDestino, T contenido)
        {
            string rutaTemp = rutaDestino + ".tmp";
            try
            {
                string json = JsonSerializer.Serialize(contenido, _jsonOptions);
                File.WriteAllText(rutaTemp, json);

                if (File.Exists(rutaDestino))
                    File.Replace(rutaTemp, rutaDestino, null);
                else
                    File.Move(rutaTemp, rutaDestino);
            }
            catch (Exception ex)
            {
                if (File.Exists(rutaTemp))
                    File.Delete(rutaTemp);
                throw new IOException($"Error al guardar el archivo '{rutaDestino}': {ex.Message}", ex);
            }
        }

        private T? CargarSeguro<T>(string ruta)
        {
            try
            {
                if (!File.Exists(ruta))
                    return default;

                string json = File.ReadAllText(ruta);
                if (string.IsNullOrWhiteSpace(json))
                    return default;

                return JsonSerializer.Deserialize<T>(json, _jsonOptions);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Advertencia] No se pudo leer '{ruta}' ({ex.Message}). Se usará una colección vacía.");
                return default;
            }
        }
    }
}
