using System;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Aglomera;
using Aglomera.D3;
using Aglomera.Linkage;
using Aglomera.Evaluation.Internal;


namespace Clustering.InterfaceAglomera
{
  public partial class UCtrl_AglomeraClustering : UserControl
  {
    private ILinkageCriterion<DataPoint> linkage;
    public int maxClusters = 30;

    private ISet<DataPoint> instances;
    private int[] xNames;
    private int widthNet;
    private ClusteringResult<DataPoint> clusterings;
    DataPoint metric = new DataPoint(null, null);
    private ArrayList criteriaNames;
    private ArrayList criteriaScores;



    public delegate void ChangedEventHandler(Object sender, System.EventArgs e);
    /// <summary>
    /// Evento para avisar que ya termino
    /// </summary>
    public event ChangedEventHandler Changed;

    public int[] clusteringList;
    public int NoClusters;



    public UCtrl_AglomeraClustering()
    {
      InitializeComponent();
      clustersNames();
    }

    public UCtrl_AglomeraClustering(int maxNoClusters)
    {
      InitializeComponent();
      maxClusters = maxNoClusters;
      clustersNames();
    }
    private void clustersNames()
    {


      xNames = new int[maxClusters - 1];
      //Clusters
      for (int i = 0; i < 29; i++)
      {
        xNames[i] = i + 2;
      }
    }
    public bool useEuclidean
    {
      get { return checkBoxUseEcuclidian.Checked; }
    }

    #region eventos

    protected virtual void OnChanged(System.EventArgs e)
    {
      if (Changed != null)
        this.Changed(this, e);
    }

    #endregion

    private void groupBoxAglomera_Enter(object sender, EventArgs e)
    {

    }

    public void setData(string[] names, double[][] data, int ancho)
    {

      instances = new HashSet<DataPoint>();
      for (int i = 0; i < names.Length; i++)
      {
        instances.Add(new DataPoint(names[i], data[i]));

      }
      widthNet = ancho;
      metric = instances.ElementAt(0);
      Console.WriteLine("Ancho " + widthNet);
      comboBoxLinkage.SelectedIndex = 5;

      maxClusters = names.Length - 1;
      if (maxClusters > 100)
        maxClusters = 100;
      Console.WriteLine("maxClusters: " + maxClusters);
      clustersNames();

    }

    /// <summary>
    /// Corre el algoritmo con el linkage seleccionado en el combobox
    /// </summary>
    private void runClustering()
    {
      if (linkage != null)
      {
        var clusteringAlg = new AgglomerativeClusteringAlgorithm<DataPoint>(linkage);
        clusterings = clusteringAlg.GetClustering(instances);

        // evaluates the clustering according to several criteria
        CentroidFunction<DataPoint> centroidFunc = DataPoint.GetCentroid;
        var criteria =
            new Dictionary<string, IInternalEvaluationCriterion<DataPoint>>
            {
                    {"Silhouette coefficient", new SilhouetteCoefficient<DataPoint>(metric)},
                    {"Davies-Bouldin index", new DaviesBouldinIndex<DataPoint>(metric, centroidFunc)},
                    {"Calinski-Harabasz index", new CalinskiHarabaszIndex<DataPoint>(metric, centroidFunc)},
                    {"Dunn index", new DunnIndex<DataPoint>(metric)},
                    {"Modified Gamma statistic", new ModifiedGammaStatistic<DataPoint>(metric, centroidFunc)},
                    {"Xie-Beni index", new XieBeniIndex<DataPoint>(metric, centroidFunc)},

                    {"I-index", new IIndex<DataPoint>(metric, centroidFunc)},
                    {"Xu index", new XuIndex<DataPoint>(metric, centroidFunc)},

                    {"Within-Between ratio", new WithinBetweenRatio<DataPoint>(metric, centroidFunc)}
                    

              //{"RMSSD", new RootMeanSquareStdDev<DataPoint>(metric, centroidFunc)},
              //{"R-squared", new RSquared<DataPoint>(metric, centroidFunc)},
            };
        frmT = new frmAglmeraClusteringResultsForm1();

        criteriaNames = new ArrayList();
        criteriaScores = new ArrayList();


        foreach (var criterion in criteria)
          GetBestPartition(clusterings, criterion.Value, criterion.Key);

        numericUpDown1.Value = 3;

        //Plot scores values
        frmRadarChart frmRadar = new frmRadarChart("");
        frmRadar.addSeries(criteriaNames, criteriaScores, xNames, new ArrayList());
        frmRadar.Show();

      }
    }



    frmAglmeraClusteringResultsForm1 frmT;

    private void GetBestPartition(
            ClusteringResult<DataPoint> clustering,
            IInternalEvaluationCriterion<DataPoint> criterion, string criterionName)
    {


      // gets coeffs for all cluster-sets
      var evals = clustering.EvaluateClustering(criterion, (uint)maxClusters);


      //save scores
      double[] scoresTemp = new double[evals.Count()];



      // gets max coeff
      var maxEval = new ClusterSetEvaluation<DataPoint>(null, double.MinValue);
      int ind = 0;
      foreach (var eval in evals)
      {
        scoresTemp[ind] = eval.EvaluationValue;
        if (eval.EvaluationValue > maxEval.EvaluationValue)
          maxEval = eval;
        ind++;
      }

      criteriaNames.Add(criterionName);
      criteriaScores.Add(scoresTemp);


      // prints cluster set info
      frmT.addLinea("======================================");
      frmT.addLinea($"Max {criterionName}: {maxEval.EvaluationValue:0.00}");
      if (maxEval.ClusterSet == null) return;
      frmT.addLinea(
          $" {maxEval.ClusterSet.Count} clusters at distance: {maxEval.ClusterSet.Dissimilarity:0.00}");
      //No mostrar los clusters
      //foreach (var cluster in maxEval.ClusterSet)
      //  frmT.addLinea($" - {cluster}");

      frmT.Show();

    }




    /// <summary>
    /// Regresa el clustering en un arreglo unidimensional (formato heredado de vibliosom)
    /// </summary>
    /// <param name="noClusters"></param>
    private void transformClustering(int noClusters)
    {
      NoClusters = noClusters;
      int noInstances = instances.Count();
      clusteringList = new int[noInstances];

      foreach (var clustering in clusterings)
      {
        if (clustering.Count == noClusters)
        {
          int noCluster = 1;
          foreach (var cluster in clustering)
          {
            foreach (var dataPoint in cluster)
            {
              //Console.WriteLine(dataPoint.ID);
              string[] temp = dataPoint.ID.Split('_');
              int i = int.Parse(temp[0]);
              int j = int.Parse(temp[1]);
              //Console.WriteLine("    "+i+"    "+j);

              clusteringList[j + i * widthNet] = noCluster;
            }
            noCluster++;
          }
        }
      }
    }


    /// <summary>
    /// Devuelve todos los clusterings en el formato ViBlioSOM
    /// </summary>
    /// <returns>Lista de clusterings</returns>
    public ArrayList bringAllClusterings()
    {
      ArrayList result = new ArrayList();
      foreach (var clustering in clusterings)
      {
        int[] tempClustering = new int[clusteringList.Length];
        int noCluster = 1;
        foreach (var cluster in clustering)
        {
          foreach (var dataPoint in cluster)
          {
            //Console.WriteLine(dataPoint.ID);
            string[] temp = dataPoint.ID.Split('_');
            int i = int.Parse(temp[0]);
            int j = int.Parse(temp[1]);
            //Console.WriteLine("    "+i+"    "+j);

            tempClustering[j + i * widthNet] = noCluster;
          }
          noCluster++;
        }
        result.Add(tempClustering);
      }

      return result;
    }


    private void comboBoxLinkage_SelectedIndexChanged(object sender, EventArgs e)
    {
      switch (comboBoxLinkage.SelectedItem.ToString())
      {
        case "Average":
          linkage = new AverageLinkage<DataPoint>(metric);
          break;
        case "Complete":
          linkage = new CompleteLinkage<DataPoint>(metric);
          break;
        case "Single":
          linkage = new SingleLinkage<DataPoint>(metric);
          break;
        case "Min - Energy":
          linkage = new MinimumEnergyLinkage<DataPoint>(metric);
          break;
        case "Centroid":
          linkage = new CentroidLinkage<DataPoint>(metric, DataPoint.GetCentroid);
          break;
        case "Ward":
          linkage = new WardsMinimumVarianceLinkage<DataPoint>(metric, DataPoint.GetCentroid);
          break;
      }
    }

    private void BtnRunClustering_Click(object sender, EventArgs e)
    {

      runClustering();
      transformClustering((int)numericUpDown1.Value);
      this.OnChanged(e);


    }

    private void numericUpDown1_ValueChanged(object sender, EventArgs e)
    {
      if (clusterings != null)
      {
        transformClustering((int)numericUpDown1.Value);
        this.OnChanged(e);
      }
    }
  }
}
