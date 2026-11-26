using System.Drawing;
using System.Windows.Forms;

namespace SistemaMantenimientoVehicular
{
    partial class FrmMantenimientoVehicular
    {
        private System.ComponentModel.IContainer? components = null;

        private GroupBox grpDatosVehiculo = null!;
        private GroupBox grpResultados = null!;
        private GroupBox grpEstadoMantenimiento = null!;
        private GroupBox grpHistorial = null!;
        private GroupBox grpAlertas = null!;

        private Label lblTitulo = null!;
        private Label lblMarca = null!;
        private Label lblModelo = null!;
        private Label lblKmActual = null!;
        private Label lblKmAceite = null!;
        private Label lblKmFiltro = null!;
        private Label lblKmGomas = null!;
        private Label lblResultadoAceite = null!;
        private Label lblResultadoFiltro = null!;
        private Label lblResultadoGomas = null!;
        private Label lblEstadoGeneral = null!;
        private Label lblRecomendaciones = null!;
        private Label lblEstadoAceite = null!;
        private Label lblEstadoFiltro = null!;
        private Label lblEstadoGomas = null!;

        private TextBox txtMarca = null!;
        private TextBox txtModelo = null!;
        private TextBox txtKmActual = null!;
        private TextBox txtKmAceite = null!;
        private TextBox txtKmFiltro = null!;
        private TextBox txtKmGomas = null!;

        private Button btnCalcular = null!;
        private Button btnActualizar = null!;
        private Button btnLimpiar = null!;
        private Button btnCargarEjemplo = null!;
        private Button btnSalir = null!;

        private ProgressBar pbAceite = null!;
        private ProgressBar pbFiltro = null!;
        private ProgressBar pbGomas = null!;
        private ListBox lstHistorial = null!;
        private ToolTip toolTip = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            grpDatosVehiculo = new GroupBox();
            lblMarca = new Label();
            txtMarca = new TextBox();
            lblModelo = new Label();
            txtModelo = new TextBox();
            lblKmActual = new Label();
            txtKmActual = new TextBox();
            lblKmAceite = new Label();
            txtKmAceite = new TextBox();
            lblKmFiltro = new Label();
            txtKmFiltro = new TextBox();
            lblKmGomas = new Label();
            txtKmGomas = new TextBox();
            grpResultados = new GroupBox();
            lblResultadoAceite = new Label();
            lblResultadoFiltro = new Label();
            lblResultadoGomas = new Label();
            lblEstadoGeneral = new Label();
            grpEstadoMantenimiento = new GroupBox();
            lblEstadoAceite = new Label();
            pbAceite = new ProgressBar();
            lblEstadoFiltro = new Label();
            pbFiltro = new ProgressBar();
            lblEstadoGomas = new Label();
            pbGomas = new ProgressBar();
            grpHistorial = new GroupBox();
            lstHistorial = new ListBox();
            grpAlertas = new GroupBox();
            lblRecomendaciones = new Label();
            lblTitulo = new Label();
            btnCalcular = new Button();
            btnActualizar = new Button();
            btnLimpiar = new Button();
            btnCargarEjemplo = new Button();
            btnSalir = new Button();
            toolTip = new ToolTip(components);
            grpDatosVehiculo.SuspendLayout();
            grpResultados.SuspendLayout();
            grpEstadoMantenimiento.SuspendLayout();
            grpHistorial.SuspendLayout();
            grpAlertas.SuspendLayout();
            SuspendLayout();
            // 
            // grpDatosVehiculo
            // 
            grpDatosVehiculo.Controls.Add(lblMarca);
            grpDatosVehiculo.Controls.Add(txtMarca);
            grpDatosVehiculo.Controls.Add(lblModelo);
            grpDatosVehiculo.Controls.Add(txtModelo);
            grpDatosVehiculo.Controls.Add(lblKmActual);
            grpDatosVehiculo.Controls.Add(txtKmActual);
            grpDatosVehiculo.Controls.Add(lblKmAceite);
            grpDatosVehiculo.Controls.Add(txtKmAceite);
            grpDatosVehiculo.Controls.Add(lblKmFiltro);
            grpDatosVehiculo.Controls.Add(txtKmFiltro);
            grpDatosVehiculo.Controls.Add(lblKmGomas);
            grpDatosVehiculo.Controls.Add(txtKmGomas);
            grpDatosVehiculo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpDatosVehiculo.Location = new Point(24, 70);
            grpDatosVehiculo.Name = "grpDatosVehiculo";
            grpDatosVehiculo.Size = new Size(300, 360);
            grpDatosVehiculo.TabIndex = 0;
            grpDatosVehiculo.TabStop = false;
            grpDatosVehiculo.Text = "Datos del Vehículo";
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Font = new Font("Segoe UI", 9F);
            lblMarca.Location = new Point(20, 35);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(107, 15);
            lblMarca.TabIndex = 0;
            lblMarca.Text = "Marca del vehículo";
            // 
            // txtMarca
            // 
            txtMarca.Location = new Point(20, 54);
            txtMarca.Name = "txtMarca";
            txtMarca.Size = new Size(245, 25);
            txtMarca.TabIndex = 1;
            // 
            // lblModelo
            // 
            lblModelo.AutoSize = true;
            lblModelo.Font = new Font("Segoe UI", 9F);
            lblModelo.Location = new Point(20, 84);
            lblModelo.Name = "lblModelo";
            lblModelo.Size = new Size(115, 15);
            lblModelo.TabIndex = 2;
            lblModelo.Text = "Modelo del vehículo";
            // 
            // txtModelo
            // 
            txtModelo.Location = new Point(20, 103);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(245, 25);
            txtModelo.TabIndex = 3;
            // 
            // lblKmActual
            // 
            lblKmActual.AutoSize = true;
            lblKmActual.Font = new Font("Segoe UI", 9F);
            lblKmActual.Location = new Point(20, 133);
            lblKmActual.Name = "lblKmActual";
            lblKmActual.Size = new Size(102, 15);
            lblKmActual.TabIndex = 4;
            lblKmActual.Text = "Kilometraje actual";
            // 
            // txtKmActual
            // 
            txtKmActual.Location = new Point(20, 152);
            txtKmActual.Name = "txtKmActual";
            txtKmActual.Size = new Size(245, 25);
            txtKmActual.TabIndex = 5;
            // 
            // lblKmAceite
            // 
            lblKmAceite.AutoSize = true;
            lblKmAceite.Font = new Font("Segoe UI", 9F);
            lblKmAceite.Location = new Point(20, 182);
            lblKmAceite.Name = "lblKmAceite";
            lblKmAceite.Size = new Size(136, 15);
            lblKmAceite.TabIndex = 6;
            lblKmAceite.Text = "Último cambio de aceite";
            // 
            // txtKmAceite
            // 
            txtKmAceite.Location = new Point(20, 201);
            txtKmAceite.Name = "txtKmAceite";
            txtKmAceite.Size = new Size(245, 25);
            txtKmAceite.TabIndex = 7;
            // 
            // lblKmFiltro
            // 
            lblKmFiltro.AutoSize = true;
            lblKmFiltro.Font = new Font("Segoe UI", 9F);
            lblKmFiltro.Location = new Point(20, 231);
            lblKmFiltro.Name = "lblKmFiltro";
            lblKmFiltro.Size = new Size(130, 15);
            lblKmFiltro.TabIndex = 8;
            lblKmFiltro.Text = "Último cambio de filtro";
            // 
            // txtKmFiltro
            // 
            txtKmFiltro.Location = new Point(20, 250);
            txtKmFiltro.Name = "txtKmFiltro";
            txtKmFiltro.Size = new Size(245, 25);
            txtKmFiltro.TabIndex = 9;
            // 
            // lblKmGomas
            // 
            lblKmGomas.AutoSize = true;
            lblKmGomas.Font = new Font("Segoe UI", 9F);
            lblKmGomas.Location = new Point(20, 280);
            lblKmGomas.Name = "lblKmGomas";
            lblKmGomas.Size = new Size(136, 15);
            lblKmGomas.TabIndex = 10;
            lblKmGomas.Text = "Instalación de las gomas";
            // 
            // txtKmGomas
            // 
            txtKmGomas.Location = new Point(20, 299);
            txtKmGomas.Name = "txtKmGomas";
            txtKmGomas.Size = new Size(245, 25);
            txtKmGomas.TabIndex = 11;
            // 
            // grpResultados
            // 
            grpResultados.Controls.Add(lblResultadoAceite);
            grpResultados.Controls.Add(lblResultadoFiltro);
            grpResultados.Controls.Add(lblResultadoGomas);
            grpResultados.Controls.Add(lblEstadoGeneral);
            grpResultados.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpResultados.Location = new Point(345, 70);
            grpResultados.Name = "grpResultados";
            grpResultados.Size = new Size(455, 205);
            grpResultados.TabIndex = 1;
            grpResultados.TabStop = false;
            grpResultados.Text = "Resultados";
            // 
            // lblResultadoAceite
            // 
            lblResultadoAceite.BorderStyle = BorderStyle.FixedSingle;
            lblResultadoAceite.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblResultadoAceite.Location = new Point(20, 35);
            lblResultadoAceite.Name = "lblResultadoAceite";
            lblResultadoAceite.Size = new Size(130, 75);
            lblResultadoAceite.TabIndex = 0;
            lblResultadoAceite.Text = "Próximo cambio de aceite";
            lblResultadoAceite.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblResultadoFiltro
            // 
            lblResultadoFiltro.BorderStyle = BorderStyle.FixedSingle;
            lblResultadoFiltro.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblResultadoFiltro.Location = new Point(160, 35);
            lblResultadoFiltro.Name = "lblResultadoFiltro";
            lblResultadoFiltro.Size = new Size(130, 75);
            lblResultadoFiltro.TabIndex = 1;
            lblResultadoFiltro.Text = "Próximo cambio de filtro";
            lblResultadoFiltro.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblResultadoGomas
            // 
            lblResultadoGomas.BorderStyle = BorderStyle.FixedSingle;
            lblResultadoGomas.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblResultadoGomas.Location = new Point(300, 35);
            lblResultadoGomas.Name = "lblResultadoGomas";
            lblResultadoGomas.Size = new Size(130, 75);
            lblResultadoGomas.TabIndex = 2;
            lblResultadoGomas.Text = "Kilómetros recorridos por las gomas";
            lblResultadoGomas.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblEstadoGeneral
            // 
            lblEstadoGeneral.AutoSize = true;
            lblEstadoGeneral.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblEstadoGeneral.ForeColor = Color.SeaGreen;
            lblEstadoGeneral.Location = new Point(20, 145);
            lblEstadoGeneral.Name = "lblEstadoGeneral";
            lblEstadoGeneral.Size = new Size(274, 20);
            lblEstadoGeneral.TabIndex = 3;
            lblEstadoGeneral.Text = "Estado general: pendiente de consulta";
            // 
            // grpEstadoMantenimiento
            // 
            grpEstadoMantenimiento.Controls.Add(lblEstadoAceite);
            grpEstadoMantenimiento.Controls.Add(pbAceite);
            grpEstadoMantenimiento.Controls.Add(lblEstadoFiltro);
            grpEstadoMantenimiento.Controls.Add(pbFiltro);
            grpEstadoMantenimiento.Controls.Add(lblEstadoGomas);
            grpEstadoMantenimiento.Controls.Add(pbGomas);
            grpEstadoMantenimiento.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpEstadoMantenimiento.Location = new Point(345, 285);
            grpEstadoMantenimiento.Name = "grpEstadoMantenimiento";
            grpEstadoMantenimiento.Size = new Size(455, 145);
            grpEstadoMantenimiento.TabIndex = 2;
            grpEstadoMantenimiento.TabStop = false;
            grpEstadoMantenimiento.Text = "Estado del Mantenimiento";
            // 
            // lblEstadoAceite
            // 
            lblEstadoAceite.AutoSize = true;
            lblEstadoAceite.Font = new Font("Segoe UI", 9F);
            lblEstadoAceite.Location = new Point(20, 31);
            lblEstadoAceite.Name = "lblEstadoAceite";
            lblEstadoAceite.Size = new Size(40, 15);
            lblEstadoAceite.TabIndex = 0;
            lblEstadoAceite.Text = "Aceite";
            // 
            // pbAceite
            // 
            pbAceite.Location = new Point(85, 29);
            pbAceite.Name = "pbAceite";
            pbAceite.Size = new Size(345, 20);
            pbAceite.TabIndex = 1;
            // 
            // lblEstadoFiltro
            // 
            lblEstadoFiltro.AutoSize = true;
            lblEstadoFiltro.Font = new Font("Segoe UI", 9F);
            lblEstadoFiltro.Location = new Point(20, 66);
            lblEstadoFiltro.Name = "lblEstadoFiltro";
            lblEstadoFiltro.Size = new Size(34, 15);
            lblEstadoFiltro.TabIndex = 2;
            lblEstadoFiltro.Text = "Filtro";
            // 
            // pbFiltro
            // 
            pbFiltro.Location = new Point(85, 64);
            pbFiltro.Name = "pbFiltro";
            pbFiltro.Size = new Size(345, 20);
            pbFiltro.TabIndex = 3;
            // 
            // lblEstadoGomas
            // 
            lblEstadoGomas.AutoSize = true;
            lblEstadoGomas.Font = new Font("Segoe UI", 9F);
            lblEstadoGomas.Location = new Point(20, 101);
            lblEstadoGomas.Name = "lblEstadoGomas";
            lblEstadoGomas.Size = new Size(44, 15);
            lblEstadoGomas.TabIndex = 4;
            lblEstadoGomas.Text = "Gomas";
            // 
            // pbGomas
            // 
            pbGomas.Location = new Point(85, 99);
            pbGomas.Name = "pbGomas";
            pbGomas.Size = new Size(345, 20);
            pbGomas.TabIndex = 5;
            // 
            // grpHistorial
            // 
            grpHistorial.Controls.Add(lstHistorial);
            grpHistorial.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpHistorial.Location = new Point(825, 70);
            grpHistorial.Name = "grpHistorial";
            grpHistorial.Size = new Size(280, 360);
            grpHistorial.TabIndex = 3;
            grpHistorial.TabStop = false;
            grpHistorial.Text = "Historial";
            // 
            // lstHistorial
            // 
            lstHistorial.Dock = DockStyle.Fill;
            lstHistorial.Font = new Font("Segoe UI", 9F);
            lstHistorial.HorizontalScrollbar = true;
            lstHistorial.IntegralHeight = false;
            lstHistorial.Location = new Point(3, 21);
            lstHistorial.Name = "lstHistorial";
            lstHistorial.Size = new Size(274, 336);
            lstHistorial.TabIndex = 0;
            // 
            // grpAlertas
            // 
            grpAlertas.Controls.Add(lblRecomendaciones);
            grpAlertas.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpAlertas.Location = new Point(24, 433);
            grpAlertas.Name = "grpAlertas";
            grpAlertas.Size = new Size(1081, 141);
            grpAlertas.TabIndex = 4;
            grpAlertas.TabStop = false;
            grpAlertas.Text = "Alertas de mantenimiento";
            grpAlertas.Enter += grpAlertas_Enter;
            // 
            // lblRecomendaciones
            // 
            lblRecomendaciones.Dock = DockStyle.Fill;
            lblRecomendaciones.Font = new Font("Segoe UI", 10F);
            lblRecomendaciones.Location = new Point(3, 21);
            lblRecomendaciones.Name = "lblRecomendaciones";
            lblRecomendaciones.Padding = new Padding(12);
            lblRecomendaciones.Size = new Size(1075, 117);
            lblRecomendaciones.TabIndex = 0;
            lblRecomendaciones.Text = "Introduzca los datos y pulse «Calcular mantenimiento».";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(31, 78, 121);
            lblTitulo.Location = new Point(24, 18);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(560, 32);
            lblTitulo.TabIndex = 5;
            lblTitulo.Text = "Sistema de Control de Mantenimiento Vehicular";
            lblTitulo.Click += lblTitulo_Click;
            // 
            // btnCalcular
            // 
            btnCalcular.BackColor = Color.FromArgb(31, 78, 121);
            btnCalcular.FlatAppearance.BorderSize = 0;
            btnCalcular.FlatStyle = FlatStyle.Flat;
            btnCalcular.ForeColor = Color.White;
            btnCalcular.Location = new Point(925, 580);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(180, 40);
            btnCalcular.TabIndex = 10;
            btnCalcular.Text = "Calcular mantenimiento";
            btnCalcular.UseVisualStyleBackColor = false;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.FromArgb(112, 173, 71);
            btnActualizar.FlatAppearance.BorderSize = 0;
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.ForeColor = Color.White;
            btnActualizar.Location = new Point(725, 580);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(180, 40);
            btnActualizar.TabIndex = 9;
            btnActualizar.Text = "Actualizar datos";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(237, 125, 49);
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(24, 580);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(180, 40);
            btnLimpiar.TabIndex = 6;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnCargarEjemplo
            // 
            btnCargarEjemplo.BackColor = Color.FromArgb(91, 155, 213);
            btnCargarEjemplo.FlatAppearance.BorderSize = 0;
            btnCargarEjemplo.FlatStyle = FlatStyle.Flat;
            btnCargarEjemplo.ForeColor = Color.White;
            btnCargarEjemplo.Location = new Point(224, 580);
            btnCargarEjemplo.Name = "btnCargarEjemplo";
            btnCargarEjemplo.Size = new Size(180, 40);
            btnCargarEjemplo.TabIndex = 7;
            btnCargarEjemplo.Text = "Cargar ejemplo";
            btnCargarEjemplo.UseVisualStyleBackColor = false;
            btnCargarEjemplo.Click += btnCargarEjemplo_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.FromArgb(192, 0, 0);
            btnSalir.FlatAppearance.BorderSize = 0;
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.ForeColor = Color.White;
            btnSalir.Location = new Point(424, 580);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(180, 40);
            btnSalir.TabIndex = 8;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // FrmMantenimientoVehicular
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1130, 650);
            Controls.Add(lblTitulo);
            Controls.Add(grpDatosVehiculo);
            Controls.Add(grpResultados);
            Controls.Add(grpEstadoMantenimiento);
            Controls.Add(grpHistorial);
            Controls.Add(grpAlertas);
            Controls.Add(btnCalcular);
            Controls.Add(btnActualizar);
            Controls.Add(btnLimpiar);
            Controls.Add(btnCargarEjemplo);
            Controls.Add(btnSalir);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmMantenimientoVehicular";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sistema de Control de Mantenimiento Vehicular";
            Load += FormMantenimiento_Load;
            grpDatosVehiculo.ResumeLayout(false);
            grpDatosVehiculo.PerformLayout();
            grpResultados.ResumeLayout(false);
            grpResultados.PerformLayout();
            grpEstadoMantenimiento.ResumeLayout(false);
            grpEstadoMantenimiento.PerformLayout();
            grpHistorial.ResumeLayout(false);
            grpAlertas.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
