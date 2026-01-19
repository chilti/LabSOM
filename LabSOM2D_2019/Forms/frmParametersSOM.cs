using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using SOM.NET;
using SOMViBlioSOM.DistanciaMD;

namespace LabSOM2D.Forms
{
  /// <summary>
  /// Descripción breve de ParemetersSOM.
  /// </summary>



  public class frmParametersSOM : System.Windows.Forms.Form
  {
    public Net net = null;
    private System.Windows.Forms.ComboBox cmbCorrecFunctions;
    private System.Windows.Forms.GroupBox grpboxFactorA;
    private System.Windows.Forms.GroupBox grpBoxSigma;
    private System.Windows.Forms.TextBox txtValueTochangeAlfa;
    private System.Windows.Forms.Label lbValueToChangeAlfa;
    private System.Windows.Forms.TextBox txtTimetoChangeAlfa;
    private System.Windows.Forms.Label lbtChangeAlfa;
    private System.Windows.Forms.CheckBox chBoxContinuoAlfa;
    private System.Windows.Forms.TextBox txtMaxValueAlfa;
    private System.Windows.Forms.Label lbMaxValueAlfa;
    private System.Windows.Forms.CheckBox chBoxContiniousSigma;
    private System.Windows.Forms.TextBox txtTimeToChangeSigma;
    private System.Windows.Forms.Label lbTimeToChangeSigma;
    private System.Windows.Forms.TextBox txtRadiusAfterChange;
    private System.Windows.Forms.Label lbRadiusAfterChange;
    private System.Windows.Forms.Button btAceptar;
    private System.Windows.Forms.Button btCancelar;
    private bool canceling = false;
    private TextBox txtInitialRadius;
    private Label lbInitalRadius;
    private ToolTip toolTipSOMParameters;
    private GroupBox grpBoxCorrectionFunction;
    private GroupBox groupBox1;
    private ComboBox comboBoxDistancia;
    private CheckBox checkBoxNormalizeBatch;
    private CheckBox chBAllowSigmaMinorToOne;
    private IContainer components;

    public frmParametersSOM()
    {
      //
      // Necesario para admitir el Diseñador de Windows Forms
      //
      InitializeComponent();

      //
      // TODO: agregar código de constructor después de llamar a InitializeComponent
      //
    }
    public frmParametersSOM(Net net_)
    {
      //
      // Necesario para admitir el Diseñador de Windows Forms
      //
      net = net_;
      InitializeComponent();

      //
      // TODO: agregar código de constructor después de llamar a InitializeComponent
      //
    }

    public frmParametersSOM(Net net_, DistanciaMD distancia)
    {
      //
      // Necesario para admitir el Diseñador de Windows Forms
      //
      net = net_;
      InitializeComponent();

      //
      // TODO: agregar código de constructor después de llamar a InitializeComponent
      //
    }

    public frmParametersSOM(Net net_, IWin32Window owner)
    {
      //
      // Necesario para admitir el Diseñador de Windows Forms
      //
      net = net_;
      InitializeComponent();

      //
      // TODO: agregar código de constructor después de llamar a InitializeComponent
      //
    }

    /// <summary>
    /// Limpiar los recursos que se estén utilizando.
    /// </summary>
    protected override void Dispose(bool disposing)
    {
      if (disposing)
      {
        if (components != null)
        {
          components.Dispose();
        }
      }
      base.Dispose(disposing);
    }

    #region Código generado por el Diseñador de Windows Forms
    /// <summary>
    /// Método necesario para admitir el Diseñador. No se puede modificar
    /// el contenido del método con el editor de código.
    /// </summary>
    private void InitializeComponent()
    {
      this.components = new System.ComponentModel.Container();
      this.cmbCorrecFunctions = new System.Windows.Forms.ComboBox();
      this.grpboxFactorA = new System.Windows.Forms.GroupBox();
      this.txtValueTochangeAlfa = new System.Windows.Forms.TextBox();
      this.lbValueToChangeAlfa = new System.Windows.Forms.Label();
      this.txtTimetoChangeAlfa = new System.Windows.Forms.TextBox();
      this.lbtChangeAlfa = new System.Windows.Forms.Label();
      this.chBoxContinuoAlfa = new System.Windows.Forms.CheckBox();
      this.txtMaxValueAlfa = new System.Windows.Forms.TextBox();
      this.lbMaxValueAlfa = new System.Windows.Forms.Label();
      this.grpBoxSigma = new System.Windows.Forms.GroupBox();
      this.txtInitialRadius = new System.Windows.Forms.TextBox();
      this.lbInitalRadius = new System.Windows.Forms.Label();
      this.chBAllowSigmaMinorToOne = new System.Windows.Forms.CheckBox();
      this.txtTimeToChangeSigma = new System.Windows.Forms.TextBox();
      this.lbTimeToChangeSigma = new System.Windows.Forms.Label();
      this.chBoxContiniousSigma = new System.Windows.Forms.CheckBox();
      this.txtRadiusAfterChange = new System.Windows.Forms.TextBox();
      this.lbRadiusAfterChange = new System.Windows.Forms.Label();
      this.btAceptar = new System.Windows.Forms.Button();
      this.btCancelar = new System.Windows.Forms.Button();
      this.toolTipSOMParameters = new System.Windows.Forms.ToolTip(this.components);
      this.grpBoxCorrectionFunction = new System.Windows.Forms.GroupBox();
      this.groupBox1 = new System.Windows.Forms.GroupBox();
      this.comboBoxDistancia = new System.Windows.Forms.ComboBox();
      this.checkBoxNormalizeBatch = new System.Windows.Forms.CheckBox();
      this.grpboxFactorA.SuspendLayout();
      this.grpBoxSigma.SuspendLayout();
      this.grpBoxCorrectionFunction.SuspendLayout();
      this.groupBox1.SuspendLayout();
      this.SuspendLayout();
      // 
      // cmbCorrecFunctions
      // 
      this.cmbCorrecFunctions.Items.AddRange(new object[] {
            "Kohonen",
            "Winne",
            "Combined",
            "W_Direction",
            "ViSOM"});
      this.cmbCorrecFunctions.Location = new System.Drawing.Point(8, 24);
      this.cmbCorrecFunctions.Name = "cmbCorrecFunctions";
      this.cmbCorrecFunctions.Size = new System.Drawing.Size(149, 23);
      this.cmbCorrecFunctions.TabIndex = 0;
      this.cmbCorrecFunctions.SelectedIndexChanged += new System.EventHandler(this.cmbCorrecFunctions_SelectedIndexChanged);
      // 
      // grpboxFactorA
      // 
      this.grpboxFactorA.Controls.Add(this.txtValueTochangeAlfa);
      this.grpboxFactorA.Controls.Add(this.lbValueToChangeAlfa);
      this.grpboxFactorA.Controls.Add(this.txtTimetoChangeAlfa);
      this.grpboxFactorA.Controls.Add(this.lbtChangeAlfa);
      this.grpboxFactorA.Controls.Add(this.chBoxContinuoAlfa);
      this.grpboxFactorA.Controls.Add(this.txtMaxValueAlfa);
      this.grpboxFactorA.Controls.Add(this.lbMaxValueAlfa);
      this.grpboxFactorA.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.grpboxFactorA.Location = new System.Drawing.Point(12, 88);
      this.grpboxFactorA.Name = "grpboxFactorA";
      this.grpboxFactorA.Size = new System.Drawing.Size(344, 80);
      this.grpboxFactorA.TabIndex = 1;
      this.grpboxFactorA.TabStop = false;
      this.grpboxFactorA.Text = "Learning Factor ";
      // 
      // txtValueTochangeAlfa
      // 
      this.txtValueTochangeAlfa.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.txtValueTochangeAlfa.Location = new System.Drawing.Point(260, 48);
      this.txtValueTochangeAlfa.Name = "txtValueTochangeAlfa";
      this.txtValueTochangeAlfa.Size = new System.Drawing.Size(66, 21);
      this.txtValueTochangeAlfa.TabIndex = 6;
      this.txtValueTochangeAlfa.Text = "0.2";
      // 
      // lbValueToChangeAlfa
      // 
      this.lbValueToChangeAlfa.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lbValueToChangeAlfa.Location = new System.Drawing.Point(156, 48);
      this.lbValueToChangeAlfa.Name = "lbValueToChangeAlfa";
      this.lbValueToChangeAlfa.Size = new System.Drawing.Size(100, 23);
      this.lbValueToChangeAlfa.TabIndex = 5;
      this.lbValueToChangeAlfa.Text = "Value to Change";
      // 
      // txtTimetoChangeAlfa
      // 
      this.txtTimetoChangeAlfa.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.txtTimetoChangeAlfa.Location = new System.Drawing.Point(260, 20);
      this.txtTimetoChangeAlfa.Name = "txtTimetoChangeAlfa";
      this.txtTimetoChangeAlfa.Size = new System.Drawing.Size(66, 21);
      this.txtTimetoChangeAlfa.TabIndex = 4;
      this.txtTimetoChangeAlfa.Text = "1000";
      // 
      // lbtChangeAlfa
      // 
      this.lbtChangeAlfa.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lbtChangeAlfa.Location = new System.Drawing.Point(156, 20);
      this.lbtChangeAlfa.Name = "lbtChangeAlfa";
      this.lbtChangeAlfa.Size = new System.Drawing.Size(100, 23);
      this.lbtChangeAlfa.TabIndex = 3;
      this.lbtChangeAlfa.Text = "Time to Change";
      // 
      // chBoxContinuoAlfa
      // 
      this.chBoxContinuoAlfa.Location = new System.Drawing.Point(8, 20);
      this.chBoxContinuoAlfa.Name = "chBoxContinuoAlfa";
      this.chBoxContinuoAlfa.Size = new System.Drawing.Size(88, 24);
      this.chBoxContinuoAlfa.TabIndex = 2;
      this.chBoxContinuoAlfa.Text = "Continuous";
      // 
      // txtMaxValueAlfa
      // 
      this.txtMaxValueAlfa.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.txtMaxValueAlfa.Location = new System.Drawing.Point(72, 48);
      this.txtMaxValueAlfa.Name = "txtMaxValueAlfa";
      this.txtMaxValueAlfa.Size = new System.Drawing.Size(44, 21);
      this.txtMaxValueAlfa.TabIndex = 1;
      this.txtMaxValueAlfa.Text = "0.9";
      // 
      // lbMaxValueAlfa
      // 
      this.lbMaxValueAlfa.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lbMaxValueAlfa.Location = new System.Drawing.Point(8, 48);
      this.lbMaxValueAlfa.Name = "lbMaxValueAlfa";
      this.lbMaxValueAlfa.Size = new System.Drawing.Size(64, 23);
      this.lbMaxValueAlfa.TabIndex = 0;
      this.lbMaxValueAlfa.Text = "Max Value";
      // 
      // grpBoxSigma
      // 
      this.grpBoxSigma.Controls.Add(this.txtInitialRadius);
      this.grpBoxSigma.Controls.Add(this.lbInitalRadius);
      this.grpBoxSigma.Controls.Add(this.chBAllowSigmaMinorToOne);
      this.grpBoxSigma.Controls.Add(this.txtTimeToChangeSigma);
      this.grpBoxSigma.Controls.Add(this.lbTimeToChangeSigma);
      this.grpBoxSigma.Controls.Add(this.chBoxContiniousSigma);
      this.grpBoxSigma.Controls.Add(this.txtRadiusAfterChange);
      this.grpBoxSigma.Controls.Add(this.lbRadiusAfterChange);
      this.grpBoxSigma.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.grpBoxSigma.Location = new System.Drawing.Point(12, 176);
      this.grpBoxSigma.Name = "grpBoxSigma";
      this.grpBoxSigma.Size = new System.Drawing.Size(344, 153);
      this.grpBoxSigma.TabIndex = 2;
      this.grpBoxSigma.TabStop = false;
      this.grpBoxSigma.Text = "Sigma";
      // 
      // txtInitialRadius
      // 
      this.txtInitialRadius.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.txtInitialRadius.Location = new System.Drawing.Point(260, 43);
      this.txtInitialRadius.Name = "txtInitialRadius";
      this.txtInitialRadius.Size = new System.Drawing.Size(66, 21);
      this.txtInitialRadius.TabIndex = 7;
      this.txtInitialRadius.Text = "2";
      // 
      // lbInitalRadius
      // 
      this.lbInitalRadius.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lbInitalRadius.Location = new System.Drawing.Point(11, 42);
      this.lbInitalRadius.Name = "lbInitalRadius";
      this.lbInitalRadius.Size = new System.Drawing.Size(243, 23);
      this.lbInitalRadius.TabIndex = 6;
      this.lbInitalRadius.Text = "Initial Radius (2 is the half of the map)";
      this.toolTipSOMParameters.SetToolTip(this.lbInitalRadius, "2 is the half of the map");
      // 
      // chBAllowSigmaMinorToOne
      // 
      this.chBAllowSigmaMinorToOne.Location = new System.Drawing.Point(11, 118);
      this.chBAllowSigmaMinorToOne.Name = "chBAllowSigmaMinorToOne";
      this.chBAllowSigmaMinorToOne.Size = new System.Drawing.Size(179, 24);
      this.chBAllowSigmaMinorToOne.TabIndex = 5;
      this.chBAllowSigmaMinorToOne.Text = "Allow Sigma minor to one";
      this.chBAllowSigmaMinorToOne.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
      // 
      // txtTimeToChangeSigma
      // 
      this.txtTimeToChangeSigma.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.txtTimeToChangeSigma.Location = new System.Drawing.Point(260, 68);
      this.txtTimeToChangeSigma.Name = "txtTimeToChangeSigma";
      this.txtTimeToChangeSigma.Size = new System.Drawing.Size(66, 21);
      this.txtTimeToChangeSigma.TabIndex = 4;
      this.txtTimeToChangeSigma.Text = "10";
      // 
      // lbTimeToChangeSigma
      // 
      this.lbTimeToChangeSigma.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lbTimeToChangeSigma.Location = new System.Drawing.Point(11, 67);
      this.lbTimeToChangeSigma.Name = "lbTimeToChangeSigma";
      this.lbTimeToChangeSigma.Size = new System.Drawing.Size(100, 23);
      this.lbTimeToChangeSigma.TabIndex = 3;
      this.lbTimeToChangeSigma.Text = "Time to Change";
      // 
      // chBoxContiniousSigma
      // 
      this.chBoxContiniousSigma.Location = new System.Drawing.Point(11, 17);
      this.chBoxContiniousSigma.Name = "chBoxContiniousSigma";
      this.chBoxContiniousSigma.Size = new System.Drawing.Size(272, 24);
      this.chBoxContiniousSigma.TabIndex = 2;
      this.chBoxContiniousSigma.Text = "Continuous (From Initial Radius to 1 or 0)";
      this.toolTipSOMParameters.SetToolTip(this.chBoxContiniousSigma, "From Initial Radius to 1 or 0");
      this.chBoxContiniousSigma.CheckedChanged += new System.EventHandler(this.chBoxContiniousSigma_CheckedChanged);
      // 
      // txtRadiusAfterChange
      // 
      this.txtRadiusAfterChange.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.txtRadiusAfterChange.Location = new System.Drawing.Point(260, 93);
      this.txtRadiusAfterChange.Name = "txtRadiusAfterChange";
      this.txtRadiusAfterChange.Size = new System.Drawing.Size(66, 21);
      this.txtRadiusAfterChange.TabIndex = 1;
      this.txtRadiusAfterChange.Text = "2";
      this.toolTipSOMParameters.SetToolTip(this.txtRadiusAfterChange, "Also, minimum sigma");
      // 
      // lbRadiusAfterChange
      // 
      this.lbRadiusAfterChange.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lbRadiusAfterChange.Location = new System.Drawing.Point(11, 92);
      this.lbRadiusAfterChange.Name = "lbRadiusAfterChange";
      this.lbRadiusAfterChange.Size = new System.Drawing.Size(243, 23);
      this.lbRadiusAfterChange.TabIndex = 0;
      this.lbRadiusAfterChange.Text = "Part of Radius after Time to Change";
      this.toolTipSOMParameters.SetToolTip(this.lbRadiusAfterChange, "2 is the half of the map");
      // 
      // btAceptar
      // 
      this.btAceptar.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.btAceptar.Location = new System.Drawing.Point(105, 368);
      this.btAceptar.Name = "btAceptar";
      this.btAceptar.Size = new System.Drawing.Size(75, 23);
      this.btAceptar.TabIndex = 3;
      this.btAceptar.Text = "Aceptar";
      this.btAceptar.Click += new System.EventHandler(this.btAceptar_Click);
      // 
      // btCancelar
      // 
      this.btCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.btCancelar.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.btCancelar.Location = new System.Drawing.Point(193, 368);
      this.btCancelar.Name = "btCancelar";
      this.btCancelar.Size = new System.Drawing.Size(75, 23);
      this.btCancelar.TabIndex = 4;
      this.btCancelar.Text = "Cancelar";
      this.btCancelar.Click += new System.EventHandler(this.btCancelar_Click);
      // 
      // grpBoxCorrectionFunction
      // 
      this.grpBoxCorrectionFunction.Controls.Add(this.cmbCorrecFunctions);
      this.grpBoxCorrectionFunction.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.grpBoxCorrectionFunction.Location = new System.Drawing.Point(12, 16);
      this.grpBoxCorrectionFunction.Name = "grpBoxCorrectionFunction";
      this.grpBoxCorrectionFunction.Size = new System.Drawing.Size(163, 64);
      this.grpBoxCorrectionFunction.TabIndex = 0;
      this.grpBoxCorrectionFunction.TabStop = false;
      this.grpBoxCorrectionFunction.Text = "Correction Functions";
      // 
      // groupBox1
      // 
      this.groupBox1.Controls.Add(this.comboBoxDistancia);
      this.groupBox1.Location = new System.Drawing.Point(181, 16);
      this.groupBox1.Name = "groupBox1";
      this.groupBox1.Size = new System.Drawing.Size(175, 64);
      this.groupBox1.TabIndex = 5;
      this.groupBox1.TabStop = false;
      this.groupBox1.Text = "Distancia";
      // 
      // comboBoxDistancia
      // 
      this.comboBoxDistancia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.comboBoxDistancia.Items.AddRange(new object[] {
            "Canberra",
            "Euclideana",
            "Mahalanobis",
            "Manhattan",
            "Minkowski",
            "Pearson",
            "Separación angular",
            "Discreta",
            "Infinito",
            "Combinar",
            "NMTDI",
            "JeffreysMatusita",
            "---TEMPORALES---",
            "Fourier Distance, Discrete Fourier Transforms",
            "DTW R (Not Parallel)",
            "DTW - ndtw - cost function",
            "--Ranking--",
            "Ranking"});
      this.comboBoxDistancia.Location = new System.Drawing.Point(8, 26);
      this.comboBoxDistancia.Name = "comboBoxDistancia";
      this.comboBoxDistancia.Size = new System.Drawing.Size(161, 21);
      this.comboBoxDistancia.TabIndex = 13;
      this.comboBoxDistancia.SelectedIndexChanged += new System.EventHandler(this.comboBoxDistancia_SelectedIndexChanged);
      // 
      // checkBoxNormalizeBatch
      // 
      this.checkBoxNormalizeBatch.AutoEllipsis = true;
      this.checkBoxNormalizeBatch.Enabled = false;
      this.checkBoxNormalizeBatch.Location = new System.Drawing.Point(12, 338);
      this.checkBoxNormalizeBatch.Name = "checkBoxNormalizeBatch";
      this.checkBoxNormalizeBatch.Size = new System.Drawing.Size(111, 24);
      this.checkBoxNormalizeBatch.TabIndex = 6;
      this.checkBoxNormalizeBatch.Text = "Normalize Batch";
      // 
      // frmParametersSOM
      // 
      this.AcceptButton = this.btAceptar;
      this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
      this.CancelButton = this.btCancelar;
      this.ClientSize = new System.Drawing.Size(446, 477);
      this.Controls.Add(this.checkBoxNormalizeBatch);
      this.Controls.Add(this.groupBox1);
      this.Controls.Add(this.btCancelar);
      this.Controls.Add(this.btAceptar);
      this.Controls.Add(this.grpBoxSigma);
      this.Controls.Add(this.grpboxFactorA);
      this.Controls.Add(this.grpBoxCorrectionFunction);
      this.MaximizeBox = false;
      this.Name = "frmParametersSOM";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
      this.Text = "Parameters";
      this.Load += new System.EventHandler(this.ParametersSOM_Load);
      this.grpboxFactorA.ResumeLayout(false);
      this.grpboxFactorA.PerformLayout();
      this.grpBoxSigma.ResumeLayout(false);
      this.grpBoxSigma.PerformLayout();
      this.grpBoxCorrectionFunction.ResumeLayout(false);
      this.groupBox1.ResumeLayout(false);
      this.ResumeLayout(false);

    }
    #endregion

    private void ParametersSOM_Load(object sender, System.EventArgs e)
    {
      cmbCorrecFunctions.SelectedIndex = net.somParameters.selectedFunction;
      chBoxContinuoAlfa.Checked = net.somParameters.alfaContinious;
      txtMaxValueAlfa.Text = "" + net.somParameters.alfaMaxValue;
      txtTimetoChangeAlfa.Text = "" + net.somParameters.alfaTimeToChange;
      txtValueTochangeAlfa.Text = "" + net.somParameters.alfaValueToChange;
      chBoxContiniousSigma.Checked = net.somParameters.sigmaContinious;
      txtInitialRadius.Text = "" + net.somParameters.initialRadius;
      txtRadiusAfterChange.Text = "" + net.somParameters.radiusAfterChange;
      txtTimeToChangeSigma.Text = "" + net.somParameters.sigmaTimeToChange;
      chBAllowSigmaMinorToOne.Checked = net.somParameters.allowSigmaMinorToOne;

      if (net.GetType().Equals(typeof(SOM.NET.Batch.BatchSOM)))
      {
        grpboxFactorA.Enabled = false;
        checkBoxNormalizeBatch.Enabled = true;
        checkBoxNormalizeBatch.Checked = ((SOM.NET.Batch.BatchSOMParameters)net.somParameters).normalizeBatch;
      }

      seleccDistancia();


    }



    private void cmbCorrecFunctions_SelectedIndexChanged(object sender, System.EventArgs e)
    {
      net.somParameters.selectedFunction = cmbCorrecFunctions.SelectedIndex;
    }

    private void btCancelar_Click(object sender, System.EventArgs e)
    {
      this.canceling = true;
    }

    private void btAceptar_Click(object sender, System.EventArgs e)
    {
      net.somParameters.selectedFunction = cmbCorrecFunctions.SelectedIndex;
      net.somParameters.alfaContinious = chBoxContinuoAlfa.Checked;

      net.somParameters.alfaMaxValue = Convert.ToDouble(txtMaxValueAlfa.Text);
      net.somParameters.alfaTimeToChange = Convert.ToInt16(txtTimetoChangeAlfa.Text);
      net.somParameters.alfaValueToChange = Convert.ToDouble(txtValueTochangeAlfa.Text);

      net.somParameters.sigmaContinious = chBoxContiniousSigma.Checked;
      net.somParameters.initialRadius = Convert.ToDouble(txtInitialRadius.Text);

      net.somParameters.radiusAfterChange = Convert.ToDouble(txtRadiusAfterChange.Text);
      net.somParameters.sigmaTimeToChange = Convert.ToInt16(txtTimeToChangeSigma.Text);
      net.somParameters.allowSigmaMinorToOne = chBAllowSigmaMinorToOne.Checked;
      if (net.GetType().Equals(typeof(SOM.NET.Batch.BatchSOM)))
      {
        ((SOM.NET.Batch.BatchSOMParameters)net.somParameters).normalizeBatch = checkBoxNormalizeBatch.Checked;
      }
      distancia();

      this.Close();
    }

    private void distancia()
    {
      int distanciaSeleccionada = comboBoxDistancia.SelectedIndex + 1;
      switch (distanciaSeleccionada)
      {
        case 1: // canberra
          net.somParameters.Distance = Canberra.Instancia;
          break;
        case 2: // euclidiana
          net.somParameters.Distance = Euclidiana.Instancia;
          break;
        case 3: // mahalanobis
          MessageBox.Show(this, "Sorry", "Mahalanobis is not supported at the moment", MessageBoxButtons.OK);
          //net.somParameters.Distance = new Mahalanobis(_m_);
          comboBoxDistancia.SelectedIndex = 2;
          break;
        case 4: // manhattan
          net.somParameters.Distance = Manhattan.Instancia;
          break;
        case 5: // minkowski
          net.somParameters.Distance = Minkowski.Instancia;
          break;
        case 6: // pearson
          net.somParameters.Distance = Pearson.Instancia;
          break;
        case 7: // separación angular
          net.somParameters.Distance = SeparacionAngular.Instancia;
          break;
        case 8://Discreta
          net.somParameters.Distance = Discreta.Instancia;
          break;
        case 9://Infinito
          net.somParameters.Distance = Infinito.Instancia;
          break;
        case 10://Combinada
          net.somParameters.Distance = DistanciaCombinada.Instancia;
          break;
        case 11:
          net.somParameters.Distance = LInfinito.Instancia;
          break;
        case 12:
          net.somParameters.Distance = JeffreysMatusita.Instancia;
          break;

        case 14:
          try
          {
            net.somParameters.Distance = TSdist_R.newInstance("FourierDistance");
          }
          catch (Exception excep)
          {
            MessageBox.Show("Error while creating distance dependent on R \n \n" + excep.Message + " \n \n" + excep.StackTrace);
            comboBoxDistancia.SelectedIndex = 1;
          }
          break;
        case 15:
          try
          {
            net.somParameters.Distance = DTW_TSdist.Instancia;
          }
          catch (Exception excep)
          {
            MessageBox.Show("Error while creating distance dependent on R \n \n" + excep.Message + " \n \n" + excep.StackTrace);
            comboBoxDistancia.SelectedIndex = 1;
          }

          break;
        case 16:
          net.somParameters.Distance = DTW_Cost_Function_ndtw.Instancia;
          break;
        case 18:
          net.somParameters.Distance = Ranking.Instancia;
          break;

      }
    }

    private void seleccDistancia()
    {
      switch (net.somParameters.Distance.NombreDistancia)
      {
        case "Canberra": // canberra
          comboBoxDistancia.SelectedIndex = 0;
          break;
        case "Euclidiana": // euclidiana
          comboBoxDistancia.SelectedIndex = 1;
          break;
        case "Mahalanobis": // mahalanobis
                            //Distance = new Mahalanobis(_m_);
          break;
        case "Manhattan": // manhattan
          comboBoxDistancia.SelectedIndex = 3;
          break;
        case "Minkowski": // minkowski
          comboBoxDistancia.SelectedIndex = 4;
          break;
        case "Pearson": // pearson
          comboBoxDistancia.SelectedIndex = 5;
          break;
        case "SeparacionAngular": // separación angular
          comboBoxDistancia.SelectedIndex = 6;
          break;
        case "Discreta"://discreta
          comboBoxDistancia.SelectedIndex = 7;
          break;
        case "Infinito"://combinada
          comboBoxDistancia.SelectedIndex = 8;
          break;
        case "DistanciaCombinada"://combinada
          comboBoxDistancia.SelectedIndex = 9;
          break;
        case "LInfinito":
          comboBoxDistancia.SelectedIndex = 10;
          break;
        case "JeffreysMatusita":
          comboBoxDistancia.SelectedIndex = 11;
          break;
        case "FourierDistance":
          comboBoxDistancia.SelectedIndex = 13;
          break;
        case "DTWDistance":
          comboBoxDistancia.SelectedIndex = 14;
          break;
        case "DTW_Cost_Function_ndtw":
          comboBoxDistancia.SelectedIndex = 15;
          break;
        case "Ranking":
          comboBoxDistancia.SelectedIndex = 17;
          break;
      }

    }

    private void chBoxContiniousSigma_CheckedChanged(object sender, EventArgs e)
    {
      if (chBoxContiniousSigma.Checked)
      {
        txtTimeToChangeSigma.Enabled = false;
      }
      else
      {
        txtTimeToChangeSigma.Enabled = true;

      }
    }

    private void comboBoxDistancia_SelectedIndexChanged(object sender, EventArgs e)
    {
      //Metrica combinada
      if (comboBoxDistancia.SelectedIndex == 9)
      {
        net.somParameters.Distance = DistanciaCombinada.Instancia;
        frmMetricaCombinada frmMetricaComb = new frmMetricaCombinada(net.ComponentNames, net.somParameters.Distance);
        if (DialogResult.OK.Equals(frmMetricaComb.ShowDialog(this)))
        {

          ((DistanciaCombinada)net.somParameters.Distance).MetricasSeleccionadas = frmMetricaComb.MetricasSeleccionadas;
          ((DistanciaCombinada)net.somParameters.Distance).DistanciasDiscretasSelecc = frmMetricaComb.MetricasDiscretasSelecc;
        }
        else
        {

          comboBoxDistancia.SelectedItem = null;
        }
      }//Metrica LInfinito
      else if (comboBoxDistancia.SelectedIndex == 10)
      {
        net.somParameters.Distance = LInfinito.Instancia;
        frmDistanceArgsLInfinito frmDis = new frmDistanceArgsLInfinito(net.somParameters.Distance);
        frmDis.ShowDialog();
      }
      else if (comboBoxDistancia.SelectedIndex == 2)
      {
        MessageBox.Show(this, "Mahalanobis is not supported at the moment", "Sorry", MessageBoxButtons.OK);

        comboBoxDistancia.SelectedIndex = 1;
      }
      if (comboBoxDistancia.SelectedIndex == 16)//Ranking
      {
        net.somParameters.Distance = Ranking.Instancia;

        //frmPesosRanking frm = new frmPesosRanking(net);
        //frm.ShowDialog();
      }
    }
  }
}
