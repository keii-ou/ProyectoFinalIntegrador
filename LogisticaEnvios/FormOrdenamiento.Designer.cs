using System;
using System.Drawing;
using System.Windows.Forms;

namespace LogisticaEnvios
{
    partial class FormOrdenamiento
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
            this.gbPedidos = new System.Windows.Forms.GroupBox();
            this.dgvOrdenados = new System.Windows.Forms.DataGridView();
            this.lblTiempoLocal = new System.Windows.Forms.Label();
            this.btnOrdenarPedidos = new System.Windows.Forms.Button();
            this.cmbCriterio = new System.Windows.Forms.ComboBox();
            this.lblCriterio = new System.Windows.Forms.Label();
            this.gbBanco = new System.Windows.Forms.GroupBox();
            this.graficaTiempos = new LogisticaEnvios.Controles.GraficaLineas();
            this.dgvMediciones = new System.Windows.Forms.DataGridView();
            this.lblEstado = new System.Windows.Forms.Label();
            this.pbProgreso = new System.Windows.Forms.ProgressBar();
            this.btnEjecutarBanco = new System.Windows.Forms.Button();
            this.chkInsercion = new System.Windows.Forms.CheckBox();
            this.chkMerge = new System.Windows.Forms.CheckBox();
            this.chkQuick = new System.Windows.Forms.CheckBox();
            this.gbPedidos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrdenados)).BeginInit();
            this.gbBanco.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMediciones)).BeginInit();
            this.SuspendLayout();
            // gbPedidos
            this.gbPedidos.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.gbPedidos.Controls.Add(this.dgvOrdenados);
            this.gbPedidos.Controls.Add(this.lblTiempoLocal);
            this.gbPedidos.Controls.Add(this.btnOrdenarPedidos);
            this.gbPedidos.Controls.Add(this.cmbCriterio);
            this.gbPedidos.Controls.Add(this.lblCriterio);
            this.gbPedidos.Location = new System.Drawing.Point(12, 12);
            this.gbPedidos.Name = "gbPedidos";
            this.gbPedidos.Size = new System.Drawing.Size(420, 700);
            this.gbPedidos.TabIndex = 0;
            this.gbPedidos.TabStop = false;
            this.gbPedidos.Text = "Clasificar los pedidos del sistema (QuickSort)";
            // lblCriterio
            this.lblCriterio.AutoSize = true;
            this.lblCriterio.Location = new System.Drawing.Point(16, 28);
            this.lblCriterio.Name = "lblCriterio";
            this.lblCriterio.Size = new System.Drawing.Size(103, 15);
            this.lblCriterio.TabIndex = 0;
            this.lblCriterio.Text = "Criterio de orden";
            // cmbCriterio
            this.cmbCriterio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCriterio.FormattingEnabled = true;
            this.cmbCriterio.Items.AddRange(new object[] {
            "Peso (kg)",
            "Código postal",
            "Urgencia (express primero)"});
            this.cmbCriterio.Location = new System.Drawing.Point(16, 46);
            this.cmbCriterio.Name = "cmbCriterio";
            this.cmbCriterio.Size = new System.Drawing.Size(250, 23);
            this.cmbCriterio.TabIndex = 1;
            // btnOrdenarPedidos
            this.btnOrdenarPedidos.Location = new System.Drawing.Point(276, 42);
            this.btnOrdenarPedidos.Name = "btnOrdenarPedidos";
            this.btnOrdenarPedidos.Size = new System.Drawing.Size(128, 30);
            this.btnOrdenarPedidos.TabIndex = 2;
            this.btnOrdenarPedidos.Text = "Ordenar";
            this.btnOrdenarPedidos.UseVisualStyleBackColor = true;
            this.btnOrdenarPedidos.Click += new System.EventHandler(this.btnOrdenarPedidos_Click);
            // lblTiempoLocal
            this.lblTiempoLocal.Location = new System.Drawing.Point(16, 82);
            this.lblTiempoLocal.Name = "lblTiempoLocal";
            this.lblTiempoLocal.Size = new System.Drawing.Size(388, 20);
            this.lblTiempoLocal.TabIndex = 3;
            // dgvOrdenados
            this.dgvOrdenados.AllowUserToAddRows = false;
            this.dgvOrdenados.AllowUserToDeleteRows = false;
            this.dgvOrdenados.AllowUserToResizeRows = false;
            this.dgvOrdenados.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvOrdenados.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOrdenados.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvOrdenados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOrdenados.Location = new System.Drawing.Point(16, 108);
            this.dgvOrdenados.Name = "dgvOrdenados";
            this.dgvOrdenados.ReadOnly = true;
            this.dgvOrdenados.RowHeadersVisible = false;
            this.dgvOrdenados.RowTemplate.Height = 25;
            this.dgvOrdenados.Size = new System.Drawing.Size(388, 578);
            this.dgvOrdenados.TabIndex = 4;
            // gbBanco
            this.gbBanco.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbBanco.Controls.Add(this.graficaTiempos);
            this.gbBanco.Controls.Add(this.dgvMediciones);
            this.gbBanco.Controls.Add(this.lblEstado);
            this.gbBanco.Controls.Add(this.pbProgreso);
            this.gbBanco.Controls.Add(this.btnEjecutarBanco);
            this.gbBanco.Controls.Add(this.chkInsercion);
            this.gbBanco.Controls.Add(this.chkMerge);
            this.gbBanco.Controls.Add(this.chkQuick);
            this.gbBanco.Location = new System.Drawing.Point(440, 12);
            this.gbBanco.Name = "gbBanco";
            this.gbBanco.Size = new System.Drawing.Size(788, 700);
            this.gbBanco.TabIndex = 1;
            this.gbBanco.TabStop = false;
            this.gbBanco.Text = "Banco de pruebas: 10,000, 50,000 y 100,000 elementos aleatorios";
            // chkQuick
            this.chkQuick.AutoSize = true;
            this.chkQuick.Checked = true;
            this.chkQuick.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkQuick.Location = new System.Drawing.Point(16, 30);
            this.chkQuick.Name = "chkQuick";
            this.chkQuick.Size = new System.Drawing.Size(76, 19);
            this.chkQuick.TabIndex = 0;
            this.chkQuick.Text = "QuickSort";
            this.chkQuick.UseVisualStyleBackColor = true;
            // chkMerge
            this.chkMerge.AutoSize = true;
            this.chkMerge.Checked = true;
            this.chkMerge.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkMerge.Location = new System.Drawing.Point(120, 30);
            this.chkMerge.Name = "chkMerge";
            this.chkMerge.Size = new System.Drawing.Size(80, 19);
            this.chkMerge.TabIndex = 1;
            this.chkMerge.Text = "MergeSort";
            this.chkMerge.UseVisualStyleBackColor = true;
            // chkInsercion
            this.chkInsercion.AutoSize = true;
            this.chkInsercion.Location = new System.Drawing.Point(230, 30);
            this.chkInsercion.Name = "chkInsercion";
            this.chkInsercion.Size = new System.Drawing.Size(280, 19);
            this.chkInsercion.TabIndex = 2;
            this.chkInsercion.Text = "Inserción O(n²) (tarda varios segundos con 100,000)";
            this.chkInsercion.UseVisualStyleBackColor = true;
            // btnEjecutarBanco
            this.btnEjecutarBanco.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEjecutarBanco.Location = new System.Drawing.Point(572, 22);
            this.btnEjecutarBanco.Name = "btnEjecutarBanco";
            this.btnEjecutarBanco.Size = new System.Drawing.Size(200, 34);
            this.btnEjecutarBanco.TabIndex = 3;
            this.btnEjecutarBanco.Text = "Ejecutar banco de pruebas";
            this.btnEjecutarBanco.UseVisualStyleBackColor = true;
            this.btnEjecutarBanco.Click += new System.EventHandler(this.btnEjecutarBanco_Click);
            // pbProgreso
            this.pbProgreso.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pbProgreso.Location = new System.Drawing.Point(16, 66);
            this.pbProgreso.Name = "pbProgreso";
            this.pbProgreso.Size = new System.Drawing.Size(756, 14);
            this.pbProgreso.TabIndex = 4;
            // lblEstado
            this.lblEstado.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblEstado.Location = new System.Drawing.Point(16, 86);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(756, 18);
            this.lblEstado.TabIndex = 5;
            this.lblEstado.Text = "Selecciona los algoritmos y ejecuta el banco de pruebas.";
            // dgvMediciones
            this.dgvMediciones.AllowUserToAddRows = false;
            this.dgvMediciones.AllowUserToDeleteRows = false;
            this.dgvMediciones.AllowUserToResizeRows = false;
            this.dgvMediciones.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvMediciones.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMediciones.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvMediciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMediciones.Location = new System.Drawing.Point(16, 110);
            this.dgvMediciones.Name = "dgvMediciones";
            this.dgvMediciones.ReadOnly = true;
            this.dgvMediciones.RowHeadersVisible = false;
            this.dgvMediciones.RowTemplate.Height = 25;
            this.dgvMediciones.Size = new System.Drawing.Size(756, 170);
            this.dgvMediciones.TabIndex = 6;
            // graficaTiempos
            this.graficaTiempos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.graficaTiempos.BackColor = System.Drawing.Color.White;
            this.graficaTiempos.Location = new System.Drawing.Point(16, 290);
            this.graficaTiempos.Name = "graficaTiempos";
            this.graficaTiempos.Size = new System.Drawing.Size(756, 396);
            this.graficaTiempos.TabIndex = 7;
            this.graficaTiempos.Titulo = "Tiempo de ordenamiento: empírico frente a teórico";
            this.graficaTiempos.TituloEjeX = "Número de elementos (n)";
            this.graficaTiempos.TituloEjeY = "Tiempo (ms)";
            // FormOrdenamiento
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1240, 724);
            this.Controls.Add(this.gbBanco);
            this.Controls.Add(this.gbPedidos);
            this.MinimumSize = new System.Drawing.Size(1000, 620);
            this.Name = "FormOrdenamiento";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Ordenamiento masivo y pruebas de rendimiento";
            this.Load += new System.EventHandler(this.FormOrdenamiento_Load);
            this.gbPedidos.ResumeLayout(false);
            this.gbPedidos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrdenados)).EndInit();
            this.gbBanco.ResumeLayout(false);
            this.gbBanco.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMediciones)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox gbPedidos;
        private System.Windows.Forms.DataGridView dgvOrdenados;
        private System.Windows.Forms.Label lblTiempoLocal;
        private System.Windows.Forms.Button btnOrdenarPedidos;
        private System.Windows.Forms.ComboBox cmbCriterio;
        private System.Windows.Forms.Label lblCriterio;
        private System.Windows.Forms.GroupBox gbBanco;
        private LogisticaEnvios.Controles.GraficaLineas graficaTiempos;
        private System.Windows.Forms.DataGridView dgvMediciones;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.ProgressBar pbProgreso;
        private System.Windows.Forms.Button btnEjecutarBanco;
        private System.Windows.Forms.CheckBox chkInsercion;
        private System.Windows.Forms.CheckBox chkMerge;
        private System.Windows.Forms.CheckBox chkQuick;
    }
}
