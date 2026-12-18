using cpe01.Configuration;
using cpe01.Persistence;
using cpe01.Services;
using cpe01.UI;

namespace cpe01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            var gestorArchivos = new GestorArchivos();
            gestorArchivos.InicializarEntorno();

            ConfiguracionSistema config = gestorArchivos.CargarConfiguracion();
            string[] especialidades = gestorArchivos.CargarEspecialidades();

            var gestorPacientes = new GestorPacientes(gestorArchivos, config.CapacidadInicialVectores);
            var gestorTurnos = new GestorTurnos(gestorArchivos, config.CapacidadInicialVectores);
            var reporteTurnos = new ReporteTurnos(config);

            var menu = new MenuPrincipal(config, especialidades, gestorArchivos, gestorPacientes, gestorTurnos, reporteTurnos);
            menu.Ejecutar();
        }
    }
}
