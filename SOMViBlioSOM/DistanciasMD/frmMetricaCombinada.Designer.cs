namespace SOMViBlioSOM.DistanciaMD
{
    partial class frmMetricaCombinada
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
          this.components = new System.ComponentModel.Container();
          this.groupBox1 = new System.Windows.Forms.GroupBox();
          this.btnBorrarMetrica = new System.Windows.Forms.Button();
          this.checkBoxDis = new System.Windows.Forms.CheckBox();
          this.lbPesoVal = new System.Windows.Forms.Label();
          this.lbPesos = new System.Windows.Forms.Label();
          this.btnQuitarComponente = new System.Windows.Forms.Button();
          this.txtPesoMetrica = new System.Windows.Forms.TextBox();
          this.lblPeso = new System.Windows.Forms.Label();
          this.listBoxComponentes = new System.Windows.Forms.ListBox();
          this.listBoxComponentesSelecc = new System.Windows.Forms.ListBox();
          this.contextMenuStripComponentesSelecc = new System.Windows.Forms.ContextMenuStrip(this.components);
          this.borrarComponenteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
          this.btnAgregarComponentes = new System.Windows.Forms.Button();
          this.listBoxMetricas = new System.Windows.Forms.ListBox();
          this.lbnComponentesXMetrica = new System.Windows.Forms.Label();
          this.listBoxMetricasSeleccionadas = new System.Windows.Forms.ListBox();
          this.contextMenuStripMetricasSeleccionadas = new System.Windows.Forms.ContextMenuStrip(this.components);
          this.borrarMétricaSeleccionadaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
          this.cambiarPesoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
          this.toolStripTextBoxPeso = new System.Windows.Forms.ToolStripTextBox();
          this.btnAgregarMetricas = new System.Windows.Forms.Button();
          this.lbMetrica = new System.Windows.Forms.Label();
          this.btnAceptar = new System.Windows.Forms.Button();
          this.toolTipCombinarMetricas = new System.Windows.Forms.ToolTip(this.components);
          this.btnCancelar = new System.Windows.Forms.Button();
          this.groupBox1.SuspendLayout();
          this.contextMenuStripComponentesSelecc.SuspendLayout();
          this.contextMenuStripMetricasSeleccionadas.SuspendLayout();
          this.SuspendLayout();
          // 
          // groupBox1
          // 
          this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                      | System.Windows.Forms.AnchorStyles.Left)
                      | System.Windows.Forms.AnchorStyles.Right)));
          this.groupBox1.Controls.Add(this.btnBorrarMetrica);
          this.groupBox1.Controls.Add(this.checkBoxDis);
          this.groupBox1.Controls.Add(this.lbPesoVal);
          this.groupBox1.Controls.Add(this.lbPesos);
          this.groupBox1.Controls.Add(this.btnQuitarComponente);
          this.groupBox1.Controls.Add(this.txtPesoMetrica);
          this.groupBox1.Controls.Add(this.lblPeso);
          this.groupBox1.Controls.Add(this.listBoxComponentes);
          this.groupBox1.Controls.Add(this.listBoxComponentesSelecc);
          this.groupBox1.Controls.Add(this.btnAgregarComponentes);
          this.groupBox1.Controls.Add(this.listBoxMetricas);
          this.groupBox1.Controls.Add(this.lbnComponentesXMetrica);
          this.groupBox1.Controls.Add(this.listBoxMetricasSeleccionadas);
          this.groupBox1.Controls.Add(this.btnAgregarMetricas);
          this.groupBox1.Controls.Add(this.lbMetrica);
          this.groupBox1.Location = new System.Drawing.Point(12, 12);
          this.groupBox1.Name = "groupBox1";
          this.groupBox1.Size = new System.Drawing.Size(499, 425);
          this.groupBox1.TabIndex = 0;
          this.groupBox1.TabStop = false;
          // 
          // btnBorrarMetrica
          // 
          this.btnBorrarMetrica.Location = new System.Drawing.Point(231, 135);
          this.btnBorrarMetrica.Name = "btnBorrarMetrica";
          this.btnBorrarMetrica.Size = new System.Drawing.Size(34, 21);
          this.btnBorrarMetrica.TabIndex = 16;
          this.btnBorrarMetrica.Text = "<<";
          this.btnBorrarMetrica.UseVisualStyleBackColor = true;
          this.btnBorrarMetrica.Click += new System.EventHandler(this.btnBorrarMetrica_Click);
          // 
          // checkBoxDis
          // 
          this.checkBoxDis.AutoSize = true;
          this.checkBoxDis.Checked = true;
          this.checkBoxDis.CheckState = System.Windows.Forms.CheckState.Checked;
          this.checkBoxDis.Location = new System.Drawing.Point(271, 12);
          this.checkBoxDis.Name = "checkBoxDis";
          this.checkBoxDis.Size = new System.Drawing.Size(106, 17);
          this.checkBoxDis.TabIndex = 15;
          this.checkBoxDis.Text = "Escalar discretas";
          this.checkBoxDis.UseVisualStyleBackColor = true;
          // 
          // lbPesoVal
          // 
          this.lbPesoVal.AutoSize = true;
          this.lbPesoVal.Location = new System.Drawing.Point(303, 208);
          this.lbPesoVal.Name = "lbPesoVal";
          this.lbPesoVal.Size = new System.Drawing.Size(0, 13);
          this.lbPesoVal.TabIndex = 14;
          // 
          // lbPesos
          // 
          this.lbPesos.AutoSize = true;
          this.lbPesos.Location = new System.Drawing.Point(268, 208);
          this.lbPesos.Name = "lbPesos";
          this.lbPesos.Size = new System.Drawing.Size(31, 13);
          this.lbPesos.TabIndex = 13;
          this.lbPesos.Text = "Peso";
          // 
          // btnQuitarComponente
          // 
          this.btnQuitarComponente.Location = new System.Drawing.Point(231, 332);
          this.btnQuitarComponente.Name = "btnQuitarComponente";
          this.btnQuitarComponente.Size = new System.Drawing.Size(34, 21);
          this.btnQuitarComponente.TabIndex = 12;
          this.btnQuitarComponente.Text = "<<";
          this.btnQuitarComponente.UseVisualStyleBackColor = true;
          this.btnQuitarComponente.Click += new System.EventHandler(this.btnQuitarComponente_Click);
          // 
          // txtPesoMetrica
          // 
          this.txtPesoMetrica.Location = new System.Drawing.Point(231, 82);
          this.txtPesoMetrica.Name = "txtPesoMetrica";
          this.txtPesoMetrica.Size = new System.Drawing.Size(34, 20);
          this.txtPesoMetrica.TabIndex = 11;
          this.txtPesoMetrica.Text = "1";
          this.txtPesoMetrica.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
          // 
          // lblPeso
          // 
          this.lblPeso.AutoSize = true;
          this.lblPeso.Location = new System.Drawing.Point(228, 66);
          this.lblPeso.Name = "lblPeso";
          this.lblPeso.Size = new System.Drawing.Size(31, 13);
          this.lblPeso.TabIndex = 10;
          this.lblPeso.Text = "Peso";
          // 
          // listBoxComponentes
          // 
          this.listBoxComponentes.FormattingEnabled = true;
          this.listBoxComponentes.Location = new System.Drawing.Point(9, 239);
          this.listBoxComponentes.Name = "listBoxComponentes";
          this.listBoxComponentes.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
          this.listBoxComponentes.Size = new System.Drawing.Size(216, 173);
          this.listBoxComponentes.TabIndex = 8;
          // 
          // listBoxComponentesSelecc
          // 
          this.listBoxComponentesSelecc.ContextMenuStrip = this.contextMenuStripComponentesSelecc;
          this.listBoxComponentesSelecc.FormattingEnabled = true;
          this.listBoxComponentesSelecc.Location = new System.Drawing.Point(271, 239);
          this.listBoxComponentesSelecc.Name = "listBoxComponentesSelecc";
          this.listBoxComponentesSelecc.Size = new System.Drawing.Size(216, 173);
          this.listBoxComponentesSelecc.TabIndex = 7;
          this.toolTipCombinarMetricas.SetToolTip(this.listBoxComponentesSelecc, "Para eliminar una componentes use la tecla \"S\"");
          this.listBoxComponentesSelecc.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.listBoxComponentesSelecc_KeyPress);
          // 
          // contextMenuStripComponentesSelecc
          // 
          this.contextMenuStripComponentesSelecc.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.borrarComponenteToolStripMenuItem});
          this.contextMenuStripComponentesSelecc.Name = "contextMenuStripComponentesSelecc";
          this.contextMenuStripComponentesSelecc.Size = new System.Drawing.Size(178, 26);
          // 
          // borrarComponenteToolStripMenuItem
          // 
          this.borrarComponenteToolStripMenuItem.Name = "borrarComponenteToolStripMenuItem";
          this.borrarComponenteToolStripMenuItem.Size = new System.Drawing.Size(177, 22);
          this.borrarComponenteToolStripMenuItem.Text = "Borrar componente";
          this.borrarComponenteToolStripMenuItem.Click += new System.EventHandler(this.borrarComponenteToolStripMenuItem_Click);
          // 
          // btnAgregarComponentes
          // 
          this.btnAgregarComponentes.Location = new System.Drawing.Point(231, 305);
          this.btnAgregarComponentes.Name = "btnAgregarComponentes";
          this.btnAgregarComponentes.Size = new System.Drawing.Size(34, 21);
          this.btnAgregarComponentes.TabIndex = 6;
          this.btnAgregarComponentes.Text = ">>";
          this.btnAgregarComponentes.UseVisualStyleBackColor = true;
          this.btnAgregarComponentes.Click += new System.EventHandler(this.btnAgregarComponentes_Click);
          // 
          // listBoxMetricas
          // 
          this.listBoxMetricas.FormattingEnabled = true;
          this.listBoxMetricas.Items.AddRange(new object[] {
            "Euclidiana",
            "Canberra",
            "Manhattan",
            "Minkowski",
            "Pearson",
            "Separación Angular",
            "Discreta"});
          this.listBoxMetricas.Location = new System.Drawing.Point(9, 32);
          this.listBoxMetricas.Name = "listBoxMetricas";
          this.listBoxMetricas.Size = new System.Drawing.Size(216, 173);
          this.listBoxMetricas.TabIndex = 4;
          // 
          // lbnComponentesXMetrica
          // 
          this.lbnComponentesXMetrica.AutoSize = true;
          this.lbnComponentesXMetrica.Location = new System.Drawing.Point(6, 223);
          this.lbnComponentesXMetrica.Name = "lbnComponentesXMetrica";
          this.lbnComponentesXMetrica.Size = new System.Drawing.Size(72, 13);
          this.lbnComponentesXMetrica.TabIndex = 5;
          this.lbnComponentesXMetrica.Text = "Componentes";
          // 
          // listBoxMetricasSeleccionadas
          // 
          this.listBoxMetricasSeleccionadas.ContextMenuStrip = this.contextMenuStripMetricasSeleccionadas;
          this.listBoxMetricasSeleccionadas.FormattingEnabled = true;
          this.listBoxMetricasSeleccionadas.Location = new System.Drawing.Point(271, 32);
          this.listBoxMetricasSeleccionadas.Name = "listBoxMetricasSeleccionadas";
          this.listBoxMetricasSeleccionadas.Size = new System.Drawing.Size(216, 173);
          this.listBoxMetricasSeleccionadas.TabIndex = 3;
          this.toolTipCombinarMetricas.SetToolTip(this.listBoxMetricasSeleccionadas, "Para eliminar una métrica use la tecla \"S\"");
          this.listBoxMetricasSeleccionadas.SelectedIndexChanged += new System.EventHandler(this.listBoxMetricasSeleccionadas_SelectedIndexChanged);
          this.listBoxMetricasSeleccionadas.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.listBoxMetricasSeleccionadas_KeyPress);
          // 
          // contextMenuStripMetricasSeleccionadas
          // 
          this.contextMenuStripMetricasSeleccionadas.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.borrarMétricaSeleccionadaToolStripMenuItem,
            this.cambiarPesoToolStripMenuItem});
          this.contextMenuStripMetricasSeleccionadas.Name = "contextMenuStripMetricasSeleccionadas";
          this.contextMenuStripMetricasSeleccionadas.Size = new System.Drawing.Size(218, 48);
          this.contextMenuStripMetricasSeleccionadas.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStripMetricasSeleccionadas_Opening);
          // 
          // borrarMétricaSeleccionadaToolStripMenuItem
          // 
          this.borrarMétricaSeleccionadaToolStripMenuItem.Name = "borrarMétricaSeleccionadaToolStripMenuItem";
          this.borrarMétricaSeleccionadaToolStripMenuItem.Size = new System.Drawing.Size(217, 22);
          this.borrarMétricaSeleccionadaToolStripMenuItem.Text = "Borrar métrica seleccionada";
          this.borrarMétricaSeleccionadaToolStripMenuItem.Click += new System.EventHandler(this.borrarMétricaSeleccionadaToolStripMenuItem_Click);
          // 
          // cambiarPesoToolStripMenuItem
          // 
          this.cambiarPesoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripTextBoxPeso});
          this.cambiarPesoToolStripMenuItem.Name = "cambiarPesoToolStripMenuItem";
          this.cambiarPesoToolStripMenuItem.Size = new System.Drawing.Size(217, 22);
          this.cambiarPesoToolStripMenuItem.Text = "Cambiar peso";
          // 
          // toolStripTextBoxPeso
          // 
          this.toolStripTextBoxPeso.Name = "toolStripTextBoxPeso";
          this.toolStripTextBoxPeso.Size = new System.Drawing.Size(100, 21);
          this.toolStripTextBoxPeso.ToolTipText = "Presione Enter depués de cambiar el peso";
          this.toolStripTextBoxPeso.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.toolStripTextBoxPeso_KeyPress);
          this.toolStripTextBoxPeso.TextChanged += new System.EventHandler(this.toolStripTextBoxPeso_TextChanged);
          // 
          // btnAgregarMetricas
          // 
          this.btnAgregarMetricas.Location = new System.Drawing.Point(231, 108);
          this.btnAgregarMetricas.Name = "btnAgregarMetricas";
          this.btnAgregarMetricas.Size = new System.Drawing.Size(34, 21);
          this.btnAgregarMetricas.TabIndex = 2;
          this.btnAgregarMetricas.Text = ">>";
          this.btnAgregarMetricas.UseVisualStyleBackColor = true;
          this.btnAgregarMetricas.Click += new System.EventHandler(this.btnAgregarMetricas_Click);
          // 
          // lbMetrica
          // 
          this.lbMetrica.AutoSize = true;
          this.lbMetrica.Location = new System.Drawing.Point(6, 16);
          this.lbMetrica.Name = "lbMetrica";
          this.lbMetrica.Size = new System.Drawing.Size(42, 13);
          this.lbMetrica.TabIndex = 0;
          this.lbMetrica.Text = "Métrica";
          // 
          // btnAceptar
          // 
          this.btnAceptar.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                      | System.Windows.Forms.AnchorStyles.Left)
                      | System.Windows.Forms.AnchorStyles.Right)));
          this.btnAceptar.DialogResult = System.Windows.Forms.DialogResult.OK;
          this.btnAceptar.Location = new System.Drawing.Point(178, 443);
          this.btnAceptar.Name = "btnAceptar";
          this.btnAceptar.Size = new System.Drawing.Size(75, 23);
          this.btnAceptar.TabIndex = 1;
          this.btnAceptar.Text = "Aceptar";
          this.btnAceptar.UseVisualStyleBackColor = true;
          this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
          // 
          // btnCancelar
          // 
          this.btnCancelar.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                      | System.Windows.Forms.AnchorStyles.Left)
                      | System.Windows.Forms.AnchorStyles.Right)));
          this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
          this.btnCancelar.Location = new System.Drawing.Point(271, 443);
          this.btnCancelar.Name = "btnCancelar";
          this.btnCancelar.Size = new System.Drawing.Size(75, 23);
          this.btnCancelar.TabIndex = 4;
          this.btnCancelar.Text = "Cancelar";
          this.btnCancelar.UseVisualStyleBackColor = true;
          this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click_1);
          // 
          // frmMetricaCombinada
          // 
          this.AcceptButton = this.btnAceptar;
          this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
          this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
          this.CancelButton = this.btnCancelar;
          this.ClientSize = new System.Drawing.Size(524, 478);
          this.Controls.Add(this.btnCancelar);
          this.Controls.Add(this.btnAceptar);
          this.Controls.Add(this.groupBox1);
          this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
          this.Name = "frmMetricaCombinada";
          this.Text = "Combinar métricas";
          this.Closing += new System.ComponentModel.CancelEventHandler(this.frmMetricaCombinada_Closing);
          this.groupBox1.ResumeLayout(false);
          this.groupBox1.PerformLayout();
          this.contextMenuStripComponentesSelecc.ResumeLayout(false);
          this.contextMenuStripMetricasSeleccionadas.ResumeLayout(false);
          this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Label lbMetrica;
        private System.Windows.Forms.ListBox listBoxMetricasSeleccionadas;
        private System.Windows.Forms.Button btnAgregarMetricas;
        private System.Windows.Forms.Label lbnComponentesXMetrica;
        private System.Windows.Forms.ListBox listBoxMetricas;
        private System.Windows.Forms.ListBox listBoxComponentes;
        private System.Windows.Forms.ListBox listBoxComponentesSelecc;
        private System.Windows.Forms.Button btnAgregarComponentes;
        private System.Windows.Forms.ToolTip toolTipCombinarMetricas;
        private System.Windows.Forms.Label lblPeso;
        private System.Windows.Forms.TextBox txtPesoMetrica;
        private System.Windows.Forms.ContextMenuStrip contextMenuStripMetricasSeleccionadas;
        private System.Windows.Forms.ToolStripMenuItem borrarMétricaSeleccionadaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cambiarPesoToolStripMenuItem;
        private System.Windows.Forms.ToolStripTextBox toolStripTextBoxPeso;
        private System.Windows.Forms.ContextMenuStrip contextMenuStripComponentesSelecc;
        private System.Windows.Forms.ToolStripMenuItem borrarComponenteToolStripMenuItem;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnQuitarComponente;
        private System.Windows.Forms.Label lbPesoVal;
        private System.Windows.Forms.Label lbPesos;
        private System.Windows.Forms.CheckBox checkBoxDis;
        private System.Windows.Forms.Button btnBorrarMetrica;
    }
}