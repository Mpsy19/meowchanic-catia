using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using DRAFTINGITF;
using INFITF;
using MECMOD;
using Microsoft.VisualBasic.CompilerServices;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class moduleTextToSketch
	{
		public static void Sketch()
		{
			string text = MyProject.Forms.SPF1.TextSketch.Text;
			decimal value = Conversions.ToDecimal(MyProject.Forms.SPF1.ComboBoxFontSize.Text);
			INFITF.Application application;
			try
			{
				application = (INFITF.Application)Marshal.GetActiveObject("CATIA.Application");
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				application = (INFITF.Application)Marshal.GetActiveObject("CNEXT");
				ProjectData.ClearProjectError();
			}
			Documents documents = application.Documents;
			string docType = "Part";
			PartDocument partDocument = (PartDocument)CatiaCompat.AddDocument(documents, ref docType);
			Part part = partDocument.Part;
			Bodies bodies = part.Bodies;
			object iIndex = "PartBody";
			Body body = CatiaCompat.GetBody(bodies, ref iIndex);
			Sketches sketches = body.Sketches;
			OriginElements originElements = part.OriginElements;
			Reference iPlane = (Reference)originElements.PlaneYZ;
			Sketch sketch = sketches.Add(iPlane);
			sketch.SetAbsoluteAxisData(new object[9] { 0.0, 0.0, 0.0, 0.0, 1.0, 0.0, 0.0, 0.0, 1.0 });
			part.InWorkObject = sketch;
			Factory2D factory2D = sketch.OpenEdition();
			Axis2D axis2D = sketch.AbsoluteAxis;
			Line2D line2D = axis2D.HorizontalReference;
			line2D.ReportName = 1;
			Line2D line2D2 = axis2D.VerticalReference;
			line2D2.ReportName = 2;
			Point2D point2D = factory2D.CreatePoint(10.0, 0.0);
			point2D.ReportName = 3;
			Point2D point2D2 = factory2D.CreatePoint(-10.0, 0.0);
			point2D2.ReportName = 4;
			Line2D line2D3 = factory2D.CreateLine(10.0, 0.0, -10.0, 0.0);
			line2D3.ReportName = 5;
			line2D3.StartPoint = point2D;
			line2D3.EndPoint = point2D2;
			Constraints constraints = sketch.Constraints;
			Reference iFirstElem = part.CreateReferenceFromObject(point2D);
			Reference iSecondElem = part.CreateReferenceFromObject(line2D);
			Constraint constraint = constraints.AddBiEltCst(CatConstraintType.catCstTypeOn, iFirstElem, iSecondElem);
			constraint.Mode = CatConstraintMode.catCstModeDrivingDimension;
			Reference iFirstElem2 = part.CreateReferenceFromObject(line2D3);
			Reference iSecondElem2 = part.CreateReferenceFromObject(line2D);
			Constraint constraint2 = constraints.AddBiEltCst(CatConstraintType.catCstTypeHorizontality, iFirstElem2, iSecondElem2);
			constraint2.Mode = CatConstraintMode.catCstModeDrivingDimension;
			sketch.CenterLine = line2D3;
			sketch.CloseEdition();
			part.InWorkObject = sketch;
			docType = "Text";
			sketch.set_Name(ref docType);
			part.Update();
			PartDocument partDocument2 = (PartDocument)application.ActiveDocument;
			Documents documents2 = application.Documents;
			docType = "Drawing";
			Document document = CatiaCompat.AddDocument(documents2, ref docType);
			object instance = NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(document, null, "Sheets", new object[0], null, null, null), null, "Item", new object[1] { 1 }, null, null, null), null, "Views", new object[0], null, null, null), null, "Item", new object[1] { 1 }, null, null, null), null, "Texts", new object[0], null, null, null);
			object[] array = new object[3] { text, 0, 10 };
			bool[] array2 = new bool[3] { true, false, false };
			object obj = NewLateBinding.LateGet(instance, null, "Add", array, null, null, array2);
			if (array2[0])
			{
				text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(string));
			}
			DrawingText drawingText = (DrawingText)obj;
			CatiaCompat.DrawingTextSetFontSize(drawingText, 0, 0, Convert.ToDouble(value));
			ComboBox comboBoxFont = MyProject.Forms.SPF1.ComboBoxFont;
			docType = comboBoxFont.Text;
			CatiaCompat.DrawingTextSetFontName(drawingText, 0, 0, ref docType);
			comboBoxFont.Text = docType;
			try
			{
				MyProject.Computer.FileSystem.DeleteFile("C:\\Windows\\Temp\\drawing1.ig2");
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
			docType = "C:\\Windows\\Temp\\drawing1.ig2";
			string format = "ig2";
			document.ExportData(ref docType, ref format);
			document.Close();
			Documents documents3 = application.Documents;
			format = "C:\\Windows\\Temp\\drawing1.ig2";
			Document document2 = documents3.Open(ref format);
			Selection selection = application.ActiveDocument.Selection;
			if (CatiaCompat.SelectDraftingPolylines(selection, document2) > 0)
			{
				selection.Copy();
			}
			partDocument2.Activate();
			Selection selection2 = application.ActiveDocument.Selection;
			Part part2 = partDocument2.Part;
			Sketches sketches2 = part2.MainBody.Sketches;
			iIndex = "Text";
			Sketch sketch2 = sketches2.Item(ref iIndex);
			sketch2.OpenEdition();
			selection2.Clear();
			selection2.Add(sketch2);
			selection2.Paste();
			sketch2.CloseEdition();
			part2.Update();
			document2.Close();
			CatiaCompat.SetRefreshDisplay(application, true);
			application.DisplayFileAlerts = true;
			CatiaCompat.SetHSOSynchronized(application, true);
		}
	}
}
