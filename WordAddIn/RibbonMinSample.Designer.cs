namespace WordAddIn
{
  partial class RibbonMinSample : Microsoft.Office.Tools.Ribbon.RibbonBase
  {
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    public RibbonMinSample()
        : base(Globals.Factory.GetRibbonFactory())
    {
      InitializeComponent();
    }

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

    #region Component Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
      this.s = this.Factory.CreateRibbonTab();
      this.groupMinSample = this.Factory.CreateRibbonGroup();
      this.buttonMinSample1 = this.Factory.CreateRibbonButton();
      this.buttonMinSample2 = this.Factory.CreateRibbonButton();
      this.s.SuspendLayout();
      this.groupMinSample.SuspendLayout();
      this.SuspendLayout();
      // 
      // s
      // 
      this.s.ControlId.ControlIdType = Microsoft.Office.Tools.Ribbon.RibbonControlIdType.Office;
      this.s.Groups.Add(this.groupMinSample);
      this.s.Label = "TabAddIns";
      this.s.Name = "s";
      // 
      // groupMinSample
      // 
      this.groupMinSample.Items.Add(this.buttonMinSample1);
      this.groupMinSample.Items.Add(this.buttonMinSample2);
      this.groupMinSample.Label = "Minimal Example";
      this.groupMinSample.Name = "groupMinSample";
      // 
      // buttonMinSample1
      // 
      this.buttonMinSample1.Label = "Bullet Hello";
      this.buttonMinSample1.Name = "buttonMinSample1";
      this.buttonMinSample1.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.buttonMinSample1_Click);
      // 
      // buttonMinSample2
      // 
      this.buttonMinSample2.Label = "Section Break Landscape";
      this.buttonMinSample2.Name = "buttonMinSample2";
      this.buttonMinSample2.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.buttonMinSample2_Click);
      // 
      // RibbonMinSample
      // 
      this.Name = "RibbonMinSample";
      this.RibbonType = "Microsoft.Word.Document";
      this.Tabs.Add(this.s);
      this.Load += new Microsoft.Office.Tools.Ribbon.RibbonUIEventHandler(this.RibbonMinSample_Load);
      this.s.ResumeLayout(false);
      this.s.PerformLayout();
      this.groupMinSample.ResumeLayout(false);
      this.groupMinSample.PerformLayout();
      this.ResumeLayout(false);

    }

    #endregion

    internal Microsoft.Office.Tools.Ribbon.RibbonTab s;
    internal Microsoft.Office.Tools.Ribbon.RibbonGroup groupMinSample;
    internal Microsoft.Office.Tools.Ribbon.RibbonButton buttonMinSample1;
    internal Microsoft.Office.Tools.Ribbon.RibbonButton buttonMinSample2;
  }

  partial class ThisRibbonCollection
  {
    internal RibbonMinSample RibbonMinSample
    {
      get { return this.GetRibbon<RibbonMinSample>(); }
    }
  }
}
