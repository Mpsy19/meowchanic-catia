using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using HybridShapeTypeLib;
using INFITF;
using KnowledgewareTypeLib;
using MECMOD;
using Microsoft.VisualBasic.CompilerServices;
using PARTITF;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class ModuleSpiralBevelSingle
	{
		public static void SpriralBevelSingle()
		{
			Application application;
			try
			{
				application = (Application)Marshal.GetActiveObject("CATIA.Application");
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				application = (Application)Marshal.GetActiveObject("CNEXT");
				ProjectData.ClearProjectError();
			}
			Documents documents = application.Documents;
			string docType = "Part";
			Document document = CatiaCompat.AddDocument(documents, ref docType);
			document = application.ActiveDocument;
			Part part = (Part)NewLateBinding.LateGet(document, null, "Part", new object[0], null, null, null);
			Parameters parameters = part.Parameters;
			Parameters parameters2 = parameters;
			docType = "";
			IntParam intParam = parameters2.CreateInteger(ref docType, 0);
			IntParam intParam2 = intParam;
			docType = "Z1(wheel)";
			intParam2.Rename(ref docType);
			intParam.Value = MeowFoundations.ParseInt(MyProject.Forms.SPF1.TextBoxBoxSpiralBevelZ1.Text);
			Parameters parameters3 = part.Parameters;
			Parameters parameters4 = parameters3;
			docType = "";
			IntParam intParam3 = parameters4.CreateInteger(ref docType, 0);
			docType = "Z2(pinion)";
			intParam3.Rename(ref docType);
			intParam3.Value = MeowFoundations.ParseInt(MyProject.Forms.SPF1.TextBoxBoxSpiralBevelZ2.Text);
			Parameters parameters5 = part.Parameters;
			Parameters parameters6 = parameters5;
			docType = "";
			string iMagnitude = "ANGLE";
			Dimension dimension = parameters6.CreateDimension(ref docType, ref iMagnitude, 0.0);
			Dimension dimension2 = dimension;
			iMagnitude = "delta";
			dimension2.Rename(ref iMagnitude);
			Relations relations = part.Relations;
			Relations relations2 = relations;
			iMagnitude = "Formula.1";
			docType = "";
			Dimension iOutputParameter = dimension;
			string iFormulaBody = "atan(`Z1(wheel)`/`Z2(pinion)`  ) ";
			Formula formula = CatiaCompat.CreateFormula(relations2, ref iMagnitude, ref docType, iOutputParameter, ref iFormulaBody);
			Formula formula2 = formula;
			iFormulaBody = "Formula.1";
			formula2.Rename(ref iFormulaBody);
			parameters = part.Parameters;
			Parameters parameters7 = parameters;
			iFormulaBody = "";
			iMagnitude = "ANGLE";
			dimension = parameters7.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			Dimension dimension3 = dimension;
			iFormulaBody = "beta";
			dimension3.Rename(ref iFormulaBody);
			relations = part.Relations;
			Relations relations3 = relations;
			iFormulaBody = "Formula.34";
			iMagnitude = "";
			Dimension iOutputParameter2 = dimension;
			docType = "90deg-delta ";
			formula = CatiaCompat.CreateFormula(relations3, ref iFormulaBody, ref iMagnitude, iOutputParameter2, ref docType);
			Formula formula3 = formula;
			iFormulaBody = "Formula.34";
			formula3.Rename(ref iFormulaBody);
			Parameters parameters8 = part.Parameters;
			Parameters parameters9 = parameters8;
			iFormulaBody = "";
			iMagnitude = "ANGLE";
			Dimension dimension4 = parameters9.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			Dimension dimension5 = dimension4;
			iFormulaBody = "pressure angle";
			dimension5.Rename(ref iFormulaBody);
			dimension4.Value = MeowFoundations.ParseDouble(MyProject.Forms.SPF1.TextBoxSpiralBevelPA.Text);
			parameters8 = part.Parameters;
			Parameters parameters10 = parameters8;
			iFormulaBody = "";
			iMagnitude = "ANGLE";
			dimension4 = parameters10.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			Dimension dimension6 = dimension4;
			iFormulaBody = "Helix angle";
			dimension6.Rename(ref iFormulaBody);
			dimension4.Value = MeowFoundations.ParseDouble(MyProject.Forms.SPF1.TextBoxHelixAngle.Text);
			Parameters parameters11 = part.Parameters;
			Parameters parameters12 = parameters11;
			iFormulaBody = "";
			iMagnitude = "LENGTH";
			Dimension dimension7 = parameters12.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			Dimension dimension8 = dimension7;
			iFormulaBody = "m(module)";
			dimension8.Rename(ref iFormulaBody);
			dimension7.Value = MeowFoundations.ParseDouble(MyProject.Forms.SPF1.TextBoxSpiralBevelm.Text);
			Parameters parameters13 = part.Parameters;
			Parameters parameters14 = parameters13;
			iFormulaBody = "";
			iMagnitude = "LENGTH";
			Dimension dimension9 = parameters14.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			Dimension dimension10 = dimension9;
			iFormulaBody = "Length of teeth";
			dimension10.Rename(ref iFormulaBody);
			dimension9.Value = MeowFoundations.ParseDouble(MyProject.Forms.SPF1.TextBoxSpiralBevelLT.Text);
			Parameters parameters15 = part.Parameters;
			Parameters parameters16 = parameters15;
			iFormulaBody = "";
			iMagnitude = "LENGTH";
			Dimension dimension11 = parameters16.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			Dimension dimension12 = dimension11;
			iFormulaBody = "dZ";
			dimension12.Rename(ref iFormulaBody);
			Parameters parameters17 = part.Parameters;
			iFormulaBody = "";
			iMagnitude = "LENGTH";
			Dimension dimension13 = parameters17.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			Dimension dimension14 = dimension13;
			iFormulaBody = "p";
			dimension14.Rename(ref iFormulaBody);
			Relations relations4 = part.Relations;
			Relations relations5 = relations4;
			iFormulaBody = "Formula.2";
			iMagnitude = "";
			Dimension iOutputParameter3 = dimension13;
			docType = "`m(module)` *PI";
			Formula formula4 = CatiaCompat.CreateFormula(relations5, ref iFormulaBody, ref iMagnitude, iOutputParameter3, ref docType);
			Formula formula5 = formula4;
			iFormulaBody = "Formula.2";
			formula5.Rename(ref iFormulaBody);
			Parameters parameters18 = part.Parameters;
			iFormulaBody = "";
			iMagnitude = "LENGTH";
			Dimension dimension15 = parameters18.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			Dimension dimension16 = dimension15;
			iFormulaBody = "radius-pitch-circle";
			dimension16.Rename(ref iFormulaBody);
			Relations relations6 = part.Relations;
			Relations relations7 = relations6;
			iFormulaBody = "Formula.3";
			iMagnitude = "";
			Dimension iOutputParameter4 = dimension15;
			docType = "`m(module)` *`Z1(wheel)` /2";
			Formula formula6 = CatiaCompat.CreateFormula(relations7, ref iFormulaBody, ref iMagnitude, iOutputParameter4, ref docType);
			Formula formula7 = formula6;
			iFormulaBody = "Formula.3";
			formula7.Rename(ref iFormulaBody);
			parameters = part.Parameters;
			Parameters parameters19 = parameters;
			iFormulaBody = "";
			iMagnitude = "LENGTH";
			dimension7 = parameters19.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			Dimension dimension17 = dimension7;
			iFormulaBody = "back-cone-radius";
			dimension17.Rename(ref iFormulaBody);
			relations = part.Relations;
			Relations relations8 = relations;
			iFormulaBody = "Formula.4";
			iMagnitude = "";
			Dimension iOutputParameter5 = dimension7;
			docType = "`radius-pitch-circle` /cos(delta ) ";
			formula = CatiaCompat.CreateFormula(relations8, ref iFormulaBody, ref iMagnitude, iOutputParameter5, ref docType);
			Formula formula8 = formula;
			iFormulaBody = "Formula.4";
			formula8.Rename(ref iFormulaBody);
			parameters3 = part.Parameters;
			Parameters parameters20 = parameters3;
			iFormulaBody = "";
			iMagnitude = "LENGTH";
			dimension9 = parameters20.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			Dimension dimension18 = dimension9;
			iFormulaBody = "radius-base-circle";
			dimension18.Rename(ref iFormulaBody);
			relations4 = part.Relations;
			Relations relations9 = relations4;
			iFormulaBody = "Formula.5";
			iMagnitude = "";
			Dimension iOutputParameter6 = dimension9;
			docType = "`back-cone-radius` *cos(`pressure angle` ) ";
			formula4 = CatiaCompat.CreateFormula(relations9, ref iFormulaBody, ref iMagnitude, iOutputParameter6, ref docType);
			Formula formula9 = formula4;
			iFormulaBody = "Formula.5";
			formula9.Rename(ref iFormulaBody);
			parameters5 = part.Parameters;
			Parameters parameters21 = parameters5;
			iFormulaBody = "";
			iMagnitude = "LENGTH";
			dimension11 = parameters21.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			Dimension dimension19 = dimension11;
			iFormulaBody = "both-cone-Length";
			dimension19.Rename(ref iFormulaBody);
			relations6 = part.Relations;
			Relations relations10 = relations6;
			iFormulaBody = "Formula.6";
			iMagnitude = "";
			Dimension iOutputParameter7 = dimension11;
			docType = "`back-cone-radius` /sin(delta ) ";
			formula6 = CatiaCompat.CreateFormula(relations10, ref iFormulaBody, ref iMagnitude, iOutputParameter7, ref docType);
			Formula formula10 = formula6;
			iFormulaBody = "Formula.6";
			formula10.Rename(ref iFormulaBody);
			parameters8 = part.Parameters;
			Parameters parameters22 = parameters8;
			iFormulaBody = "";
			iMagnitude = "LENGTH";
			dimension13 = parameters22.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			Dimension dimension20 = dimension13;
			iFormulaBody = "addendum";
			dimension20.Rename(ref iFormulaBody);
			Relations relations11 = part.Relations;
			iFormulaBody = "Formula.7";
			iMagnitude = "";
			Dimension iOutputParameter8 = dimension13;
			docType = "`m(module)` ";
			Formula formula11 = CatiaCompat.CreateFormula(relations11, ref iFormulaBody, ref iMagnitude, iOutputParameter8, ref docType);
			iFormulaBody = "Formula.7";
			formula11.Rename(ref iFormulaBody);
			parameters = part.Parameters;
			Parameters parameters23 = parameters;
			iFormulaBody = "";
			iMagnitude = "LENGTH";
			dimension7 = parameters23.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			Dimension dimension21 = dimension7;
			iFormulaBody = "dedendume";
			dimension21.Rename(ref iFormulaBody);
			Dimension dimension22 = dimension7;
			iFormulaBody = "dedendum";
			dimension22.Rename(ref iFormulaBody);
			relations = part.Relations;
			Relations relations12 = relations;
			iFormulaBody = "Formula.8";
			iMagnitude = "";
			Dimension iOutputParameter9 = dimension7;
			docType = "1.25*`m(module)` ";
			formula = CatiaCompat.CreateFormula(relations12, ref iFormulaBody, ref iMagnitude, iOutputParameter9, ref docType);
			Formula formula12 = formula;
			iFormulaBody = "Formula.8";
			formula12.Rename(ref iFormulaBody);
			parameters3 = part.Parameters;
			Parameters parameters24 = parameters3;
			iFormulaBody = "";
			iMagnitude = "LENGTH";
			dimension9 = parameters24.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			Dimension dimension23 = dimension9;
			iFormulaBody = "Length.1";
			dimension23.Rename(ref iFormulaBody);
			dimension9.Value = 2.383;
			parameters5 = part.Parameters;
			Parameters parameters25 = parameters5;
			iFormulaBody = "";
			iMagnitude = "LENGTH";
			dimension11 = parameters25.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			Dimension dimension24 = dimension11;
			iFormulaBody = "root-radius";
			dimension24.Rename(ref iFormulaBody);
			relations4 = part.Relations;
			Relations relations13 = relations4;
			iFormulaBody = "Formula.9";
			iMagnitude = "";
			Dimension iOutputParameter10 = dimension11;
			docType = "Length.1 *0.7763";
			formula4 = CatiaCompat.CreateFormula(relations13, ref iFormulaBody, ref iMagnitude, iOutputParameter10, ref docType);
			Formula formula13 = formula4;
			iFormulaBody = "Formula.9";
			formula13.Rename(ref iFormulaBody);
			parameters8 = part.Parameters;
			Parameters parameters26 = parameters8;
			iFormulaBody = "";
			iMagnitude = "LENGTH";
			dimension13 = parameters26.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			Dimension dimension25 = dimension13;
			iFormulaBody = "rb.1";
			dimension25.Rename(ref iFormulaBody);
			dimension13.Value = 66.0;
			dimension13.Value = 66.446;
			parameters11 = part.Parameters;
			Parameters parameters27 = parameters11;
			iFormulaBody = "";
			iMagnitude = "LENGTH";
			dimension15 = parameters27.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			Dimension dimension26 = dimension15;
			iFormulaBody = "ld.1";
			dimension26.Rename(ref iFormulaBody);
			dimension15.Value = 20.0;
			parameters13 = part.Parameters;
			Parameters parameters28 = parameters13;
			iFormulaBody = "";
			iMagnitude = "LENGTH";
			Dimension dimension27 = parameters28.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			iFormulaBody = "lc.1";
			dimension27.Rename(ref iFormulaBody);
			dimension27.Value = 100.0;
			parameters15 = part.Parameters;
			Parameters parameters29 = parameters15;
			iFormulaBody = "";
			iMagnitude = "ANGLE";
			dimension = parameters29.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			Dimension dimension28 = dimension;
			iFormulaBody = "tc";
			dimension28.Rename(ref iFormulaBody);
			dimension.Value = -0.758;
			Parameters parameters30 = part.Parameters;
			iFormulaBody = "";
			RealParam realParam = parameters30.CreateReal(ref iFormulaBody, 0.0);
			RealParam realParam2 = realParam;
			iFormulaBody = "ratio";
			realParam2.Rename(ref iFormulaBody);
			relations6 = part.Relations;
			Relations relations14 = relations6;
			iFormulaBody = "Formula.10";
			iMagnitude = "";
			RealParam iOutputParameter11 = realParam;
			docType = "1-`Length of teeth` /`both-cone-Length` /cos(delta ) ";
			formula6 = CatiaCompat.CreateFormula(relations14, ref iFormulaBody, ref iMagnitude, iOutputParameter11, ref docType);
			Formula formula14 = formula6;
			iFormulaBody = "Formula.10";
			formula14.Rename(ref iFormulaBody);
			parameters = part.Parameters;
			Parameters parameters31 = parameters;
			iFormulaBody = "";
			iMagnitude = "LENGTH";
			dimension7 = parameters31.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			Dimension dimension29 = dimension7;
			iFormulaBody = "Helix Height";
			dimension29.Rename(ref iFormulaBody);
			relations = part.Relations;
			Relations relations15 = relations;
			iFormulaBody = "Formula.34";
			iMagnitude = "";
			Dimension iOutputParameter12 = dimension7;
			docType = "`Length of teeth` *sin(beta )";
			formula = CatiaCompat.CreateFormula(relations15, ref iFormulaBody, ref iMagnitude, iOutputParameter12, ref docType);
			Formula formula15 = formula;
			iFormulaBody = "Formula.34";
			formula15.Rename(ref iFormulaBody);
			parameters = part.Parameters;
			Parameters parameters32 = parameters;
			iFormulaBody = "";
			iMagnitude = "LENGTH";
			dimension7 = parameters32.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			Dimension dimension30 = dimension7;
			iFormulaBody = "Helix Pitch";
			dimension30.Rename(ref iFormulaBody);
			relations = part.Relations;
			Relations relations16 = relations;
			iFormulaBody = "Formula.45";
			iMagnitude = "";
			Dimension iOutputParameter13 = dimension7;
			docType = "(`radius-pitch-circle` +`radius-pitch-circle` *ratio )*PI *cos(delta )/tan(`Helix angle` )  ";
			formula = CatiaCompat.CreateFormula(relations16, ref iFormulaBody, ref iMagnitude, iOutputParameter13, ref docType);
			Formula formula16 = formula;
			iFormulaBody = "Formula.45";
			formula16.Rename(ref iFormulaBody);
			Factory hybridShapeFactory = part.HybridShapeFactory;
			HybridShapePointCoord hybridShapePointCoord = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 0.0, 0.0, 0.0 }, null, null, null);
			Bodies bodies = part.Bodies;
			Bodies bodies2 = bodies;
			object iIndex = "PartBody";
			Body body = CatiaCompat.GetBody(bodies2, ref iIndex);
			body.InsertHybridShape(hybridShapePointCoord);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord, "Point");
			part.InWorkObject = hybridShapePointCoord;
			HybridShapePointCoord hybridShapePointCoord2 = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 0.0, 0.0, 0.0 }, null, null, null);
			Reference ptRef = part.CreateReferenceFromObject(hybridShapePointCoord);
			hybridShapePointCoord2.PtRef = ptRef;
			body.InsertHybridShape(hybridShapePointCoord2);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord2, "Point");
			part.InWorkObject = hybridShapePointCoord2;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters33 = parameters;
			iIndex = "PartBody\\Point.2\\Z";
			dimension7 = (Dimension)CatiaCompat.GetParameter(parameters33, ref iIndex);
			Relations relations17 = relations;
			iFormulaBody = "Formula.11";
			iMagnitude = "";
			Dimension iOutputParameter14 = dimension7;
			docType = "-`radius-pitch-circle` *tan(delta ) ";
			formula = CatiaCompat.CreateFormula(relations17, ref iFormulaBody, ref iMagnitude, iOutputParameter14, ref docType);
			Formula formula17 = formula;
			iFormulaBody = "Formula.11";
			formula17.Rename(ref iFormulaBody);
			HybridShapePointCoord hybridShapePointCoord3 = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 0.0, 0.0, 0.0 }, null, null, null);
			Reference ptRef2 = part.CreateReferenceFromObject(hybridShapePointCoord2);
			hybridShapePointCoord3.PtRef = ptRef2;
			body.InsertHybridShape(hybridShapePointCoord3);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord3, "Point");
			part.InWorkObject = hybridShapePointCoord3;
			relations4 = part.Relations;
			parameters3 = part.Parameters;
			Parameters parameters34 = parameters3;
			iIndex = "PartBody\\Point.3\\Z";
			dimension9 = (Dimension)CatiaCompat.GetParameter(parameters34, ref iIndex);
			Relations relations18 = relations4;
			iFormulaBody = "Formula.12";
			iMagnitude = "";
			Dimension iOutputParameter15 = dimension9;
			docType = "`both-cone-Length` ";
			formula4 = CatiaCompat.CreateFormula(relations18, ref iFormulaBody, ref iMagnitude, iOutputParameter15, ref docType);
			Formula formula18 = formula4;
			iFormulaBody = "Formula.12";
			formula18.Rename(ref iFormulaBody);
			hybridShapeFactory = part.HybridShapeFactory;
			bodies = part.Bodies;
			Bodies bodies3 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies3, ref iIndex);
			HybridShapes hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes2 = hybridShapes;
			iIndex = "Point.1";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes2, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapePointCoord);
			OriginElements originElements = part.OriginElements;
			HybridShapePlaneExplicit iObject = (HybridShapePlaneExplicit)originElements.PlaneXY;
			ptRef2 = part.CreateReferenceFromObject(iObject);
			Factory instance = hybridShapeFactory;
			object[] array = new object[4] { ptRef, ptRef2, false, 20.0 };
			object[] arguments = array;
			bool[] array2 = new bool[4] { true, true, false, false };
			object obj = NewLateBinding.LateGet(instance, null, "AddNewCircleCtrRad", arguments, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(Reference));
			}
			HybridShapeCircleCtrRad hybridShapeCircleCtrRad = (HybridShapeCircleCtrRad)obj;
			CatiaCompat.SetLimitation(hybridShapeCircleCtrRad, 1);
			body.InsertHybridShape(hybridShapeCircleCtrRad);
			CatiaCompat.NormalizeFeature(hybridShapeCircleCtrRad, "Circle");
			part.InWorkObject = hybridShapeCircleCtrRad;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters35 = parameters;
			iIndex = "PartBody\\Circle.1\\Radius";
			dimension7 = (Dimension)CatiaCompat.GetParameter(parameters35, ref iIndex);
			Relations relations19 = relations;
			iFormulaBody = "Formula.13";
			iMagnitude = "";
			Dimension iOutputParameter16 = dimension7;
			docType = "`radius-pitch-circle` ";
			formula = CatiaCompat.CreateFormula(relations19, ref iFormulaBody, ref iMagnitude, iOutputParameter16, ref docType);
			Formula formula19 = formula;
			iFormulaBody = "Formula.13";
			formula19.Rename(ref iFormulaBody);
			hybridShapeFactory = part.HybridShapeFactory;
			hybridShapePointCoord = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 0.0, 0.0, 0.0 }, null, null, null);
			bodies = part.Bodies;
			Bodies bodies4 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies4, ref iIndex);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes3 = hybridShapes;
			iIndex = "Point.1";
			hybridShapePointCoord2 = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes3, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapePointCoord2);
			hybridShapePointCoord.PtRef = ptRef;
			body.InsertHybridShape(hybridShapePointCoord);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord, "Point");
			part.InWorkObject = hybridShapePointCoord;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters36 = parameters;
			iIndex = "PartBody\\Point.4\\X";
			dimension7 = (Dimension)CatiaCompat.GetParameter(parameters36, ref iIndex);
			Relations relations20 = relations;
			iFormulaBody = "Formula.14";
			iMagnitude = "";
			Dimension iOutputParameter17 = dimension7;
			docType = "`radius-pitch-circle` ";
			formula = CatiaCompat.CreateFormula(relations20, ref iFormulaBody, ref iMagnitude, iOutputParameter17, ref docType);
			Formula formula20 = formula;
			iFormulaBody = "Formula.14";
			formula20.Rename(ref iFormulaBody);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes4 = hybridShapes;
			iIndex = "Point.4";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes4, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapePointCoord);
			HybridShapes hybridShapes5 = hybridShapes;
			iIndex = "Point.2";
			hybridShapePointCoord2 = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes5, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(hybridShapePointCoord2);
			Factory instance2 = hybridShapeFactory;
			object[] array3 = new object[2] { ptRef, ptRef2 };
			object[] arguments2 = array3;
			array2 = new bool[2] { true, true };
			object obj2 = NewLateBinding.LateGet(instance2, null, "AddNewLinePtPt", arguments2, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeLinePtPt hybridShapeLinePtPt = (HybridShapeLinePtPt)obj2;
			body.InsertHybridShape(hybridShapeLinePtPt);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt, "Line");
			part.InWorkObject = hybridShapeLinePtPt;
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes6 = hybridShapes;
			iIndex = "Point.4";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes6, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapePointCoord);
			HybridShapes hybridShapes7 = hybridShapes;
			iIndex = "Point.3";
			hybridShapePointCoord2 = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes7, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(hybridShapePointCoord2);
			Factory instance3 = hybridShapeFactory;
			array3 = new object[2] { ptRef, ptRef2 };
			object[] arguments3 = array3;
			array2 = new bool[2] { true, true };
			object obj3 = NewLateBinding.LateGet(instance3, null, "AddNewLinePtPt", arguments3, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeLinePtPt = (HybridShapeLinePtPt)obj3;
			body.InsertHybridShape(hybridShapeLinePtPt);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt, "Line");
			part.InWorkObject = hybridShapeLinePtPt;
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes8 = hybridShapes;
			iIndex = "Point.1";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes8, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapePointCoord);
			HybridShapes hybridShapes9 = hybridShapes;
			iIndex = "Point.4";
			hybridShapePointCoord2 = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes9, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(hybridShapePointCoord2);
			originElements = part.OriginElements;
			iObject = (HybridShapePlaneExplicit)originElements.PlaneXY;
			Reference reference = part.CreateReferenceFromObject(iObject);
			Factory instance4 = hybridShapeFactory;
			array3 = new object[6] { ptRef, ptRef2, reference, false, -30.0, 30.0 };
			object[] arguments4 = array3;
			array2 = new bool[6] { true, true, true, false, false, false };
			object obj4 = NewLateBinding.LateGet(instance4, null, "AddNewCircleCtrPtWithAngles", arguments4, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			if (array2[2])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
			}
			HybridShapeCircleCtrPt hybridShapeCircleCtrPt = (HybridShapeCircleCtrPt)obj4;
			CatiaCompat.SetLimitation(hybridShapeCircleCtrPt, 0);
			body.InsertHybridShape(hybridShapeCircleCtrPt);
			CatiaCompat.NormalizeFeature(hybridShapeCircleCtrPt, "Circle");
			part.InWorkObject = hybridShapeCircleCtrPt;
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes10 = hybridShapes;
			iIndex = "Line.2";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes10, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			HybridShapes hybridShapes11 = hybridShapes;
			iIndex = "Point.2";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes11, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(hybridShapePointCoord);
			Factory instance5 = hybridShapeFactory;
			array3 = new object[2] { ptRef, ptRef2 };
			object[] arguments5 = array3;
			array2 = new bool[2] { true, true };
			object obj5 = NewLateBinding.LateGet(instance5, null, "AddNewPlaneNormal", arguments5, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapePlaneNormal hybridShapePlaneNormal = (HybridShapePlaneNormal)obj5;
			body.InsertHybridShape(hybridShapePlaneNormal);
			CatiaCompat.NormalizeFeature(hybridShapePlaneNormal, "Plane");
			part.InWorkObject = hybridShapePlaneNormal;
			relations = part.Relations;
			Relations relations21 = relations;
			iFormulaBody = "x";
			iMagnitude = "/*Law created by ehsan 8/22/2015*/";
			docType = "";
			Law law = relations21.CreateLaw(ref iFormulaBody, ref iMagnitude, ref docType);
			Law law2 = law;
			iFormulaBody = "t";
			iMagnitude = "Real";
			law2.AddFormalParameter(ref iFormulaBody, ref iMagnitude);
			Law law3 = law;
			iFormulaBody = "x";
			iMagnitude = "LENGTH";
			law3.AddFormalParameter(ref iFormulaBody, ref iMagnitude);
			Law law4 = law;
			iFormulaBody = "/*Law created by ehsan 8/22/2015*/\r\nx=`radius-base-circle` *(sin(t*PI*1rad))-`radius-base-circle` *t*PI*cos(t*PI*1rad)";
			law4.Modify(ref iFormulaBody);
			Law law5 = law;
			iFormulaBody = "xd";
			law5.Rename(ref iFormulaBody);
			Relations relations22 = relations;
			iFormulaBody = "y";
			iMagnitude = "/*Law created by ehsan 8/22/2015*/";
			docType = "";
			law = relations22.CreateLaw(ref iFormulaBody, ref iMagnitude, ref docType);
			Law law6 = law;
			iFormulaBody = "y";
			iMagnitude = "LENGTH";
			law6.AddFormalParameter(ref iFormulaBody, ref iMagnitude);
			Law law7 = law;
			iFormulaBody = "t";
			iMagnitude = "Real";
			law7.AddFormalParameter(ref iFormulaBody, ref iMagnitude);
			Law law8 = law;
			iFormulaBody = "/*Law created by ehsan 8/22/2015*/\r\ny=`radius-base-circle` *(cos(t*PI*1rad))+`radius-base-circle` *t*PI*sin(t*PI*1rad)";
			law8.Modify(ref iFormulaBody);
			Law law9 = law;
			iFormulaBody = "yd";
			law9.Rename(ref iFormulaBody);
			HybridShapes hybridShapes12 = hybridShapes;
			iIndex = "Plane.1";
			hybridShapePlaneNormal = (HybridShapePlaneNormal)CatiaCompat.GetHybridShape(hybridShapes12, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapePlaneNormal);
			HybridShapes hybridShapes13 = hybridShapes;
			iIndex = "Point.2";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes13, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(hybridShapePointCoord);
			Factory instance6 = hybridShapeFactory;
			array3 = new object[4] { ptRef, ptRef2, 0.0, 0.0 };
			object[] arguments6 = array3;
			array2 = new bool[4] { true, true, false, false };
			object obj6 = NewLateBinding.LateGet(instance6, null, "AddNewPointOnPlaneWithReference", arguments6, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapePointOnPlane hybridShapePointOnPlane = (HybridShapePointOnPlane)obj6;
			body.InsertHybridShape(hybridShapePointOnPlane);
			CatiaCompat.NormalizeFeature(hybridShapePointOnPlane, "Point");
			part.InWorkObject = hybridShapePointOnPlane;
			part = (Part)NewLateBinding.LateGet(document, null, "Part", new object[0], null, null, null);
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters37 = parameters;
			iIndex = "PartBody\\Point.5\\H";
			dimension7 = (Dimension)CatiaCompat.GetParameter(parameters37, ref iIndex);
			Relations relations23 = relations;
			iFormulaBody = "Formula.16";
			iMagnitude = "";
			Dimension iOutputParameter18 = dimension7;
			docType = "-Relations\\xd .Evaluate(0)";
			formula = CatiaCompat.CreateFormula(relations23, ref iFormulaBody, ref iMagnitude, iOutputParameter18, ref docType);
			Formula formula21 = formula;
			iFormulaBody = "Formula.16";
			formula21.Rename(ref iFormulaBody);
			relations4 = part.Relations;
			parameters3 = part.Parameters;
			Parameters parameters38 = parameters3;
			iIndex = "PartBody\\Point.5\\V";
			dimension9 = (Dimension)CatiaCompat.GetParameter(parameters38, ref iIndex);
			Relations relations24 = relations4;
			iFormulaBody = "Formula.17";
			iMagnitude = "";
			Dimension iOutputParameter19 = dimension9;
			docType = "Relations\\yd .Evaluate(0)";
			formula4 = CatiaCompat.CreateFormula(relations24, ref iFormulaBody, ref iMagnitude, iOutputParameter19, ref docType);
			Formula formula22 = formula4;
			iFormulaBody = "Formula.17";
			formula22.Rename(ref iFormulaBody);
			HybridShapes hybridShapes14 = hybridShapes;
			iIndex = "Plane.1";
			hybridShapePlaneNormal = (HybridShapePlaneNormal)CatiaCompat.GetHybridShape(hybridShapes14, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapePlaneNormal);
			HybridShapes hybridShapes15 = hybridShapes;
			iIndex = "Point.2";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes15, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(hybridShapePointCoord);
			Factory instance7 = hybridShapeFactory;
			array3 = new object[4] { ptRef, ptRef2, 0.0, 0.0 };
			object[] arguments7 = array3;
			array2 = new bool[4] { true, true, false, false };
			object obj7 = NewLateBinding.LateGet(instance7, null, "AddNewPointOnPlaneWithReference", arguments7, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapePointOnPlane = (HybridShapePointOnPlane)obj7;
			body.InsertHybridShape(hybridShapePointOnPlane);
			CatiaCompat.NormalizeFeature(hybridShapePointOnPlane, "Point");
			part.InWorkObject = hybridShapePointOnPlane;
			part = (Part)NewLateBinding.LateGet(document, null, "Part", new object[0], null, null, null);
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters39 = parameters;
			iIndex = "PartBody\\Point.6\\H";
			dimension7 = (Dimension)CatiaCompat.GetParameter(parameters39, ref iIndex);
			Relations relations25 = relations;
			iFormulaBody = "Formula.16";
			iMagnitude = "";
			Dimension iOutputParameter20 = dimension7;
			docType = "-Relations\\xd .Evaluate(0.1)";
			formula = CatiaCompat.CreateFormula(relations25, ref iFormulaBody, ref iMagnitude, iOutputParameter20, ref docType);
			Formula formula23 = formula;
			iFormulaBody = "Formula.16";
			formula23.Rename(ref iFormulaBody);
			relations4 = part.Relations;
			parameters3 = part.Parameters;
			Parameters parameters40 = parameters3;
			iIndex = "PartBody\\Point.6\\V";
			dimension9 = (Dimension)CatiaCompat.GetParameter(parameters40, ref iIndex);
			Relations relations26 = relations4;
			iFormulaBody = "Formula.17";
			iMagnitude = "";
			Dimension iOutputParameter21 = dimension9;
			docType = "Relations\\yd .Evaluate(0.1)";
			formula4 = CatiaCompat.CreateFormula(relations26, ref iFormulaBody, ref iMagnitude, iOutputParameter21, ref docType);
			Formula formula24 = formula4;
			iFormulaBody = "Formula.17";
			formula24.Rename(ref iFormulaBody);
			HybridShapes hybridShapes16 = hybridShapes;
			iIndex = "Plane.1";
			hybridShapePlaneNormal = (HybridShapePlaneNormal)CatiaCompat.GetHybridShape(hybridShapes16, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapePlaneNormal);
			HybridShapes hybridShapes17 = hybridShapes;
			iIndex = "Point.2";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes17, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(hybridShapePointCoord);
			Factory instance8 = hybridShapeFactory;
			array3 = new object[4] { ptRef, ptRef2, 0.0, 0.0 };
			object[] arguments8 = array3;
			array2 = new bool[4] { true, true, false, false };
			object obj8 = NewLateBinding.LateGet(instance8, null, "AddNewPointOnPlaneWithReference", arguments8, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapePointOnPlane = (HybridShapePointOnPlane)obj8;
			body.InsertHybridShape(hybridShapePointOnPlane);
			CatiaCompat.NormalizeFeature(hybridShapePointOnPlane, "Point");
			part.InWorkObject = hybridShapePointOnPlane;
			part = (Part)NewLateBinding.LateGet(document, null, "Part", new object[0], null, null, null);
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters41 = parameters;
			iIndex = "PartBody\\Point.7\\H";
			dimension7 = (Dimension)CatiaCompat.GetParameter(parameters41, ref iIndex);
			Relations relations27 = relations;
			iFormulaBody = "Formula.16";
			iMagnitude = "";
			Dimension iOutputParameter22 = dimension7;
			docType = "-Relations\\xd .Evaluate(0.2)";
			formula = CatiaCompat.CreateFormula(relations27, ref iFormulaBody, ref iMagnitude, iOutputParameter22, ref docType);
			Formula formula25 = formula;
			iFormulaBody = "Formula.16";
			formula25.Rename(ref iFormulaBody);
			relations4 = part.Relations;
			parameters3 = part.Parameters;
			Parameters parameters42 = parameters3;
			iIndex = "PartBody\\Point.7\\V";
			dimension9 = (Dimension)CatiaCompat.GetParameter(parameters42, ref iIndex);
			Relations relations28 = relations4;
			iFormulaBody = "Formula.17";
			iMagnitude = "";
			Dimension iOutputParameter23 = dimension9;
			docType = "Relations\\yd .Evaluate(0.2)";
			formula4 = CatiaCompat.CreateFormula(relations28, ref iFormulaBody, ref iMagnitude, iOutputParameter23, ref docType);
			Formula formula26 = formula4;
			iFormulaBody = "Formula.17";
			formula26.Rename(ref iFormulaBody);
			HybridShapes hybridShapes18 = hybridShapes;
			iIndex = "Plane.1";
			hybridShapePlaneNormal = (HybridShapePlaneNormal)CatiaCompat.GetHybridShape(hybridShapes18, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapePlaneNormal);
			HybridShapes hybridShapes19 = hybridShapes;
			iIndex = "Point.2";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes19, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(hybridShapePointCoord);
			Factory instance9 = hybridShapeFactory;
			array3 = new object[4] { ptRef, ptRef2, 0.0, 0.0 };
			object[] arguments9 = array3;
			array2 = new bool[4] { true, true, false, false };
			object obj9 = NewLateBinding.LateGet(instance9, null, "AddNewPointOnPlaneWithReference", arguments9, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapePointOnPlane = (HybridShapePointOnPlane)obj9;
			body.InsertHybridShape(hybridShapePointOnPlane);
			CatiaCompat.NormalizeFeature(hybridShapePointOnPlane, "Point");
			part.InWorkObject = hybridShapePointOnPlane;
			part = (Part)NewLateBinding.LateGet(document, null, "Part", new object[0], null, null, null);
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters43 = parameters;
			iIndex = "PartBody\\Point.8\\H";
			dimension7 = (Dimension)CatiaCompat.GetParameter(parameters43, ref iIndex);
			Relations relations29 = relations;
			iFormulaBody = "Formula.16";
			iMagnitude = "";
			Dimension iOutputParameter24 = dimension7;
			docType = "-Relations\\xd .Evaluate(0.3)";
			formula = CatiaCompat.CreateFormula(relations29, ref iFormulaBody, ref iMagnitude, iOutputParameter24, ref docType);
			Formula formula27 = formula;
			iFormulaBody = "Formula.16";
			formula27.Rename(ref iFormulaBody);
			relations4 = part.Relations;
			parameters3 = part.Parameters;
			Parameters parameters44 = parameters3;
			iIndex = "PartBody\\Point.8\\V";
			dimension9 = (Dimension)CatiaCompat.GetParameter(parameters44, ref iIndex);
			Relations relations30 = relations4;
			iFormulaBody = "Formula.17";
			iMagnitude = "";
			Dimension iOutputParameter25 = dimension9;
			docType = "Relations\\yd .Evaluate(0.3)";
			formula4 = CatiaCompat.CreateFormula(relations30, ref iFormulaBody, ref iMagnitude, iOutputParameter25, ref docType);
			Formula formula28 = formula4;
			iFormulaBody = "Formula.17";
			formula28.Rename(ref iFormulaBody);
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapeSpline hybridShapeSpline = (HybridShapeSpline)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewSpline", new object[0], null, null, null);
			hybridShapeSpline.SetSplineType(0);
			hybridShapeSpline.SetClosing(0);
			bodies = part.Bodies;
			Bodies bodies5 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies5, ref iIndex);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes20 = hybridShapes;
			iIndex = "Point.5";
			hybridShapePointOnPlane = (HybridShapePointOnPlane)CatiaCompat.GetHybridShape(hybridShapes20, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapePointOnPlane);
			hybridShapeSpline.AddPointWithConstraintExplicit(ptRef, null, -1.0, 1, null, 0.0);
			HybridShapes hybridShapes21 = hybridShapes;
			iIndex = "Point.6";
			HybridShapePointOnPlane iObject2 = (HybridShapePointOnPlane)CatiaCompat.GetHybridShape(hybridShapes21, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(iObject2);
			hybridShapeSpline.AddPointWithConstraintExplicit(ptRef2, null, -1.0, 1, null, 0.0);
			HybridShapes hybridShapes22 = hybridShapes;
			iIndex = "Point.7";
			HybridShapePointOnPlane iObject3 = (HybridShapePointOnPlane)CatiaCompat.GetHybridShape(hybridShapes22, ref iIndex);
			reference = part.CreateReferenceFromObject(iObject3);
			hybridShapeSpline.AddPointWithConstraintExplicit(reference, null, -1.0, 1, null, 0.0);
			HybridShapes hybridShapes23 = hybridShapes;
			iIndex = "Point.8";
			HybridShapePointOnPlane iObject4 = (HybridShapePointOnPlane)CatiaCompat.GetHybridShape(hybridShapes23, ref iIndex);
			Reference ipIAPoint = part.CreateReferenceFromObject(iObject4);
			hybridShapeSpline.AddPointWithConstraintExplicit(ipIAPoint, null, -1.0, 1, null, 0.0);
			body.InsertHybridShape(hybridShapeSpline);
			CatiaCompat.NormalizeFeature(hybridShapeSpline, "Spline");
			part.InWorkObject = hybridShapeSpline;
			HybridShapes hybridShapes24 = hybridShapes;
			iIndex = "Point.5";
			hybridShapePointOnPlane = (HybridShapePointOnPlane)CatiaCompat.GetHybridShape(hybridShapes24, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapePointOnPlane);
			HybridShapes hybridShapes25 = hybridShapes;
			iIndex = "Spline.1";
			hybridShapeSpline = (HybridShapeSpline)CatiaCompat.GetHybridShape(hybridShapes25, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(hybridShapeSpline);
			Factory instance10 = hybridShapeFactory;
			array3 = new object[3] { ptRef, ptRef2, 25.0 };
			object[] arguments10 = array3;
			array2 = new bool[3] { true, true, false };
			object obj10 = NewLateBinding.LateGet(instance10, null, "AddNewExtrapolLength", arguments10, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeExtrapol hybridShapeExtrapol = (HybridShapeExtrapol)obj10;
			CatiaCompat.SafeLateSet(hybridShapeExtrapol, "ContinuityType", 0);
			CatiaCompat.SafeLateSet(hybridShapeExtrapol, "BorderType", 1);
			CatiaCompat.SafeLateSet(hybridShapeExtrapol, "LimitType", 0);
			CatiaCompat.SetExtrapolAssemble(hybridShapeExtrapol, true);
			CatiaCompat.SafeLateSet(hybridShapeExtrapol, "PropagationMode", 0);
			CatiaCompat.SafeLateSet(hybridShapeExtrapol, "ExtendEdgesMode", false);
			CatiaCompat.SafeLateSet(hybridShapeExtrapol, "ConstantLengthMode", false);
			body.InsertHybridShape(hybridShapeExtrapol);
			CatiaCompat.NormalizeFeature(hybridShapeExtrapol, "Extrapol");
			part.InWorkObject = hybridShapeExtrapol;
			hybridShapeFactory = part.HybridShapeFactory;
			bodies = part.Bodies;
			Bodies bodies6 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies6, ref iIndex);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes26 = hybridShapes;
			iIndex = "Point.2";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes26, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapePointCoord);
			HybridShapes hybridShapes27 = hybridShapes;
			iIndex = "Line.2";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes27, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			Factory instance11 = hybridShapeFactory;
			array3 = new object[2] { ptRef, ptRef2 };
			object[] arguments11 = array3;
			array2 = new bool[2] { true, true };
			object obj11 = NewLateBinding.LateGet(instance11, null, "AddNewSymmetry", arguments11, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeSymmetry hybridShapeSymmetry = (HybridShapeSymmetry)obj11;
			hybridShapeSymmetry.VolumeResult = false;
			body.InsertHybridShape(hybridShapeSymmetry);
			CatiaCompat.NormalizeFeature(hybridShapeSymmetry, "Symmetry");
			part.InWorkObject = hybridShapeSymmetry;
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes28 = hybridShapes;
			iIndex = "Point.2";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes28, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapePointCoord);
			HybridShapes hybridShapes29 = hybridShapes;
			iIndex = "Symmetry.1";
			hybridShapeSymmetry = (HybridShapeSymmetry)CatiaCompat.GetHybridShape(hybridShapes29, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(hybridShapeSymmetry);
			Factory instance12 = hybridShapeFactory;
			array3 = new object[2] { ptRef, ptRef2 };
			object[] arguments12 = array3;
			array2 = new bool[2] { true, true };
			object obj12 = NewLateBinding.LateGet(instance12, null, "AddNewLinePtPt", arguments12, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeLinePtPt = (HybridShapeLinePtPt)obj12;
			body.InsertHybridShape(hybridShapeLinePtPt);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt, "Line");
			part.InWorkObject = hybridShapeLinePtPt;
			reference = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			Factory instance13 = hybridShapeFactory;
			array3 = new object[3] { reference, 0.25, false };
			object[] arguments13 = array3;
			array2 = new bool[3] { true, false, false };
			object obj13 = NewLateBinding.LateGet(instance13, null, "AddNewPointOnCurveFromPercent", arguments13, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			HybridShapePointOnCurve hybridShapePointOnCurve = (HybridShapePointOnCurve)obj13;
			body.InsertHybridShape(hybridShapePointOnCurve);
			CatiaCompat.NormalizeFeature(hybridShapePointOnCurve, "Point");
			part.InWorkObject = hybridShapePointOnCurve;
			Bodies bodies7 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies7, ref iIndex);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes30 = hybridShapes;
			iIndex = "Point.9";
			hybridShapePointOnCurve = (HybridShapePointOnCurve)CatiaCompat.GetHybridShape(hybridShapes30, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapePointOnCurve);
			HybridShapes hybridShapes31 = hybridShapes;
			iIndex = "Symmetry.1";
			hybridShapeSymmetry = (HybridShapeSymmetry)CatiaCompat.GetHybridShape(hybridShapes31, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(hybridShapeSymmetry);
			Factory instance14 = hybridShapeFactory;
			array3 = new object[2] { ptRef, ptRef2 };
			object[] arguments14 = array3;
			array2 = new bool[2] { true, true };
			object obj14 = NewLateBinding.LateGet(instance14, null, "AddNewLinePtPt", arguments14, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeLinePtPt = (HybridShapeLinePtPt)obj14;
			body.InsertHybridShape(hybridShapeLinePtPt);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt, "Line");
			part.InWorkObject = hybridShapeLinePtPt;
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes32 = hybridShapes;
			iIndex = "Point.2";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes32, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapePointCoord);
			HybridShapes hybridShapes33 = hybridShapes;
			iIndex = "Point.3";
			hybridShapePointCoord2 = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes33, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(hybridShapePointCoord2);
			Factory instance15 = hybridShapeFactory;
			array3 = new object[2] { ptRef, ptRef2 };
			object[] arguments15 = array3;
			array2 = new bool[2] { true, true };
			object obj15 = NewLateBinding.LateGet(instance15, null, "AddNewLinePtPt", arguments15, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeLinePtPt = (HybridShapeLinePtPt)obj15;
			body.InsertHybridShape(hybridShapeLinePtPt);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt, "Line");
			part.InWorkObject = hybridShapeLinePtPt;
			HybridShapes hybridShapes34 = hybridShapes;
			iIndex = "Line.4";
			HybridShapeLinePtPt iObject5 = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes34, ref iIndex);
			reference = part.CreateReferenceFromObject(iObject5);
			ipIAPoint = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			Factory instance16 = hybridShapeFactory;
			array3 = new object[4] { reference, 360.0, 0.0, ipIAPoint };
			object[] arguments16 = array3;
			array2 = new bool[4] { true, false, false, true };
			object obj16 = NewLateBinding.LateGet(instance16, null, "AddNewRevol", arguments16, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[3])
			{
				ipIAPoint = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[3]), typeof(Reference));
			}
			HybridShapeRevol hybridShapeRevol = (HybridShapeRevol)obj16;
			body.InsertHybridShape(hybridShapeRevol);
			CatiaCompat.NormalizeFeature(hybridShapeRevol, "Revol");
			part.InWorkObject = hybridShapeRevol;
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes35 = hybridShapes;
			iIndex = "Extrapol.1";
			hybridShapeExtrapol = (HybridShapeExtrapol)CatiaCompat.GetHybridShape(hybridShapes35, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapeExtrapol);
			HybridShapes hybridShapes36 = hybridShapes;
			iIndex = "Revolute.1";
			hybridShapeRevol = (HybridShapeRevol)CatiaCompat.GetHybridShape(hybridShapes36, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(hybridShapeRevol);
			Factory instance17 = hybridShapeFactory;
			array3 = new object[2] { ptRef, ptRef2 };
			object[] arguments17 = array3;
			array2 = new bool[2] { true, true };
			object obj17 = NewLateBinding.LateGet(instance17, null, "AddNewProject", arguments17, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeProject hybridShapeProject = (HybridShapeProject)obj17;
			hybridShapeProject.SolutionType = 0;
			hybridShapeProject.Normal = true;
			hybridShapeProject.SmoothingType = 0;
			body.InsertHybridShape(hybridShapeProject);
			CatiaCompat.NormalizeFeature(hybridShapeProject, "Project");
			part.InWorkObject = hybridShapeProject;
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes37 = hybridShapes;
			iIndex = "Circle.2";
			hybridShapeCircleCtrPt = (HybridShapeCircleCtrPt)CatiaCompat.GetHybridShape(hybridShapes37, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapeCircleCtrPt);
			HybridShapes hybridShapes38 = hybridShapes;
			iIndex = "Project.1";
			hybridShapeProject = (HybridShapeProject)CatiaCompat.GetHybridShape(hybridShapes38, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(hybridShapeProject);
			Factory instance18 = hybridShapeFactory;
			array3 = new object[2] { ptRef, ptRef2 };
			object[] arguments18 = array3;
			array2 = new bool[2] { true, true };
			object obj18 = NewLateBinding.LateGet(instance18, null, "AddNewIntersection", arguments18, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeIntersection hybridShapeIntersection = (HybridShapeIntersection)obj18;
			hybridShapeIntersection.PointType = 0;
			body.InsertHybridShape(hybridShapeIntersection);
			CatiaCompat.NormalizeFeature(hybridShapeIntersection, "Intersect");
			part.InWorkObject = hybridShapeIntersection;
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes39 = hybridShapes;
			iIndex = "Line.5";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes39, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			HybridShapes hybridShapes40 = hybridShapes;
			iIndex = "Intersect.1";
			hybridShapeIntersection = (HybridShapeIntersection)CatiaCompat.GetHybridShape(hybridShapes40, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(hybridShapeIntersection);
			Factory instance19 = hybridShapeFactory;
			array3 = new object[2] { ptRef, ptRef2 };
			object[] arguments19 = array3;
			array2 = new bool[2] { true, true };
			object obj19 = NewLateBinding.LateGet(instance19, null, "AddNewPlane1Line1Pt", arguments19, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapePlane1Line1Pt hybridShapePlane1Line1Pt = (HybridShapePlane1Line1Pt)obj19;
			body.InsertHybridShape(hybridShapePlane1Line1Pt);
			CatiaCompat.NormalizeFeature(hybridShapePlane1Line1Pt, "Plane");
			part.InWorkObject = hybridShapePlane1Line1Pt;
			hybridShapeFactory = part.HybridShapeFactory;
			bodies = part.Bodies;
			Bodies bodies8 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies8, ref iIndex);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes41 = hybridShapes;
			iIndex = "Point.1";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes41, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapePointCoord);
			HybridShapes hybridShapes42 = hybridShapes;
			iIndex = "Intersect.1";
			hybridShapeIntersection = (HybridShapeIntersection)CatiaCompat.GetHybridShape(hybridShapes42, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(hybridShapeIntersection);
			originElements = part.OriginElements;
			iObject = (HybridShapePlaneExplicit)originElements.PlaneXY;
			reference = part.CreateReferenceFromObject(iObject);
			Factory instance20 = hybridShapeFactory;
			array3 = new object[6] { ptRef, ptRef2, reference, false, 4.285714, -4.285714 };
			object[] arguments20 = array3;
			array2 = new bool[6] { true, true, true, false, false, false };
			object obj20 = NewLateBinding.LateGet(instance20, null, "AddNewCircleCtrPtWithAngles", arguments20, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			if (array2[2])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
			}
			hybridShapeCircleCtrPt = (HybridShapeCircleCtrPt)obj20;
			CatiaCompat.SetLimitation(hybridShapeCircleCtrPt, 0);
			body.InsertHybridShape(hybridShapeCircleCtrPt);
			CatiaCompat.NormalizeFeature(hybridShapeCircleCtrPt, "Circle");
			part.InWorkObject = hybridShapeCircleCtrPt;
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes43 = hybridShapes;
			iIndex = "Circle.3";
			hybridShapeCircleCtrPt = (HybridShapeCircleCtrPt)CatiaCompat.GetHybridShape(hybridShapes43, ref iIndex);
			dimension = CatiaCompat.GetStartAngle(hybridShapeCircleCtrPt);
			Relations relations31 = relations;
			iFormulaBody = "Formula.34";
			iMagnitude = "";
			Dimension iOutputParameter26 = dimension;
			docType = "90deg/`Z1(wheel)` ";
			formula = CatiaCompat.CreateFormula(relations31, ref iFormulaBody, ref iMagnitude, iOutputParameter26, ref docType);
			Formula formula29 = formula;
			iFormulaBody = "Formula.34";
			formula29.Rename(ref iFormulaBody);
			relations4 = part.Relations;
			dimension4 = CatiaCompat.GetEndAngle(hybridShapeCircleCtrPt);
			Relations relations32 = relations4;
			iFormulaBody = "Formula.35";
			iMagnitude = "";
			Dimension iOutputParameter27 = dimension4;
			docType = "-90deg/`Z1(wheel)` ";
			formula4 = CatiaCompat.CreateFormula(relations32, ref iFormulaBody, ref iMagnitude, iOutputParameter27, ref docType);
			Formula formula30 = formula4;
			iFormulaBody = "Formula.35";
			formula30.Rename(ref iFormulaBody);
			HybridShapes hybridShapes44 = hybridShapes;
			iIndex = "Circle.3";
			hybridShapeCircleCtrPt = (HybridShapeCircleCtrPt)CatiaCompat.GetHybridShape(hybridShapes44, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapeCircleCtrPt);
			Part part2 = part;
			iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMCircle.3;2);None:(Limits1:();Limits2:();-1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			ptRef2 = part2.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeCircleCtrPt);
			Factory instance21 = hybridShapeFactory;
			array3 = new object[2] { ptRef, ptRef2 };
			object[] arguments21 = array3;
			array2 = new bool[2] { true, true };
			object obj21 = NewLateBinding.LateGet(instance21, null, "AddNewPlaneNormal", arguments21, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapePlaneNormal = (HybridShapePlaneNormal)obj21;
			body.InsertHybridShape(hybridShapePlaneNormal);
			CatiaCompat.NormalizeFeature(hybridShapePlaneNormal, "Plane");
			part.InWorkObject = hybridShapePlaneNormal;
			Part part3 = part;
			iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMCircle.3;1);None:(Limits1:();Limits2:();+1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			reference = part3.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeCircleCtrPt);
			HybridShapes hybridShapes45 = hybridShapes;
			iIndex = "Point.2";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes45, ref iIndex);
			ipIAPoint = part.CreateReferenceFromObject(hybridShapePointCoord);
			Factory instance22 = hybridShapeFactory;
			array3 = new object[2] { reference, ipIAPoint };
			object[] arguments22 = array3;
			array2 = new bool[2] { true, true };
			object obj22 = NewLateBinding.LateGet(instance22, null, "AddNewLinePtPt", arguments22, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ipIAPoint = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeLinePtPt = (HybridShapeLinePtPt)obj22;
			body.InsertHybridShape(hybridShapeLinePtPt);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt, "Line");
			part.InWorkObject = hybridShapeLinePtPt;
			HybridShapes hybridShapes46 = hybridShapes;
			iIndex = "Line.6";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes46, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			hybridShapeFactory = part.HybridShapeFactory;
			Factory instance23 = hybridShapeFactory;
			array3 = new object[3] { ptRef, 8.129197, false };
			object[] arguments23 = array3;
			array2 = new bool[3] { true, false, false };
			object obj23 = NewLateBinding.LateGet(instance23, null, "AddNewPointOnCurveFromDistance", arguments23, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			hybridShapePointOnCurve = (HybridShapePointOnCurve)obj23;
			hybridShapePointOnCurve.DistanceType = 1;
			body.InsertHybridShape(hybridShapePointOnCurve);
			CatiaCompat.NormalizeFeature(hybridShapePointOnCurve, "Point");
			part.InWorkObject = hybridShapePointOnCurve;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters45 = parameters;
			iIndex = "PartBody\\Point.10\\Length";
			dimension7 = (Dimension)CatiaCompat.GetParameter(parameters45, ref iIndex);
			Relations relations33 = relations;
			iFormulaBody = "Formula.27";
			iMagnitude = "";
			Dimension iOutputParameter28 = dimension7;
			docType = "dedendum ";
			formula = CatiaCompat.CreateFormula(relations33, ref iFormulaBody, ref iMagnitude, iOutputParameter28, ref docType);
			Formula formula31 = formula;
			iFormulaBody = "Formula.27";
			formula31.Rename(ref iFormulaBody);
			HybridShapes hybridShapes47 = hybridShapes;
			iIndex = "Line.6";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes47, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapes hybridShapes48 = hybridShapes;
			iIndex = "Circle.3";
			hybridShapeCircleCtrPt = (HybridShapeCircleCtrPt)CatiaCompat.GetHybridShape(hybridShapes48, ref iIndex);
			Part part4 = part;
			iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMCircle.3;1);None:(Limits1:();Limits2:();+1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			ptRef2 = part4.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeCircleCtrPt);
			Factory instance24 = hybridShapeFactory;
			array3 = new object[4] { ptRef, ptRef2, 5.0, true };
			object[] arguments24 = array3;
			array2 = new bool[4] { true, true, false, false };
			object obj24 = NewLateBinding.LateGet(instance24, null, "AddNewPointOnCurveWithReferenceFromDistance", arguments24, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapePointOnCurve = (HybridShapePointOnCurve)obj24;
			hybridShapePointOnCurve.DistanceType = 1;
			body.InsertHybridShape(hybridShapePointOnCurve);
			CatiaCompat.NormalizeFeature(hybridShapePointOnCurve, "Point");
			part.InWorkObject = hybridShapePointOnCurve;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters46 = parameters;
			iIndex = "PartBody\\Point.11\\Length";
			dimension7 = (Dimension)CatiaCompat.GetParameter(parameters46, ref iIndex);
			Relations relations34 = relations;
			iFormulaBody = "Formula.28";
			iMagnitude = "";
			Dimension iOutputParameter29 = dimension7;
			docType = "addendum ";
			formula = CatiaCompat.CreateFormula(relations34, ref iFormulaBody, ref iMagnitude, iOutputParameter29, ref docType);
			Formula formula32 = formula;
			iFormulaBody = "Formula.28";
			formula32.Rename(ref iFormulaBody);
			hybridShapeFactory = part.HybridShapeFactory;
			originElements = part.OriginElements;
			iObject = (HybridShapePlaneExplicit)originElements.PlaneXY;
			ptRef = part.CreateReferenceFromObject(iObject);
			bodies = part.Bodies;
			Bodies bodies9 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies9, ref iIndex);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes49 = hybridShapes;
			iIndex = "Point.10";
			hybridShapePointOnCurve = (HybridShapePointOnCurve)CatiaCompat.GetHybridShape(hybridShapes49, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(hybridShapePointOnCurve);
			Factory instance25 = hybridShapeFactory;
			array3 = new object[2] { ptRef, ptRef2 };
			object[] arguments25 = array3;
			array2 = new bool[2] { true, true };
			object obj25 = NewLateBinding.LateGet(instance25, null, "AddNewPlaneOffsetPt", arguments25, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapePlaneOffsetPt hybridShapePlaneOffsetPt = (HybridShapePlaneOffsetPt)obj25;
			body.InsertHybridShape(hybridShapePlaneOffsetPt);
			CatiaCompat.NormalizeFeature(hybridShapePlaneOffsetPt, "Plane");
			part.InWorkObject = hybridShapePlaneOffsetPt;
			reference = part.CreateReferenceFromObject(iObject);
			HybridShapes hybridShapes50 = hybridShapes;
			iIndex = "Point.11";
			HybridShapePointOnCurve iObject6 = (HybridShapePointOnCurve)CatiaCompat.GetHybridShape(hybridShapes50, ref iIndex);
			ipIAPoint = part.CreateReferenceFromObject(iObject6);
			Factory instance26 = hybridShapeFactory;
			array3 = new object[2] { reference, ipIAPoint };
			object[] arguments26 = array3;
			array2 = new bool[2] { true, true };
			object obj26 = NewLateBinding.LateGet(instance26, null, "AddNewPlaneOffsetPt", arguments26, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ipIAPoint = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapePlaneOffsetPt hybridShapePlaneOffsetPt2 = (HybridShapePlaneOffsetPt)obj26;
			body.InsertHybridShape(hybridShapePlaneOffsetPt2);
			CatiaCompat.NormalizeFeature(hybridShapePlaneOffsetPt2, "Plane");
			part.InWorkObject = hybridShapePlaneOffsetPt2;
			hybridShapeFactory = part.HybridShapeFactory;
			bodies = part.Bodies;
			Bodies bodies10 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies10, ref iIndex);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes51 = hybridShapes;
			iIndex = "Plane.4";
			hybridShapePlaneOffsetPt = (HybridShapePlaneOffsetPt)CatiaCompat.GetHybridShape(hybridShapes51, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapePlaneOffsetPt);
			HybridShapes hybridShapes52 = hybridShapes;
			iIndex = "Line.5";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes52, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			Factory instance27 = hybridShapeFactory;
			array3 = new object[2] { ptRef, ptRef2 };
			object[] arguments27 = array3;
			array2 = new bool[2] { true, true };
			object obj27 = NewLateBinding.LateGet(instance27, null, "AddNewIntersection", arguments27, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeIntersection = (HybridShapeIntersection)obj27;
			hybridShapeIntersection.PointType = 0;
			body.InsertHybridShape(hybridShapeIntersection);
			CatiaCompat.NormalizeFeature(hybridShapeIntersection, "Intersect");
			part.InWorkObject = hybridShapeIntersection;
			HybridShapes hybridShapes53 = hybridShapes;
			iIndex = "Plane.5";
			hybridShapePlaneOffsetPt2 = (HybridShapePlaneOffsetPt)CatiaCompat.GetHybridShape(hybridShapes53, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapePlaneOffsetPt2);
			ipIAPoint = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			Factory instance28 = hybridShapeFactory;
			array3 = new object[2] { reference, ipIAPoint };
			object[] arguments28 = array3;
			array2 = new bool[2] { true, true };
			object obj28 = NewLateBinding.LateGet(instance28, null, "AddNewIntersection", arguments28, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ipIAPoint = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeIntersection hybridShapeIntersection2 = (HybridShapeIntersection)obj28;
			hybridShapeIntersection2.PointType = 0;
			body.InsertHybridShape(hybridShapeIntersection2);
			CatiaCompat.NormalizeFeature(hybridShapeIntersection2, "Intersect");
			part.InWorkObject = hybridShapeIntersection2;
			hybridShapeFactory = part.HybridShapeFactory;
			bodies = part.Bodies;
			Bodies bodies11 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies11, ref iIndex);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes54 = hybridShapes;
			iIndex = "Intersect.2";
			hybridShapeIntersection = (HybridShapeIntersection)CatiaCompat.GetHybridShape(hybridShapes54, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapeIntersection);
			HybridShapes hybridShapes55 = hybridShapes;
			iIndex = "Point.10";
			hybridShapePointOnCurve = (HybridShapePointOnCurve)CatiaCompat.GetHybridShape(hybridShapes55, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(hybridShapePointOnCurve);
			HybridShapes hybridShapes56 = hybridShapes;
			iIndex = "Plane.4";
			hybridShapePlaneOffsetPt = (HybridShapePlaneOffsetPt)CatiaCompat.GetHybridShape(hybridShapes56, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapePlaneOffsetPt);
			Factory instance29 = hybridShapeFactory;
			array3 = new object[6] { ptRef, ptRef2, reference, false, 0.0, 30.0 };
			object[] arguments29 = array3;
			array2 = new bool[6] { true, true, true, false, false, false };
			object obj29 = NewLateBinding.LateGet(instance29, null, "AddNewCircleCtrPtWithAngles", arguments29, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			if (array2[2])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
			}
			hybridShapeCircleCtrPt = (HybridShapeCircleCtrPt)obj29;
			CatiaCompat.SetLimitation(hybridShapeCircleCtrPt, 0);
			body.InsertHybridShape(hybridShapeCircleCtrPt);
			CatiaCompat.NormalizeFeature(hybridShapeCircleCtrPt, "Circle");
			part.InWorkObject = hybridShapeCircleCtrPt;
			HybridShapes hybridShapes57 = hybridShapes;
			iIndex = "Intersect.3";
			hybridShapeIntersection2 = (HybridShapeIntersection)CatiaCompat.GetHybridShape(hybridShapes57, ref iIndex);
			ipIAPoint = part.CreateReferenceFromObject(hybridShapeIntersection2);
			HybridShapes hybridShapes58 = hybridShapes;
			iIndex = "Point.11";
			iObject6 = (HybridShapePointOnCurve)CatiaCompat.GetHybridShape(hybridShapes58, ref iIndex);
			Reference reference2 = part.CreateReferenceFromObject(iObject6);
			HybridShapes hybridShapes59 = hybridShapes;
			iIndex = "Plane.5";
			hybridShapePlaneOffsetPt2 = (HybridShapePlaneOffsetPt)CatiaCompat.GetHybridShape(hybridShapes59, ref iIndex);
			Reference reference3 = part.CreateReferenceFromObject(hybridShapePlaneOffsetPt2);
			Factory instance30 = hybridShapeFactory;
			array3 = new object[6] { ipIAPoint, reference2, reference3, false, 0.0, 30.0 };
			object[] arguments30 = array3;
			array2 = new bool[6] { true, true, true, false, false, false };
			object obj30 = NewLateBinding.LateGet(instance30, null, "AddNewCircleCtrPtWithAngles", arguments30, null, null, array2);
			if (array2[0])
			{
				ipIAPoint = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			if (array2[2])
			{
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
			}
			HybridShapeCircleCtrPt hybridShapeCircleCtrPt2 = (HybridShapeCircleCtrPt)obj30;
			CatiaCompat.SetLimitation(hybridShapeCircleCtrPt2, 0);
			body.InsertHybridShape(hybridShapeCircleCtrPt2);
			CatiaCompat.NormalizeFeature(hybridShapeCircleCtrPt2, "Circle");
			part.InWorkObject = hybridShapeCircleCtrPt2;
			hybridShapeFactory = part.HybridShapeFactory;
			bodies = part.Bodies;
			Bodies bodies12 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies12, ref iIndex);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes60 = hybridShapes;
			iIndex = "Circle.4";
			hybridShapeCircleCtrPt = (HybridShapeCircleCtrPt)CatiaCompat.GetHybridShape(hybridShapes60, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapeCircleCtrPt);
			HybridShapes hybridShapes61 = hybridShapes;
			iIndex = "Project.1";
			hybridShapeProject = (HybridShapeProject)CatiaCompat.GetHybridShape(hybridShapes61, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(hybridShapeProject);
			Factory instance31 = hybridShapeFactory;
			array3 = new object[2] { ptRef, ptRef2 };
			object[] arguments31 = array3;
			array2 = new bool[2] { true, true };
			object obj31 = NewLateBinding.LateGet(instance31, null, "AddNewIntersection", arguments31, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeIntersection = (HybridShapeIntersection)obj31;
			hybridShapeIntersection.PointType = 0;
			body.InsertHybridShape(hybridShapeIntersection);
			CatiaCompat.NormalizeFeature(hybridShapeIntersection, "Intersect");
			part.InWorkObject = hybridShapeIntersection;
			HybridShapes hybridShapes62 = hybridShapes;
			iIndex = "Project.1";
			hybridShapeProject = (HybridShapeProject)CatiaCompat.GetHybridShape(hybridShapes62, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapeProject);
			HybridShapes hybridShapes63 = hybridShapes;
			iIndex = "Circle.4";
			hybridShapeCircleCtrPt = (HybridShapeCircleCtrPt)CatiaCompat.GetHybridShape(hybridShapes63, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(hybridShapeCircleCtrPt);
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapeDirection hybridShapeDirection = (HybridShapeDirection)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewDirectionByCoord", new object[3] { 0.0, 0.0, 0.0 }, null, null, null);
			Factory instance32 = hybridShapeFactory;
			array3 = new object[7] { ptRef, ptRef2, hybridShapeDirection, 1.0, -1, -1, true };
			object[] arguments32 = array3;
			array2 = new bool[7] { true, true, true, false, false, false, false };
			object obj32 = NewLateBinding.LateGet(instance32, null, "AddNew3DCorner", arguments32, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			if (array2[2])
			{
				hybridShapeDirection = (HybridShapeDirection)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(HybridShapeDirection));
			}
			HybridShapeCorner hybridShapeCorner = (HybridShapeCorner)obj32;
			hybridShapeCorner.DiscriminationIndex = 1;
			hybridShapeCorner.BeginOfCorner = 1;
			hybridShapeCorner.FirstTangentOrientation = -1;
			hybridShapeCorner.SecondTangentOrientation = -1;
			Factory instance33 = hybridShapeFactory;
			array3 = new object[2] { ptRef, 0 };
			object[] arguments33 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance33, null, "GSMVisibility", arguments33, null, null, array2, true);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			Factory instance34 = hybridShapeFactory;
			array3 = new object[2] { ptRef2, 0 };
			object[] arguments34 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance34, null, "GSMVisibility", arguments34, null, null, array2, true);
			if (array2[0])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			body.InsertHybridShape(hybridShapeCorner);
			CatiaCompat.NormalizeFeature(hybridShapeCorner, "Corner");
			part.InWorkObject = hybridShapeCorner;
			HybridShapes hybridShapes64 = hybridShapes;
			iIndex = "Corner.1";
			hybridShapeCorner = (HybridShapeCorner)CatiaCompat.GetHybridShape(hybridShapes64, ref iIndex);
			dimension7 = hybridShapeCorner.Radius;
			Relations relations35 = relations;
			iFormulaBody = "Formula.27";
			iMagnitude = "";
			Dimension iOutputParameter30 = dimension7;
			docType = "0.157*`m(module)` ";
			formula = CatiaCompat.CreateFormula(relations35, ref iFormulaBody, ref iMagnitude, iOutputParameter30, ref docType);
			Formula formula33 = formula;
			iFormulaBody = "Formula.27";
			formula33.Rename(ref iFormulaBody);
			hybridShapeFactory = part.HybridShapeFactory;
			ptRef = part.CreateReferenceFromObject(hybridShapeCorner);
			HybridShapes hybridShapes65 = hybridShapes;
			iIndex = "Plane.3";
			hybridShapePlaneNormal = (HybridShapePlaneNormal)CatiaCompat.GetHybridShape(hybridShapes65, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(hybridShapePlaneNormal);
			Factory instance35 = hybridShapeFactory;
			array3 = new object[2] { ptRef, ptRef2 };
			object[] arguments35 = array3;
			array2 = new bool[2] { true, true };
			object obj33 = NewLateBinding.LateGet(instance35, null, "AddNewSymmetry", arguments35, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeSymmetry = (HybridShapeSymmetry)obj33;
			hybridShapeSymmetry.VolumeResult = false;
			body.InsertHybridShape(hybridShapeSymmetry);
			CatiaCompat.NormalizeFeature(hybridShapeSymmetry, "Symmetry");
			part.InWorkObject = hybridShapeSymmetry;
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes66 = hybridShapes;
			iIndex = "Corner.1";
			hybridShapeCorner = (HybridShapeCorner)CatiaCompat.GetHybridShape(hybridShapes66, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapeCorner);
			HybridShapes hybridShapes67 = hybridShapes;
			iIndex = "Circle.5";
			hybridShapeCircleCtrPt = (HybridShapeCircleCtrPt)CatiaCompat.GetHybridShape(hybridShapes67, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(hybridShapeCircleCtrPt);
			Factory instance36 = hybridShapeFactory;
			array3 = new object[4] { ptRef, 1, ptRef2, -1 };
			object[] arguments36 = array3;
			array2 = new bool[4] { true, false, true, false };
			object obj34 = NewLateBinding.LateGet(instance36, null, "AddNewHybridTrim", arguments36, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[2])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
			}
			HybridShapeTrim hybridShapeTrim = (HybridShapeTrim)obj34;
			hybridShapeTrim.Mode = 1;
			Factory instance37 = hybridShapeFactory;
			array3 = new object[2] { ptRef, 0 };
			object[] arguments37 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance37, null, "GSMVisibility", arguments37, null, null, array2, true);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			Factory instance38 = hybridShapeFactory;
			array3 = new object[2] { ptRef2, 0 };
			object[] arguments38 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance38, null, "GSMVisibility", arguments38, null, null, array2, true);
			if (array2[0])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			body.InsertHybridShape(hybridShapeTrim);
			CatiaCompat.NormalizeFeature(hybridShapeTrim, "Trim");
			part.InWorkObject = hybridShapeTrim;
			Factory instance39 = hybridShapeFactory;
			array3 = new object[2] { hybridShapeTrim, 1 };
			object[] arguments39 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance39, null, "GSMVisibility", arguments39, null, null, array2, true);
			if (array2[0])
			{
				hybridShapeTrim = (HybridShapeTrim)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(HybridShapeTrim));
			}
			HybridShapes hybridShapes68 = hybridShapes;
			iIndex = "Symmetry.2";
			hybridShapeSymmetry = (HybridShapeSymmetry)CatiaCompat.GetHybridShape(hybridShapes68, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeSymmetry);
			ipIAPoint = part.CreateReferenceFromObject(hybridShapeTrim);
			Factory instance40 = hybridShapeFactory;
			array3 = new object[4] { reference, 1, ipIAPoint, 1 };
			object[] arguments40 = array3;
			array2 = new bool[4] { true, false, true, false };
			object obj35 = NewLateBinding.LateGet(instance40, null, "AddNewHybridTrim", arguments40, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[2])
			{
				ipIAPoint = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
			}
			HybridShapeTrim hybridShapeTrim2 = (HybridShapeTrim)obj35;
			hybridShapeTrim2.Mode = 1;
			Factory instance41 = hybridShapeFactory;
			array3 = new object[2] { reference, 0 };
			object[] arguments41 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance41, null, "GSMVisibility", arguments41, null, null, array2, true);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			Factory instance42 = hybridShapeFactory;
			array3 = new object[2] { ipIAPoint, 0 };
			object[] arguments42 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance42, null, "GSMVisibility", arguments42, null, null, array2, true);
			if (array2[0])
			{
				ipIAPoint = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			body.InsertHybridShape(hybridShapeTrim2);
			CatiaCompat.NormalizeFeature(hybridShapeTrim2, "Trim");
			part.InWorkObject = hybridShapeTrim2;
			Factory instance43 = hybridShapeFactory;
			array3 = new object[2] { hybridShapeTrim2, 1 };
			object[] arguments43 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance43, null, "GSMVisibility", arguments43, null, null, array2, true);
			if (array2[0])
			{
				hybridShapeTrim2 = (HybridShapeTrim)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(HybridShapeTrim));
			}
			Bodies bodies13 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies13, ref iIndex);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes69 = hybridShapes;
			iIndex = "Trim.2";
			hybridShapeTrim = (HybridShapeTrim)CatiaCompat.GetHybridShape(hybridShapes69, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapeTrim);
			HybridShapes hybridShapes70 = hybridShapes;
			iIndex = "Point.3";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes70, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(hybridShapePointCoord);
			Factory instance44 = hybridShapeFactory;
			array3 = new object[3] { ptRef, ptRef2, 1.0 };
			object[] arguments44 = array3;
			array2 = new bool[3] { true, true, false };
			object obj36 = NewLateBinding.LateGet(instance44, null, "AddNewHybridScaling", arguments44, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeScaling hybridShapeScaling = (HybridShapeScaling)obj36;
			hybridShapeScaling.VolumeResult = false;
			body.InsertHybridShape(hybridShapeScaling);
			CatiaCompat.NormalizeFeature(hybridShapeScaling, "Scaling");
			part.InWorkObject = hybridShapeScaling;
			relations = part.Relations;
			realParam = hybridShapeScaling.Ratio;
			Relations relations36 = relations;
			iFormulaBody = "Formula.28";
			iMagnitude = "";
			RealParam iOutputParameter31 = realParam;
			docType = "ratio ";
			formula = CatiaCompat.CreateFormula(relations36, ref iFormulaBody, ref iMagnitude, iOutputParameter31, ref docType);
			Formula formula34 = formula;
			iFormulaBody = "Formula.28";
			formula34.Rename(ref iFormulaBody);
			hybridShapeFactory = part.HybridShapeFactory;
			bodies = part.Bodies;
			Bodies bodies14 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies14, ref iIndex);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes71 = hybridShapes;
			iIndex = "Trim.2";
			hybridShapeTrim = (HybridShapeTrim)CatiaCompat.GetHybridShape(hybridShapes71, ref iIndex);
			Part part5 = part;
			iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMSymmetry.2;(Brp:(GSMCircle.4;1)));None:(Limits1:();Limits2:();+1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			ptRef = part5.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeTrim);
			HybridShapes hybridShapes72 = hybridShapes;
			iIndex = "Scaling.1";
			hybridShapeScaling = (HybridShapeScaling)CatiaCompat.GetHybridShape(hybridShapes72, ref iIndex);
			Part part6 = part;
			iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMScaling.1;(Brp:(GSMSymmetry.2;(Brp:(GSMCircle.4;1)))));None:(Limits1:();Limits2:();+1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			ptRef2 = part6.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeScaling);
			Factory instance45 = hybridShapeFactory;
			array3 = new object[2] { ptRef, ptRef2 };
			object[] arguments45 = array3;
			array2 = new bool[2] { true, true };
			object obj37 = NewLateBinding.LateGet(instance45, null, "AddNewLinePtPt", arguments45, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeLinePtPt = (HybridShapeLinePtPt)obj37;
			body.InsertHybridShape(hybridShapeLinePtPt);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt, "Line");
			part.InWorkObject = hybridShapeLinePtPt;
			HybridShapes hybridShapes73 = hybridShapes;
			iIndex = "Point.10";
			hybridShapePointOnCurve = (HybridShapePointOnCurve)CatiaCompat.GetHybridShape(hybridShapes73, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapePointOnCurve);
			Part part7 = part;
			iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMScaling.1;(Brp:(GSMCircle.4;1)));None:(Limits1:();Limits2:();-1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			ipIAPoint = part7.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeScaling);
			Factory instance46 = hybridShapeFactory;
			array3 = new object[2] { reference, ipIAPoint };
			object[] arguments46 = array3;
			array2 = new bool[2] { true, true };
			object obj38 = NewLateBinding.LateGet(instance46, null, "AddNewLinePtPt", arguments46, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ipIAPoint = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			iObject5 = (HybridShapeLinePtPt)obj38;
			body.InsertHybridShape(iObject5);
			CatiaCompat.NormalizeFeature(iObject5, "Line");
			part.InWorkObject = iObject5;
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes74 = hybridShapes;
			iIndex = "Intersect.2";
			hybridShapeIntersection = (HybridShapeIntersection)CatiaCompat.GetHybridShape(hybridShapes74, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapeIntersection);
			HybridShapes hybridShapes75 = hybridShapes;
			iIndex = "Point.10";
			hybridShapePointOnCurve = (HybridShapePointOnCurve)CatiaCompat.GetHybridShape(hybridShapes75, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(hybridShapePointOnCurve);
			HybridShapes hybridShapes76 = hybridShapes;
			iIndex = "Plane.4";
			hybridShapePlaneOffsetPt = (HybridShapePlaneOffsetPt)CatiaCompat.GetHybridShape(hybridShapes76, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapePlaneOffsetPt);
			Factory instance47 = hybridShapeFactory;
			array3 = new object[6] { ptRef, ptRef2, reference, false, -30.0, 30.0 };
			object[] arguments47 = array3;
			array2 = new bool[6] { true, true, true, false, false, false };
			object obj39 = NewLateBinding.LateGet(instance47, null, "AddNewCircleCtrPtWithAngles", arguments47, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			if (array2[2])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
			}
			hybridShapeCircleCtrPt = (HybridShapeCircleCtrPt)obj39;
			CatiaCompat.SetLimitation(hybridShapeCircleCtrPt, 0);
			body.InsertHybridShape(hybridShapeCircleCtrPt);
			CatiaCompat.NormalizeFeature(hybridShapeCircleCtrPt, "Circle");
			part.InWorkObject = hybridShapeCircleCtrPt;
			HybridShapes hybridShapes77 = hybridShapes;
			iIndex = "Point.2";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes77, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapePointCoord);
			HybridShapes hybridShapes78 = hybridShapes;
			iIndex = "Trim.2";
			hybridShapeTrim = (HybridShapeTrim)CatiaCompat.GetHybridShape(hybridShapes78, ref iIndex);
			Part part8 = part;
			iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMSymmetry.2;(Brp:(GSMCircle.4;1)));None:(Limits1:();Limits2:();+1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			ptRef2 = part8.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeTrim);
			Factory instance48 = hybridShapeFactory;
			array3 = new object[2] { ptRef, ptRef2 };
			object[] arguments48 = array3;
			array2 = new bool[2] { true, true };
			object obj40 = NewLateBinding.LateGet(instance48, null, "AddNewLinePtPt", arguments48, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeLinePtPt = (HybridShapeLinePtPt)obj40;
			body.InsertHybridShape(hybridShapeLinePtPt);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt, "Line");
			part.InWorkObject = hybridShapeLinePtPt;
			hybridShapeFactory = part.HybridShapeFactory;
			bodies = part.Bodies;
			Bodies bodies15 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies15, ref iIndex);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes79 = hybridShapes;
			iIndex = "Circle.6";
			hybridShapeCircleCtrPt = (HybridShapeCircleCtrPt)CatiaCompat.GetHybridShape(hybridShapes79, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapeCircleCtrPt);
			HybridShapes hybridShapes80 = hybridShapes;
			iIndex = "Line.9";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes80, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			Factory instance49 = hybridShapeFactory;
			array3 = new object[3] { ptRef, ptRef2, 1 };
			object[] arguments49 = array3;
			array2 = new bool[3] { true, true, false };
			object obj41 = NewLateBinding.LateGet(instance49, null, "AddNewHybridSplit", arguments49, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeSplit hybridShapeSplit = (HybridShapeSplit)obj41;
			Factory instance50 = hybridShapeFactory;
			array3 = new object[2] { ptRef, 0 };
			object[] arguments50 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance50, null, "GSMVisibility", arguments50, null, null, array2, true);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			body.InsertHybridShape(hybridShapeSplit);
			CatiaCompat.NormalizeFeature(hybridShapeSplit, "Split");
			part.InWorkObject = hybridShapeSplit;
			Bodies bodies16 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies16, ref iIndex);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes81 = hybridShapes;
			iIndex = "Split.1";
			hybridShapeSplit = (HybridShapeSplit)CatiaCompat.GetHybridShape(hybridShapes81, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapeSplit);
			HybridShapes hybridShapes82 = hybridShapes;
			iIndex = "Line.6";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes82, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			Factory instance51 = hybridShapeFactory;
			array3 = new object[3] { ptRef, ptRef2, -1 };
			object[] arguments51 = array3;
			array2 = new bool[3] { true, true, false };
			object obj42 = NewLateBinding.LateGet(instance51, null, "AddNewHybridSplit", arguments51, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeSplit hybridShapeSplit2 = (HybridShapeSplit)obj42;
			Factory instance52 = hybridShapeFactory;
			array3 = new object[2] { ptRef, 0 };
			object[] arguments52 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance52, null, "GSMVisibility", arguments52, null, null, array2, true);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			body.InsertHybridShape(hybridShapeSplit2);
			CatiaCompat.NormalizeFeature(hybridShapeSplit2, "Split");
			part.InWorkObject = hybridShapeSplit2;
			HybridShapes hybridShapes83 = hybridShapes;
			iIndex = "Split.2";
			hybridShapeSplit = (HybridShapeSplit)CatiaCompat.GetHybridShape(hybridShapes83, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapeSplit);
			HybridShapes hybridShapes84 = hybridShapes;
			iIndex = "Point.3";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes84, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(hybridShapePointCoord);
			Factory instance53 = hybridShapeFactory;
			array3 = new object[3] { ptRef, ptRef2, 1.0 };
			object[] arguments53 = array3;
			array2 = new bool[3] { true, true, false };
			object obj43 = NewLateBinding.LateGet(instance53, null, "AddNewHybridScaling", arguments53, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeScaling = (HybridShapeScaling)obj43;
			hybridShapeScaling.VolumeResult = false;
			body.InsertHybridShape(hybridShapeScaling);
			CatiaCompat.NormalizeFeature(hybridShapeScaling, "Scaling");
			part.InWorkObject = hybridShapeScaling;
			relations = part.Relations;
			realParam = hybridShapeScaling.Ratio;
			Relations relations37 = relations;
			iFormulaBody = "Formula.29";
			iMagnitude = "";
			RealParam iOutputParameter32 = realParam;
			docType = "ratio ";
			formula = CatiaCompat.CreateFormula(relations37, ref iFormulaBody, ref iMagnitude, iOutputParameter32, ref docType);
			Formula formula35 = formula;
			iFormulaBody = "Formula.29";
			formula35.Rename(ref iFormulaBody);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes85 = hybridShapes;
			iIndex = "Split.2";
			hybridShapeSplit = (HybridShapeSplit)CatiaCompat.GetHybridShape(hybridShapes85, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapeSplit);
			hybridShapeFactory = part.HybridShapeFactory;
			Factory instance54 = hybridShapeFactory;
			array3 = new object[3] { ptRef, 0.5, false };
			object[] arguments54 = array3;
			array2 = new bool[3] { true, false, false };
			object obj44 = NewLateBinding.LateGet(instance54, null, "AddNewPointOnCurveFromPercent", arguments54, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			hybridShapePointOnCurve = (HybridShapePointOnCurve)obj44;
			body.InsertHybridShape(hybridShapePointOnCurve);
			CatiaCompat.NormalizeFeature(hybridShapePointOnCurve, "Point");
			part.InWorkObject = hybridShapePointOnCurve;
			HybridShapes hybridShapes86 = hybridShapes;
			iIndex = "Scaling.2";
			hybridShapeScaling = (HybridShapeScaling)CatiaCompat.GetHybridShape(hybridShapes86, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(hybridShapeScaling);
			Factory instance55 = hybridShapeFactory;
			array3 = new object[3] { ptRef2, 0.5, false };
			object[] arguments55 = array3;
			array2 = new bool[3] { true, false, false };
			object obj45 = NewLateBinding.LateGet(instance55, null, "AddNewPointOnCurveFromPercent", arguments55, null, null, array2);
			if (array2[0])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			iObject6 = (HybridShapePointOnCurve)obj45;
			body.InsertHybridShape(iObject6);
			CatiaCompat.NormalizeFeature(iObject6, "Point");
			part.InWorkObject = iObject6;
			reference = part.CreateReferenceFromObject(hybridShapePointOnCurve);
			ipIAPoint = part.CreateReferenceFromObject(iObject6);
			Factory instance56 = hybridShapeFactory;
			array3 = new object[2] { reference, ipIAPoint };
			object[] arguments56 = array3;
			array2 = new bool[2] { true, true };
			object obj46 = NewLateBinding.LateGet(instance56, null, "AddNewLinePtPt", arguments56, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ipIAPoint = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeLinePtPt = (HybridShapeLinePtPt)obj46;
			body.InsertHybridShape(hybridShapeLinePtPt);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt, "Line");
			part.InWorkObject = hybridShapeLinePtPt;
			Bodies bodies17 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies17, ref iIndex);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes87 = hybridShapes;
			iIndex = "Line.10";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes87, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			HybridShapes hybridShapes88 = hybridShapes;
			iIndex = "Line.5";
			iObject5 = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes88, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(iObject5);
			Factory instance57 = hybridShapeFactory;
			array3 = new object[4] { ptRef, 360.0, 0.0, ptRef2 };
			object[] arguments57 = array3;
			array2 = new bool[4] { true, false, false, true };
			object obj47 = NewLateBinding.LateGet(instance57, null, "AddNewRevol", arguments57, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[3])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[3]), typeof(Reference));
			}
			hybridShapeRevol = (HybridShapeRevol)obj47;
			body.InsertHybridShape(hybridShapeRevol);
			CatiaCompat.NormalizeFeature(hybridShapeRevol, "Revol");
			part.InWorkObject = hybridShapeRevol;
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes89 = hybridShapes;
			iIndex = "Scaling.1";
			hybridShapeScaling = (HybridShapeScaling)CatiaCompat.GetHybridShape(hybridShapes89, ref iIndex);
			Part part9 = part;
			iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMScaling.1;(Brp:(GSMCircle.4;1)));None:(Limits1:();Limits2:();-1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			ptRef = part9.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeScaling);
			originElements = part.OriginElements;
			iObject = (HybridShapePlaneExplicit)originElements.PlaneXY;
			ptRef2 = part.CreateReferenceFromObject(iObject);
			Factory instance58 = hybridShapeFactory;
			array3 = new object[2] { ptRef, ptRef2 };
			object[] arguments58 = array3;
			array2 = new bool[2] { true, true };
			object obj48 = NewLateBinding.LateGet(instance58, null, "AddNewProject", arguments58, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeProject = (HybridShapeProject)obj48;
			hybridShapeProject.SolutionType = 0;
			hybridShapeProject.Normal = true;
			hybridShapeProject.SmoothingType = 0;
			body.InsertHybridShape(hybridShapeProject);
			CatiaCompat.NormalizeFeature(hybridShapeProject, "Project");
			part.InWorkObject = hybridShapeProject;
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes90 = hybridShapes;
			iIndex = "Line.10";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes90, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			hybridShapeFactory = part.HybridShapeFactory;
			Factory instance59 = hybridShapeFactory;
			array3 = new object[3] { ptRef, 0.5, false };
			object[] arguments59 = array3;
			array2 = new bool[3] { true, false, false };
			object obj49 = NewLateBinding.LateGet(instance59, null, "AddNewPointOnCurveFromPercent", arguments59, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			hybridShapePointOnCurve = (HybridShapePointOnCurve)obj49;
			body.InsertHybridShape(hybridShapePointOnCurve);
			CatiaCompat.NormalizeFeature(hybridShapePointOnCurve, "Point");
			part.InWorkObject = hybridShapePointOnCurve;
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes91 = hybridShapes;
			iIndex = "Line.2";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes91, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			HybridShapes hybridShapes92 = hybridShapes;
			iIndex = "Line.5";
			iObject5 = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes92, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(iObject5);
			Factory instance60 = hybridShapeFactory;
			array3 = new object[4] { ptRef, 180.0, 0.0, ptRef2 };
			object[] arguments60 = array3;
			array2 = new bool[4] { true, false, false, true };
			object obj50 = NewLateBinding.LateGet(instance60, null, "AddNewRevol", arguments60, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[3])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[3]), typeof(Reference));
			}
			hybridShapeRevol = (HybridShapeRevol)obj50;
			body.InsertHybridShape(hybridShapeRevol);
			CatiaCompat.NormalizeFeature(hybridShapeRevol, "Revol");
			part.InWorkObject = hybridShapeRevol;
			reference = part.CreateReferenceFromObject(hybridShapeRevol);
			HybridShapes hybridShapes93 = hybridShapes;
			iIndex = "Scaling.1";
			hybridShapeScaling = (HybridShapeScaling)CatiaCompat.GetHybridShape(hybridShapes93, ref iIndex);
			ipIAPoint = part.CreateReferenceFromObject(hybridShapeScaling);
			Factory instance61 = hybridShapeFactory;
			array3 = new object[2] { reference, ipIAPoint };
			object[] arguments61 = array3;
			array2 = new bool[2] { true, true };
			object obj51 = NewLateBinding.LateGet(instance61, null, "AddNewIntersection", arguments61, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ipIAPoint = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeIntersection = (HybridShapeIntersection)obj51;
			hybridShapeIntersection.PointType = 0;
			body.InsertHybridShape(hybridShapeIntersection);
			CatiaCompat.NormalizeFeature(hybridShapeIntersection, "Intersect");
			part.InWorkObject = hybridShapeIntersection;
			Part part10 = part;
			iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMIntersect.5;(Brp:(GSMRevol.3;0:(Brp:(GSMLine.2)));Brp:(GSMScaling.1;(Brp:(GSMProject.1;(Brp:(GSMCurve.1);Brp:(GSMRevol.1;0:(Brp:(GSMLine.4)))))))));None:(Limits1:();Limits2:();+1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			reference2 = part10.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeIntersection);
			Factory instance62 = hybridShapeFactory;
			array3 = new object[1] { reference2 };
			object[] arguments62 = array3;
			array2 = new bool[1] { true };
			object obj52 = NewLateBinding.LateGet(instance62, null, "AddNewExtract", arguments62, null, null, array2);
			if (array2[0])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			HybridShapeExtract hybridShapeExtract = (HybridShapeExtract)obj52;
			hybridShapeExtract.PropagationType = 3;
			hybridShapeExtract.ComplementaryExtract = false;
			hybridShapeExtract.IsFederated = false;
			body.InsertHybridShape(hybridShapeExtract);
			CatiaCompat.NormalizeFeature(hybridShapeExtract, "Extract");
			part.InWorkObject = hybridShapeExtract;
			Part part11 = part;
			iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMIntersect.5;(Brp:(GSMRevol.3;0:(Brp:(GSMLine.2)));Brp:(GSMScaling.1;(Brp:(GSMSymmetry.2;(Brp:(GSMProject.1;(Brp:(GSMCurve.1);Brp:(GSMRevol.1;0:(Brp:(GSMLine.4)))))))))));None:(Limits1:();Limits2:();+1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			reference3 = part11.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeIntersection);
			Factory instance63 = hybridShapeFactory;
			array3 = new object[1] { reference3 };
			object[] arguments63 = array3;
			array2 = new bool[1] { true };
			object obj53 = NewLateBinding.LateGet(instance63, null, "AddNewExtract", arguments63, null, null, array2);
			if (array2[0])
			{
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			HybridShapeExtract hybridShapeExtract2 = (HybridShapeExtract)obj53;
			hybridShapeExtract2.PropagationType = 3;
			hybridShapeExtract2.ComplementaryExtract = false;
			hybridShapeExtract2.IsFederated = false;
			body.InsertHybridShape(hybridShapeExtract2);
			CatiaCompat.NormalizeFeature(hybridShapeExtract2, "Extract");
			part.InWorkObject = hybridShapeExtract2;
			Reference reference4 = part.CreateReferenceFromObject(hybridShapeRevol);
			HybridShapes hybridShapes94 = hybridShapes;
			iIndex = "Trim.2";
			hybridShapeTrim = (HybridShapeTrim)CatiaCompat.GetHybridShape(hybridShapes94, ref iIndex);
			Reference reference5 = part.CreateReferenceFromObject(hybridShapeTrim);
			Factory instance64 = hybridShapeFactory;
			array3 = new object[2] { reference4, reference5 };
			object[] arguments64 = array3;
			array2 = new bool[2] { true, true };
			object obj54 = NewLateBinding.LateGet(instance64, null, "AddNewIntersection", arguments64, null, null, array2);
			if (array2[0])
			{
				reference4 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference5 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeIntersection2 = (HybridShapeIntersection)obj54;
			hybridShapeIntersection2.PointType = 0;
			body.InsertHybridShape(hybridShapeIntersection2);
			CatiaCompat.NormalizeFeature(hybridShapeIntersection2, "Intersect");
			part.InWorkObject = hybridShapeIntersection2;
			part.Update();
			HybridShapes hybridShapes95 = hybridShapes;
			iIndex = "Intersect.6";
			hybridShapeIntersection = (HybridShapeIntersection)CatiaCompat.GetHybridShape(hybridShapes95, ref iIndex);
			Reference reference6 = default(Reference);
			try
			{
				Part part12 = part;
				iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMIntersect.6;(Brp:(GSMRevol.3;0:(Brp:(GSMLine.2;1)));Brp:(GSMProject.1;(Brp:(GSMCurve.1);Brp:(GSMRevol.1;0:(Brp:(GSMLine.4)))))));None:(Limits1:();Limits2:();+1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
				reference6 = part12.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeIntersection);
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
			if (CatiaCompat.GetCatiaRelease(application) == 20)
			{
				Part part13 = part;
				iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMIntersect.6;(Brp:(GSMRevol.3;0:(Brp:(GSMLine.2)));Brp:(GSMProject.1;(Brp:(GSMRevol.1;0:(Brp:(GSMLine.4)));Brp:(GSMCurve.1)))));None:(Limits1:();Limits2:();+1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
				reference6 = part13.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeIntersection);
			}
			if (CatiaCompat.GetCatiaRelease(application) == 21)
			{
				Part part14 = part;
				iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMIntersect.6;(Brp:(GSMRevol.3;0:(Brp:(GSMLine.2)));Brp:(GSMProject.1;(Brp:(GSMCurve.1);Brp:(GSMRevol.1;0:(Brp:(GSMLine.4)))))));None:(Limits1:();Limits2:();+1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
				reference6 = part14.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeIntersection);
			}
			if (CatiaCompat.GetCatiaRelease(application) == 27)
			{
				Part part15 = part;
				iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMIntersect.6;(Brp:(GSMRevol.3;0:(Brp:(GSMLine.2;1)));Brp:(GSMProject.1;(Brp:(GSMCurve.1);Brp:(GSMRevol.1;0:(Brp:(GSMLine.4)))))));None:(Limits1:();Limits2:();+1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
				reference6 = part15.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeIntersection);
			}
			if (CatiaCompat.GetCatiaRelease(application) == 31)
			{
				Part part16 = part;
				iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMIntersect.6;(Brp:(GSMRevol.3;0:(Brp:(GSMLine.2;1)));Brp:(GSMProject.1;(Brp:(GSMCurve.1);Brp:(GSMRevol.1;0:(Brp:(GSMLine.4)))))));None:(Limits1:();Limits2:();+1);Cf12:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR29)";
				reference6 = part16.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeIntersection);
			}
			Factory instance65 = hybridShapeFactory;
			array3 = new object[1] { reference6 };
			object[] arguments65 = array3;
			array2 = new bool[1] { true };
			object obj55 = NewLateBinding.LateGet(instance65, null, "AddNewExtract", arguments65, null, null, array2);
			if (array2[0])
			{
				reference6 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			hybridShapeExtract = (HybridShapeExtract)obj55;
			hybridShapeExtract.PropagationType = 3;
			hybridShapeExtract.ComplementaryExtract = false;
			hybridShapeExtract.IsFederated = false;
			body.InsertHybridShape(hybridShapeExtract);
			CatiaCompat.NormalizeFeature(hybridShapeExtract, "Extract");
			part.InWorkObject = hybridShapeExtract;
			Reference reference7 = default(Reference);
			try
			{
				Part part17 = part;
				iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMIntersect.6;(Brp:(GSMRevol.3;0:(Brp:(GSMLine.2;1)));Brp:(GSMSymmetry.2;(Brp:(GSMProject.1;(Brp:(GSMCurve.1);Brp:(GSMRevol.1;0:(Brp:(GSMLine.4)))))))));None:(Limits1:();Limits2:();+1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
				reference7 = part17.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeIntersection);
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				ProjectData.ClearProjectError();
			}
			if (CatiaCompat.GetCatiaRelease(application) == 20)
			{
				Part part18 = part;
				iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMIntersect.6;(Brp:(GSMRevol.3;0:(Brp:(GSMLine.2)));Brp:(GSMSymmetry.2;(Brp:(GSMProject.1;(Brp:(GSMRevol.1;0:(Brp:(GSMLine.4)));Brp:(GSMCurve.1)))))));None:(Limits1:();Limits2:();+1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
				reference7 = part18.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeIntersection);
			}
			if (CatiaCompat.GetCatiaRelease(application) == 21)
			{
				Part part19 = part;
				iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMIntersect.6;(Brp:(GSMRevol.3;0:(Brp:(GSMLine.2)));Brp:(GSMSymmetry.2;(Brp:(GSMProject.1;(Brp:(GSMCurve.1);Brp:(GSMRevol.1;0:(Brp:(GSMLine.4)))))))));None:(Limits1:();Limits2:();+1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
				reference7 = part19.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeIntersection);
			}
			if (CatiaCompat.GetCatiaRelease(application) == 27)
			{
				Part part20 = part;
				iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMIntersect.6;(Brp:(GSMRevol.3;0:(Brp:(GSMLine.2;1)));Brp:(GSMSymmetry.2;(Brp:(GSMProject.1;(Brp:(GSMCurve.1);Brp:(GSMRevol.1;0:(Brp:(GSMLine.4)))))))));None:(Limits1:();Limits2:();+1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
				reference7 = part20.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeIntersection);
			}
			if (CatiaCompat.GetCatiaRelease(application) == 31)
			{
				Part part21 = part;
				iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMIntersect.6;(Brp:(GSMRevol.3;0:(Brp:(GSMLine.2;1)));Brp:(GSMSymmetry.2;(Brp:(GSMProject.1;(Brp:(GSMCurve.1);Brp:(GSMRevol.1;0:(Brp:(GSMLine.4)))))))));None:(Limits1:();Limits2:();+1);Cf12:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR29)";
				reference7 = part21.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeIntersection);
			}
			Factory instance66 = hybridShapeFactory;
			array3 = new object[1] { reference7 };
			object[] arguments66 = array3;
			array2 = new bool[1] { true };
			object obj56 = NewLateBinding.LateGet(instance66, null, "AddNewExtract", arguments66, null, null, array2);
			if (array2[0])
			{
				reference7 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			hybridShapeExtract2 = (HybridShapeExtract)obj56;
			hybridShapeExtract2.PropagationType = 3;
			hybridShapeExtract2.ComplementaryExtract = false;
			hybridShapeExtract2.IsFederated = false;
			body.InsertHybridShape(hybridShapeExtract2);
			CatiaCompat.NormalizeFeature(hybridShapeExtract2, "Extract");
			part.InWorkObject = hybridShapeExtract2;
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes96 = hybridShapes;
			iIndex = "Line.5";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes96, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			HybridShapes hybridShapes97 = hybridShapes;
			iIndex = "Extract.1";
			hybridShapeExtract = (HybridShapeExtract)CatiaCompat.GetHybridShape(hybridShapes97, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(hybridShapeExtract);
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapeHelix hybridShapeHelix;
			if (Operators.CompareString(MyProject.Forms.SPF1.ComboBoxSpiralBevelDirection.Text, "Right Hand", false) == 0)
			{
				Factory instance67 = hybridShapeFactory;
				array3 = new object[9] { ptRef, true, ptRef2, 1.0, 10.0, false, 0.0, 0.0, false };
				object[] arguments67 = array3;
				array2 = new bool[9] { true, false, true, false, false, false, false, false, false };
				object obj57 = NewLateBinding.LateGet(instance67, null, "AddNewHelix", arguments67, null, null, array2);
				if (array2[0])
				{
					ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
				}
				if (array2[2])
				{
					ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
				}
				hybridShapeHelix = (HybridShapeHelix)obj57;
			}
			else
			{
				Factory instance68 = hybridShapeFactory;
				array3 = new object[9] { ptRef, true, ptRef2, 1.0, 10.0, true, 0.0, 0.0, false };
				object[] arguments68 = array3;
				array2 = new bool[9] { true, false, true, false, false, false, false, false, false };
				object obj58 = NewLateBinding.LateGet(instance68, null, "AddNewHelix", arguments68, null, null, array2);
				if (array2[0])
				{
					ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
				}
				if (array2[2])
				{
					ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
				}
				hybridShapeHelix = (HybridShapeHelix)obj58;
			}
			hybridShapeHelix.PitchLawType = 0;
			hybridShapeHelix.SetStartingAngle(0.0);
			hybridShapeHelix.SetHeight(10.0);
			body.InsertHybridShape(hybridShapeHelix);
			CatiaCompat.NormalizeFeature(hybridShapeHelix, "Helix");
			part.InWorkObject = hybridShapeHelix;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters47 = parameters;
			iIndex = "PartBody\\Helix.1\\Height";
			dimension7 = (Dimension)CatiaCompat.GetParameter(parameters47, ref iIndex);
			Relations relations38 = relations;
			iFormulaBody = "Formula.33";
			iMagnitude = "";
			Dimension iOutputParameter33 = dimension7;
			docType = "`Helix Height` ";
			formula = CatiaCompat.CreateFormula(relations38, ref iFormulaBody, ref iMagnitude, iOutputParameter33, ref docType);
			Formula formula36 = formula;
			iFormulaBody = "Formula.33";
			formula36.Rename(ref iFormulaBody);
			relations4 = part.Relations;
			parameters3 = part.Parameters;
			try
			{
				Parameters parameters48 = parameters3;
				iIndex = "PartBody\\Helix.1\\TaperAngle";
				dimension = (Dimension)CatiaCompat.GetParameter(parameters48, ref iIndex);
			}
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7);
				Exception ex8 = ex7;
				Parameters parameters49 = parameters3;
				iIndex = "PartBody\\Helix.1\\Taper Angle";
				dimension = (Dimension)CatiaCompat.GetParameter(parameters49, ref iIndex);
				ProjectData.ClearProjectError();
			}
			Relations relations39 = relations4;
			iFormulaBody = "Formula.34";
			iMagnitude = "";
			Dimension iOutputParameter34 = dimension;
			docType = "-delta ";
			formula4 = CatiaCompat.CreateFormula(relations39, ref iFormulaBody, ref iMagnitude, iOutputParameter34, ref docType);
			Formula formula37 = formula4;
			iFormulaBody = "Formula.34";
			formula37.Rename(ref iFormulaBody);
			relations6 = part.Relations;
			parameters5 = part.Parameters;
			Parameters parameters50 = parameters5;
			iIndex = "PartBody\\Helix.1\\Pitch";
			dimension9 = (Dimension)CatiaCompat.GetParameter(parameters50, ref iIndex);
			Relations relations40 = relations6;
			iFormulaBody = "Formula.35";
			iMagnitude = "";
			Dimension iOutputParameter35 = dimension9;
			docType = "`Helix Pitch` ";
			formula6 = CatiaCompat.CreateFormula(relations40, ref iFormulaBody, ref iMagnitude, iOutputParameter35, ref docType);
			Formula formula38 = formula6;
			iFormulaBody = "Formula.35";
			formula38.Rename(ref iFormulaBody);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes98 = hybridShapes;
			iIndex = "Line.5";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes98, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			HybridShapes hybridShapes99 = hybridShapes;
			iIndex = "Extract.2";
			hybridShapeExtract = (HybridShapeExtract)CatiaCompat.GetHybridShape(hybridShapes99, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(hybridShapeExtract);
			hybridShapeFactory = part.HybridShapeFactory;
			if (Operators.CompareString(MyProject.Forms.SPF1.ComboBoxSpiralBevelDirection.Text, "Right Hand", false) == 0)
			{
				Factory instance69 = hybridShapeFactory;
				array3 = new object[9] { ptRef, true, ptRef2, 1.0, 10.0, false, 0.0, 0.0, false };
				object[] arguments69 = array3;
				array2 = new bool[9] { true, false, true, false, false, false, false, false, false };
				object obj59 = NewLateBinding.LateGet(instance69, null, "AddNewHelix", arguments69, null, null, array2);
				if (array2[0])
				{
					ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
				}
				if (array2[2])
				{
					ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
				}
				hybridShapeHelix = (HybridShapeHelix)obj59;
			}
			else
			{
				Factory instance70 = hybridShapeFactory;
				array3 = new object[9] { ptRef, true, ptRef2, 1.0, 10.0, true, 0.0, 0.0, false };
				object[] arguments70 = array3;
				array2 = new bool[9] { true, false, true, false, false, false, false, false, false };
				object obj60 = NewLateBinding.LateGet(instance70, null, "AddNewHelix", arguments70, null, null, array2);
				if (array2[0])
				{
					ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
				}
				if (array2[2])
				{
					ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
				}
				hybridShapeHelix = (HybridShapeHelix)obj60;
			}
			hybridShapeHelix.PitchLawType = 0;
			hybridShapeHelix.SetStartingAngle(0.0);
			hybridShapeHelix.SetHeight(10.0);
			body.InsertHybridShape(hybridShapeHelix);
			CatiaCompat.NormalizeFeature(hybridShapeHelix, "Helix");
			part.InWorkObject = hybridShapeHelix;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters51 = parameters;
			iIndex = "PartBody\\Helix.2\\Height";
			dimension7 = (Dimension)CatiaCompat.GetParameter(parameters51, ref iIndex);
			Relations relations41 = relations;
			iFormulaBody = "Formula.33";
			iMagnitude = "";
			Dimension iOutputParameter36 = dimension7;
			docType = "`Helix Height` ";
			formula = CatiaCompat.CreateFormula(relations41, ref iFormulaBody, ref iMagnitude, iOutputParameter36, ref docType);
			Formula formula39 = formula;
			iFormulaBody = "Formula.33";
			formula39.Rename(ref iFormulaBody);
			relations4 = part.Relations;
			parameters3 = part.Parameters;
			try
			{
				Parameters parameters52 = parameters3;
				iIndex = "PartBody\\Helix.2\\TaperAngle";
				dimension = (Dimension)CatiaCompat.GetParameter(parameters52, ref iIndex);
			}
			catch (Exception ex9)
			{
				ProjectData.SetProjectError(ex9);
				Exception ex10 = ex9;
				Parameters parameters53 = parameters3;
				iIndex = "PartBody\\Helix.2\\Taper Angle";
				dimension = (Dimension)CatiaCompat.GetParameter(parameters53, ref iIndex);
				ProjectData.ClearProjectError();
			}
			Relations relations42 = relations4;
			iFormulaBody = "Formula.34";
			iMagnitude = "";
			Dimension iOutputParameter37 = dimension;
			docType = "-delta ";
			formula4 = CatiaCompat.CreateFormula(relations42, ref iFormulaBody, ref iMagnitude, iOutputParameter37, ref docType);
			Formula formula40 = formula4;
			iFormulaBody = "Formula.34";
			formula40.Rename(ref iFormulaBody);
			relations6 = part.Relations;
			parameters5 = part.Parameters;
			Parameters parameters54 = parameters5;
			iIndex = "PartBody\\Helix.2\\Pitch";
			dimension9 = (Dimension)CatiaCompat.GetParameter(parameters54, ref iIndex);
			Relations relations43 = relations6;
			iFormulaBody = "Formula.35";
			iMagnitude = "";
			Dimension iOutputParameter38 = dimension9;
			docType = "`Helix Pitch` ";
			formula6 = CatiaCompat.CreateFormula(relations43, ref iFormulaBody, ref iMagnitude, iOutputParameter38, ref docType);
			Formula formula41 = formula6;
			iFormulaBody = "Formula.35";
			formula41.Rename(ref iFormulaBody);
			HybridShapeRotate hybridShapeRotate = (HybridShapeRotate)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewEmptyRotate", new object[0], null, null, null);
			bodies = part.Bodies;
			Bodies bodies18 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies18, ref iIndex);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes100 = hybridShapes;
			iIndex = "Trim.2";
			hybridShapeTrim = (HybridShapeTrim)CatiaCompat.GetHybridShape(hybridShapes100, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapeTrim);
			hybridShapeRotate.ElemToRotate = ptRef;
			hybridShapeRotate.VolumeResult = false;
			hybridShapeRotate.RotationType = 1;
			HybridShapes hybridShapes101 = hybridShapes;
			iIndex = "Line.5";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes101, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			hybridShapeRotate.Axis = ptRef2;
			HybridShapes hybridShapes102 = hybridShapes;
			iIndex = "Extract.3";
			hybridShapeExtract = (HybridShapeExtract)CatiaCompat.GetHybridShape(hybridShapes102, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeExtract);
			hybridShapeRotate.FirstElement = reference;
			HybridShapes hybridShapes103 = hybridShapes;
			iIndex = "Helix.1";
			hybridShapeHelix = (HybridShapeHelix)CatiaCompat.GetHybridShape(hybridShapes103, ref iIndex);
			Part part22 = part;
			iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMHelix.1;2);None:(Limits1:();Limits2:();-1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			ipIAPoint = part22.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeHelix);
			hybridShapeRotate.SecondElement = ipIAPoint;
			hybridShapeRotate.OrientationOfFirstElement = false;
			hybridShapeRotate.OrientationOfSecondElement = false;
			body.InsertHybridShape(hybridShapeRotate);
			CatiaCompat.NormalizeFeature(hybridShapeRotate, "Rotate");
			part.InWorkObject = hybridShapeRotate;
			HybridShapeLoft hybridShapeLoft = (HybridShapeLoft)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewLoft", new object[0], null, null, null);
			hybridShapeLoft.SectionCoupling = 1;
			hybridShapeLoft.Relimitation = 1;
			hybridShapeLoft.CanonicalDetection = 2;
			reference2 = part.CreateReferenceFromObject(hybridShapeHelix);
			hybridShapeLoft.AddGuide(reference2);
			HybridShapes hybridShapes104 = hybridShapes;
			iIndex = "Helix.2";
			HybridShapeHelix iObject7 = (HybridShapeHelix)CatiaCompat.GetHybridShape(hybridShapes104, ref iIndex);
			reference3 = part.CreateReferenceFromObject(iObject7);
			hybridShapeLoft.AddGuide(reference3);
			reference4 = part.CreateReferenceFromObject(hybridShapeRotate);
			hybridShapeLoft.AddSectionToLoft(reference4, 1, null);
			HybridShapes hybridShapes105 = hybridShapes;
			iIndex = "Scaling.1";
			hybridShapeScaling = (HybridShapeScaling)CatiaCompat.GetHybridShape(hybridShapes105, ref iIndex);
			reference5 = part.CreateReferenceFromObject(hybridShapeScaling);
			hybridShapeLoft.AddSectionToLoft(reference5, 1, null);
			body.InsertHybridShape(hybridShapeLoft);
			CatiaCompat.NormalizeFeature(hybridShapeLoft, "Loft");
			part.InWorkObject = hybridShapeLoft;
			ShapeFactory shapeFactory = (ShapeFactory)part.ShapeFactory;
			bodies = part.Bodies;
			Bodies bodies19 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies19, ref iIndex);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes106 = hybridShapes;
			iIndex = "Multi-sections Surface.1";
			AnyObject iShapeToCopy = CatiaCompat.GetHybridShape(hybridShapes106, ref iIndex);
			Part part23 = part;
			iFormulaBody = "";
			ptRef = part23.CreateReferenceFromName(ref iFormulaBody);
			Part part24 = part;
			iFormulaBody = "";
			ptRef2 = part24.CreateReferenceFromName(ref iFormulaBody);
			CircPattern circPattern = shapeFactory.AddNewSurfacicCircPattern(iShapeToCopy, 1, 2, 20.0, 45.0, 1, 1, ptRef, ptRef2, true, 0.0, true, false);
			CatiaCompat.NormalizeFeature(circPattern, "CircPattern");
			circPattern.CircularPatternParameters = CatCircularPatternParameters.catInstancesandAngularSpacing;
			relations = part.Relations;
			AngularRepartition angularRepartition = circPattern.AngularRepartition;
			intParam = angularRepartition.InstancesCount;
			Relations relations44 = relations;
			iFormulaBody = "Formula.40";
			iMagnitude = "";
			IntParam iOutputParameter39 = intParam;
			docType = "`Z1(wheel)` ";
			formula = CatiaCompat.CreateFormula(relations44, ref iFormulaBody, ref iMagnitude, iOutputParameter39, ref docType);
			Formula formula42 = formula;
			iFormulaBody = "Formula.40";
			formula42.Rename(ref iFormulaBody);
			relations4 = part.Relations;
			AngularRepartition angularRepartition2 = circPattern.AngularRepartition;
			dimension = angularRepartition2.AngularSpacing;
			Relations relations45 = relations4;
			iFormulaBody = "Formula.41";
			iMagnitude = "";
			Dimension iOutputParameter40 = dimension;
			docType = "360deg/`Z1(wheel)` ";
			formula4 = CatiaCompat.CreateFormula(relations45, ref iFormulaBody, ref iMagnitude, iOutputParameter40, ref docType);
			Formula formula43 = formula4;
			iFormulaBody = "Formula.41";
			formula43.Rename(ref iFormulaBody);
			HybridShapes hybridShapes107 = hybridShapes;
			iIndex = "Line.5";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes107, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			circPattern.SetRotationAxis(reference);
			hybridShapeFactory = part.HybridShapeFactory;
			Shapes shapes = body.Shapes;
			iIndex = "CircPattern.1";
			ipIAPoint = (Reference)CatiaCompat.GetShape(shapes, ref iIndex);
			HybridShapes hybridShapes108 = hybridShapes;
			iIndex = "Multi-sections Surface.1";
			hybridShapeLoft = (HybridShapeLoft)CatiaCompat.GetHybridShape(hybridShapes108, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapeLoft);
			Factory instance71 = hybridShapeFactory;
			array3 = new object[2] { ipIAPoint, reference2 };
			object[] arguments71 = array3;
			array2 = new bool[2] { true, true };
			object obj61 = NewLateBinding.LateGet(instance71, null, "AddNewJoin", arguments71, null, null, array2);
			if (array2[0])
			{
				ipIAPoint = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeAssemble hybridShapeAssemble = (HybridShapeAssemble)obj61;
			hybridShapeAssemble.SetConnex(false);
			hybridShapeAssemble.SetManifold(false);
			hybridShapeAssemble.SetSimplify(false);
			hybridShapeAssemble.SetSuppressMode(true);
			hybridShapeAssemble.SetDeviation(0.1);
			hybridShapeAssemble.SetAngularToleranceMode(false);
			hybridShapeAssemble.SetAngularTolerance(0.5);
			hybridShapeAssemble.SetFederationPropagation(0);
			body.InsertHybridShape(hybridShapeAssemble);
			CatiaCompat.NormalizeFeature(hybridShapeAssemble, "Join");
			part.InWorkObject = hybridShapeAssemble;
			hybridShapeFactory = part.HybridShapeFactory;
			bodies = part.Bodies;
			Bodies bodies20 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies20, ref iIndex);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes109 = hybridShapes;
			iIndex = "Revolute.1";
			hybridShapeRevol = (HybridShapeRevol)CatiaCompat.GetHybridShape(hybridShapes109, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapeRevol);
			HybridShapes hybridShapes110 = hybridShapes;
			iIndex = "Join.1";
			hybridShapeAssemble = (HybridShapeAssemble)CatiaCompat.GetHybridShape(hybridShapes110, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(hybridShapeAssemble);
			Factory instance72 = hybridShapeFactory;
			array3 = new object[3] { ptRef, ptRef2, 1 };
			object[] arguments72 = array3;
			array2 = new bool[3] { true, true, false };
			object obj62 = NewLateBinding.LateGet(instance72, null, "AddNewHybridSplit", arguments72, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeSplit = (HybridShapeSplit)obj62;
			Factory instance73 = hybridShapeFactory;
			array3 = new object[2] { ptRef, 0 };
			object[] arguments73 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance73, null, "GSMVisibility", arguments73, null, null, array2, true);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			body.InsertHybridShape(hybridShapeSplit);
			CatiaCompat.NormalizeFeature(hybridShapeSplit, "Split");
			part.InWorkObject = hybridShapeSplit;
			hybridShapeFactory = part.HybridShapeFactory;
			bodies = part.Bodies;
			Bodies bodies21 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies21, ref iIndex);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes111 = hybridShapes;
			iIndex = "Line.4";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes111, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			HybridShapes hybridShapes112 = hybridShapes;
			iIndex = "Point.3";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes112, ref iIndex);
			ptRef2 = part.CreateReferenceFromObject(hybridShapePointCoord);
			Factory instance74 = hybridShapeFactory;
			array3 = new object[3] { ptRef, ptRef2, 0.5 };
			object[] arguments74 = array3;
			array2 = new bool[3] { true, true, false };
			object obj63 = NewLateBinding.LateGet(instance74, null, "AddNewHybridScaling", arguments74, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ptRef2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeScaling = (HybridShapeScaling)obj63;
			hybridShapeScaling.VolumeResult = false;
			body.InsertHybridShape(hybridShapeScaling);
			CatiaCompat.NormalizeFeature(hybridShapeScaling, "Scaling");
			part.InWorkObject = hybridShapeScaling;
			relations = part.Relations;
			realParam = hybridShapeScaling.Ratio;
			Relations relations46 = relations;
			iFormulaBody = "Formula.43";
			iMagnitude = "";
			RealParam iOutputParameter41 = realParam;
			docType = "ratio ";
			formula = CatiaCompat.CreateFormula(relations46, ref iFormulaBody, ref iMagnitude, iOutputParameter41, ref docType);
			Formula formula44 = formula;
			iFormulaBody = "Formula.43";
			formula44.Rename(ref iFormulaBody);
			reference = part.CreateReferenceFromObject(hybridShapeScaling);
			HybridShapes hybridShapes113 = hybridShapes;
			iIndex = "Line.5";
			iObject5 = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes113, ref iIndex);
			ipIAPoint = part.CreateReferenceFromObject(iObject5);
			Factory instance75 = hybridShapeFactory;
			array3 = new object[4] { reference, 360.0, 0.0, ipIAPoint };
			object[] arguments75 = array3;
			array2 = new bool[4] { true, false, false, true };
			object obj64 = NewLateBinding.LateGet(instance75, null, "AddNewRevol", arguments75, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[3])
			{
				ipIAPoint = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[3]), typeof(Reference));
			}
			hybridShapeRevol = (HybridShapeRevol)obj64;
			body.InsertHybridShape(hybridShapeRevol);
			CatiaCompat.NormalizeFeature(hybridShapeRevol, "Revol");
			part.InWorkObject = hybridShapeRevol;
			reference2 = part.CreateReferenceFromObject(hybridShapeRevol);
			HybridShapes hybridShapes114 = hybridShapes;
			iIndex = "Join.1";
			hybridShapeAssemble = (HybridShapeAssemble)CatiaCompat.GetHybridShape(hybridShapes114, ref iIndex);
			reference3 = part.CreateReferenceFromObject(hybridShapeAssemble);
			Factory instance76 = hybridShapeFactory;
			array3 = new object[3] { reference2, reference3, 1 };
			object[] arguments76 = array3;
			array2 = new bool[3] { true, true, false };
			object obj65 = NewLateBinding.LateGet(instance76, null, "AddNewHybridSplit", arguments76, null, null, array2);
			if (array2[0])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeSplit = (HybridShapeSplit)obj65;
			Factory instance77 = hybridShapeFactory;
			array3 = new object[2] { reference2, 0 };
			object[] arguments77 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance77, null, "GSMVisibility", arguments77, null, null, array2, true);
			if (array2[0])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			body.InsertHybridShape(hybridShapeSplit);
			CatiaCompat.NormalizeFeature(hybridShapeSplit, "Split");
			part.InWorkObject = hybridShapeSplit;
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapeFill hybridShapeFill = (HybridShapeFill)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewFill", new object[0], null, null, null);
			bodies = part.Bodies;
			Bodies bodies22 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies22, ref iIndex);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes115 = hybridShapes;
			iIndex = "Split.4";
			hybridShapeSplit = (HybridShapeSplit)CatiaCompat.GetHybridShape(hybridShapes115, ref iIndex);
			Part part25 = part;
			iFormulaBody = "BorderREdge:(BEdge:(Brp:(GSMRevol.4;0:(Brp:(GSMScaling.3;(Brp:(GSMLine.4;1)))));None:(Limits1:();Limits2:();-1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			ptRef = part25.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeSplit);
			CatiaCompat.FillAddBound(hybridShapeFill, ptRef);
			CatiaCompat.SetFillContinuity(hybridShapeFill, 0);
			body.InsertHybridShape(hybridShapeFill);
			CatiaCompat.NormalizeFeature(hybridShapeFill, "Fill");
			part.InWorkObject = hybridShapeFill;
			HybridShapeFill hybridShapeFill2 = (HybridShapeFill)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewFill", new object[0], null, null, null);
			HybridShapes hybridShapes116 = hybridShapes;
			iIndex = "Split.3";
			hybridShapeSplit2 = (HybridShapeSplit)CatiaCompat.GetHybridShape(hybridShapes116, ref iIndex);
			Part part26 = part;
			iFormulaBody = "BorderREdge:(BEdge:(Brp:(GSMRevol.1;0:(Brp:(GSMLine.4;1)));None:(Limits1:();Limits2:();-1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			ptRef2 = part26.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeSplit2);
			CatiaCompat.FillAddBound(hybridShapeFill2, ptRef2);
			CatiaCompat.SetFillContinuity(hybridShapeFill2, 0);
			body.InsertHybridShape(hybridShapeFill2);
			CatiaCompat.NormalizeFeature(hybridShapeFill2, "Fill");
			part.InWorkObject = hybridShapeFill2;
			reference = part.CreateReferenceFromObject(hybridShapeFill2);
			ipIAPoint = part.CreateReferenceFromObject(hybridShapeFill);
			Factory instance78 = hybridShapeFactory;
			array3 = new object[2] { reference, ipIAPoint };
			object[] arguments78 = array3;
			array2 = new bool[2] { true, true };
			object obj66 = NewLateBinding.LateGet(instance78, null, "AddNewJoin", arguments78, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ipIAPoint = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeAssemble = (HybridShapeAssemble)obj66;
			reference2 = part.CreateReferenceFromObject(hybridShapeSplit);
			hybridShapeAssemble.AddElement(reference2);
			reference3 = part.CreateReferenceFromObject(hybridShapeSplit2);
			hybridShapeAssemble.AddElement(reference3);
			HybridShapes hybridShapes117 = hybridShapes;
			iIndex = "Join.1";
			HybridShapeAssemble iObject8 = (HybridShapeAssemble)CatiaCompat.GetHybridShape(hybridShapes117, ref iIndex);
			reference4 = part.CreateReferenceFromObject(iObject8);
			hybridShapeAssemble.AddElement(reference4);
			hybridShapeAssemble.SetConnex(true);
			hybridShapeAssemble.SetManifold(false);
			hybridShapeAssemble.SetSimplify(false);
			hybridShapeAssemble.SetSuppressMode(false);
			hybridShapeAssemble.SetDeviation(0.001);
			hybridShapeAssemble.SetAngularToleranceMode(false);
			hybridShapeAssemble.SetAngularTolerance(0.5);
			hybridShapeAssemble.SetFederationPropagation(0);
			body.InsertHybridShape(hybridShapeAssemble);
			CatiaCompat.NormalizeFeature(hybridShapeAssemble, "Join");
			part.InWorkObject = hybridShapeAssemble;
			shapeFactory = (ShapeFactory)part.ShapeFactory;
			Part part27 = part;
			iFormulaBody = "";
			reference5 = part27.CreateReferenceFromName(ref iFormulaBody);
			CloseSurface closeSurface = shapeFactory.AddNewCloseSurface(reference5);
			CatiaCompat.NormalizeFeature(closeSurface, "CloseSurface");
			reference6 = part.CreateReferenceFromObject(hybridShapeAssemble);
			closeSurface.Surface = reference6;
			part.Update();
			Selection selection = document.Selection;
			iFormulaBody = "(CATPrtSearch.AxisSystem.Visibility=Visible + (CATPrtSearch.Surface.Visibility=Visible + (CATPrtSearch.Wireframe.Visibility=Visible + CATPrtSearch.Sketch.Visibility=Visible))),all";
			selection.Search(ref iFormulaBody);
			VisPropertySet visProperties = selection.VisProperties;
			visProperties.SetShow(CatVisPropertyShow.catVisPropertyNoShowAttr);
			selection.Clear();
		}
	}
}
