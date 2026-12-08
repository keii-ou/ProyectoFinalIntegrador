using System;
using System.Drawing;
using System.Windows.Forms;

namespace LogisticaEnvios
{
    partial class FormPrincipal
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
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.btnReiniciar = new System.Windows.Forms.Button();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.tlpMenu = new System.Windows.Forms.TableLayoutPanel();
            this.btnRecepcion = new System.Windows.Forms.Button();
            this.btnDespacho = new System.Windows.Forms.Button();
            this.btnCatalogo = new System.Windows.Forms.Button();
            this.btnRutas = new System.Windows.Forms.Button();
            this.btnOrdenamiento = new System.Windows.Forms.Button();
            this.btnPruebas = new System.Windows.Forms.Button();
            this.statusPrincipal = new System.Windows.Forms.StatusStrip();
            this.tslResumen = new System.Windows.Forms.ToolStripStatusLabel();
            this.pnlEncabezado.SuspendLayout();
            this.tlpMenu.SuspendLayout();
            this.statusPrincipal.SuspendLayout();
            this.SuspendLayout();
            // pnlEncabezado
            this.pnlEncabezado.BackColor = System.Drawing.Color.FromArgb(31, 56, 100);
            this.pnlEncabezado.Controls.Add(this.btnReiniciar);
            this.pnlEncabezado.Controls.Add(this.lblSubtitulo);
            this.pnlEncabezado.Controls.Add(this.lblTitulo);
            this.pnlEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEncabezado.Location = new System.Drawing.Point(0, 0);
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.Size = new System.Drawing.Size(960, 96);
            this.pnlEncabezado.TabIndex = 1;
            // btnReiniciar
            this.btnReiniciar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReiniciar.BackColor = System.Drawing.Color.White;
            this.btnReiniciar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReiniciar.Location = new System.Drawing.Point(820, 14);
            this.btnReiniciar.Name = "btnReiniciar";
            this.btnReiniciar.Size = new System.Drawing.Size(124, 30);
            this.btnReiniciar.TabIndex = 2;
            this.btnReiniciar.Text = "Reiniciar datos";
            this.btnReiniciar.UseVisualStyleBackColor = false;
            this.btnReiniciar.Click += new System.EventHandler(this.btnReiniciar_Click);
            // lblSubtitulo
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(200, 215, 235);
            this.lblSubtitulo.Location = new System.Drawing.Point(20, 58);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(420, 19);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Tecnológico Nacional de México · Informática III · Proyecto Integrador";
            // lblTitulo
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 17F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(18, 14);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(640, 31);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Sistema de Gestión Logística y Ruteo Dinámico de Envíos";
            // tlpMenu
            this.tlpMenu.ColumnCount = 3;
            this.tlpMenu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpMenu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpMenu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tlpMenu.Controls.Add(this.btnRecepcion, 0, 0);
            this.tlpMenu.Controls.Add(this.btnDespacho, 1, 0);
            this.tlpMenu.Controls.Add(this.btnCatalogo, 2, 0);
            this.tlpMenu.Controls.Add(this.btnRutas, 0, 1);
            this.tlpMenu.Controls.Add(this.btnOrdenamiento, 1, 1);
            this.tlpMenu.Controls.Add(this.btnPruebas, 2, 1);
            this.tlpMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMenu.Location = new System.Drawing.Point(0, 96);
            this.tlpMenu.Name = "tlpMenu";
            this.tlpMenu.Padding = new System.Windows.Forms.Padding(12);
            this.tlpMenu.RowCount = 2;
            this.tlpMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpMenu.Size = new System.Drawing.Size(960, 412);
            this.tlpMenu.TabIndex = 0;
            // btnRecepcion
            this.btnRecepcion.BackColor = System.Drawing.Color.FromArgb(46, 117, 182);
            this.btnRecepcion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRecepcion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRecepcion.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.btnRecepcion.ForeColor = System.Drawing.Color.White;
            this.btnRecepcion.Location = new System.Drawing.Point(24, 24);
            this.btnRecepcion.Margin = new System.Windows.Forms.Padding(12);
            this.btnRecepcion.Name = "btnRecepcion";
            this.btnRecepcion.Size = new System.Drawing.Size(276, 170);
            this.btnRecepcion.TabIndex = 0;
            this.btnRecepcion.Text = "Recepción\r\ny almacén\r\n(cola circular)";
            this.btnRecepcion.UseVisualStyleBackColor = false;
            this.btnRecepcion.Click += new System.EventHandler(this.btnRecepcion_Click);
            // btnDespacho
            this.btnDespacho.BackColor = System.Drawing.Color.FromArgb(84, 130, 53);
            this.btnDespacho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDespacho.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDespacho.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.btnDespacho.ForeColor = System.Drawing.Color.White;
            this.btnDespacho.Location = new System.Drawing.Point(324, 24);
            this.btnDespacho.Margin = new System.Windows.Forms.Padding(12);
            this.btnDespacho.Name = "btnDespacho";
            this.btnDespacho.Size = new System.Drawing.Size(276, 170);
            this.btnDespacho.TabIndex = 1;
            this.btnDespacho.Text = "Despacho y flota\r\n(cola de prioridad\r\ny pila de auditoría)";
            this.btnDespacho.UseVisualStyleBackColor = false;
            this.btnDespacho.Click += new System.EventHandler(this.btnDespacho_Click);
            // btnCatalogo
            this.btnCatalogo.BackColor = System.Drawing.Color.FromArgb(191, 144, 0);
            this.btnCatalogo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCatalogo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCatalogo.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.btnCatalogo.ForeColor = System.Drawing.Color.White;
            this.btnCatalogo.Location = new System.Drawing.Point(624, 24);
            this.btnCatalogo.Margin = new System.Windows.Forms.Padding(12);
            this.btnCatalogo.Name = "btnCatalogo";
            this.btnCatalogo.Size = new System.Drawing.Size(276, 170);
            this.btnCatalogo.TabIndex = 2;
            this.btnCatalogo.Text = "Catálogo y búsqueda\r\n(ABB y tabla hash)";
            this.btnCatalogo.UseVisualStyleBackColor = false;
            this.btnCatalogo.Click += new System.EventHandler(this.btnCatalogo_Click);
            // btnRutas
            this.btnRutas.BackColor = System.Drawing.Color.FromArgb(197, 90, 17);
            this.btnRutas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRutas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRutas.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.btnRutas.ForeColor = System.Drawing.Color.White;
            this.btnRutas.Location = new System.Drawing.Point(24, 218);
            this.btnRutas.Margin = new System.Windows.Forms.Padding(12);
            this.btnRutas.Name = "btnRutas";
            this.btnRutas.Size = new System.Drawing.Size(276, 170);
            this.btnRutas.TabIndex = 3;
            this.btnRutas.Text = "Red logística y rutas\r\n(grafo y Dijkstra)";
            this.btnRutas.UseVisualStyleBackColor = false;
            this.btnRutas.Click += new System.EventHandler(this.btnRutas_Click);
            // btnOrdenamiento
            this.btnOrdenamiento.BackColor = System.Drawing.Color.FromArgb(112, 48, 160);
            this.btnOrdenamiento.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnOrdenamiento.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOrdenamiento.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.btnOrdenamiento.ForeColor = System.Drawing.Color.White;
            this.btnOrdenamiento.Location = new System.Drawing.Point(324, 218);
            this.btnOrdenamiento.Margin = new System.Windows.Forms.Padding(12);
            this.btnOrdenamiento.Name = "btnOrdenamiento";
            this.btnOrdenamiento.Size = new System.Drawing.Size(276, 170);
            this.btnOrdenamiento.TabIndex = 4;
            this.btnOrdenamiento.Text = "Ordenamiento y\r\nrendimiento\r\n(QuickSort)";
            this.btnOrdenamiento.UseVisualStyleBackColor = false;
            this.btnOrdenamiento.Click += new System.EventHandler(this.btnOrdenamiento_Click);
            // btnPruebas
            this.btnPruebas.BackColor = System.Drawing.Color.FromArgb(89, 89, 89);
            this.btnPruebas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnPruebas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPruebas.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.btnPruebas.ForeColor = System.Drawing.Color.White;
            this.btnPruebas.Location = new System.Drawing.Point(624, 218);
            this.btnPruebas.Margin = new System.Windows.Forms.Padding(12);
            this.btnPruebas.Name = "btnPruebas";
            this.btnPruebas.Size = new System.Drawing.Size(276, 170);
            this.btnPruebas.TabIndex = 5;
            this.btnPruebas.Text = "Pruebas del sistema\r\n(unitarias, integración\r\ny estrés)";
            this.btnPruebas.UseVisualStyleBackColor = false;
            this.btnPruebas.Click += new System.EventHandler(this.btnPruebas_Click);
            // statusPrincipal
            this.statusPrincipal.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tslResumen});
            this.statusPrincipal.Location = new System.Drawing.Point(0, 508);
            this.statusPrincipal.Name = "statusPrincipal";
            this.statusPrincipal.Size = new System.Drawing.Size(960, 22);
            this.statusPrincipal.TabIndex = 2;
            // tslResumen
            this.tslResumen.Name = "tslResumen";
            this.tslResumen.Size = new System.Drawing.Size(39, 17);
            this.tslResumen.Text = "Listo";
            // FormPrincipal
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(960, 530);
            this.Controls.Add(this.tlpMenu);
            this.Controls.Add(this.pnlEncabezado);
            this.Controls.Add(this.statusPrincipal);
            this.MinimumSize = new System.Drawing.Size(760, 480);
            this.Name = "FormPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Logística de Envíos - Proyecto Integrador";
            this.Activated += new System.EventHandler(this.FormPrincipal_Activated);
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            this.tlpMenu.ResumeLayout(false);
            this.statusPrincipal.ResumeLayout(false);
            this.statusPrincipal.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Button btnReiniciar;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.TableLayoutPanel tlpMenu;
        private System.Windows.Forms.Button btnRecepcion;
        private System.Windows.Forms.Button btnDespacho;
        private System.Windows.Forms.Button btnCatalogo;
        private System.Windows.Forms.Button btnRutas;
        private System.Windows.Forms.Button btnOrdenamiento;
        private System.Windows.Forms.Button btnPruebas;
        private System.Windows.Forms.StatusStrip statusPrincipal;
        private System.Windows.Forms.ToolStripStatusLabel tslResumen;
    }
}
