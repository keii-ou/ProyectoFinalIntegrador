using System;
using System.Drawing;
using System.Windows.Forms;

namespace LogisticaEnvios
{
    partial class FormRecepcion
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
            this.gbPedido = new System.Windows.Forms.GroupBox();
            this.btnGenerar = new System.Windows.Forms.Button();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.cmbServicio = new System.Windows.Forms.ComboBox();
            this.lblServicio = new System.Windows.Forms.Label();
            this.txtCodigoPostal = new System.Windows.Forms.TextBox();
            this.lblCodigoPostal = new System.Windows.Forms.Label();
            this.nudPeso = new System.Windows.Forms.NumericUpDown();
            this.lblPeso = new System.Windows.Forms.Label();
            this.txtDescripcion = new System.Windows.Forms.TextBox();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.cmbCliente = new System.Windows.Forms.ComboBox();
            this.lblCliente = new System.Windows.Forms.Label();
            this.gbBuffer = new System.Windows.Forms.GroupBox();
            this.btnProcesarTodo = new System.Windows.Forms.Button();
            this.btnProcesarUno = new System.Windows.Forms.Button();
            this.lblMemoria = new System.Windows.Forms.Label();
            this.pbBuffer = new System.Windows.Forms.ProgressBar();
            this.lblOcupacion = new System.Windows.Forms.Label();
            this.gbPedidos = new System.Windows.Forms.GroupBox();
            this.dgvPedidos = new System.Windows.Forms.DataGridView();
            this.pnlAcciones = new System.Windows.Forms.Panel();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.lblMensaje = new System.Windows.Forms.Label();
            this.gbPedido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPeso)).BeginInit();
            this.gbBuffer.SuspendLayout();
            this.gbPedidos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPedidos)).BeginInit();
            this.pnlAcciones.SuspendLayout();
            this.SuspendLayout();
            // gbPedido
            this.gbPedido.Controls.Add(this.btnGenerar);
            this.gbPedido.Controls.Add(this.btnRegistrar);
            this.gbPedido.Controls.Add(this.cmbServicio);
            this.gbPedido.Controls.Add(this.lblServicio);
            this.gbPedido.Controls.Add(this.txtCodigoPostal);
            this.gbPedido.Controls.Add(this.lblCodigoPostal);
            this.gbPedido.Controls.Add(this.nudPeso);
            this.gbPedido.Controls.Add(this.lblPeso);
            this.gbPedido.Controls.Add(this.txtDescripcion);
            this.gbPedido.Controls.Add(this.lblDescripcion);
            this.gbPedido.Controls.Add(this.cmbCliente);
            this.gbPedido.Controls.Add(this.lblCliente);
            this.gbPedido.Location = new System.Drawing.Point(12, 12);
            this.gbPedido.Name = "gbPedido";
            this.gbPedido.Size = new System.Drawing.Size(340, 292);
            this.gbPedido.TabIndex = 0;
            this.gbPedido.TabStop = false;
            this.gbPedido.Text = "Nuevo pedido";
            // lblCliente
            this.lblCliente.AutoSize = true;
            this.lblCliente.Location = new System.Drawing.Point(16, 28);
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.Size = new System.Drawing.Size(44, 15);
            this.lblCliente.TabIndex = 0;
            this.lblCliente.Text = "Cliente";
            // cmbCliente
            this.cmbCliente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCliente.FormattingEnabled = true;
            this.cmbCliente.Location = new System.Drawing.Point(16, 46);
            this.cmbCliente.Name = "cmbCliente";
            this.cmbCliente.Size = new System.Drawing.Size(306, 23);
            this.cmbCliente.TabIndex = 1;
            this.cmbCliente.SelectedIndexChanged += new System.EventHandler(this.cmbCliente_SelectedIndexChanged);
            // lblDescripcion
            this.lblDescripcion.AutoSize = true;
            this.lblDescripcion.Location = new System.Drawing.Point(16, 80);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size = new System.Drawing.Size(69, 15);
            this.lblDescripcion.TabIndex = 2;
            this.lblDescripcion.Text = "Descripción";
            // txtDescripcion
            this.txtDescripcion.Location = new System.Drawing.Point(16, 98);
            this.txtDescripcion.MaxLength = 60;
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.Size = new System.Drawing.Size(306, 23);
            this.txtDescripcion.TabIndex = 3;
            // lblPeso
            this.lblPeso.AutoSize = true;
            this.lblPeso.Location = new System.Drawing.Point(16, 132);
            this.lblPeso.Name = "lblPeso";
            this.lblPeso.Size = new System.Drawing.Size(55, 15);
            this.lblPeso.TabIndex = 4;
            this.lblPeso.Text = "Peso (kg)";
            // nudPeso
            this.nudPeso.DecimalPlaces = 2;
            this.nudPeso.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            this.nudPeso.Location = new System.Drawing.Point(16, 150);
            this.nudPeso.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            this.nudPeso.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            this.nudPeso.Name = "nudPeso";
            this.nudPeso.Size = new System.Drawing.Size(140, 23);
            this.nudPeso.TabIndex = 5;
            this.nudPeso.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // lblCodigoPostal
            this.lblCodigoPostal.AutoSize = true;
            this.lblCodigoPostal.Location = new System.Drawing.Point(178, 132);
            this.lblCodigoPostal.Name = "lblCodigoPostal";
            this.lblCodigoPostal.Size = new System.Drawing.Size(80, 15);
            this.lblCodigoPostal.TabIndex = 6;
            this.lblCodigoPostal.Text = "Código postal";
            // txtCodigoPostal
            this.txtCodigoPostal.Location = new System.Drawing.Point(178, 150);
            this.txtCodigoPostal.MaxLength = 5;
            this.txtCodigoPostal.Name = "txtCodigoPostal";
            this.txtCodigoPostal.Size = new System.Drawing.Size(144, 23);
            this.txtCodigoPostal.TabIndex = 7;
            // lblServicio
            this.lblServicio.AutoSize = true;
            this.lblServicio.Location = new System.Drawing.Point(16, 186);
            this.lblServicio.Name = "lblServicio";
            this.lblServicio.Size = new System.Drawing.Size(49, 15);
            this.lblServicio.TabIndex = 8;
            this.lblServicio.Text = "Servicio";
            // cmbServicio
            this.cmbServicio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbServicio.FormattingEnabled = true;
            this.cmbServicio.Items.AddRange(new object[] {
            "Express",
            "Estándar"});
            this.cmbServicio.Location = new System.Drawing.Point(16, 204);
            this.cmbServicio.Name = "cmbServicio";
            this.cmbServicio.Size = new System.Drawing.Size(306, 23);
            this.cmbServicio.TabIndex = 9;
            // btnRegistrar
            this.btnRegistrar.Location = new System.Drawing.Point(16, 242);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(196, 34);
            this.btnRegistrar.TabIndex = 10;
            this.btnRegistrar.Text = "Registrar en el buffer";
            this.btnRegistrar.UseVisualStyleBackColor = true;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // btnGenerar
            this.btnGenerar.Location = new System.Drawing.Point(220, 242);
            this.btnGenerar.Name = "btnGenerar";
            this.btnGenerar.Size = new System.Drawing.Size(102, 34);
            this.btnGenerar.TabIndex = 11;
            this.btnGenerar.Text = "Demo x8";
            this.btnGenerar.UseVisualStyleBackColor = true;
            this.btnGenerar.Click += new System.EventHandler(this.btnGenerar_Click);
            // gbBuffer
            this.gbBuffer.Controls.Add(this.btnProcesarTodo);
            this.gbBuffer.Controls.Add(this.btnProcesarUno);
            this.gbBuffer.Controls.Add(this.lblMemoria);
            this.gbBuffer.Controls.Add(this.pbBuffer);
            this.gbBuffer.Controls.Add(this.lblOcupacion);
            this.gbBuffer.Location = new System.Drawing.Point(12, 312);
            this.gbBuffer.Name = "gbBuffer";
            this.gbBuffer.Size = new System.Drawing.Size(340, 262);
            this.gbBuffer.TabIndex = 1;
            this.gbBuffer.TabStop = false;
            this.gbBuffer.Text = "Buffer de recepción (cola circular)";
            // lblOcupacion
            this.lblOcupacion.AutoSize = true;
            this.lblOcupacion.Location = new System.Drawing.Point(16, 28);
            this.lblOcupacion.Name = "lblOcupacion";
            this.lblOcupacion.Size = new System.Drawing.Size(66, 15);
            this.lblOcupacion.TabIndex = 0;
            this.lblOcupacion.Text = "Ocupación";
            // pbBuffer
            this.pbBuffer.Location = new System.Drawing.Point(16, 50);
            this.pbBuffer.Name = "pbBuffer";
            this.pbBuffer.Size = new System.Drawing.Size(306, 22);
            this.pbBuffer.TabIndex = 1;
            // lblMemoria
            this.lblMemoria.Location = new System.Drawing.Point(16, 84);
            this.lblMemoria.Name = "lblMemoria";
            this.lblMemoria.Size = new System.Drawing.Size(306, 108);
            this.lblMemoria.TabIndex = 2;
            this.lblMemoria.Text = "Memoria";
            // btnProcesarUno
            this.btnProcesarUno.Location = new System.Drawing.Point(16, 208);
            this.btnProcesarUno.Name = "btnProcesarUno";
            this.btnProcesarUno.Size = new System.Drawing.Size(150, 34);
            this.btnProcesarUno.TabIndex = 3;
            this.btnProcesarUno.Text = "Procesar siguiente";
            this.btnProcesarUno.UseVisualStyleBackColor = true;
            this.btnProcesarUno.Click += new System.EventHandler(this.btnProcesarUno_Click);
            // btnProcesarTodo
            this.btnProcesarTodo.Location = new System.Drawing.Point(172, 208);
            this.btnProcesarTodo.Name = "btnProcesarTodo";
            this.btnProcesarTodo.Size = new System.Drawing.Size(150, 34);
            this.btnProcesarTodo.TabIndex = 4;
            this.btnProcesarTodo.Text = "Procesar todo";
            this.btnProcesarTodo.UseVisualStyleBackColor = true;
            this.btnProcesarTodo.Click += new System.EventHandler(this.btnProcesarTodo_Click);
            // gbPedidos
            this.gbPedidos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbPedidos.Controls.Add(this.dgvPedidos);
            this.gbPedidos.Controls.Add(this.pnlAcciones);
            this.gbPedidos.Location = new System.Drawing.Point(362, 12);
            this.gbPedidos.Name = "gbPedidos";
            this.gbPedidos.Size = new System.Drawing.Size(666, 562);
            this.gbPedidos.TabIndex = 2;
            this.gbPedidos.TabStop = false;
            this.gbPedidos.Text = "Pedidos registrados";
            // dgvPedidos
            this.dgvPedidos.AllowUserToAddRows = false;
            this.dgvPedidos.AllowUserToDeleteRows = false;
            this.dgvPedidos.AllowUserToResizeRows = false;
            this.dgvPedidos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPedidos.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvPedidos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPedidos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPedidos.Location = new System.Drawing.Point(3, 19);
            this.dgvPedidos.MultiSelect = false;
            this.dgvPedidos.Name = "dgvPedidos";
            this.dgvPedidos.ReadOnly = true;
            this.dgvPedidos.RowHeadersVisible = false;
            this.dgvPedidos.RowTemplate.Height = 25;
            this.dgvPedidos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPedidos.Size = new System.Drawing.Size(660, 494);
            this.dgvPedidos.TabIndex = 0;
            // pnlAcciones
            this.pnlAcciones.Controls.Add(this.btnActualizar);
            this.pnlAcciones.Controls.Add(this.btnCancelar);
            this.pnlAcciones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAcciones.Location = new System.Drawing.Point(3, 513);
            this.pnlAcciones.Name = "pnlAcciones";
            this.pnlAcciones.Size = new System.Drawing.Size(660, 46);
            this.pnlAcciones.TabIndex = 1;
            // btnCancelar
            this.btnCancelar.Location = new System.Drawing.Point(8, 6);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(200, 32);
            this.btnCancelar.TabIndex = 0;
            this.btnCancelar.Text = "Cancelar pedido seleccionado";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // btnActualizar
            this.btnActualizar.Location = new System.Drawing.Point(216, 6);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(110, 32);
            this.btnActualizar.TabIndex = 1;
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.UseVisualStyleBackColor = true;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            // lblMensaje
            this.lblMensaje.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMensaje.ForeColor = System.Drawing.Color.FromArgb(31, 56, 100);
            this.lblMensaje.Location = new System.Drawing.Point(12, 586);
            this.lblMensaje.Name = "lblMensaje";
            this.lblMensaje.Size = new System.Drawing.Size(1016, 23);
            this.lblMensaje.TabIndex = 3;
            this.lblMensaje.Text = "Registra pedidos, procésalos al despacho o genera datos de demostración.";
            // FormRecepcion
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1040, 620);
            this.Controls.Add(this.lblMensaje);
            this.Controls.Add(this.gbPedidos);
            this.Controls.Add(this.gbBuffer);
            this.Controls.Add(this.gbPedido);
            this.MinimumSize = new System.Drawing.Size(900, 560);
            this.Name = "FormRecepcion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Recepción de pedidos y buffer de almacén";
            this.Load += new System.EventHandler(this.FormRecepcion_Load);
            this.gbPedido.ResumeLayout(false);
            this.gbPedido.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPeso)).EndInit();
            this.gbBuffer.ResumeLayout(false);
            this.gbBuffer.PerformLayout();
            this.gbPedidos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPedidos)).EndInit();
            this.pnlAcciones.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox gbPedido;
        private System.Windows.Forms.Button btnGenerar;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.ComboBox cmbServicio;
        private System.Windows.Forms.Label lblServicio;
        private System.Windows.Forms.TextBox txtCodigoPostal;
        private System.Windows.Forms.Label lblCodigoPostal;
        private System.Windows.Forms.NumericUpDown nudPeso;
        private System.Windows.Forms.Label lblPeso;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.ComboBox cmbCliente;
        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.GroupBox gbBuffer;
        private System.Windows.Forms.Button btnProcesarTodo;
        private System.Windows.Forms.Button btnProcesarUno;
        private System.Windows.Forms.Label lblMemoria;
        private System.Windows.Forms.ProgressBar pbBuffer;
        private System.Windows.Forms.Label lblOcupacion;
        private System.Windows.Forms.GroupBox gbPedidos;
        private System.Windows.Forms.DataGridView dgvPedidos;
        private System.Windows.Forms.Panel pnlAcciones;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Label lblMensaje;
    }
}
