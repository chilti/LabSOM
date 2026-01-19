using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ComponentesGraficosWPF
{
  public class SelectedNeuronEventArgs : EventArgs
  {
    private int i;
    private int j;
    private int clickcount;

    public SelectedNeuronEventArgs(int i_, int j_, int clickcount_)
    {
      this.i = i_;
      this.j = j_;
      clickcount = clickcount_;
    }

    public int I
    {
      get { return i; }
    }

    public int J
    {
      get { return j; }
    }

    public int ClickCount
    {
      get { return clickcount; }
    }
  }
}
