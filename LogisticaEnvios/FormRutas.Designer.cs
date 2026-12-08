using System;
using System.Drawing;
using System.Windows.Forms;

namespace LogisticaEnvios
{
    partial class FormRutas
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.gbConsulta = new System.Windows.Forms.GroupBox();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.cmbDestino = new System.Windows.Forms.ComboBox();
            this.lblDestino = new System.Windows.Forms.Label();
            this.cmbOrigen = new System.Windows.Forms.ComboBox();
            this.lblOrigen = new System.Windows.Forms.Label();
            this.gbVias = new System.Windows.Forms.GroupBox();
            this.btnCerrarVia = new System.Windows.Forms.Button();
            this.btnActualizarVia = new System.Windows.Forms.Button();
            this.nudPesoVia = new System.Windows.Forms.NumericUpDown();
            this.lblPesoVia = new System.Windows.Forms.Label();
            this.cmbViaB = new System.Windows.Forms.ComboBox();
            this.lblViaB = new System.Windows.Forms.Label();
            this.cmbViaA = new System.Windows.Forms.ComboBox();
            this.lblViaA = new System.Windows.Forms.Label();
            this.tabResultados = new System.Windows.Forms.TabControl();
            this.tabRuta = new System.Windows.Forms.TabPage();
            this.txtRuta = new System.Windows.Forms.TextBox();
            this.tabTraza = new System.Windows.Forms.TabPage();
            this.txtTraza = new System.Windows.Forms.TextBox();
            this.tabDistancias = new System.Windows.Forms.TabPage();
            this.dgvDistancias = new System.Windows.Forms.DataGridView();
            this.mapaRed = new LogisticaEnvios.Controles.MapaRed();
            this.statusRutas = new System.Windows.Forms.StatusStrip();
            this.tslEstado = new System.Windows.Forms.ToolStripStatusLabel();
            this.gbConsulta.SuspendLayout();
            this.gbVias.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPesoVia)).BeginInit();
            this.tabResultados.SuspendLayout();
            this.tabRuta.SuspendLayout();
            this.tabTraza.SuspendLayout();
            this.tabDistancias.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDistancias)).BeginInit();
            this.statusRutas.SuspendLayout();
            this.SuspendLayout();
            // gbConsulta
            this.gbConsulta.Controls.Add(this.btnCalcular);
            this.gbConsulta.Controls.Add(this.cmbDestino);
            this.gbConsulta.Controls.Add(this.lblDestino);
            this.gbConsulta.Controls.Add(this.cmbOrigen);
            this.gbConsulta.Controls.Add(this.lblOrigen);
            this.gbConsulta.Location = new System.Drawing.Point(12, 12);
            this.gbConsulta.Name = "gbConsulta";
            this.gbConsulta.Size = new System.Drawing.Size(360, 132);
            this.gbConsulta.TabIndex = 0;
            this.gbConsulta.TabStop = false;
            this.gbConsulta.Text = "Consulta de ruta óptima";
            // lblOrigen
            this.lblOrigen.AutoSize = true;
            this.lblOrigen.Location = new System.Drawing.Point(16, 26);
            this.lblOrigen.Name = "lblOrigen";
            this.lblOrigen.Size = new System.Drawing.Size(41, 15);
            this.lblOrigen.TabIndex = 0;
            this.lblOrigen.Text = "Origen";
            // cmbOrigen
            this.cmbOrigen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOrigen.FormattingEnabled = true;
            this.cmbOrigen.Location = new System.Drawing.Point(16, 44);
            this.cmbOrigen.Name = "cmbOrigen";
            this.cmbOrigen.Size = new System.Drawing.Size(150, 23);
            this.cmbOrigen.TabIndex = 1;
            // lblDestino
            this.lblDestino.AutoSize = true;
            this.lblDestino.Location = new System.Drawing.Point(186, 26);
            this.lblDestino.Name = "lblDestino";
            this.lblDestino.Size = new System.Drawing.Size(47, 15);
            this.lblDestino.TabIndex = 2;
            this.lblDestino.Text = "Destino";
            // cmbDestino
            this.cmbDestino.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDestino.FormattingEnabled = true;
            this.cmbDestino.Location = new System.Drawing.Point(186, 44);
            this.cmbDestino.Name = "cmbDestino";
            this.cmbDestino.Size = new System.Drawing.Size(150, 23);
            this.cmbDestino.TabIndex = 3;
            // btnCalcular
            this.btnCalcular.Location = new System.Drawing.Point(16, 84);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(320, 34);
            this.btnCalcular.TabIndex = 4;
            this.btnCalcular.Text = "Calcular ruta óptima (Dijkstra)";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // gbVias
            this.gbVias.Controls.Add(this.btnCerrarVia);
            this.gbVias.Controls.Add(this.btnActualizarVia);
            this.gbVias.Controls.Add(this.nudPesoVia);
            this.gbVias.Controls.Add(this.lblPesoVia);
            this.gbVias.Controls.Add(this.cmbViaB);
            this.gbVias.Controls.Add(this.lblViaB);
            this.gbVias.Controls.Add(this.cmbViaA);
            this.gbVias.Controls.Add(this.lblViaA);
            this.gbVias.Location = new System.Drawing.Point(12, 152);
            this.gbVias.Name = "gbVias";
            this.gbVias.Size = new System.Drawing.Size(360, 176);
            this.gbVias.TabIndex = 1;
            this.gbVias.TabStop = false;
            this.gbVias.Text = "Gestión dinámica de vías";
            // lblViaA
            this.lblViaA.AutoSize = true;
            this.lblViaA.Location = new System.Drawing.Point(16, 26);
            this.lblViaA.Name = "lblViaA";
            this.lblViaA.Size = new System.Drawing.Size(59, 15);
            this.lblViaA.TabIndex = 0;
            this.lblViaA.Text = "Extremo A";
            // cmbViaA
            this.cmbViaA.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbViaA.FormattingEnabled = true;
            this.cmbViaA.Location = new System.Drawing.Point(16, 44);
            this.cmbViaA.Name = "cmbViaA";
            this.cmbViaA.Size = new System.Drawing.Size(150, 23);
            this.cmbViaA.TabIndex = 1;
            // lblViaB
            this.lblViaB.AutoSize = true;
            this.lblViaB.Location = new System.Drawing.Point(186, 26);
            this.lblViaB.Name = "lblViaB";
            this.lblViaB.Size = new System.Drawing.Size(59, 15);
            this.lblViaB.TabIndex = 2;
            this.lblViaB.Text = "Extremo B";
            // cmbViaB
            this.cmbViaB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbViaB.FormattingEnabled = true;
            this.cmbViaB.Location = new System.Drawing.Point(186, 44);
            this.cmbViaB.Name = "cmbViaB";
            this.cmbViaB.Size = new System.Drawing.Size(150, 23);
            this.cmbViaB.TabIndex = 3;
            // lblPesoVia
            this.lblPesoVia.AutoSize = true;
            this.lblPesoVia.Location = new System.Drawing.Point(16, 80);
            this.lblPesoVia.Name = "lblPesoVia";
            this.lblPesoVia.Size = new System.Drawing.Size(79, 15);
            this.lblPesoVia.TabIndex = 4;
            this.lblPesoVia.Text = "Distancia (km)";
            // nudPesoVia
            this.nudPesoVia.DecimalPlaces = 1;
            this.nudPesoVia.Location = new System.Drawing.Point(16, 98);
            this.nudPesoVia.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            this.nudPesoVia.Minimum = new decimal(new int[] { 1, 0, 0, 65536 });
            this.nudPesoVia.Name = "nudPesoVia";
            this.nudPesoVia.Size = new System.Drawing.Size(150, 23);
            this.nudPesoVia.TabIndex = 5;
            this.nudPesoVia.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // btnActualizarVia
            this.btnActualizarVia.Location = new System.Drawing.Point(16, 134);
            this.btnActualizarVia.Name = "btnActualizarVia";
            this.btnActualizarVia.Size = new System.Drawing.Size(170, 32);
            this.btnActualizarVia.TabIndex = 6;
            this.btnActualizarVia.Text = "Agregar o actualizar vía";
            this.btnActualizarVia.UseVisualStyleBackColor = true;
            this.btnActualizarVia.Click += new System.EventHandler(this.btnActualizarVia_Click);
            // btnCerrarVia
            this.btnCerrarVia.Location = new System.Drawing.Point(194, 134);
            this.btnCerrarVia.Name = "btnCerrarVia";
            this.btnCerrarVia.Size = new System.Drawing.Size(142, 32);
            this.btnCerrarVia.TabIndex = 7;
            this.btnCerrarVia.Text = "Cerrar vía";
            this.btnCerrarVia.UseVisualStyleBackColor = true;
            this.btnCerrarVia.Click += new System.EventHandler(this.btnCerrarVia_Click);
            // tabResultados
            this.tabResultados.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.tabResultados.Controls.Add(this.tabRuta);
            this.tabResultados.Controls.Add(this.tabTraza);
            this.tabResultados.Controls.Add(this.tabDistancias);
            this.tabResultados.Location = new System.Drawing.Point(12, 336);
            this.tabResultados.Name = "tabResultados";
            this.tabResultados.SelectedIndex = 0;
            this.tabResultados.Size = new System.Drawing.Size(360, 370);
            this.tabResultados.TabIndex = 2;
            // tabRuta
            this.tabRuta.Controls.Add(this.txtRuta);
            this.tabRuta.Location = new System.Drawing.Point(4, 24);
            this.tabRuta.Name = "tabRuta";
            this.tabRuta.Padding = new System.Windows.Forms.Padding(3);
            this.tabRuta.Size = new System.Drawing.Size(352, 342);
            this.tabRuta.TabIndex = 0;
            this.tabRuta.Text = "Hoja de ruta";
            this.tabRuta.UseVisualStyleBackColor = true;
            // txtRuta
            this.txtRuta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtRuta.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtRuta.Location = new System.Drawing.Point(3, 3);
            this.txtRuta.Multiline = true;
            this.txtRuta.Name = "txtRuta";
            this.txtRuta.ReadOnly = true;
            this.txtRuta.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRuta.Size = new System.Drawing.Size(346, 336);
            this.txtRuta.TabIndex = 0;
            // tabTraza
            this.tabTraza.Controls.Add(this.txtTraza);
            this.tabTraza.Location = new System.Drawing.Point(4, 24);
            this.tabTraza.Name = "tabTraza";
            this.tabTraza.Padding = new System.Windows.Forms.Padding(3);
            this.tabTraza.Size = new System.Drawing.Size(352, 342);
            this.tabTraza.TabIndex = 1;
            this.tabTraza.Text = "Traza de Dijkstra";
            this.tabTraza.UseVisualStyleBackColor = true;
            // txtTraza
            this.txtTraza.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTraza.Font = new System.Drawing.Font("Consolas", 8.5F);
            this.txtTraza.Location = new System.Drawing.Point(3, 3);
            this.txtTraza.Multiline = true;
            this.txtTraza.Name = "txtTraza";
            this.txtTraza.ReadOnly = true;
            this.txtTraza.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtTraza.Size = new System.Drawing.Size(346, 336);
            this.txtTraza.TabIndex = 0;
            this.txtTraza.WordWrap = false;
            // tabDistancias
            this.tabDistancias.Controls.Add(this.dgvDistancias);
            this.tabDistancias.Location = new System.Drawing.Point(4, 24);
            this.tabDistancias.Name = "tabDistancias";
            this.tabDistancias.Padding = new System.Windows.Forms.Padding(3);
            this.tabDistancias.Size = new System.Drawing.Size(352, 342);
            this.tabDistancias.TabIndex = 2;
            this.tabDistancias.Text = "Tabla de distancias";
            this.tabDistancias.UseVisualStyleBackColor = true;
            // dgvDistancias
            this.dgvDistancias.AllowUserToAddRows = false;
            this.dgvDistancias.AllowUserToDeleteRows = false;
            this.dgvDistancias.AllowUserToResizeRows = false;
            this.dgvDistancias.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDistancias.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvDistancias.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDistancias.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDistancias.Location = new System.Drawing.Point(3, 3);
            this.dgvDistancias.Name = "dgvDistancias";
            this.dgvDistancias.ReadOnly = true;
            this.dgvDistancias.RowHeadersVisible = false;
            this.dgvDistancias.RowTemplate.Height = 25;
            this.dgvDistancias.Size = new System.Drawing.Size(346, 336);
            this.dgvDistancias.TabIndex = 0;
            // mapaRed
            this.mapaRed.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.mapaRed.BackColor = System.Drawing.Color.White;
            this.mapaRed.Location = new System.Drawing.Point(384, 12);
            this.mapaRed.Name = "mapaRed";
            this.mapaRed.Size = new System.Drawing.Size(774, 694);
            this.mapaRed.TabIndex = 3;
            // statusRutas
            this.statusRutas.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tslEstado});
            this.statusRutas.Location = new System.Drawing.Point(0, 718);
            this.statusRutas.Name = "statusRutas";
            this.statusRutas.Size = new System.Drawing.Size(1170, 22);
            this.statusRutas.TabIndex = 4;
            // tslEstado
            this.tslEstado.Name = "tslEstado";
            this.tslEstado.Size = new System.Drawing.Size(39, 17);
            this.tslEstado.Text = "Listo";
            // FormRutas
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1170, 740);
            this.Controls.Add(this.statusRutas);
            this.Controls.Add(this.mapaRed);
            this.Controls.Add(this.tabResultados);
            this.Controls.Add(this.gbVias);
            this.Controls.Add(this.gbConsulta);
            this.MinimumSize = new System.Drawing.Size(1000, 640);
            this.Name = "FormRutas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Red logística y ruteo óptimo";
            this.Load += new System.EventHandler(this.FormRutas_Load);
            this.gbConsulta.ResumeLayout(false);
            this.gbConsulta.PerformLayout();
            this.gbVias.ResumeLayout(false);
            this.gbVias.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPesoVia)).EndInit();
            this.tabResultados.ResumeLayout(false);
            this.tabRuta.ResumeLayout(false);
            this.tabRuta.PerformLayout();
            this.tabTraza.ResumeLayout(false);
            this.tabTraza.PerformLayout();
            this.tabDistancias.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDistancias)).EndInit();
            this.statusRutas.ResumeLayout(false);
            this.statusRutas.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox gbConsulta;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.ComboBox cmbDestino;
        private System.Windows.Forms.Label lblDestino;
        private System.Windows.Forms.ComboBox cmbOrigen;
        private System.Windows.Forms.Label lblOrigen;
        private System.Windows.Forms.GroupBox gbVias;
        private System.Windows.Forms.Button btnCerrarVia;
        private System.Windows.Forms.Button btnActualizarVia;
        private System.Windows.Forms.NumericUpDown nudPesoVia;
        private System.Windows.Forms.Label lblPesoVia;
        private System.Windows.Forms.ComboBox cmbViaB;
        private System.Windows.Forms.Label lblViaB;
        private System.Windows.Forms.ComboBox cmbViaA;
        private System.Windows.Forms.Label lblViaA;
        private System.Windows.Forms.TabControl tabResultados;
        private System.Windows.Forms.TabPage tabRuta;
        private System.Windows.Forms.TextBox txtRuta;
        private System.Windows.Forms.TabPage tabTraza;
        private System.Windows.Forms.TextBox txtTraza;
        private System.Windows.Forms.TabPage tabDistancias;
        private System.Windows.Forms.DataGridView dgvDistancias;
        private LogisticaEnvios.Controles.MapaRed mapaRed;
        private System.Windows.Forms.StatusStrip statusRutas;
        private System.Windows.Forms.ToolStripStatusLabel tslEstado;
    }
}
