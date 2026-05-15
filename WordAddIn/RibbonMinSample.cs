using Microsoft.Office.Interop.Word;
using Microsoft.Office.Tools.Ribbon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace WordAddIn
{
  public partial class RibbonMinSample
  {
    private void RibbonMinSample_Load(object sender, RibbonUIEventArgs e)
    {

    }

    private void buttonMinSample1_Click(object sender, RibbonControlEventArgs e)
    {
      var app = Globals.ThisAddIn.Application;

      if (app.Selection != null)
      {
        var range = app.Selection.Range;

        // Bullet List aktivieren
        //range.ListFormat.ApplyBulletDefault();
        range.set_Style("List Bullet");

      }
      //  Globals.ThisAddIn.Application.Selection.set_Style("Emphasis");
      Globals.ThisAddIn.Application.Selection.TypeText("Hello World");
    //  Globals.ThisAddIn.Application.Selection.set_Style("Default Paragraph Font");
    }

    private void buttonMinSample2_Click(object sender, RibbonControlEventArgs e)
    {
      var app = Globals.ThisAddIn.Application;
      var selection = app.Selection;

      if (selection != null)
      {
        var range = selection.Range;

        // 1. Section Break (neue Seite)
        range.InsertBreak(WdBreakType.wdSectionBreakNextPage);

        // 2. Neue Section holen
        Section newSection = app.ActiveDocument.Sections[app.ActiveDocument.Sections.Count];

        // 3. Orientierung auf Landscape setzen
        newSection.PageSetup.Orientation = WdOrientation.wdOrientLandscape;
      }
    }
  }
}
