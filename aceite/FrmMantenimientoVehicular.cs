using System;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaMantenimientoVehicular
{
    /// <summary>
    /// Formulario principal de la aplicación de mantenimiento vehicular.
    /// </summary>
    // partial permite repartir la clase entre este archivo y el archivo generado por el diseñador.
    // FrmMantenimientoVehicular hereda de Form: esta es la relación de herencia principal del proyecto.
    public partial class FrmMantenimientoVehicular : Form
    {
        // Campo privado que encapsula el vehículo actualmente cargado en el formulario.
        private Vehiculo vehiculo = new();
        // Campo nullable: todavía no hay resultados hasta pulsar el botón de cálculo.
        private Resultados? resultados;

        // Constructor: inicializa los controles y configura la ayuda contextual.
        public FrmMantenimientoVehicular()
        {
            InitializeComponent();
            ConfigurarToolTips();
        }

        // Método privado que configura los textos de ayuda de los controles.
        private void ConfigurarToolTips()
        {
            toolTip.SetToolTip(txtMarca, "Escriba la marca del vehículo, por ejemplo Toyota.");
            toolTip.SetToolTip(txtModelo, "Escriba el modelo del vehículo, por ejemplo Corolla.");
            toolTip.SetToolTip(txtKmActual, "Ingrese los kilómetros que muestra actualmente el odómetro.");
            toolTip.SetToolTip(txtKmAceite, "Ingrese los kilómetros que tenía el vehículo en el último cambio de aceite.");
            toolTip.SetToolTip(txtKmFiltro, "Ingrese los kilómetros que tenía el vehículo en el último cambio de filtro.");
            toolTip.SetToolTip(txtKmGomas, "Ingrese los kilómetros que tenía el vehículo cuando se instalaron las gomas.");
            toolTip.SetToolTip(btnCalcular, "Valida los datos y calcula el estado del mantenimiento.");
            toolTip.SetToolTip(btnActualizar, "Actualiza los datos y recalcula el mantenimiento.");
            toolTip.SetToolTip(btnLimpiar, "Borra los datos introducidos y los resultados actuales.");
            toolTip.SetToolTip(btnCargarEjemplo, "Carga datos de ejemplo para probar la aplicación.");
            toolTip.SetToolTip(btnSalir, "Cierra la aplicación.");
            toolTip.SetToolTip(pbAceite, "Porcentaje del intervalo de aceite utilizado.");
            toolTip.SetToolTip(pbFiltro, "Porcentaje del intervalo de filtro utilizado.");
            toolTip.SetToolTip(pbGomas, "Porcentaje estimado de vida útil de las gomas utilizado.");
        }

        // Evento ejecutado al pulsar «Calcular mantenimiento».
        // sender y EventArgs proceden del modelo de eventos polimórfico de Windows Forms.
        private void btnCalcular_Click(object? sender, EventArgs e)
        {
            CalcularMantenimiento(true);
        }

        private void CalcularMantenimiento(bool agregarHistorial)
        {
            // Variables locales de salida: ValidarEntradas escribe en ellas mediante out.
            // if de una línea: detiene el método si los datos no superan la validación.
            if (!ValidarEntradas(out int kilometrajeActual, out int cambioAceite, out int cambioFiltro, out int gomas)) return;
            // try/catch: intenta realizar el cálculo y captura errores de datos del modelo.
            try
            {
                vehiculo = new Vehiculo { Marca = txtMarca.Text.Trim(), Modelo = txtModelo.Text.Trim(), KilometrajeActual = kilometrajeActual, UltimoCambioAceite = cambioAceite, UltimoCambioFiltro = cambioFiltro, InstalacionGomas = gomas };
                resultados = vehiculo.CalcularMantenimiento();
                MostrarResultados(resultados);
                if (agregarHistorial) AgregarAlHistorial(resultados);
            }
            // catch: se ejecuta si alguna validación lanza una ArgumentException.
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Datos no válidos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Valida los datos introducidos y convierte los textos a números enteros.
        private bool ValidarEntradas(out int kilometrajeActual, out int cambioAceite, out int cambioFiltro, out int gomas)
        {
            // Secuencia de inicialización: asigna valores iniciales a todas las salidas.
            kilometrajeActual = cambioAceite = cambioFiltro = gomas = 0;
            // if: comprueba que ningún campo de texto esté vacío.
            if (string.IsNullOrWhiteSpace(txtMarca.Text) || string.IsNullOrWhiteSpace(txtModelo.Text) || string.IsNullOrWhiteSpace(txtKmActual.Text) || string.IsNullOrWhiteSpace(txtKmAceite.Text) || string.IsNullOrWhiteSpace(txtKmFiltro.Text) || string.IsNullOrWhiteSpace(txtKmGomas.Text))
            {
                MessageBox.Show("Complete todos los campos antes de continuar.", "Datos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            // if: comprueba que los textos numéricos puedan convertirse a enteros.
            if (!int.TryParse(txtKmActual.Text.Trim(), out kilometrajeActual) || !int.TryParse(txtKmAceite.Text.Trim(), out cambioAceite) || !int.TryParse(txtKmFiltro.Text.Trim(), out cambioFiltro) || !int.TryParse(txtKmGomas.Text.Trim(), out gomas))
            {
                MessageBox.Show("Por favor, introduzca únicamente números válidos.", "Error de entrada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            // if: rechaza cualquier kilometraje negativo.
            if (kilometrajeActual < 0 || cambioAceite < 0 || cambioFiltro < 0 || gomas < 0)
            {
                MessageBox.Show("Los kilometrajes no pueden ser negativos.", "Error de entrada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            // if: comprueba que los registros anteriores no superen el kilometraje actual.
            if (cambioAceite > kilometrajeActual || cambioFiltro > kilometrajeActual || gomas > kilometrajeActual)
            {
                MessageBox.Show("El kilometraje del último cambio o instalación no puede ser mayor que el kilometraje actual.", "Datos incoherentes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        // Copia los resultados del modelo a las etiquetas, barras y colores de la interfaz.
        private void MostrarResultados(Resultados resultado)
        {
            lblResultadoAceite.Text = $"Próximo cambio de aceite: {resultado.ProximoCambioAceite:N0} km\n{Math.Max(0, resultado.AceiteKmRestantes):N0} km restantes";
            lblResultadoFiltro.Text = $"Próximo cambio de filtro: {resultado.ProximoCambioFiltro:N0} km\n{Math.Max(0, resultado.FiltroKmRestantes):N0} km restantes";
            lblResultadoGomas.Text = $"Gomas: {resultado.GomasKmRecorridos:N0} km recorridos\n{Math.Max(0, resultado.GomasVidaUtil):N0} km restantes";
            pbAceite.Value = LimitarPorcentaje(resultado.AceitePorcentaje);
            pbFiltro.Value = LimitarPorcentaje(resultado.FiltroPorcentaje);
            pbGomas.Value = LimitarPorcentaje(resultado.GomasPorcentaje);
            lblResultadoAceite.ForeColor = ObtenerColorEstado(resultado.AceitePorcentaje);
            lblResultadoFiltro.ForeColor = ObtenerColorEstado(resultado.FiltroPorcentaje);
            lblResultadoGomas.ForeColor = ObtenerColorEstado(resultado.GomasPorcentaje);
            lblEstadoGeneral.Text = $"Estado general: {resultado.EstadoGeneral}";
            lblEstadoGeneral.ForeColor = ObtenerColorEstado(Math.Max(resultado.AceitePorcentaje, Math.Max(resultado.FiltroPorcentaje, resultado.GomasPorcentaje)));
            lblRecomendaciones.Text = string.Join(Environment.NewLine,
                resultado.AceitePorcentaje >= 100
                    ? "⚠ Cambio de aceite pendiente"
                    : $"Aceite: faltan {Math.Max(0, resultado.AceiteKmRestantes):N0} km.",
                resultado.FiltroPorcentaje >= 100
                    ? "⚠ Cambio de filtro pendiente"
                    : $"Filtro: faltan {Math.Max(0, resultado.FiltroKmRestantes):N0} km.",
                resultado.GomasPorcentaje >= 100
                    ? "⚠ Revisar o reemplazar las gomas"
                    : $"Gomas: quedan {Math.Max(0, resultado.GomasVidaUtil):N0} km disponibles.");
        }

        // Añade una consulta al control de historial.
        private void AgregarAlHistorial(Resultados resultado)
        {
            lstHistorial.Items.Add($"{vehiculo.Marca} {vehiculo.Modelo} | {vehiculo.KilometrajeActual:N0} km | {resultado.EstadoGeneral}");
            lstHistorial.TopIndex = lstHistorial.Items.Count - 1;
        }

        // Método estático: no necesita acceder al estado del formulario.
        private static int LimitarPorcentaje(double valor) => Math.Max(0, Math.Min(100, (int)Math.Round(valor)));

        // Decide el color visual según el porcentaje consumido del intervalo.
        private static Color ObtenerColorEstado(double porcentaje)
        {
            if (porcentaje >= 100) return Color.Firebrick;
            if (porcentaje >= 80) return Color.DarkOrange;
            if (porcentaje >= 50) return Color.DarkGoldenrod;
            return Color.SeaGreen;
        }

        // Evento que restablece los campos y resultados de la pantalla.
        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            txtMarca.Clear(); txtModelo.Clear(); txtKmActual.Clear(); txtKmAceite.Clear(); txtKmFiltro.Clear(); txtKmGomas.Clear();
            resultados = null; pbAceite.Value = 0; pbFiltro.Value = 0; pbGomas.Value = 0;
            lblResultadoAceite.Text = "Próximo cambio de aceite"; lblResultadoFiltro.Text = "Próximo cambio de filtro"; lblResultadoGomas.Text = "Kilómetros recorridos por las gomas";
            lblEstadoGeneral.Text = "Estado general: pendiente de consulta"; lblEstadoGeneral.ForeColor = Color.SeaGreen;
            lblRecomendaciones.Text = "Introduzca los datos y pulse «Calcular mantenimiento».";
        }

        private void btnActualizar_Click(object? sender, EventArgs e) => CalcularMantenimiento(false);

        // Evento que carga valores de prueba en los controles de entrada.
        private void btnCargarEjemplo_Click(object? sender, EventArgs e)
        {
            txtMarca.Text = "Toyota"; txtModelo.Text = "Corolla"; txtKmActual.Text = "7000"; txtKmAceite.Text = "5000"; txtKmFiltro.Text = "6000"; txtKmGomas.Text = "1000";
        }

        // Evento que cierra el formulario; Close es un método heredado de Form.
        private void btnSalir_Click(object? sender, EventArgs e) => Close();

        private void FormMantenimiento_Load(object sender, EventArgs e)
        {

        }

        private void lblTitulo_Click(object sender, EventArgs e)
        {

        }

        private void grpAlertas_Enter(object sender, EventArgs e)
        {

        }
    }
}
