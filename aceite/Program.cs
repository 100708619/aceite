using System;
using System.Windows.Forms;

namespace SistemaMantenimientoVehicular
{
    /// <summary>
    /// Punto de entrada de la aplicación Windows Forms.
    /// </summary>
    // Clase estática interna: contiene el punto de entrada y no se instancia.
    internal static class Program
    {
        /// <summary>
        /// Inicia el bucle de mensajes y muestra el formulario principal.
        /// </summary>
        [STAThread]
        // Método Main: primera función ejecutada al iniciar la aplicación.
        private static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FrmMantenimientoVehicular());
        }
    }
}
