using System;
using System.Drawing;
using System.Windows.Forms;

namespace LogisticaEnvios
{
    partial class FormCatalogo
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
            this.gbBusqueda = new System.Windows.Forms.GroupBox();
            this.txtDetalle = new System.Windows.Forms.TextBox();
            this.lblEstructuras = new System.Windows.Forms.Label();
            this.lblMetricas = new System.Windows.Forms.Label();
            this.btnBuscarSecuencial = new System.Windows.Forms.Button();
            this.btnBuscarHash = new System.Windows.Forms.Button();
            this.btnBuscarArbol = new System.Windows.Forms.Button();
            this.txtGuia = new System.Windows.Forms.TextBox();
            this.lblGuia = new System.Windows.Forms.Label();
            this.gbRendimiento = new System.Windows.Forms.GroupBox();
            this.dgvRendimiento = new System.Windows.Forms.DataGridView();
            this.lblAltura = new System.Windows.Forms.Label();
            this.btnRendimiento = new System.Windows.Forms.Button();
            this.nudBusquedas = new System.Windows.Forms.NumericUpDown();
            this.lblBusquedas = new System.Windows.Forms.Label();
            this.cmbTamano = new System.Windows.Forms.ComboBox();
            this.lblTamano = new System.Windows.Forms.Label();
            this.gbBusqueda.SuspendLayout();
            this.gbRendimiento.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRendimiento)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBusquedas)).BeginInit();
            this.SuspendLayout();
            // gbBusqueda
            this.gbBusqueda.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbBusqueda.Controls.Add(this.txtDetalle);
            this.gbBusqueda.Controls.Add(this.lblEstructuras);
            this.gbBusqueda.Controls.Add(this.lblMetricas);
            this.gbBusqueda.Controls.Add(this.btnBuscarSecuencial);
            this.gbBusqueda.Controls.Add(this.btnBuscarHash);
            this.gbBusqueda.Controls.Add(this.btnBuscarArbol);
            this.gbBusqueda.Controls.Add(this.txtGuia);
            this.gbBusqueda.Controls.Add(this.lblGuia);
            this.gbBusqueda.Location = new System.Drawing.Point(12, 12);
            this.gbBusqueda.Name = "gbBusqueda";
            this.gbBusqueda.Size = new System.Drawing.Size(1036, 214);
            this.gbBusqueda.TabIndex = 0;
            this.gbBusqueda.TabStop = false;
            this.gbBusqueda.Text = "Búsqueda por número de guía";
            // lblGuia
            this.lblGuia.AutoSize = true;
            this.lblGuia.Location = new System.Drawing.Point(16, 28);
            this.lblGuia.Name = "lblGuia";
            this.lblGuia.Size = new System.Drawing.Size(89, 15);
            this.lblGuia.TabIndex = 0;
            this.lblGuia.Text = "Número de guía";
            // txtGuia
            this.txtGuia.Location = new System.Drawing.Point(16, 48);
            this.txtGuia.MaxLength = 9;
            this.txtGuia.Name = "txtGuia";
            this.txtGuia.Size = new System.Drawing.Size(160, 23);
            this.txtGuia.TabIndex = 1;
            // btnBuscarArbol
            this.btnBuscarArbol.Location = new System.Drawing.Point(190, 44);
            this.btnBuscarArbol.Name = "btnBuscarArbol";
            this.btnBuscarArbol.Size = new System.Drawing.Size(150, 32);
            this.btnBuscarArbol.TabIndex = 2;
            this.btnBuscarArbol.Text = "Buscar en el ABB";
            this.btnBuscarArbol.UseVisualStyleBackColor = true;
            this.btnBuscarArbol.Click += new System.EventHandler(this.btnBuscarArbol_Click);
            // btnBuscarHash
            this.btnBuscarHash.Location = new System.Drawing.Point(346, 44);
            this.btnBuscarHash.Name = "btnBuscarHash";
            this.btnBuscarHash.Size = new System.Drawing.Size(150, 32);
            this.btnBuscarHash.TabIndex = 3;
            this.btnBuscarHash.Text = "Buscar en la tabla hash";
            this.btnBuscarHash.UseVisualStyleBackColor = true;
            this.btnBuscarHash.Click += new System.EventHandler(this.btnBuscarHash_Click);
            // btnBuscarSecuencial
            this.btnBuscarSecuencial.Location = new System.Drawing.Point(502, 44);
            this.btnBuscarSecuencial.Name = "btnBuscarSecuencial";
            this.btnBuscarSecuencial.Size = new System.Drawing.Size(170, 32);
            this.btnBuscarSecuencial.TabIndex = 4;
            this.btnBuscarSecuencial.Text = "Búsqueda secuencial";
            this.btnBuscarSecuencial.UseVisualStyleBackColor = true;
            this.btnBuscarSecuencial.Click += new System.EventHandler(this.btnBuscarSecuencial_Click);
            // lblMetricas
            this.lblMetricas.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMetricas.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblMetricas.ForeColor = System.Drawing.Color.FromArgb(31, 56, 100);
            this.lblMetricas.Location = new System.Drawing.Point(16, 88);
            this.lblMetricas.Name = "lblMetricas";
            this.lblMetricas.Size = new System.Drawing.Size(1004, 20);
            this.lblMetricas.TabIndex = 5;
            this.lblMetricas.Text = "Elige un método de búsqueda para ver comparaciones y tiempo.";
            // lblEstructuras
            this.lblEstructuras.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblEstructuras.Location = new System.Drawing.Point(16, 112);
            this.lblEstructuras.Name = "lblEstructuras";
            this.lblEstructuras.Size = new System.Drawing.Size(1004, 20);
            this.lblEstructuras.TabIndex = 6;
            this.lblEstructuras.Text = "Índices";
            // txtDetalle
            this.txtDetalle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDetalle.Location = new System.Drawing.Point(16, 138);
            this.txtDetalle.Multiline = true;
            this.txtDetalle.Name = "txtDetalle";
            this.txtDetalle.ReadOnly = true;
            this.txtDetalle.Size = new System.Drawing.Size(1004, 62);
            this.txtDetalle.TabIndex = 7;
            // gbRendimiento
            this.gbRendimiento.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbRendimiento.Controls.Add(this.dgvRendimiento);
            this.gbRendimiento.Controls.Add(this.lblAltura);
            this.gbRendimiento.Controls.Add(this.btnRendimiento);
            this.gbRendimiento.Controls.Add(this.nudBusquedas);
            this.gbRendimiento.Controls.Add(this.lblBusquedas);
            this.gbRendimiento.Controls.Add(this.cmbTamano);
            this.gbRendimiento.Controls.Add(this.lblTamano);
            this.gbRendimiento.Location = new System.Drawing.Point(12, 236);
            this.gbRendimiento.Name = "gbRendimiento";
            this.gbRendimiento.Size = new System.Drawing.Size(1036, 432);
            this.gbRendimiento.TabIndex = 1;
            this.gbRendimiento.TabStop = false;
            this.gbRendimiento.Text = "Prueba de rendimiento: recuperación de datos";
            // lblTamano
            this.lblTamano.AutoSize = true;
            this.lblTamano.Location = new System.Drawing.Point(16, 28);
            this.lblTamano.Name = "lblTamano";
            this.lblTamano.Size = new System.Drawing.Size(113, 15);
            this.lblTamano.TabIndex = 0;
            this.lblTamano.Text = "Elementos indexados";
            // cmbTamano
            this.cmbTamano.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTamano.FormattingEnabled = true;
            this.cmbTamano.Items.AddRange(new object[] {
            "10000",
            "50000",
            "100000"});
            this.cmbTamano.Location = new System.Drawing.Point(16, 48);
            this.cmbTamano.Name = "cmbTamano";
            this.cmbTamano.Size = new System.Drawing.Size(130, 23);
            this.cmbTamano.TabIndex = 1;
            // lblBusquedas
            this.lblBusquedas.AutoSize = true;
            this.lblBusquedas.Location = new System.Drawing.Point(164, 28);
            this.lblBusquedas.Name = "lblBusquedas";
            this.lblBusquedas.Size = new System.Drawing.Size(116, 15);
            this.lblBusquedas.TabIndex = 2;
            this.lblBusquedas.Text = "Búsquedas a realizar";
            // nudBusquedas
            this.nudBusquedas.Increment = new decimal(new int[] { 500, 0, 0, 0 });
            this.nudBusquedas.Location = new System.Drawing.Point(164, 48);
            this.nudBusquedas.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.nudBusquedas.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
            this.nudBusquedas.Name = "nudBusquedas";
            this.nudBusquedas.Size = new System.Drawing.Size(120, 23);
            this.nudBusquedas.TabIndex = 3;
            this.nudBusquedas.Value = new decimal(new int[] { 2000, 0, 0, 0 });
            // btnRendimiento
            this.btnRendimiento.Location = new System.Drawing.Point(302, 42);
            this.btnRendimiento.Name = "btnRendimiento";
            this.btnRendimiento.Size = new System.Drawing.Size(200, 34);
            this.btnRendimiento.TabIndex = 4;
            this.btnRendimiento.Text = "Ejecutar comparación";
            this.btnRendimiento.UseVisualStyleBackColor = true;
            this.btnRendimiento.Click += new System.EventHandler(this.btnRendimiento_Click);
            // lblAltura
            this.lblAltura.Location = new System.Drawing.Point(520, 50);
            this.lblAltura.Name = "lblAltura";
            this.lblAltura.Size = new System.Drawing.Size(500, 22);
            this.lblAltura.TabIndex = 5;
            // dgvRendimiento
            this.dgvRendimiento.AllowUserToAddRows = false;
            this.dgvRendimiento.AllowUserToDeleteRows = false;
            this.dgvRendimiento.AllowUserToResizeRows = false;
            this.dgvRendimiento.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRendimiento.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRendimiento.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvRendimiento.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRendimiento.Location = new System.Drawing.Point(16, 92);
            this.dgvRendimiento.Name = "dgvRendimiento";
            this.dgvRendimiento.ReadOnly = true;
            this.dgvRendimiento.RowHeadersVisible = false;
            this.dgvRendimiento.RowTemplate.Height = 25;
            this.dgvRendimiento.Size = new System.Drawing.Size(1004, 326);
            this.dgvRendimiento.TabIndex = 6;
            // FormCatalogo
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1060, 680);
            this.Controls.Add(this.gbRendimiento);
            this.Controls.Add(this.gbBusqueda);
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "FormCatalogo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Catálogo de paquetería e indexación";
            this.Load += new System.EventHandler(this.FormCatalogo_Load);
            this.gbBusqueda.ResumeLayout(false);
            this.gbBusqueda.PerformLayout();
            this.gbRendimiento.ResumeLayout(false);
            this.gbRendimiento.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRendimiento)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBusquedas)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox gbBusqueda;
        private System.Windows.Forms.TextBox txtDetalle;
        private System.Windows.Forms.Label lblEstructuras;
        private System.Windows.Forms.Label lblMetricas;
        private System.Windows.Forms.Button btnBuscarSecuencial;
        private System.Windows.Forms.Button btnBuscarHash;
        private System.Windows.Forms.Button btnBuscarArbol;
        private System.Windows.Forms.TextBox txtGuia;
        private System.Windows.Forms.Label lblGuia;
        private System.Windows.Forms.GroupBox gbRendimiento;
        private System.Windows.Forms.DataGridView dgvRendimiento;
        private System.Windows.Forms.Label lblAltura;
        private System.Windows.Forms.Button btnRendimiento;
        private System.Windows.Forms.NumericUpDown nudBusquedas;
        private System.Windows.Forms.Label lblBusquedas;
        private System.Windows.Forms.ComboBox cmbTamano;
        private System.Windows.Forms.Label lblTamano;
    }
}
