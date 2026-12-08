using System;
using System.Drawing;
using System.Windows.Forms;

namespace LogisticaEnvios
{
    partial class FormDespacho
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
            this.tlpPrincipal = new System.Windows.Forms.TableLayoutPanel();
            this.gbCola = new System.Windows.Forms.GroupBox();
            this.dgvCola = new System.Windows.Forms.DataGridView();
            this.gbVehiculo = new System.Windows.Forms.GroupBox();
            this.txtHojaRuta = new System.Windows.Forms.TextBox();
            this.btnHojaRuta = new System.Windows.Forms.Button();
            this.btnEntregar = new System.Windows.Forms.Button();
            this.btnCargar = new System.Windows.Forms.Button();
            this.pbCarga = new System.Windows.Forms.ProgressBar();
            this.lblCapacidad = new System.Windows.Forms.Label();
            this.cmbVehiculo = new System.Windows.Forms.ComboBox();
            this.lblVehiculo = new System.Windows.Forms.Label();
            this.gbCarga = new System.Windows.Forms.GroupBox();
            this.dgvCarga = new System.Windows.Forms.DataGridView();
            this.gbAuditoria = new System.Windows.Forms.GroupBox();
            this.dgvAuditoria = new System.Windows.Forms.DataGridView();
            this.btnDeshacer = new System.Windows.Forms.Button();
            this.statusDespacho = new System.Windows.Forms.StatusStrip();
            this.tslEstado = new System.Windows.Forms.ToolStripStatusLabel();
            this.tlpPrincipal.SuspendLayout();
            this.gbCola.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCola)).BeginInit();
            this.gbVehiculo.SuspendLayout();
            this.gbCarga.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCarga)).BeginInit();
            this.gbAuditoria.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuditoria)).BeginInit();
            this.statusDespacho.SuspendLayout();
            this.SuspendLayout();
            // tlpPrincipal
            this.tlpPrincipal.ColumnCount = 2;
            this.tlpPrincipal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpPrincipal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpPrincipal.Controls.Add(this.gbCola, 0, 0);
            this.tlpPrincipal.Controls.Add(this.gbVehiculo, 1, 0);
            this.tlpPrincipal.Controls.Add(this.gbCarga, 0, 1);
            this.tlpPrincipal.Controls.Add(this.gbAuditoria, 1, 1);
            this.tlpPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPrincipal.Location = new System.Drawing.Point(0, 0);
            this.tlpPrincipal.Name = "tlpPrincipal";
            this.tlpPrincipal.Padding = new System.Windows.Forms.Padding(6);
            this.tlpPrincipal.RowCount = 2;
            this.tlpPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpPrincipal.Size = new System.Drawing.Size(1180, 698);
            this.tlpPrincipal.TabIndex = 0;
            // gbCola
            this.gbCola.Controls.Add(this.dgvCola);
            this.gbCola.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbCola.Location = new System.Drawing.Point(9, 9);
            this.gbCola.Name = "gbCola";
            this.gbCola.Size = new System.Drawing.Size(572, 337);
            this.gbCola.TabIndex = 0;
            this.gbCola.TabStop = false;
            this.gbCola.Text = "Cola de prioridad de despacho";
            // dgvCola
            this.dgvCola.AllowUserToAddRows = false;
            this.dgvCola.AllowUserToDeleteRows = false;
            this.dgvCola.AllowUserToResizeRows = false;
            this.dgvCola.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCola.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvCola.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCola.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCola.Location = new System.Drawing.Point(3, 19);
            this.dgvCola.Name = "dgvCola";
            this.dgvCola.ReadOnly = true;
            this.dgvCola.RowHeadersVisible = false;
            this.dgvCola.RowTemplate.Height = 25;
            this.dgvCola.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCola.Size = new System.Drawing.Size(566, 315);
            this.dgvCola.TabIndex = 0;
            // gbVehiculo
            this.gbVehiculo.Controls.Add(this.txtHojaRuta);
            this.gbVehiculo.Controls.Add(this.btnHojaRuta);
            this.gbVehiculo.Controls.Add(this.btnEntregar);
            this.gbVehiculo.Controls.Add(this.btnCargar);
            this.gbVehiculo.Controls.Add(this.pbCarga);
            this.gbVehiculo.Controls.Add(this.lblCapacidad);
            this.gbVehiculo.Controls.Add(this.cmbVehiculo);
            this.gbVehiculo.Controls.Add(this.lblVehiculo);
            this.gbVehiculo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbVehiculo.Location = new System.Drawing.Point(587, 9);
            this.gbVehiculo.Name = "gbVehiculo";
            this.gbVehiculo.Size = new System.Drawing.Size(584, 337);
            this.gbVehiculo.TabIndex = 1;
            this.gbVehiculo.TabStop = false;
            this.gbVehiculo.Text = "Vehículo, carga y hoja de ruta";
            // lblVehiculo
            this.lblVehiculo.AutoSize = true;
            this.lblVehiculo.Location = new System.Drawing.Point(12, 26);
            this.lblVehiculo.Name = "lblVehiculo";
            this.lblVehiculo.Size = new System.Drawing.Size(50, 15);
            this.lblVehiculo.TabIndex = 0;
            this.lblVehiculo.Text = "Vehículo";
            // cmbVehiculo
            this.cmbVehiculo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVehiculo.FormattingEnabled = true;
            this.cmbVehiculo.Location = new System.Drawing.Point(12, 44);
            this.cmbVehiculo.Name = "cmbVehiculo";
            this.cmbVehiculo.Size = new System.Drawing.Size(260, 23);
            this.cmbVehiculo.TabIndex = 1;
            this.cmbVehiculo.SelectedIndexChanged += new System.EventHandler(this.cmbVehiculo_SelectedIndexChanged);
            // lblCapacidad
            this.lblCapacidad.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCapacidad.Location = new System.Drawing.Point(12, 76);
            this.lblCapacidad.Name = "lblCapacidad";
            this.lblCapacidad.Size = new System.Drawing.Size(560, 18);
            this.lblCapacidad.TabIndex = 2;
            this.lblCapacidad.Text = "Capacidad";
            // pbCarga
            this.pbCarga.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pbCarga.Location = new System.Drawing.Point(12, 98);
            this.pbCarga.Name = "pbCarga";
            this.pbCarga.Size = new System.Drawing.Size(560, 18);
            this.pbCarga.TabIndex = 3;
            // btnCargar
            this.btnCargar.Location = new System.Drawing.Point(12, 126);
            this.btnCargar.Name = "btnCargar";
            this.btnCargar.Size = new System.Drawing.Size(170, 32);
            this.btnCargar.TabIndex = 4;
            this.btnCargar.Text = "Cargar desde la cola";
            this.btnCargar.UseVisualStyleBackColor = true;
            this.btnCargar.Click += new System.EventHandler(this.btnCargar_Click);
            // btnHojaRuta
            this.btnHojaRuta.Location = new System.Drawing.Point(190, 126);
            this.btnHojaRuta.Name = "btnHojaRuta";
            this.btnHojaRuta.Size = new System.Drawing.Size(190, 32);
            this.btnHojaRuta.TabIndex = 5;
            this.btnHojaRuta.Text = "Generar hoja de ruta";
            this.btnHojaRuta.UseVisualStyleBackColor = true;
            this.btnHojaRuta.Click += new System.EventHandler(this.btnHojaRuta_Click);
            // btnEntregar
            this.btnEntregar.Location = new System.Drawing.Point(388, 126);
            this.btnEntregar.Name = "btnEntregar";
            this.btnEntregar.Size = new System.Drawing.Size(184, 32);
            this.btnEntregar.TabIndex = 6;
            this.btnEntregar.Text = "Completar entrega";
            this.btnEntregar.UseVisualStyleBackColor = true;
            this.btnEntregar.Click += new System.EventHandler(this.btnEntregar_Click);
            // txtHojaRuta
            this.txtHojaRuta.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtHojaRuta.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtHojaRuta.Location = new System.Drawing.Point(12, 168);
            this.txtHojaRuta.Multiline = true;
            this.txtHojaRuta.Name = "txtHojaRuta";
            this.txtHojaRuta.ReadOnly = true;
            this.txtHojaRuta.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtHojaRuta.Size = new System.Drawing.Size(560, 158);
            this.txtHojaRuta.TabIndex = 7;
            // gbCarga
            this.gbCarga.Controls.Add(this.dgvCarga);
            this.gbCarga.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbCarga.Location = new System.Drawing.Point(9, 352);
            this.gbCarga.Name = "gbCarga";
            this.gbCarga.Size = new System.Drawing.Size(572, 337);
            this.gbCarga.TabIndex = 2;
            this.gbCarga.TabStop = false;
            this.gbCarga.Text = "Carga del vehículo seleccionado";
            // dgvCarga
            this.dgvCarga.AllowUserToAddRows = false;
            this.dgvCarga.AllowUserToDeleteRows = false;
            this.dgvCarga.AllowUserToResizeRows = false;
            this.dgvCarga.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCarga.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvCarga.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCarga.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCarga.Location = new System.Drawing.Point(3, 19);
            this.dgvCarga.Name = "dgvCarga";
            this.dgvCarga.ReadOnly = true;
            this.dgvCarga.RowHeadersVisible = false;
            this.dgvCarga.RowTemplate.Height = 25;
            this.dgvCarga.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCarga.Size = new System.Drawing.Size(566, 315);
            this.dgvCarga.TabIndex = 0;
            // gbAuditoria
            this.gbAuditoria.Controls.Add(this.dgvAuditoria);
            this.gbAuditoria.Controls.Add(this.btnDeshacer);
            this.gbAuditoria.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbAuditoria.Location = new System.Drawing.Point(587, 352);
            this.gbAuditoria.Name = "gbAuditoria";
            this.gbAuditoria.Size = new System.Drawing.Size(584, 337);
            this.gbAuditoria.TabIndex = 3;
            this.gbAuditoria.TabStop = false;
            this.gbAuditoria.Text = "Pila de auditoría (la cima es la operación más reciente)";
            // dgvAuditoria
            this.dgvAuditoria.AllowUserToAddRows = false;
            this.dgvAuditoria.AllowUserToDeleteRows = false;
            this.dgvAuditoria.AllowUserToResizeRows = false;
            this.dgvAuditoria.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAuditoria.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvAuditoria.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAuditoria.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAuditoria.Location = new System.Drawing.Point(3, 19);
            this.dgvAuditoria.Name = "dgvAuditoria";
            this.dgvAuditoria.ReadOnly = true;
            this.dgvAuditoria.RowHeadersVisible = false;
            this.dgvAuditoria.RowTemplate.Height = 25;
            this.dgvAuditoria.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAuditoria.Size = new System.Drawing.Size(578, 277);
            this.dgvAuditoria.TabIndex = 0;
            // btnDeshacer
            this.btnDeshacer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnDeshacer.Location = new System.Drawing.Point(3, 296);
            this.btnDeshacer.Name = "btnDeshacer";
            this.btnDeshacer.Size = new System.Drawing.Size(578, 38);
            this.btnDeshacer.TabIndex = 1;
            this.btnDeshacer.Text = "Deshacer la última operación (registro, encolado o despacho)";
            this.btnDeshacer.UseVisualStyleBackColor = true;
            this.btnDeshacer.Click += new System.EventHandler(this.btnDeshacer_Click);
            // statusDespacho
            this.statusDespacho.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tslEstado});
            this.statusDespacho.Location = new System.Drawing.Point(0, 698);
            this.statusDespacho.Name = "statusDespacho";
            this.statusDespacho.Size = new System.Drawing.Size(1180, 22);
            this.statusDespacho.TabIndex = 1;
            // tslEstado
            this.tslEstado.Name = "tslEstado";
            this.tslEstado.Size = new System.Drawing.Size(39, 17);
            this.tslEstado.Text = "Listo";
            // FormDespacho
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1180, 720);
            this.Controls.Add(this.tlpPrincipal);
            this.Controls.Add(this.statusDespacho);
            this.MinimumSize = new System.Drawing.Size(980, 600);
            this.Name = "FormDespacho";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Despacho priorizado, flota y auditoría";
            this.Load += new System.EventHandler(this.FormDespacho_Load);
            this.tlpPrincipal.ResumeLayout(false);
            this.gbCola.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCola)).EndInit();
            this.gbVehiculo.ResumeLayout(false);
            this.gbVehiculo.PerformLayout();
            this.gbCarga.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCarga)).EndInit();
            this.gbAuditoria.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuditoria)).EndInit();
            this.statusDespacho.ResumeLayout(false);
            this.statusDespacho.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpPrincipal;
        private System.Windows.Forms.GroupBox gbCola;
        private System.Windows.Forms.DataGridView dgvCola;
        private System.Windows.Forms.GroupBox gbVehiculo;
        private System.Windows.Forms.TextBox txtHojaRuta;
        private System.Windows.Forms.Button btnHojaRuta;
        private System.Windows.Forms.Button btnEntregar;
        private System.Windows.Forms.Button btnCargar;
        private System.Windows.Forms.ProgressBar pbCarga;
        private System.Windows.Forms.Label lblCapacidad;
        private System.Windows.Forms.ComboBox cmbVehiculo;
        private System.Windows.Forms.Label lblVehiculo;
        private System.Windows.Forms.GroupBox gbCarga;
        private System.Windows.Forms.DataGridView dgvCarga;
        private System.Windows.Forms.GroupBox gbAuditoria;
        private System.Windows.Forms.DataGridView dgvAuditoria;
        private System.Windows.Forms.Button btnDeshacer;
        private System.Windows.Forms.StatusStrip statusDespacho;
        private System.Windows.Forms.ToolStripStatusLabel tslEstado;
    }
}
