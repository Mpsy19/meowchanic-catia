using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using HybridShapeTypeLib;
using INFITF;
using KinTypeLib;
using KnowledgewareTypeLib;
using MECMOD;
using Microsoft.VisualBasic.CompilerServices;
using PARTITF;
using ProductStructureTypeLib;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class ModuleRackAndPinion
	{
		public static void RackAndPinionPair()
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
			Documents documents2 = documents;
			string docType = "Product";
			ProductDocument productDocument = (ProductDocument)CatiaCompat.AddDocument(documents2, ref docType);
			Product product = productDocument.Product;
			Products products = product.Products;
			productDocument = (ProductDocument)application.ActiveDocument;
			product = productDocument.Product;
			Product product2 = product;
			docType = "Rack & Pinion";
			product2.set_PartNumber(ref docType);
			Products products2 = products;
			docType = "Part";
			string iPartNumber = "Center Distance";
			Product product3 = products2.AddNewComponent(ref docType, ref iPartNumber);
			Documents documents3 = documents;
			object iIndex = "Center Distance.CATPart";
			PartDocument partDocument = (PartDocument)documents3.Item(ref iIndex);
			Part part = partDocument.Part;
			part = partDocument.Part;
			Parameters parameters = part.Parameters;
			Parameters parameters2 = parameters;
			iPartNumber = "";
			docType = "LENGTH";
			Length length = (Length)parameters2.CreateDimension(ref iPartNumber, ref docType, 0.0);
			Length length2 = length;
			iPartNumber = "m";
			length2.Rename(ref iPartNumber);
			length.Value = MeowFoundations.ParseDouble(MyProject.Forms.SPF1.TextBoxRackm.Text);
			Parameters parameters3 = part.Parameters;
			Parameters parameters4 = parameters3;
			iPartNumber = "";
			docType = "ANGLE";
			Dimension dimension = parameters4.CreateDimension(ref iPartNumber, ref docType, 0.0);
			Dimension dimension2 = dimension;
			iPartNumber = "a";
			dimension2.Rename(ref iPartNumber);
			dimension.Value = 20.0;
			Parameters parameters5 = part.Parameters;
			Parameters parameters6 = parameters5;
			iPartNumber = "";
			IntParam intParam = parameters6.CreateInteger(ref iPartNumber, 0);
			IntParam intParam2 = intParam;
			iPartNumber = "Z";
			intParam2.Rename(ref iPartNumber);
			intParam.Value = MeowFoundations.ParseInt(MyProject.Forms.SPF1.TextBoxRackZ1.Text);
			parameters = part.Parameters;
			Parameters parameters7 = parameters;
			iPartNumber = "";
			RealParam realParam = parameters7.CreateReal(ref iPartNumber, 0.0);
			RealParam realParam2 = realParam;
			iPartNumber = "N";
			realParam2.Rename(ref iPartNumber);
			realParam.Value = MeowFoundations.ParseDouble(MyProject.Forms.SPF1.TextBoxRackN.Text);
			Parameters parameters8 = part.Parameters;
			Parameters parameters9 = parameters8;
			iPartNumber = "";
			docType = "LENGTH";
			Length length3 = (Length)parameters9.CreateDimension(ref iPartNumber, ref docType, MeowFoundations.ParseDouble(MyProject.Forms.SPF1.TextBoxRackThick.Text));
			Length length4 = length3;
			iPartNumber = "thick";
			length4.Rename(ref iPartNumber);
			Parameters parameters10 = part.Parameters;
			Parameters parameters11 = parameters10;
			iPartNumber = "";
			docType = "LENGTH";
			Length length5 = (Length)parameters11.CreateDimension(ref iPartNumber, ref docType, 0.0);
			Length length6 = length5;
			iPartNumber = "rp";
			length6.Rename(ref iPartNumber);
			Relations relations = part.Relations;
			Relations relations2 = relations;
			iPartNumber = "Formula.1";
			docType = "";
			Length iOutputParameter = length5;
			string iFormulaBody = "m *Z /2";
			Formula formula = CatiaCompat.CreateFormula(relations2, ref iPartNumber, ref docType, iOutputParameter, ref iFormulaBody);
			Formula formula2 = formula;
			iFormulaBody = "Formula.1";
			formula2.Rename(ref iFormulaBody);
			Parameters parameters12 = part.Parameters;
			Parameters parameters13 = parameters12;
			iFormulaBody = "";
			iPartNumber = "LENGTH";
			Length length7 = (Length)parameters13.CreateDimension(ref iFormulaBody, ref iPartNumber, 0.0);
			Length length8 = length7;
			iFormulaBody = "ra";
			length8.Rename(ref iFormulaBody);
			Relations relations3 = part.Relations;
			Relations relations4 = relations3;
			iFormulaBody = "Formula.2";
			iPartNumber = "";
			Length iOutputParameter2 = length7;
			docType = "rp +m ";
			Formula formula3 = CatiaCompat.CreateFormula(relations4, ref iFormulaBody, ref iPartNumber, iOutputParameter2, ref docType);
			Formula formula4 = formula3;
			iFormulaBody = "Formula.2";
			formula4.Rename(ref iFormulaBody);
			Parameters parameters14 = part.Parameters;
			Parameters parameters15 = parameters14;
			iFormulaBody = "";
			iPartNumber = "LENGTH";
			Length length9 = (Length)parameters15.CreateDimension(ref iFormulaBody, ref iPartNumber, 0.0);
			Length length10 = length9;
			iFormulaBody = "rb";
			length10.Rename(ref iFormulaBody);
			Relations relations5 = part.Relations;
			Relations relations6 = relations5;
			iFormulaBody = "Formula.3";
			iPartNumber = "";
			Length iOutputParameter3 = length9;
			docType = "rp *cos(a )";
			Formula formula5 = CatiaCompat.CreateFormula(relations6, ref iFormulaBody, ref iPartNumber, iOutputParameter3, ref docType);
			Formula formula6 = formula5;
			iFormulaBody = "Formula.3";
			formula6.Rename(ref iFormulaBody);
			Parameters parameters16 = part.Parameters;
			Parameters parameters17 = parameters16;
			iFormulaBody = "";
			iPartNumber = "LENGTH";
			Length length11 = (Length)parameters17.CreateDimension(ref iFormulaBody, ref iPartNumber, 0.0);
			Length length12 = length11;
			iFormulaBody = "rf";
			length12.Rename(ref iFormulaBody);
			Relations relations7 = part.Relations;
			Relations relations8 = relations7;
			iFormulaBody = "Formula.4";
			iPartNumber = "";
			Length iOutputParameter4 = length11;
			docType = "rp -1.25*m ";
			Formula formula7 = CatiaCompat.CreateFormula(relations8, ref iFormulaBody, ref iPartNumber, iOutputParameter4, ref docType);
			Formula formula8 = formula7;
			iFormulaBody = "Formula.4";
			formula8.Rename(ref iFormulaBody);
			Parameters parameters18 = part.Parameters;
			Parameters parameters19 = parameters18;
			iFormulaBody = "";
			iPartNumber = "LENGTH";
			Length length13 = (Length)parameters19.CreateDimension(ref iFormulaBody, ref iPartNumber, 0.0);
			Length length14 = length13;
			iFormulaBody = "rc";
			length14.Rename(ref iFormulaBody);
			Relations relations9 = part.Relations;
			Relations relations10 = relations9;
			iFormulaBody = "Formula.5";
			iPartNumber = "";
			Length iOutputParameter5 = length13;
			docType = "m *0.38";
			Formula formula9 = CatiaCompat.CreateFormula(relations10, ref iFormulaBody, ref iPartNumber, iOutputParameter5, ref docType);
			Formula formula10 = formula9;
			iFormulaBody = "Formula.5";
			formula10.Rename(ref iFormulaBody);
			Parameters parameters20 = part.Parameters;
			Parameters parameters21 = parameters20;
			iFormulaBody = "";
			realParam = parameters21.CreateReal(ref iFormulaBody, 0.0);
			RealParam realParam3 = realParam;
			iFormulaBody = "c";
			realParam3.Rename(ref iFormulaBody);
			Relations relations11 = part.Relations;
			Relations relations12 = relations11;
			iFormulaBody = "Formula.19";
			iPartNumber = "";
			RealParam iOutputParameter6 = realParam;
			docType = "sqrt(1/(cos(a)*cos(a))-1)/PI";
			Formula formula11 = CatiaCompat.CreateFormula(relations12, ref iFormulaBody, ref iPartNumber, iOutputParameter6, ref docType);
			Formula formula12 = formula11;
			iFormulaBody = "Formula.19";
			formula12.Rename(ref iFormulaBody);
			Parameters parameters22 = parameters;
			iFormulaBody = "";
			iPartNumber = "ANGLE";
			Dimension dimension3 = parameters22.CreateDimension(ref iFormulaBody, ref iPartNumber, 0.0);
			Dimension dimension4 = dimension3;
			iFormulaBody = "phi";
			dimension4.Rename(ref iFormulaBody);
			relations = part.Relations;
			Relations relations13 = relations;
			iFormulaBody = "Formula.10";
			iPartNumber = "";
			Dimension iOutputParameter7 = dimension3;
			docType = "atan((Relations\\Yd .Evaluate(c))/(Relations\\zd.Evaluate(c)))+90deg/Z";
			formula = CatiaCompat.CreateFormula(relations13, ref iFormulaBody, ref iPartNumber, iOutputParameter7, ref docType);
			Formula formula13 = formula;
			iFormulaBody = "Formula.10";
			formula13.Rename(ref iFormulaBody);
			Factory hybridShapeFactory = part.HybridShapeFactory;
			HybridShapePointCoord hybridShapePointCoord = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 0.0, 0.0, 0.0 }, null, null, null);
			Bodies bodies = part.Bodies;
			Bodies bodies2 = bodies;
			iIndex = "PartBody";
			Body body = CatiaCompat.GetBody(bodies2, ref iIndex);
			body.InsertHybridShape(hybridShapePointCoord);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord, "Point");
			part.InWorkObject = hybridShapePointCoord;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters23 = parameters;
			iIndex = "PartBody\\Point.1\\Y";
			length = (Length)CatiaCompat.GetParameter(parameters23, ref iIndex);
			Relations relations14 = relations;
			iFormulaBody = "Formula.9";
			iPartNumber = "";
			Length iOutputParameter8 = length;
			docType = "- m * PI / 4";
			formula = CatiaCompat.CreateFormula(relations14, ref iFormulaBody, ref iPartNumber, iOutputParameter8, ref docType);
			Formula formula14 = formula;
			iFormulaBody = "Formula.9";
			formula14.Rename(ref iFormulaBody);
			relations3 = part.Relations;
			parameters3 = part.Parameters;
			Parameters parameters24 = parameters3;
			iIndex = "PartBody\\Point.1\\Z";
			length5 = (Length)CatiaCompat.GetParameter(parameters24, ref iIndex);
			Relations relations15 = relations3;
			iFormulaBody = "Formula.10";
			iPartNumber = "";
			Length iOutputParameter9 = length5;
			docType = "rp ";
			formula3 = CatiaCompat.CreateFormula(relations15, ref iFormulaBody, ref iPartNumber, iOutputParameter9, ref docType);
			Formula formula15 = formula3;
			iFormulaBody = "Formula.10";
			formula15.Rename(ref iFormulaBody);
			hybridShapeFactory = part.HybridShapeFactory;
			hybridShapePointCoord = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 0.0, -2.0, 0.0 }, null, null, null);
			HybridShapes hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes2 = hybridShapes;
			iIndex = "Point.1";
			HybridShapePointCoord iObject = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes2, ref iIndex);
			Reference ptRef = part.CreateReferenceFromObject(iObject);
			hybridShapePointCoord.PtRef = ptRef;
			body.InsertHybridShape(hybridShapePointCoord);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord, "Point");
			part.InWorkObject = hybridShapePointCoord;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters25 = parameters;
			iIndex = "PartBody\\Point.2\\Y";
			length = (Length)CatiaCompat.GetParameter(parameters25, ref iIndex);
			Relations relations16 = relations;
			iFormulaBody = "Formula.11";
			iPartNumber = "";
			Length iOutputParameter10 = length;
			docType = "- m * PI / 2";
			formula = CatiaCompat.CreateFormula(relations16, ref iFormulaBody, ref iPartNumber, iOutputParameter10, ref docType);
			Formula formula16 = formula;
			iFormulaBody = "Formula.11";
			formula16.Rename(ref iFormulaBody);
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapes hybridShapes3 = hybridShapes;
			iIndex = "Point.1";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes3, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapePointCoord);
			HybridShapes hybridShapes4 = hybridShapes;
			iIndex = "Point.2";
			iObject = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes4, ref iIndex);
			Reference reference = part.CreateReferenceFromObject(iObject);
			Factory instance = hybridShapeFactory;
			object[] array = new object[2] { ptRef, reference };
			object[] arguments = array;
			bool[] array2 = new bool[2] { true, true };
			object obj = NewLateBinding.LateGet(instance, null, "AddNewLinePtPt", arguments, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(Reference));
			}
			HybridShapeLinePtPt hybridShapeLinePtPt = (HybridShapeLinePtPt)obj;
			body.InsertHybridShape(hybridShapeLinePtPt);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt, "Line");
			part.InWorkObject = hybridShapeLinePtPt;
			HybridShapes hybridShapes5 = hybridShapes;
			iIndex = "Line.1";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes5, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			hybridShapeFactory = part.HybridShapeFactory;
			Factory instance2 = hybridShapeFactory;
			object[] array3 = new object[3] { ptRef, 0.5, false };
			object[] arguments2 = array3;
			array2 = new bool[3] { true, false, false };
			object obj2 = NewLateBinding.LateGet(instance2, null, "AddNewPointOnCurveFromPercent", arguments2, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			HybridShapePointOnCurve hybridShapePointOnCurve = (HybridShapePointOnCurve)obj2;
			body.InsertHybridShape(hybridShapePointOnCurve);
			CatiaCompat.NormalizeFeature(hybridShapePointOnCurve, "Point");
			part.InWorkObject = hybridShapePointOnCurve;
			reference = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			Reference reference2 = part.CreateReferenceFromObject(hybridShapePointOnCurve);
			Factory instance3 = hybridShapeFactory;
			array3 = new object[2] { reference, reference2 };
			object[] arguments3 = array3;
			array2 = new bool[2] { true, true };
			object obj3 = NewLateBinding.LateGet(instance3, null, "AddNewPlaneNormal", arguments3, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapePlaneNormal hybridShapePlaneNormal = (HybridShapePlaneNormal)obj3;
			body.InsertHybridShape(hybridShapePlaneNormal);
			CatiaCompat.NormalizeFeature(hybridShapePlaneNormal, "Plane");
			part.InWorkObject = hybridShapePlaneNormal;
			part.Update();
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapes hybridShapes6 = hybridShapes;
			iIndex = "Plane.1";
			hybridShapePlaneNormal = (HybridShapePlaneNormal)CatiaCompat.GetHybridShape(hybridShapes6, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapePlaneNormal);
			HybridShapes hybridShapes7 = hybridShapes;
			iIndex = "Point.1";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes7, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapePointCoord);
			Factory instance4 = hybridShapeFactory;
			array3 = new object[4] { ptRef, reference, 0.0, 2.0 };
			object[] arguments4 = array3;
			array2 = new bool[4] { true, true, false, false };
			object obj4 = NewLateBinding.LateGet(instance4, null, "AddNewPointOnPlaneWithReference", arguments4, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapePointOnPlane hybridShapePointOnPlane = (HybridShapePointOnPlane)obj4;
			body.InsertHybridShape(hybridShapePointOnPlane);
			CatiaCompat.NormalizeFeature(hybridShapePointOnPlane, "Point");
			part.InWorkObject = hybridShapePointOnPlane;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters26 = parameters;
			iIndex = "PartBody\\Point.4\\V";
			length = (Length)CatiaCompat.GetParameter(parameters26, ref iIndex);
			Relations relations17 = relations;
			iFormulaBody = "Formula.13";
			iPartNumber = "";
			Length iOutputParameter11 = length;
			docType = "m";
			formula = CatiaCompat.CreateFormula(relations17, ref iFormulaBody, ref iPartNumber, iOutputParameter11, ref docType);
			Formula formula17 = formula;
			iFormulaBody = "Formula.13";
			formula17.Rename(ref iFormulaBody);
			HybridShapes hybridShapes8 = hybridShapes;
			iIndex = "Plane.1";
			hybridShapePlaneNormal = (HybridShapePlaneNormal)CatiaCompat.GetHybridShape(hybridShapes8, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapePlaneNormal);
			HybridShapes hybridShapes9 = hybridShapes;
			iIndex = "Point.1";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes9, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapePointCoord);
			Factory instance5 = hybridShapeFactory;
			array3 = new object[4] { ptRef, reference, 0.0, -2.0 };
			object[] arguments5 = array3;
			array2 = new bool[4] { true, true, false, false };
			object obj5 = NewLateBinding.LateGet(instance5, null, "AddNewPointOnPlaneWithReference", arguments5, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapePointOnPlane = (HybridShapePointOnPlane)obj5;
			body.InsertHybridShape(hybridShapePointOnPlane);
			CatiaCompat.NormalizeFeature(hybridShapePointOnPlane, "Point");
			part.InWorkObject = hybridShapePointOnPlane;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters27 = parameters;
			iIndex = "PartBody\\Point.5\\V";
			length = (Length)CatiaCompat.GetParameter(parameters27, ref iIndex);
			Relations relations18 = relations;
			iFormulaBody = "Formula.14";
			iPartNumber = "";
			Length iOutputParameter12 = length;
			docType = "-1.25*m ";
			formula = CatiaCompat.CreateFormula(relations18, ref iFormulaBody, ref iPartNumber, iOutputParameter12, ref docType);
			Formula formula18 = formula;
			iFormulaBody = "Formula.14";
			formula18.Rename(ref iFormulaBody);
			HybridShapes hybridShapes10 = hybridShapes;
			iIndex = "Line.1";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes10, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			OriginElements originElements = part.OriginElements;
			HybridShapePlaneExplicit iObject2 = (HybridShapePlaneExplicit)originElements.PlaneYZ;
			reference = part.CreateReferenceFromObject(iObject2);
			HybridShapes hybridShapes11 = hybridShapes;
			iIndex = "Point.1";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes11, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapePointCoord);
			Factory instance6 = hybridShapeFactory;
			array3 = new object[8] { ptRef, reference, reference2, false, 0.0, 20.0, 70.0, true };
			object[] arguments6 = array3;
			array2 = new bool[8] { true, true, true, false, false, false, false, false };
			object obj6 = NewLateBinding.LateGet(instance6, null, "AddNewLineAngle", arguments6, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			if (array2[2])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
			}
			HybridShapeLineAngle hybridShapeLineAngle = (HybridShapeLineAngle)obj6;
			body.InsertHybridShape(hybridShapeLineAngle);
			CatiaCompat.NormalizeFeature(hybridShapeLineAngle, "Line");
			part.InWorkObject = hybridShapeLineAngle;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters28 = parameters;
			iIndex = "PartBody\\Line.2\\End";
			length = (Length)CatiaCompat.GetParameter(parameters28, ref iIndex);
			Relations relations19 = relations;
			iFormulaBody = "Formula.16";
			iPartNumber = "";
			Length iOutputParameter13 = length;
			docType = "2*m ";
			formula = CatiaCompat.CreateFormula(relations19, ref iFormulaBody, ref iPartNumber, iOutputParameter13, ref docType);
			Formula formula19 = formula;
			iFormulaBody = "Formula.16";
			formula19.Rename(ref iFormulaBody);
			HybridShapes hybridShapes12 = hybridShapes;
			iIndex = "Point.5";
			hybridShapePointOnPlane = (HybridShapePointOnPlane)CatiaCompat.GetHybridShape(hybridShapes12, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapePointOnPlane);
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapes hybridShapes13 = hybridShapes;
			iIndex = "Line.1";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes13, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			Factory instance7 = hybridShapeFactory;
			array3 = new object[1] { reference };
			object[] arguments7 = array3;
			array2 = new bool[1] { true };
			object obj7 = NewLateBinding.LateGet(instance7, null, "AddNewDirection", arguments7, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			HybridShapeDirection hybridShapeDirection = (HybridShapeDirection)obj7;
			Factory instance8 = hybridShapeFactory;
			array3 = new object[5] { ptRef, hybridShapeDirection, 0.0, 20.0, true };
			object[] arguments8 = array3;
			array2 = new bool[5] { true, true, false, false, false };
			object obj8 = NewLateBinding.LateGet(instance8, null, "AddNewLinePtDir", arguments8, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				hybridShapeDirection = (HybridShapeDirection)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(HybridShapeDirection));
			}
			HybridShapeLinePtDir hybridShapeLinePtDir = (HybridShapeLinePtDir)obj8;
			body.InsertHybridShape(hybridShapeLinePtDir);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtDir, "Line");
			part.InWorkObject = hybridShapeLinePtDir;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters29 = parameters;
			iIndex = "PartBody\\Line.3\\End";
			length = (Length)CatiaCompat.GetParameter(parameters29, ref iIndex);
			Relations relations20 = relations;
			iFormulaBody = "Formula.17";
			iPartNumber = "";
			Length iOutputParameter14 = length;
			docType = "m ";
			formula = CatiaCompat.CreateFormula(relations20, ref iFormulaBody, ref iPartNumber, iOutputParameter14, ref docType);
			Formula formula20 = formula;
			iFormulaBody = "Formula.17";
			formula20.Rename(ref iFormulaBody);
			HybridShapes hybridShapes14 = hybridShapes;
			iIndex = "Point.1";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes14, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapePointCoord);
			HybridShapes hybridShapes15 = hybridShapes;
			iIndex = "Line.2";
			hybridShapeLineAngle = (HybridShapeLineAngle)CatiaCompat.GetHybridShape(hybridShapes15, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeLineAngle);
			HybridShapes hybridShapes16 = hybridShapes;
			iIndex = "Line.3";
			hybridShapeLinePtDir = (HybridShapeLinePtDir)CatiaCompat.GetHybridShape(hybridShapes16, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapeLinePtDir);
			Factory instance9 = hybridShapeFactory;
			array3 = new object[3] { ptRef, reference, reference2 };
			object[] arguments9 = array3;
			array2 = new bool[3] { true, true, true };
			object obj9 = NewLateBinding.LateGet(instance9, null, "AddNewExtrapolUntil", arguments9, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			if (array2[2])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
			}
			HybridShapeExtrapol hybridShapeExtrapol = (HybridShapeExtrapol)obj9;
			CatiaCompat.SafeLateSet(hybridShapeExtrapol, "ContinuityType", 0);
			CatiaCompat.SafeLateSet(hybridShapeExtrapol, "BorderType", 1);
			CatiaCompat.SafeLateSet(hybridShapeExtrapol, "LimitType", 1);
			CatiaCompat.SetExtrapolAssemble(hybridShapeExtrapol, true);
			CatiaCompat.SafeLateSet(hybridShapeExtrapol, "PropagationMode", 0);
			CatiaCompat.SafeLateSet(hybridShapeExtrapol, "ExtendEdgesMode", false);
			CatiaCompat.SafeLateSet(hybridShapeExtrapol, "ConstantLengthMode", false);
			body.InsertHybridShape(hybridShapeExtrapol);
			CatiaCompat.NormalizeFeature(hybridShapeExtrapol, "Extrapol");
			part.InWorkObject = hybridShapeExtrapol;
			hybridShapeFactory = part.HybridShapeFactory;
			originElements = part.OriginElements;
			iObject2 = (HybridShapePlaneExplicit)originElements.PlaneXY;
			ptRef = part.CreateReferenceFromObject(iObject2);
			HybridShapes hybridShapes17 = hybridShapes;
			iIndex = "Point.4";
			hybridShapePointOnPlane = (HybridShapePointOnPlane)CatiaCompat.GetHybridShape(hybridShapes17, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapePointOnPlane);
			Factory instance10 = hybridShapeFactory;
			array3 = new object[2] { ptRef, reference };
			object[] arguments10 = array3;
			array2 = new bool[2] { true, true };
			object obj10 = NewLateBinding.LateGet(instance10, null, "AddNewPlaneOffsetPt", arguments10, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapePlaneOffsetPt hybridShapePlaneOffsetPt = (HybridShapePlaneOffsetPt)obj10;
			body.InsertHybridShape(hybridShapePlaneOffsetPt);
			CatiaCompat.NormalizeFeature(hybridShapePlaneOffsetPt, "Plane");
			part.InWorkObject = hybridShapePlaneOffsetPt;
			reference2 = part.CreateReferenceFromObject(hybridShapePlaneOffsetPt);
			HybridShapes hybridShapes18 = hybridShapes;
			iIndex = "Extrapol.1";
			hybridShapeExtrapol = (HybridShapeExtrapol)CatiaCompat.GetHybridShape(hybridShapes18, ref iIndex);
			Reference reference3 = part.CreateReferenceFromObject(hybridShapeExtrapol);
			Factory instance11 = hybridShapeFactory;
			array3 = new object[2] { reference2, reference3 };
			object[] arguments11 = array3;
			array2 = new bool[2] { true, true };
			object obj11 = NewLateBinding.LateGet(instance11, null, "AddNewIntersection", arguments11, null, null, array2);
			if (array2[0])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeIntersection hybridShapeIntersection = (HybridShapeIntersection)obj11;
			hybridShapeIntersection.PointType = 0;
			body.InsertHybridShape(hybridShapeIntersection);
			CatiaCompat.NormalizeFeature(hybridShapeIntersection, "Intersect");
			part.InWorkObject = hybridShapeIntersection;
			Reference reference4 = part.CreateReferenceFromObject(hybridShapeIntersection);
			HybridShapePlaneExplicit iObject3 = (HybridShapePlaneExplicit)originElements.PlaneZX;
			Reference reference5 = part.CreateReferenceFromObject(iObject3);
			Factory instance12 = hybridShapeFactory;
			array3 = new object[2] { reference4, reference5 };
			object[] arguments12 = array3;
			array2 = new bool[2] { true, true };
			object obj12 = NewLateBinding.LateGet(instance12, null, "AddNewSymmetry", arguments12, null, null, array2);
			if (array2[0])
			{
				reference4 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference5 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeSymmetry hybridShapeSymmetry = (HybridShapeSymmetry)obj12;
			hybridShapeSymmetry.VolumeResult = false;
			body.InsertHybridShape(hybridShapeSymmetry);
			CatiaCompat.NormalizeFeature(hybridShapeSymmetry, "Symmetry");
			part.InWorkObject = hybridShapeSymmetry;
			Reference reference6 = part.CreateReferenceFromObject(hybridShapeIntersection);
			Reference reference7 = part.CreateReferenceFromObject(hybridShapeSymmetry);
			Factory instance13 = hybridShapeFactory;
			array3 = new object[2] { reference6, reference7 };
			object[] arguments13 = array3;
			array2 = new bool[2] { true, true };
			object obj13 = NewLateBinding.LateGet(instance13, null, "AddNewLinePtPt", arguments13, null, null, array2);
			if (array2[0])
			{
				reference6 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference7 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeLinePtPt = (HybridShapeLinePtPt)obj13;
			body.InsertHybridShape(hybridShapeLinePtPt);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt, "Line");
			part.InWorkObject = hybridShapeLinePtPt;
			HybridShapes hybridShapes19 = hybridShapes;
			iIndex = "Extrapol.1";
			hybridShapeExtrapol = (HybridShapeExtrapol)CatiaCompat.GetHybridShape(hybridShapes19, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapeExtrapol);
			HybridShapes hybridShapes20 = hybridShapes;
			iIndex = "Line.4";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes20, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			Factory instance14 = hybridShapeFactory;
			array3 = new object[3] { ptRef, reference, -1 };
			object[] arguments14 = array3;
			array2 = new bool[3] { true, true, false };
			object obj14 = NewLateBinding.LateGet(instance14, null, "AddNewHybridSplit", arguments14, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeSplit hybridShapeSplit = (HybridShapeSplit)obj14;
			Factory instance15 = hybridShapeFactory;
			array3 = new object[2] { ptRef, 0 };
			object[] arguments15 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance15, null, "GSMVisibility", arguments15, null, null, array2, true);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			body.InsertHybridShape(hybridShapeSplit);
			CatiaCompat.NormalizeFeature(hybridShapeSplit, "Split");
			part.InWorkObject = hybridShapeSplit;
			HybridShapes hybridShapes21 = hybridShapes;
			iIndex = "Split.1";
			hybridShapeSplit = (HybridShapeSplit)CatiaCompat.GetHybridShape(hybridShapes21, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapeSplit);
			HybridShapes hybridShapes22 = hybridShapes;
			iIndex = "Line.3";
			hybridShapeLinePtDir = (HybridShapeLinePtDir)CatiaCompat.GetHybridShape(hybridShapes22, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeLinePtDir);
			originElements = part.OriginElements;
			iObject2 = (HybridShapePlaneExplicit)originElements.PlaneYZ;
			reference2 = part.CreateReferenceFromObject(iObject2);
			hybridShapeFactory = part.HybridShapeFactory;
			Factory instance16 = hybridShapeFactory;
			array3 = new object[7] { ptRef, reference, reference2, 1.0, -1, -1, true };
			object[] arguments16 = array3;
			array2 = new bool[7] { true, true, true, false, false, false, false };
			object obj15 = NewLateBinding.LateGet(instance16, null, "AddNewCorner", arguments16, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			if (array2[2])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
			}
			HybridShapeCorner hybridShapeCorner = (HybridShapeCorner)obj15;
			hybridShapeCorner.DiscriminationIndex = 1;
			hybridShapeCorner.BeginOfCorner = 2;
			hybridShapeCorner.FirstTangentOrientation = -1;
			hybridShapeCorner.SecondTangentOrientation = -1;
			Factory instance17 = hybridShapeFactory;
			array3 = new object[2] { ptRef, 0 };
			object[] arguments17 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance17, null, "GSMVisibility", arguments17, null, null, array2, true);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			Factory instance18 = hybridShapeFactory;
			array3 = new object[2] { reference, 0 };
			object[] arguments18 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance18, null, "GSMVisibility", arguments18, null, null, array2, true);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			body.InsertHybridShape(hybridShapeCorner);
			CatiaCompat.NormalizeFeature(hybridShapeCorner, "Corner");
			part.InWorkObject = hybridShapeCorner;
			relations = part.Relations;
			HybridShapes hybridShapes23 = hybridShapes;
			iIndex = "Corner.1";
			hybridShapeCorner = (HybridShapeCorner)CatiaCompat.GetHybridShape(hybridShapes23, ref iIndex);
			length = hybridShapeCorner.Radius;
			Relations relations21 = relations;
			iFormulaBody = "Formula.19";
			iPartNumber = "";
			Length iOutputParameter15 = length;
			docType = "rc ";
			formula = CatiaCompat.CreateFormula(relations21, ref iFormulaBody, ref iPartNumber, iOutputParameter15, ref docType);
			Formula formula21 = formula;
			iFormulaBody = "Formula.19";
			formula21.Rename(ref iFormulaBody);
			hybridShapeFactory = part.HybridShapeFactory;
			ptRef = part.CreateReferenceFromObject(hybridShapeCorner);
			HybridShapes hybridShapes24 = hybridShapes;
			iIndex = "Plane.1";
			hybridShapePlaneNormal = (HybridShapePlaneNormal)CatiaCompat.GetHybridShape(hybridShapes24, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapePlaneNormal);
			Factory instance19 = hybridShapeFactory;
			array3 = new object[2] { ptRef, reference };
			object[] arguments19 = array3;
			array2 = new bool[2] { true, true };
			object obj16 = NewLateBinding.LateGet(instance19, null, "AddNewSymmetry", arguments19, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeSymmetry = (HybridShapeSymmetry)obj16;
			hybridShapeSymmetry.VolumeResult = false;
			body.InsertHybridShape(hybridShapeSymmetry);
			CatiaCompat.NormalizeFeature(hybridShapeSymmetry, "Symmetry");
			part.InWorkObject = hybridShapeSymmetry;
			hybridShapeFactory = part.HybridShapeFactory;
			originElements = part.OriginElements;
			iObject2 = (HybridShapePlaneExplicit)originElements.PlaneYZ;
			ptRef = part.CreateReferenceFromObject(iObject2);
			HybridShapes hybridShapes25 = hybridShapes;
			iIndex = "Symmetry.1";
			hybridShapeSymmetry = (HybridShapeSymmetry)CatiaCompat.GetHybridShape(hybridShapes25, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeSymmetry);
			Factory instance20 = hybridShapeFactory;
			array3 = new object[4] { ptRef, reference, 0.0, 6.0 };
			object[] arguments20 = array3;
			array2 = new bool[4] { true, true, false, false };
			object obj17 = NewLateBinding.LateGet(instance20, null, "AddNewPointOnPlaneWithReference", arguments20, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapePointOnPlane = (HybridShapePointOnPlane)obj17;
			body.InsertHybridShape(hybridShapePointOnPlane);
			CatiaCompat.NormalizeFeature(hybridShapePointOnPlane, "Point");
			part.InWorkObject = hybridShapePointOnPlane;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters30 = parameters;
			iIndex = "PartBody\\Point.6\\V";
			length = (Length)CatiaCompat.GetParameter(parameters30, ref iIndex);
			Relations relations22 = relations;
			iFormulaBody = "Formula.21";
			iPartNumber = "";
			Length iOutputParameter16 = length;
			docType = "3*m ";
			formula = CatiaCompat.CreateFormula(relations22, ref iFormulaBody, ref iPartNumber, iOutputParameter16, ref docType);
			Formula formula22 = formula;
			iFormulaBody = "Formula.21";
			formula22.Rename(ref iFormulaBody);
			reference2 = part.CreateReferenceFromObject(iObject2);
			HybridShapes hybridShapes26 = hybridShapes;
			iIndex = "Symmetry.2";
			HybridShapeSymmetry iObjectContext = (HybridShapeSymmetry)CatiaCompat.GetHybridShape(hybridShapes26, ref iIndex);
			Part part2 = part;
			iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMSymmetry.2;(Brp:(GSMSplit.1;(Brp:(GSMLine.2);Brp:(GSMLine.4)))));None:(Limits1:();Limits2:();+1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			reference3 = part2.CreateReferenceFromBRepName(ref iFormulaBody, iObjectContext);
			Factory instance21 = hybridShapeFactory;
			array3 = new object[4] { reference2, reference3, 0.0, 6.0 };
			object[] arguments21 = array3;
			array2 = new bool[4] { true, true, false, false };
			object obj18 = NewLateBinding.LateGet(instance21, null, "AddNewPointOnPlaneWithReference", arguments21, null, null, array2);
			if (array2[0])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapePointOnPlane hybridShapePointOnPlane2 = (HybridShapePointOnPlane)obj18;
			body.InsertHybridShape(hybridShapePointOnPlane2);
			CatiaCompat.NormalizeFeature(hybridShapePointOnPlane2, "Point");
			part.InWorkObject = hybridShapePointOnPlane2;
			relations3 = part.Relations;
			parameters3 = part.Parameters;
			Parameters parameters31 = parameters3;
			iIndex = "PartBody\\Point.7\\V";
			length5 = (Length)CatiaCompat.GetParameter(parameters31, ref iIndex);
			Relations relations23 = relations3;
			iFormulaBody = "Formula.22";
			iPartNumber = "";
			Length iOutputParameter17 = length5;
			docType = "3*m ";
			formula3 = CatiaCompat.CreateFormula(relations23, ref iFormulaBody, ref iPartNumber, iOutputParameter17, ref docType);
			Formula formula23 = formula3;
			iFormulaBody = "Formula.22";
			formula23.Rename(ref iFormulaBody);
			reference4 = part.CreateReferenceFromObject(hybridShapePointOnPlane2);
			Part part3 = part;
			iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMSymmetry.2;(Brp:(GSMSplit.1;(Brp:(GSMLine.2);Brp:(GSMLine.4)))));None:(Limits1:();Limits2:();+1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			reference5 = part3.CreateReferenceFromBRepName(ref iFormulaBody, iObjectContext);
			Factory instance22 = hybridShapeFactory;
			array3 = new object[2] { reference4, reference5 };
			object[] arguments22 = array3;
			array2 = new bool[2] { true, true };
			object obj19 = NewLateBinding.LateGet(instance22, null, "AddNewLinePtPt", arguments22, null, null, array2);
			if (array2[0])
			{
				reference4 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference5 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeLinePtPt = (HybridShapeLinePtPt)obj19;
			body.InsertHybridShape(hybridShapeLinePtPt);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt, "Line");
			part.InWorkObject = hybridShapeLinePtPt;
			reference6 = part.CreateReferenceFromObject(hybridShapePointOnPlane2);
			reference7 = part.CreateReferenceFromObject(hybridShapePointOnPlane);
			Factory instance23 = hybridShapeFactory;
			array3 = new object[2] { reference6, reference7 };
			object[] arguments23 = array3;
			array2 = new bool[2] { true, true };
			object obj20 = NewLateBinding.LateGet(instance23, null, "AddNewLinePtPt", arguments23, null, null, array2);
			if (array2[0])
			{
				reference6 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference7 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeLinePtPt hybridShapeLinePtPt2 = (HybridShapeLinePtPt)obj20;
			body.InsertHybridShape(hybridShapeLinePtPt2);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt2, "Line");
			part.InWorkObject = hybridShapeLinePtPt2;
			hybridShapeFactory = part.HybridShapeFactory;
			hybridShapePointCoord = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 0.0, 0.0, 0.0 }, null, null, null);
			bodies = part.Bodies;
			Bodies bodies3 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies3, ref iIndex);
			body.InsertHybridShape(hybridShapePointCoord);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord, "Point");
			part.InWorkObject = hybridShapePointCoord;
			ptRef = part.CreateReferenceFromObject(hybridShapePointCoord);
			hybridShapeDirection = (HybridShapeDirection)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewDirectionByCoord", new object[3] { 1.0, 0.0, 0.0 }, null, null, null);
			Factory instance24 = hybridShapeFactory;
			array3 = new object[5] { ptRef, hybridShapeDirection, 0.0, 20.0, false };
			object[] arguments24 = array3;
			array2 = new bool[5] { true, true, false, false, false };
			object obj21 = NewLateBinding.LateGet(instance24, null, "AddNewLinePtDir", arguments24, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				hybridShapeDirection = (HybridShapeDirection)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(HybridShapeDirection));
			}
			hybridShapeLinePtDir = (HybridShapeLinePtDir)obj21;
			body.InsertHybridShape(hybridShapeLinePtDir);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtDir, "Line");
			part.InWorkObject = hybridShapeLinePtDir;
			hybridShapeFactory = part.HybridShapeFactory;
			bodies = part.Bodies;
			Bodies bodies4 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies4, ref iIndex);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes27 = hybridShapes;
			iIndex = "Line.7";
			hybridShapeLinePtDir = (HybridShapeLinePtDir)CatiaCompat.GetHybridShape(hybridShapes27, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapeLinePtDir);
			HybridShapes hybridShapes28 = hybridShapes;
			iIndex = "Point.8";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes28, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapePointCoord);
			Factory instance25 = hybridShapeFactory;
			array3 = new object[2] { ptRef, reference };
			object[] arguments25 = array3;
			array2 = new bool[2] { true, true };
			object obj22 = NewLateBinding.LateGet(instance25, null, "AddNewPlaneNormal", arguments25, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapePlaneNormal = (HybridShapePlaneNormal)obj22;
			body.InsertHybridShape(hybridShapePlaneNormal);
			CatiaCompat.NormalizeFeature(hybridShapePlaneNormal, "Plane");
			part.InWorkObject = hybridShapePlaneNormal;
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapes hybridShapes29 = hybridShapes;
			iIndex = "Plane.2";
			hybridShapePlaneOffsetPt = (HybridShapePlaneOffsetPt)CatiaCompat.GetHybridShape(hybridShapes29, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapePlaneOffsetPt);
			HybridShapes hybridShapes30 = hybridShapes;
			iIndex = "Point.6";
			hybridShapePointOnPlane = (HybridShapePointOnPlane)CatiaCompat.GetHybridShape(hybridShapes30, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapePointOnPlane);
			Factory instance26 = hybridShapeFactory;
			array3 = new object[2] { ptRef, reference };
			object[] arguments26 = array3;
			array2 = new bool[2] { true, true };
			object obj23 = NewLateBinding.LateGet(instance26, null, "AddNewPlaneOffsetPt", arguments26, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapePlaneOffsetPt hybridShapePlaneOffsetPt2 = (HybridShapePlaneOffsetPt)obj23;
			bodies = part.Bodies;
			Bodies bodies5 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies5, ref iIndex);
			body.InsertHybridShape(hybridShapePlaneOffsetPt2);
			CatiaCompat.NormalizeFeature(hybridShapePlaneOffsetPt2, "Plane");
			part.InWorkObject = hybridShapePlaneOffsetPt2;
			productDocument = (ProductDocument)application.ActiveDocument;
			product = productDocument.Product;
			products = product.Products;
			Products products3 = products;
			iFormulaBody = "Part";
			iPartNumber = "";
			product3 = products3.AddNewComponent(ref iFormulaBody, ref iPartNumber);
			Move move = product3.Move;
			move = move.MovableObject;
			double[] array4 = new double[12]
			{
				1.0, 0.0, 0.0, 0.0, 1.0, 0.0, 0.0, 0.0, 1.0, 0.0,
				0.0, 0.0
			};
			documents = application.Documents;
			Documents documents4 = documents;
			iIndex = "Part1.CATPart";
			partDocument = (PartDocument)documents4.Item(ref iIndex);
			part = partDocument.Part;
			documents = application.Documents;
			Documents documents5 = documents;
			iIndex = "Part1.CATPart";
			partDocument = (PartDocument)documents5.Item(ref iIndex);
			PartDocument partDocument2 = partDocument;
			iFormulaBody = "Part1";
			product = (Product)partDocument2.GetItem(ref iFormulaBody);
			Product product4 = product;
			iFormulaBody = "Rack";
			product4.set_PartNumber(ref iFormulaBody);
			part = partDocument.Part;
			parameters = part.Parameters;
			Parameters parameters32 = parameters;
			iFormulaBody = "";
			iPartNumber = "LENGTH";
			length = (Length)parameters32.CreateDimension(ref iFormulaBody, ref iPartNumber, 0.0);
			Length length15 = length;
			iFormulaBody = "m";
			length15.Rename(ref iFormulaBody);
			length.Value = MeowFoundations.ParseDouble(MyProject.Forms.SPF1.TextBoxRackm.Text);
			parameters3 = part.Parameters;
			Parameters parameters33 = parameters3;
			iFormulaBody = "";
			iPartNumber = "ANGLE";
			dimension = parameters33.CreateDimension(ref iFormulaBody, ref iPartNumber, 0.0);
			Dimension dimension5 = dimension;
			iFormulaBody = "a";
			dimension5.Rename(ref iFormulaBody);
			dimension.Value = 20.0;
			parameters5 = part.Parameters;
			Parameters parameters34 = parameters5;
			iFormulaBody = "";
			intParam = parameters34.CreateInteger(ref iFormulaBody, 0);
			IntParam intParam3 = intParam;
			iFormulaBody = "Z";
			intParam3.Rename(ref iFormulaBody);
			intParam.Value = MeowFoundations.ParseInt(MyProject.Forms.SPF1.TextBoxRackZ1.Text);
			parameters = part.Parameters;
			Parameters parameters35 = parameters;
			iFormulaBody = "";
			realParam = parameters35.CreateReal(ref iFormulaBody, 0.0);
			RealParam realParam4 = realParam;
			iFormulaBody = "N";
			realParam4.Rename(ref iFormulaBody);
			realParam.Value = MeowFoundations.ParseDouble(MyProject.Forms.SPF1.TextBoxRackN.Text);
			parameters8 = part.Parameters;
			Parameters parameters36 = parameters8;
			iFormulaBody = "";
			iPartNumber = "LENGTH";
			length3 = (Length)parameters36.CreateDimension(ref iFormulaBody, ref iPartNumber, MeowFoundations.ParseDouble(MyProject.Forms.SPF1.TextBoxRackThick.Text));
			Length length16 = length3;
			iFormulaBody = "thick";
			length16.Rename(ref iFormulaBody);
			parameters10 = part.Parameters;
			Parameters parameters37 = parameters10;
			iFormulaBody = "";
			iPartNumber = "LENGTH";
			length5 = (Length)parameters37.CreateDimension(ref iFormulaBody, ref iPartNumber, 0.0);
			Length length17 = length5;
			iFormulaBody = "rp";
			length17.Rename(ref iFormulaBody);
			relations = part.Relations;
			Relations relations24 = relations;
			iFormulaBody = "Formula.1";
			iPartNumber = "";
			Length iOutputParameter18 = length5;
			docType = "m *Z /2";
			formula = CatiaCompat.CreateFormula(relations24, ref iFormulaBody, ref iPartNumber, iOutputParameter18, ref docType);
			Formula formula24 = formula;
			iFormulaBody = "Formula.1";
			formula24.Rename(ref iFormulaBody);
			parameters12 = part.Parameters;
			Parameters parameters38 = parameters12;
			iFormulaBody = "";
			iPartNumber = "LENGTH";
			length7 = (Length)parameters38.CreateDimension(ref iFormulaBody, ref iPartNumber, 0.0);
			Length length18 = length7;
			iFormulaBody = "ra";
			length18.Rename(ref iFormulaBody);
			relations3 = part.Relations;
			Relations relations25 = relations3;
			iFormulaBody = "Formula.2";
			iPartNumber = "";
			Length iOutputParameter19 = length7;
			docType = "rp +m ";
			formula3 = CatiaCompat.CreateFormula(relations25, ref iFormulaBody, ref iPartNumber, iOutputParameter19, ref docType);
			Formula formula25 = formula3;
			iFormulaBody = "Formula.2";
			formula25.Rename(ref iFormulaBody);
			parameters14 = part.Parameters;
			Parameters parameters39 = parameters14;
			iFormulaBody = "";
			iPartNumber = "LENGTH";
			length9 = (Length)parameters39.CreateDimension(ref iFormulaBody, ref iPartNumber, 0.0);
			Length length19 = length9;
			iFormulaBody = "rb";
			length19.Rename(ref iFormulaBody);
			relations5 = part.Relations;
			Relations relations26 = relations5;
			iFormulaBody = "Formula.3";
			iPartNumber = "";
			Length iOutputParameter20 = length9;
			docType = "rp *cos(a )";
			formula5 = CatiaCompat.CreateFormula(relations26, ref iFormulaBody, ref iPartNumber, iOutputParameter20, ref docType);
			Formula formula26 = formula5;
			iFormulaBody = "Formula.3";
			formula26.Rename(ref iFormulaBody);
			parameters16 = part.Parameters;
			Parameters parameters40 = parameters16;
			iFormulaBody = "";
			iPartNumber = "LENGTH";
			length11 = (Length)parameters40.CreateDimension(ref iFormulaBody, ref iPartNumber, 0.0);
			Length length20 = length11;
			iFormulaBody = "rf";
			length20.Rename(ref iFormulaBody);
			relations7 = part.Relations;
			Relations relations27 = relations7;
			iFormulaBody = "Formula.4";
			iPartNumber = "";
			Length iOutputParameter21 = length11;
			docType = "rp -1.25*m ";
			formula7 = CatiaCompat.CreateFormula(relations27, ref iFormulaBody, ref iPartNumber, iOutputParameter21, ref docType);
			Formula formula27 = formula7;
			iFormulaBody = "Formula.4";
			formula27.Rename(ref iFormulaBody);
			parameters18 = part.Parameters;
			Parameters parameters41 = parameters18;
			iFormulaBody = "";
			iPartNumber = "LENGTH";
			length13 = (Length)parameters41.CreateDimension(ref iFormulaBody, ref iPartNumber, 0.0);
			Length length21 = length13;
			iFormulaBody = "rc";
			length21.Rename(ref iFormulaBody);
			relations9 = part.Relations;
			Relations relations28 = relations9;
			iFormulaBody = "Formula.5";
			iPartNumber = "";
			Length iOutputParameter22 = length13;
			docType = "m *0.38";
			formula9 = CatiaCompat.CreateFormula(relations28, ref iFormulaBody, ref iPartNumber, iOutputParameter22, ref docType);
			Formula formula28 = formula9;
			iFormulaBody = "Formula.5";
			formula28.Rename(ref iFormulaBody);
			parameters20 = part.Parameters;
			Parameters parameters42 = parameters20;
			iFormulaBody = "";
			realParam = parameters42.CreateReal(ref iFormulaBody, 0.0);
			RealParam realParam5 = realParam;
			iFormulaBody = "c";
			realParam5.Rename(ref iFormulaBody);
			relations11 = part.Relations;
			Relations relations29 = relations11;
			iFormulaBody = "Formula.19";
			iPartNumber = "";
			RealParam iOutputParameter23 = realParam;
			docType = "sqrt(1/(cos(a)*cos(a))-1)/PI";
			formula11 = CatiaCompat.CreateFormula(relations29, ref iFormulaBody, ref iPartNumber, iOutputParameter23, ref docType);
			Formula formula29 = formula11;
			iFormulaBody = "Formula.19";
			formula29.Rename(ref iFormulaBody);
			part = partDocument.Part;
			parameters = part.Parameters;
			Parameters parameters43 = parameters;
			iFormulaBody = "";
			iPartNumber = "ANGLE";
			dimension3 = parameters43.CreateDimension(ref iFormulaBody, ref iPartNumber, 0.0);
			Dimension dimension6 = dimension3;
			iFormulaBody = "phi";
			dimension6.Rename(ref iFormulaBody);
			relations = part.Relations;
			Relations relations30 = relations;
			iFormulaBody = "Formula.10";
			iPartNumber = "";
			Dimension iOutputParameter24 = dimension3;
			docType = "atan((Relations\\Yd .Evaluate(c))/(Relations\\zd.Evaluate(c)))+90deg/Z";
			formula = CatiaCompat.CreateFormula(relations30, ref iFormulaBody, ref iPartNumber, iOutputParameter24, ref docType);
			Formula formula30 = formula;
			iFormulaBody = "Formula.10";
			formula30.Rename(ref iFormulaBody);
			hybridShapeFactory = part.HybridShapeFactory;
			hybridShapePointCoord = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 0.0, 0.0, 0.0 }, null, null, null);
			bodies = part.Bodies;
			Bodies bodies6 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies6, ref iIndex);
			body.InsertHybridShape(hybridShapePointCoord);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord, "Point");
			part.InWorkObject = hybridShapePointCoord;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters44 = parameters;
			iIndex = "PartBody\\Point.1\\Y";
			length = (Length)CatiaCompat.GetParameter(parameters44, ref iIndex);
			Relations relations31 = relations;
			iFormulaBody = "Formula.9";
			iPartNumber = "";
			Length iOutputParameter25 = length;
			docType = "- m * PI / 4";
			formula = CatiaCompat.CreateFormula(relations31, ref iFormulaBody, ref iPartNumber, iOutputParameter25, ref docType);
			Formula formula31 = formula;
			iFormulaBody = "Formula.9";
			formula31.Rename(ref iFormulaBody);
			relations3 = part.Relations;
			parameters3 = part.Parameters;
			Parameters parameters45 = parameters3;
			iIndex = "PartBody\\Point.1\\Z";
			length5 = (Length)CatiaCompat.GetParameter(parameters45, ref iIndex);
			Relations relations32 = relations3;
			iFormulaBody = "Formula.10";
			iPartNumber = "";
			Length iOutputParameter26 = length5;
			docType = "rp ";
			formula3 = CatiaCompat.CreateFormula(relations32, ref iFormulaBody, ref iPartNumber, iOutputParameter26, ref docType);
			Formula formula32 = formula3;
			iFormulaBody = "Formula.10";
			formula32.Rename(ref iFormulaBody);
			hybridShapeFactory = part.HybridShapeFactory;
			hybridShapePointCoord = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 0.0, -2.0, 0.0 }, null, null, null);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes31 = hybridShapes;
			iIndex = "Point.1";
			iObject = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes31, ref iIndex);
			ptRef = part.CreateReferenceFromObject(iObject);
			hybridShapePointCoord.PtRef = ptRef;
			body.InsertHybridShape(hybridShapePointCoord);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord, "Point");
			part.InWorkObject = hybridShapePointCoord;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters46 = parameters;
			iIndex = "PartBody\\Point.2\\Y";
			length = (Length)CatiaCompat.GetParameter(parameters46, ref iIndex);
			Relations relations33 = relations;
			iFormulaBody = "Formula.11";
			iPartNumber = "";
			Length iOutputParameter27 = length;
			docType = "- m * PI / 2";
			formula = CatiaCompat.CreateFormula(relations33, ref iFormulaBody, ref iPartNumber, iOutputParameter27, ref docType);
			Formula formula33 = formula;
			iFormulaBody = "Formula.11";
			formula33.Rename(ref iFormulaBody);
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapes hybridShapes32 = hybridShapes;
			iIndex = "Point.1";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes32, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapePointCoord);
			HybridShapes hybridShapes33 = hybridShapes;
			iIndex = "Point.2";
			iObject = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes33, ref iIndex);
			reference = part.CreateReferenceFromObject(iObject);
			Factory instance27 = hybridShapeFactory;
			array3 = new object[2] { ptRef, reference };
			object[] arguments27 = array3;
			array2 = new bool[2] { true, true };
			object obj24 = NewLateBinding.LateGet(instance27, null, "AddNewLinePtPt", arguments27, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeLinePtPt = (HybridShapeLinePtPt)obj24;
			body.InsertHybridShape(hybridShapeLinePtPt);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt, "Line");
			part.InWorkObject = hybridShapeLinePtPt;
			HybridShapes hybridShapes34 = hybridShapes;
			iIndex = "Line.1";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes34, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			hybridShapeFactory = part.HybridShapeFactory;
			Factory instance28 = hybridShapeFactory;
			array3 = new object[3] { ptRef, 0.5, false };
			object[] arguments28 = array3;
			array2 = new bool[3] { true, false, false };
			object obj25 = NewLateBinding.LateGet(instance28, null, "AddNewPointOnCurveFromPercent", arguments28, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			hybridShapePointOnCurve = (HybridShapePointOnCurve)obj25;
			body.InsertHybridShape(hybridShapePointOnCurve);
			CatiaCompat.NormalizeFeature(hybridShapePointOnCurve, "Point");
			part.InWorkObject = hybridShapePointOnCurve;
			reference = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			reference2 = part.CreateReferenceFromObject(hybridShapePointOnCurve);
			Factory instance29 = hybridShapeFactory;
			array3 = new object[2] { reference, reference2 };
			object[] arguments29 = array3;
			array2 = new bool[2] { true, true };
			object obj26 = NewLateBinding.LateGet(instance29, null, "AddNewPlaneNormal", arguments29, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapePlaneNormal = (HybridShapePlaneNormal)obj26;
			body.InsertHybridShape(hybridShapePlaneNormal);
			CatiaCompat.NormalizeFeature(hybridShapePlaneNormal, "Plane");
			part.InWorkObject = hybridShapePlaneNormal;
			part.Update();
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapes hybridShapes35 = hybridShapes;
			iIndex = "Plane.1";
			hybridShapePlaneNormal = (HybridShapePlaneNormal)CatiaCompat.GetHybridShape(hybridShapes35, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapePlaneNormal);
			HybridShapes hybridShapes36 = hybridShapes;
			iIndex = "Point.1";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes36, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapePointCoord);
			Factory instance30 = hybridShapeFactory;
			array3 = new object[4] { ptRef, reference, 0.0, 2.0 };
			object[] arguments30 = array3;
			array2 = new bool[4] { true, true, false, false };
			object obj27 = NewLateBinding.LateGet(instance30, null, "AddNewPointOnPlaneWithReference", arguments30, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapePointOnPlane = (HybridShapePointOnPlane)obj27;
			body.InsertHybridShape(hybridShapePointOnPlane);
			CatiaCompat.NormalizeFeature(hybridShapePointOnPlane, "Point");
			part.InWorkObject = hybridShapePointOnPlane;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters47 = parameters;
			iIndex = "PartBody\\Point.4\\V";
			length = (Length)CatiaCompat.GetParameter(parameters47, ref iIndex);
			Relations relations34 = relations;
			iFormulaBody = "Formula.13";
			iPartNumber = "";
			Length iOutputParameter28 = length;
			docType = "m";
			formula = CatiaCompat.CreateFormula(relations34, ref iFormulaBody, ref iPartNumber, iOutputParameter28, ref docType);
			Formula formula34 = formula;
			iFormulaBody = "Formula.13";
			formula34.Rename(ref iFormulaBody);
			HybridShapes hybridShapes37 = hybridShapes;
			iIndex = "Plane.1";
			hybridShapePlaneNormal = (HybridShapePlaneNormal)CatiaCompat.GetHybridShape(hybridShapes37, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapePlaneNormal);
			HybridShapes hybridShapes38 = hybridShapes;
			iIndex = "Point.1";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes38, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapePointCoord);
			Factory instance31 = hybridShapeFactory;
			array3 = new object[4] { ptRef, reference, 0.0, -2.0 };
			object[] arguments31 = array3;
			array2 = new bool[4] { true, true, false, false };
			object obj28 = NewLateBinding.LateGet(instance31, null, "AddNewPointOnPlaneWithReference", arguments31, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapePointOnPlane = (HybridShapePointOnPlane)obj28;
			body.InsertHybridShape(hybridShapePointOnPlane);
			CatiaCompat.NormalizeFeature(hybridShapePointOnPlane, "Point");
			part.InWorkObject = hybridShapePointOnPlane;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters48 = parameters;
			iIndex = "PartBody\\Point.5\\V";
			length = (Length)CatiaCompat.GetParameter(parameters48, ref iIndex);
			Relations relations35 = relations;
			iFormulaBody = "Formula.14";
			iPartNumber = "";
			Length iOutputParameter29 = length;
			docType = "-1.25*m ";
			formula = CatiaCompat.CreateFormula(relations35, ref iFormulaBody, ref iPartNumber, iOutputParameter29, ref docType);
			Formula formula35 = formula;
			iFormulaBody = "Formula.14";
			formula35.Rename(ref iFormulaBody);
			HybridShapes hybridShapes39 = hybridShapes;
			iIndex = "Line.1";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes39, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			originElements = part.OriginElements;
			iObject2 = (HybridShapePlaneExplicit)originElements.PlaneYZ;
			reference = part.CreateReferenceFromObject(iObject2);
			HybridShapes hybridShapes40 = hybridShapes;
			iIndex = "Point.1";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes40, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapePointCoord);
			Factory instance32 = hybridShapeFactory;
			array3 = new object[8] { ptRef, reference, reference2, false, 0.0, 20.0, 70.0, true };
			object[] arguments32 = array3;
			array2 = new bool[8] { true, true, true, false, false, false, false, false };
			object obj29 = NewLateBinding.LateGet(instance32, null, "AddNewLineAngle", arguments32, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			if (array2[2])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
			}
			hybridShapeLineAngle = (HybridShapeLineAngle)obj29;
			body.InsertHybridShape(hybridShapeLineAngle);
			CatiaCompat.NormalizeFeature(hybridShapeLineAngle, "Line");
			part.InWorkObject = hybridShapeLineAngle;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters49 = parameters;
			iIndex = "PartBody\\Line.2\\End";
			length = (Length)CatiaCompat.GetParameter(parameters49, ref iIndex);
			Relations relations36 = relations;
			iFormulaBody = "Formula.16";
			iPartNumber = "";
			Length iOutputParameter30 = length;
			docType = "2*m ";
			formula = CatiaCompat.CreateFormula(relations36, ref iFormulaBody, ref iPartNumber, iOutputParameter30, ref docType);
			Formula formula36 = formula;
			iFormulaBody = "Formula.16";
			formula36.Rename(ref iFormulaBody);
			HybridShapes hybridShapes41 = hybridShapes;
			iIndex = "Point.5";
			hybridShapePointOnPlane = (HybridShapePointOnPlane)CatiaCompat.GetHybridShape(hybridShapes41, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapePointOnPlane);
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapes hybridShapes42 = hybridShapes;
			iIndex = "Line.1";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes42, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			Factory instance33 = hybridShapeFactory;
			array3 = new object[1] { reference };
			object[] arguments33 = array3;
			array2 = new bool[1] { true };
			object obj30 = NewLateBinding.LateGet(instance33, null, "AddNewDirection", arguments33, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			hybridShapeDirection = (HybridShapeDirection)obj30;
			Factory instance34 = hybridShapeFactory;
			array3 = new object[5] { ptRef, hybridShapeDirection, 0.0, 20.0, true };
			object[] arguments34 = array3;
			array2 = new bool[5] { true, true, false, false, false };
			object obj31 = NewLateBinding.LateGet(instance34, null, "AddNewLinePtDir", arguments34, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				hybridShapeDirection = (HybridShapeDirection)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(HybridShapeDirection));
			}
			hybridShapeLinePtDir = (HybridShapeLinePtDir)obj31;
			body.InsertHybridShape(hybridShapeLinePtDir);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtDir, "Line");
			part.InWorkObject = hybridShapeLinePtDir;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters50 = parameters;
			iIndex = "PartBody\\Line.3\\End";
			length = (Length)CatiaCompat.GetParameter(parameters50, ref iIndex);
			Relations relations37 = relations;
			iFormulaBody = "Formula.17";
			iPartNumber = "";
			Length iOutputParameter31 = length;
			docType = "m ";
			formula = CatiaCompat.CreateFormula(relations37, ref iFormulaBody, ref iPartNumber, iOutputParameter31, ref docType);
			Formula formula37 = formula;
			iFormulaBody = "Formula.17";
			formula37.Rename(ref iFormulaBody);
			HybridShapes hybridShapes43 = hybridShapes;
			iIndex = "Point.1";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes43, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapePointCoord);
			HybridShapes hybridShapes44 = hybridShapes;
			iIndex = "Line.2";
			hybridShapeLineAngle = (HybridShapeLineAngle)CatiaCompat.GetHybridShape(hybridShapes44, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeLineAngle);
			HybridShapes hybridShapes45 = hybridShapes;
			iIndex = "Line.3";
			hybridShapeLinePtDir = (HybridShapeLinePtDir)CatiaCompat.GetHybridShape(hybridShapes45, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapeLinePtDir);
			Factory instance35 = hybridShapeFactory;
			array3 = new object[3] { ptRef, reference, reference2 };
			object[] arguments35 = array3;
			array2 = new bool[3] { true, true, true };
			object obj32 = NewLateBinding.LateGet(instance35, null, "AddNewExtrapolUntil", arguments35, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			if (array2[2])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
			}
			hybridShapeExtrapol = (HybridShapeExtrapol)obj32;
			CatiaCompat.SafeLateSet(hybridShapeExtrapol, "ContinuityType", 0);
			CatiaCompat.SafeLateSet(hybridShapeExtrapol, "BorderType", 1);
			CatiaCompat.SafeLateSet(hybridShapeExtrapol, "LimitType", 1);
			CatiaCompat.SetExtrapolAssemble(hybridShapeExtrapol, true);
			CatiaCompat.SafeLateSet(hybridShapeExtrapol, "PropagationMode", 0);
			CatiaCompat.SafeLateSet(hybridShapeExtrapol, "ExtendEdgesMode", false);
			CatiaCompat.SafeLateSet(hybridShapeExtrapol, "ConstantLengthMode", false);
			body.InsertHybridShape(hybridShapeExtrapol);
			CatiaCompat.NormalizeFeature(hybridShapeExtrapol, "Extrapol");
			part.InWorkObject = hybridShapeExtrapol;
			hybridShapeFactory = part.HybridShapeFactory;
			originElements = part.OriginElements;
			iObject2 = (HybridShapePlaneExplicit)originElements.PlaneXY;
			ptRef = part.CreateReferenceFromObject(iObject2);
			HybridShapes hybridShapes46 = hybridShapes;
			iIndex = "Point.4";
			hybridShapePointOnPlane = (HybridShapePointOnPlane)CatiaCompat.GetHybridShape(hybridShapes46, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapePointOnPlane);
			Factory instance36 = hybridShapeFactory;
			array3 = new object[2] { ptRef, reference };
			object[] arguments36 = array3;
			array2 = new bool[2] { true, true };
			object obj33 = NewLateBinding.LateGet(instance36, null, "AddNewPlaneOffsetPt", arguments36, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapePlaneOffsetPt = (HybridShapePlaneOffsetPt)obj33;
			body.InsertHybridShape(hybridShapePlaneOffsetPt);
			CatiaCompat.NormalizeFeature(hybridShapePlaneOffsetPt, "Plane");
			part.InWorkObject = hybridShapePlaneOffsetPt;
			reference2 = part.CreateReferenceFromObject(hybridShapePlaneOffsetPt);
			HybridShapes hybridShapes47 = hybridShapes;
			iIndex = "Extrapol.1";
			hybridShapeExtrapol = (HybridShapeExtrapol)CatiaCompat.GetHybridShape(hybridShapes47, ref iIndex);
			reference3 = part.CreateReferenceFromObject(hybridShapeExtrapol);
			Factory instance37 = hybridShapeFactory;
			array3 = new object[2] { reference2, reference3 };
			object[] arguments37 = array3;
			array2 = new bool[2] { true, true };
			object obj34 = NewLateBinding.LateGet(instance37, null, "AddNewIntersection", arguments37, null, null, array2);
			if (array2[0])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeIntersection = (HybridShapeIntersection)obj34;
			hybridShapeIntersection.PointType = 0;
			body.InsertHybridShape(hybridShapeIntersection);
			CatiaCompat.NormalizeFeature(hybridShapeIntersection, "Intersect");
			part.InWorkObject = hybridShapeIntersection;
			reference4 = part.CreateReferenceFromObject(hybridShapeIntersection);
			iObject3 = (HybridShapePlaneExplicit)originElements.PlaneZX;
			reference5 = part.CreateReferenceFromObject(iObject3);
			Factory instance38 = hybridShapeFactory;
			array3 = new object[2] { reference4, reference5 };
			object[] arguments38 = array3;
			array2 = new bool[2] { true, true };
			object obj35 = NewLateBinding.LateGet(instance38, null, "AddNewSymmetry", arguments38, null, null, array2);
			if (array2[0])
			{
				reference4 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference5 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeSymmetry = (HybridShapeSymmetry)obj35;
			hybridShapeSymmetry.VolumeResult = false;
			body.InsertHybridShape(hybridShapeSymmetry);
			CatiaCompat.NormalizeFeature(hybridShapeSymmetry, "Symmetry");
			part.InWorkObject = hybridShapeSymmetry;
			reference6 = part.CreateReferenceFromObject(hybridShapeIntersection);
			reference7 = part.CreateReferenceFromObject(hybridShapeSymmetry);
			Factory instance39 = hybridShapeFactory;
			array3 = new object[2] { reference6, reference7 };
			object[] arguments39 = array3;
			array2 = new bool[2] { true, true };
			object obj36 = NewLateBinding.LateGet(instance39, null, "AddNewLinePtPt", arguments39, null, null, array2);
			if (array2[0])
			{
				reference6 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference7 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeLinePtPt = (HybridShapeLinePtPt)obj36;
			body.InsertHybridShape(hybridShapeLinePtPt);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt, "Line");
			part.InWorkObject = hybridShapeLinePtPt;
			HybridShapes hybridShapes48 = hybridShapes;
			iIndex = "Extrapol.1";
			hybridShapeExtrapol = (HybridShapeExtrapol)CatiaCompat.GetHybridShape(hybridShapes48, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapeExtrapol);
			HybridShapes hybridShapes49 = hybridShapes;
			iIndex = "Line.4";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes49, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			Factory instance40 = hybridShapeFactory;
			array3 = new object[3] { ptRef, reference, -1 };
			object[] arguments40 = array3;
			array2 = new bool[3] { true, true, false };
			object obj37 = NewLateBinding.LateGet(instance40, null, "AddNewHybridSplit", arguments40, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeSplit = (HybridShapeSplit)obj37;
			Factory instance41 = hybridShapeFactory;
			array3 = new object[2] { ptRef, 0 };
			object[] arguments41 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance41, null, "GSMVisibility", arguments41, null, null, array2, true);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			body.InsertHybridShape(hybridShapeSplit);
			CatiaCompat.NormalizeFeature(hybridShapeSplit, "Split");
			part.InWorkObject = hybridShapeSplit;
			HybridShapes hybridShapes50 = hybridShapes;
			iIndex = "Split.1";
			hybridShapeSplit = (HybridShapeSplit)CatiaCompat.GetHybridShape(hybridShapes50, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapeSplit);
			HybridShapes hybridShapes51 = hybridShapes;
			iIndex = "Line.3";
			hybridShapeLinePtDir = (HybridShapeLinePtDir)CatiaCompat.GetHybridShape(hybridShapes51, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeLinePtDir);
			originElements = part.OriginElements;
			iObject2 = (HybridShapePlaneExplicit)originElements.PlaneYZ;
			reference2 = part.CreateReferenceFromObject(iObject2);
			hybridShapeFactory = part.HybridShapeFactory;
			Factory instance42 = hybridShapeFactory;
			array3 = new object[7] { ptRef, reference, reference2, 1.0, -1, -1, true };
			object[] arguments42 = array3;
			array2 = new bool[7] { true, true, true, false, false, false, false };
			object obj38 = NewLateBinding.LateGet(instance42, null, "AddNewCorner", arguments42, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			if (array2[2])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
			}
			hybridShapeCorner = (HybridShapeCorner)obj38;
			hybridShapeCorner.DiscriminationIndex = 1;
			hybridShapeCorner.BeginOfCorner = 2;
			hybridShapeCorner.FirstTangentOrientation = -1;
			hybridShapeCorner.SecondTangentOrientation = -1;
			body.InsertHybridShape(hybridShapeCorner);
			CatiaCompat.NormalizeFeature(hybridShapeCorner, "Corner");
			part.InWorkObject = hybridShapeCorner;
			relations = part.Relations;
			HybridShapes hybridShapes52 = hybridShapes;
			iIndex = "Corner.1";
			hybridShapeCorner = (HybridShapeCorner)CatiaCompat.GetHybridShape(hybridShapes52, ref iIndex);
			length = hybridShapeCorner.Radius;
			Relations relations38 = relations;
			iFormulaBody = "Formula.19";
			iPartNumber = "";
			Length iOutputParameter32 = length;
			docType = "rc ";
			formula = CatiaCompat.CreateFormula(relations38, ref iFormulaBody, ref iPartNumber, iOutputParameter32, ref docType);
			Formula formula38 = formula;
			iFormulaBody = "Formula.19";
			formula38.Rename(ref iFormulaBody);
			hybridShapeFactory = part.HybridShapeFactory;
			ptRef = part.CreateReferenceFromObject(hybridShapeCorner);
			HybridShapes hybridShapes53 = hybridShapes;
			iIndex = "Plane.1";
			hybridShapePlaneNormal = (HybridShapePlaneNormal)CatiaCompat.GetHybridShape(hybridShapes53, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapePlaneNormal);
			Factory instance43 = hybridShapeFactory;
			array3 = new object[2] { ptRef, reference };
			object[] arguments43 = array3;
			array2 = new bool[2] { true, true };
			object obj39 = NewLateBinding.LateGet(instance43, null, "AddNewSymmetry", arguments43, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeSymmetry = (HybridShapeSymmetry)obj39;
			hybridShapeSymmetry.VolumeResult = false;
			body.InsertHybridShape(hybridShapeSymmetry);
			CatiaCompat.NormalizeFeature(hybridShapeSymmetry, "Symmetry");
			part.InWorkObject = hybridShapeSymmetry;
			hybridShapeFactory = part.HybridShapeFactory;
			originElements = part.OriginElements;
			iObject2 = (HybridShapePlaneExplicit)originElements.PlaneYZ;
			ptRef = part.CreateReferenceFromObject(iObject2);
			HybridShapes hybridShapes54 = hybridShapes;
			iIndex = "Symmetry.1";
			hybridShapeSymmetry = (HybridShapeSymmetry)CatiaCompat.GetHybridShape(hybridShapes54, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeSymmetry);
			Factory instance44 = hybridShapeFactory;
			array3 = new object[4] { ptRef, reference, 0.0, 6.0 };
			object[] arguments44 = array3;
			array2 = new bool[4] { true, true, false, false };
			object obj40 = NewLateBinding.LateGet(instance44, null, "AddNewPointOnPlaneWithReference", arguments44, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapePointOnPlane = (HybridShapePointOnPlane)obj40;
			body.InsertHybridShape(hybridShapePointOnPlane);
			CatiaCompat.NormalizeFeature(hybridShapePointOnPlane, "Point");
			part.InWorkObject = hybridShapePointOnPlane;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters51 = parameters;
			iIndex = "PartBody\\Point.6\\V";
			length = (Length)CatiaCompat.GetParameter(parameters51, ref iIndex);
			Relations relations39 = relations;
			iFormulaBody = "Formula.21";
			iPartNumber = "";
			Length iOutputParameter33 = length;
			docType = "3*m ";
			formula = CatiaCompat.CreateFormula(relations39, ref iFormulaBody, ref iPartNumber, iOutputParameter33, ref docType);
			Formula formula39 = formula;
			iFormulaBody = "Formula.21";
			formula39.Rename(ref iFormulaBody);
			ptRef = part.CreateReferenceFromObject(iObject2);
			HybridShapes hybridShapes55 = hybridShapes;
			iIndex = "Symmetry.2";
			hybridShapeSymmetry = (HybridShapeSymmetry)CatiaCompat.GetHybridShape(hybridShapes55, ref iIndex);
			Part part4 = part;
			iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMSymmetry.2;(Brp:(GSMSplit.1;(Brp:(GSMLine.4);Brp:(GSMLine.2)))));None:(Limits1:();Limits2:();+1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			reference = part4.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeSymmetry);
			Factory instance45 = hybridShapeFactory;
			array3 = new object[4] { ptRef, reference, 0.0, 9.0 };
			object[] arguments45 = array3;
			array2 = new bool[4] { true, true, false, false };
			object obj41 = NewLateBinding.LateGet(instance45, null, "AddNewPointOnPlaneWithReference", arguments45, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapePointOnPlane2 = (HybridShapePointOnPlane)obj41;
			body.InsertHybridShape(hybridShapePointOnPlane2);
			CatiaCompat.NormalizeFeature(hybridShapePointOnPlane2, "Point");
			part.InWorkObject = hybridShapePointOnPlane2;
			relations3 = part.Relations;
			parameters3 = part.Parameters;
			Parameters parameters52 = parameters3;
			iIndex = "PartBody\\Point.7\\V";
			length5 = (Length)CatiaCompat.GetParameter(parameters52, ref iIndex);
			Relations relations40 = relations3;
			iFormulaBody = "Formula.22";
			iPartNumber = "";
			Length iOutputParameter34 = length5;
			docType = "3*m ";
			formula3 = CatiaCompat.CreateFormula(relations40, ref iFormulaBody, ref iPartNumber, iOutputParameter34, ref docType);
			Formula formula40 = formula3;
			iFormulaBody = "Formula.22";
			formula40.Rename(ref iFormulaBody);
			reference4 = part.CreateReferenceFromObject(hybridShapePointOnPlane2);
			Part part5 = part;
			iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMSymmetry.2;(Brp:(GSMSplit.1;(Brp:(GSMLine.4);Brp:(GSMLine.2)))));None:(Limits1:();Limits2:();+1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			reference5 = part5.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeSymmetry);
			Factory instance46 = hybridShapeFactory;
			array3 = new object[2] { reference4, reference5 };
			object[] arguments46 = array3;
			array2 = new bool[2] { true, true };
			object obj42 = NewLateBinding.LateGet(instance46, null, "AddNewLinePtPt", arguments46, null, null, array2);
			if (array2[0])
			{
				reference4 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference5 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeLinePtPt = (HybridShapeLinePtPt)obj42;
			body.InsertHybridShape(hybridShapeLinePtPt);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt, "Line");
			part.InWorkObject = hybridShapeLinePtPt;
			reference6 = part.CreateReferenceFromObject(hybridShapePointOnPlane2);
			reference7 = part.CreateReferenceFromObject(hybridShapePointOnPlane);
			Factory instance47 = hybridShapeFactory;
			array3 = new object[2] { reference6, reference7 };
			object[] arguments47 = array3;
			array2 = new bool[2] { true, true };
			object obj43 = NewLateBinding.LateGet(instance47, null, "AddNewLinePtPt", arguments47, null, null, array2);
			if (array2[0])
			{
				reference6 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference7 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeLinePtPt2 = (HybridShapeLinePtPt)obj43;
			body.InsertHybridShape(hybridShapeLinePtPt2);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt2, "Line");
			part.InWorkObject = hybridShapeLinePtPt2;
			HybridShapes hybridShapes56 = hybridShapes;
			iIndex = "Point.6";
			hybridShapePointOnPlane = (HybridShapePointOnPlane)CatiaCompat.GetHybridShape(hybridShapes56, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapePointOnPlane);
			HybridShapes hybridShapes57 = hybridShapes;
			iIndex = "Symmetry.1";
			hybridShapeSymmetry = (HybridShapeSymmetry)CatiaCompat.GetHybridShape(hybridShapes57, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeSymmetry);
			Factory instance48 = hybridShapeFactory;
			array3 = new object[2] { ptRef, reference };
			object[] arguments48 = array3;
			array2 = new bool[2] { true, true };
			object obj44 = NewLateBinding.LateGet(instance48, null, "AddNewLinePtPt", arguments48, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeLinePtPt = (HybridShapeLinePtPt)obj44;
			body.InsertHybridShape(hybridShapeLinePtPt);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt, "Line");
			part.InWorkObject = hybridShapeLinePtPt;
			HybridShapes hybridShapes58 = hybridShapes;
			iIndex = "Corner.1";
			hybridShapeCorner = (HybridShapeCorner)CatiaCompat.GetHybridShape(hybridShapes58, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapeCorner);
			HybridShapes hybridShapes59 = hybridShapes;
			iIndex = "Line.4";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes59, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			Factory instance49 = hybridShapeFactory;
			array3 = new object[2] { ptRef, reference };
			object[] arguments49 = array3;
			array2 = new bool[2] { true, true };
			object obj45 = NewLateBinding.LateGet(instance49, null, "AddNewJoin", arguments49, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeAssemble hybridShapeAssemble = (HybridShapeAssemble)obj45;
			HybridShapes hybridShapes60 = hybridShapes;
			iIndex = "Line.7";
			hybridShapeLinePtPt2 = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes60, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapeLinePtPt2);
			hybridShapeAssemble.AddElement(reference2);
			HybridShapes hybridShapes61 = hybridShapes;
			iIndex = "Line.6";
			HybridShapeLinePtPt iObject4 = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes61, ref iIndex);
			reference3 = part.CreateReferenceFromObject(iObject4);
			hybridShapeAssemble.AddElement(reference3);
			HybridShapes hybridShapes62 = hybridShapes;
			iIndex = "Line.5";
			HybridShapeLinePtPt iObject5 = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes62, ref iIndex);
			reference4 = part.CreateReferenceFromObject(iObject5);
			hybridShapeAssemble.AddElement(reference4);
			HybridShapes hybridShapes63 = hybridShapes;
			iIndex = "Symmetry.2";
			hybridShapeSymmetry = (HybridShapeSymmetry)CatiaCompat.GetHybridShape(hybridShapes63, ref iIndex);
			reference5 = part.CreateReferenceFromObject(hybridShapeSymmetry);
			hybridShapeAssemble.AddElement(reference5);
			hybridShapeAssemble.SetConnex(true);
			hybridShapeAssemble.SetManifold(true);
			hybridShapeAssemble.SetSimplify(false);
			hybridShapeAssemble.SetSuppressMode(false);
			hybridShapeAssemble.SetDeviation(0.001);
			hybridShapeAssemble.SetAngularToleranceMode(false);
			hybridShapeAssemble.SetAngularTolerance(0.5);
			hybridShapeAssemble.SetFederationPropagation(0);
			body.InsertHybridShape(hybridShapeAssemble);
			CatiaCompat.NormalizeFeature(hybridShapeAssemble, "Join");
			part.InWorkObject = hybridShapeAssemble;
			ShapeFactory shapeFactory = (ShapeFactory)part.ShapeFactory;
			Part part6 = part;
			iFormulaBody = "";
			reference6 = part6.CreateReferenceFromName(ref iFormulaBody);
			Pad pad = shapeFactory.AddNewPadFromRef(reference6, MeowFoundations.ParseDouble(MyProject.Forms.SPF1.TextBoxRackThick.Text));
			CatiaCompat.NormalizeFeature(pad, "Pad");
			reference7 = part.CreateReferenceFromObject(hybridShapeAssemble);
			pad.SetProfileElement(reference7);
			Reference profileElement = part.CreateReferenceFromObject(hybridShapeAssemble);
			pad.SetProfileElement(profileElement);
			part = partDocument.Part;
			shapeFactory = (ShapeFactory)part.ShapeFactory;
			Part part7 = part;
			iFormulaBody = "";
			ptRef = part7.CreateReferenceFromName(ref iFormulaBody);
			Part part8 = part;
			iFormulaBody = "";
			reference = part8.CreateReferenceFromName(ref iFormulaBody);
			RectPattern rectPattern = shapeFactory.AddNewRectPattern(null, 2, 1, 20.0, 20.0, 1, 1, ptRef, reference, true, true, 0.0);
			CatiaCompat.NormalizeFeature(rectPattern, "RectPattern");
			rectPattern.FirstRectangularPatternParameters = CatRectangularPatternParameters.catInstancesandSpacing;
			rectPattern.SecondRectangularPatternParameters = CatRectangularPatternParameters.catInstancesandSpacing;
			relations = part.Relations;
			LinearRepartition firstDirectionRepartition = rectPattern.FirstDirectionRepartition;
			intParam = firstDirectionRepartition.InstancesCount;
			Relations relations41 = relations;
			iFormulaBody = "Formula.24";
			iPartNumber = "";
			IntParam iOutputParameter35 = intParam;
			docType = "N";
			formula = CatiaCompat.CreateFormula(relations41, ref iFormulaBody, ref iPartNumber, iOutputParameter35, ref docType);
			Formula formula41 = formula;
			iFormulaBody = "Formula.24";
			formula41.Rename(ref iFormulaBody);
			relations3 = part.Relations;
			LinearRepartition firstDirectionRepartition2 = rectPattern.FirstDirectionRepartition;
			length = firstDirectionRepartition2.Spacing;
			Relations relations42 = relations3;
			iFormulaBody = "Formula.25";
			iPartNumber = "";
			Length iOutputParameter36 = length;
			docType = "m*PI";
			formula3 = CatiaCompat.CreateFormula(relations42, ref iFormulaBody, ref iPartNumber, iOutputParameter36, ref docType);
			Formula formula42 = formula3;
			iFormulaBody = "Formula.25";
			formula42.Rename(ref iFormulaBody);
			HybridShapes hybridShapes64 = hybridShapes;
			iIndex = "Line.1";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes64, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			rectPattern.SetFirstDirection(reference2);
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapes hybridShapes65 = hybridShapes;
			iIndex = "Plane.2";
			hybridShapePlaneOffsetPt = (HybridShapePlaneOffsetPt)CatiaCompat.GetHybridShape(hybridShapes65, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapePlaneOffsetPt);
			HybridShapes hybridShapes66 = hybridShapes;
			iIndex = "Point.6";
			hybridShapePointOnPlane = (HybridShapePointOnPlane)CatiaCompat.GetHybridShape(hybridShapes66, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapePointOnPlane);
			Factory instance50 = hybridShapeFactory;
			array3 = new object[2] { ptRef, reference };
			object[] arguments50 = array3;
			array2 = new bool[2] { true, true };
			object obj46 = NewLateBinding.LateGet(instance50, null, "AddNewPlaneOffsetPt", arguments50, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapePlaneOffsetPt2 = (HybridShapePlaneOffsetPt)obj46;
			bodies = part.Bodies;
			Bodies bodies7 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies7, ref iIndex);
			body.InsertHybridShape(hybridShapePlaneOffsetPt2);
			CatiaCompat.NormalizeFeature(hybridShapePlaneOffsetPt2, "Plane");
			part.InWorkObject = hybridShapePlaneOffsetPt2;
			PartDocument partDocument3 = partDocument;
			iFormulaBody = "Rack";
			product = (Product)partDocument3.GetItem(ref iFormulaBody);
			Product product5 = product;
			iFormulaBody = "Rack-m=" + MyProject.Forms.SPF1.TextBoxRackm.Text + "-N=" + MyProject.Forms.SPF1.TextBoxRackN.Text;
			product5.set_PartNumber(ref iFormulaBody);
			part.Update();
			part.Update();
			productDocument = (ProductDocument)application.ActiveDocument;
			product = productDocument.Product;
			products = product.Products;
			Products products4 = products;
			iFormulaBody = "Part";
			iPartNumber = "";
			product3 = products4.AddNewComponent(ref iFormulaBody, ref iPartNumber);
			move = product3.Move;
			move = move.MovableObject;
			double[] array5 = new double[12]
			{
				1.0, 0.0, 0.0, 0.0, 1.0, 0.0, 0.0, 0.0, 1.0, 0.0,
				0.0, 0.0
			};
			documents = application.Documents;
			Documents documents6 = documents;
			iIndex = "Part1.CATPart";
			partDocument = (PartDocument)documents6.Item(ref iIndex);
			part = partDocument.Part;
			documents = application.Documents;
			Documents documents7 = documents;
			iIndex = "Part1.CATPart";
			partDocument = (PartDocument)documents7.Item(ref iIndex);
			PartDocument partDocument4 = partDocument;
			iFormulaBody = "Part1";
			product = (Product)partDocument4.GetItem(ref iFormulaBody);
			Product product6 = product;
			iFormulaBody = "SpureGear";
			product6.set_PartNumber(ref iFormulaBody);
			parameters = part.Parameters;
			Parameters parameters53 = parameters;
			iFormulaBody = "";
			iPartNumber = "LENGTH";
			length = (Length)parameters53.CreateDimension(ref iFormulaBody, ref iPartNumber, 0.0);
			Length length22 = length;
			iFormulaBody = "m";
			length22.Rename(ref iFormulaBody);
			length.Value = 2.0;
			parameters3 = part.Parameters;
			Parameters parameters54 = parameters3;
			iFormulaBody = "";
			iPartNumber = "ANGLE";
			dimension = parameters54.CreateDimension(ref iFormulaBody, ref iPartNumber, 0.0);
			Dimension dimension7 = dimension;
			iFormulaBody = "a";
			dimension7.Rename(ref iFormulaBody);
			dimension.Value = MeowFoundations.ParseDouble(MyProject.Forms.SPF1.aSpureTextBox.Text);
			parameters5 = part.Parameters;
			Parameters parameters55 = parameters5;
			iFormulaBody = "";
			intParam = parameters55.CreateInteger(ref iFormulaBody, 0);
			IntParam intParam4 = intParam;
			iFormulaBody = "Z";
			intParam4.Rename(ref iFormulaBody);
			intParam.Value = MeowFoundations.ParseInt(MyProject.Forms.SPF1.TextBoxRackZ1.Text);
			parameters8 = part.Parameters;
			Parameters parameters56 = parameters8;
			iFormulaBody = "";
			iPartNumber = "LENGTH";
			length3 = (Length)parameters56.CreateDimension(ref iFormulaBody, ref iPartNumber, MeowFoundations.ParseDouble(MyProject.Forms.SPF1.TextBoxRackThick.Text));
			Length length23 = length3;
			iFormulaBody = "thick";
			length23.Rename(ref iFormulaBody);
			parameters10 = part.Parameters;
			Parameters parameters57 = parameters10;
			iFormulaBody = "";
			iPartNumber = "LENGTH";
			length5 = (Length)parameters57.CreateDimension(ref iFormulaBody, ref iPartNumber, 0.0);
			Length length24 = length5;
			iFormulaBody = "rp";
			length24.Rename(ref iFormulaBody);
			relations = part.Relations;
			Relations relations43 = relations;
			iFormulaBody = "Formula.1";
			iPartNumber = "";
			Length iOutputParameter37 = length5;
			docType = "m *Z /2";
			formula = CatiaCompat.CreateFormula(relations43, ref iFormulaBody, ref iPartNumber, iOutputParameter37, ref docType);
			Formula formula43 = formula;
			iFormulaBody = "Formula.1";
			formula43.Rename(ref iFormulaBody);
			parameters12 = part.Parameters;
			Parameters parameters58 = parameters12;
			iFormulaBody = "";
			iPartNumber = "LENGTH";
			length7 = (Length)parameters58.CreateDimension(ref iFormulaBody, ref iPartNumber, 0.0);
			Length length25 = length7;
			iFormulaBody = "ra";
			length25.Rename(ref iFormulaBody);
			relations3 = part.Relations;
			Relations relations44 = relations3;
			iFormulaBody = "Formula.2";
			iPartNumber = "";
			Length iOutputParameter38 = length7;
			docType = "rp +m ";
			formula3 = CatiaCompat.CreateFormula(relations44, ref iFormulaBody, ref iPartNumber, iOutputParameter38, ref docType);
			Formula formula44 = formula3;
			iFormulaBody = "Formula.2";
			formula44.Rename(ref iFormulaBody);
			parameters14 = part.Parameters;
			Parameters parameters59 = parameters14;
			iFormulaBody = "";
			iPartNumber = "LENGTH";
			length9 = (Length)parameters59.CreateDimension(ref iFormulaBody, ref iPartNumber, 0.0);
			Length length26 = length9;
			iFormulaBody = "rb";
			length26.Rename(ref iFormulaBody);
			relations5 = part.Relations;
			Relations relations45 = relations5;
			iFormulaBody = "Formula.3";
			iPartNumber = "";
			Length iOutputParameter39 = length9;
			docType = "rp *cos(a )";
			formula5 = CatiaCompat.CreateFormula(relations45, ref iFormulaBody, ref iPartNumber, iOutputParameter39, ref docType);
			Formula formula45 = formula5;
			iFormulaBody = "Formula.3";
			formula45.Rename(ref iFormulaBody);
			parameters16 = part.Parameters;
			Parameters parameters60 = parameters16;
			iFormulaBody = "";
			iPartNumber = "LENGTH";
			length11 = (Length)parameters60.CreateDimension(ref iFormulaBody, ref iPartNumber, 0.0);
			Length length27 = length11;
			iFormulaBody = "rf";
			length27.Rename(ref iFormulaBody);
			relations7 = part.Relations;
			Relations relations46 = relations7;
			iFormulaBody = "Formula.4";
			iPartNumber = "";
			Length iOutputParameter40 = length11;
			docType = "rp -1.25*m ";
			formula7 = CatiaCompat.CreateFormula(relations46, ref iFormulaBody, ref iPartNumber, iOutputParameter40, ref docType);
			Formula formula46 = formula7;
			iFormulaBody = "Formula.4";
			formula46.Rename(ref iFormulaBody);
			parameters18 = part.Parameters;
			Parameters parameters61 = parameters18;
			iFormulaBody = "";
			iPartNumber = "LENGTH";
			length13 = (Length)parameters61.CreateDimension(ref iFormulaBody, ref iPartNumber, 0.0);
			Length length28 = length13;
			iFormulaBody = "rc";
			length28.Rename(ref iFormulaBody);
			relations9 = part.Relations;
			Relations relations47 = relations9;
			iFormulaBody = "Formula.5";
			iPartNumber = "";
			Length iOutputParameter41 = length13;
			docType = "m *0.38";
			formula9 = CatiaCompat.CreateFormula(relations47, ref iFormulaBody, ref iPartNumber, iOutputParameter41, ref docType);
			Formula formula47 = formula9;
			iFormulaBody = "Formula.5";
			formula47.Rename(ref iFormulaBody);
			parameters20 = part.Parameters;
			Parameters parameters62 = parameters20;
			iFormulaBody = "";
			realParam = parameters62.CreateReal(ref iFormulaBody, 0.0);
			RealParam realParam6 = realParam;
			iFormulaBody = "c";
			realParam6.Rename(ref iFormulaBody);
			relations11 = part.Relations;
			Relations relations48 = relations11;
			iFormulaBody = "Formula.19";
			iPartNumber = "";
			RealParam iOutputParameter42 = realParam;
			docType = "sqrt(1/(cos(a)*cos(a))-1)/PI";
			formula11 = CatiaCompat.CreateFormula(relations48, ref iFormulaBody, ref iPartNumber, iOutputParameter42, ref docType);
			Formula formula48 = formula11;
			iFormulaBody = "Formula.19";
			formula48.Rename(ref iFormulaBody);
			Relations relations49 = part.Relations;
			iFormulaBody = "Yd";
			iPartNumber = "/*Law created by ehsan 11/29/2014*/";
			docType = "";
			Law law = relations49.CreateLaw(ref iFormulaBody, ref iPartNumber, ref docType);
			iFormulaBody = "yd";
			iPartNumber = "LENGTH";
			law.AddFormalParameter(ref iFormulaBody, ref iPartNumber);
			iFormulaBody = "t";
			iPartNumber = "Real";
			law.AddFormalParameter(ref iFormulaBody, ref iPartNumber);
			iFormulaBody = "yd = rb * ( sin( t * PI * 1rad ) - cos( t * PI * 1rad ) * t * PI )";
			law.Modify(ref iFormulaBody);
			iFormulaBody = "Yd";
			law.Rename(ref iFormulaBody);
			Relations relations50 = part.Relations;
			iFormulaBody = "zd";
			iPartNumber = "/*Law created by ehsan 11/29/2014*/";
			docType = "";
			Law law2 = relations50.CreateLaw(ref iFormulaBody, ref iPartNumber, ref docType);
			iFormulaBody = "zd";
			iPartNumber = "LENGTH";
			law2.AddFormalParameter(ref iFormulaBody, ref iPartNumber);
			iFormulaBody = "t";
			iPartNumber = "Real";
			law2.AddFormalParameter(ref iFormulaBody, ref iPartNumber);
			iFormulaBody = "zd = rb * ( cos( t * PI * 1rad ) + sin( t * PI * 1rad ) * t * PI )";
			law2.Modify(ref iFormulaBody);
			iFormulaBody = "zd";
			law2.Rename(ref iFormulaBody);
			Parameters parameters63 = parameters;
			iFormulaBody = "";
			iPartNumber = "ANGLE";
			dimension3 = parameters63.CreateDimension(ref iFormulaBody, ref iPartNumber, 0.0);
			Dimension dimension8 = dimension3;
			iFormulaBody = "phi";
			dimension8.Rename(ref iFormulaBody);
			relations = part.Relations;
			Relations relations51 = relations;
			iFormulaBody = "Formula.10";
			iPartNumber = "";
			Dimension iOutputParameter43 = dimension3;
			docType = "atan((Relations\\Yd .Evaluate(c))/(Relations\\zd.Evaluate(c)))+90deg/Z";
			formula = CatiaCompat.CreateFormula(relations51, ref iFormulaBody, ref iPartNumber, iOutputParameter43, ref docType);
			Formula formula49 = formula;
			iFormulaBody = "Formula.10";
			formula49.Rename(ref iFormulaBody);
			parameters = part.Parameters;
			Parameters parameters64 = parameters;
			iFormulaBody = "";
			iPartNumber = "ANGLE";
			Dimension dimension9 = parameters64.CreateDimension(ref iFormulaBody, ref iPartNumber, 0.0);
			iFormulaBody = "plane1angle";
			dimension9.Rename(ref iFormulaBody);
			relations = part.Relations;
			Relations relations52 = relations;
			iFormulaBody = "Formula.10";
			iPartNumber = "";
			docType = "180deg/Z";
			formula = CatiaCompat.CreateFormula(relations52, ref iFormulaBody, ref iPartNumber, dimension9, ref docType);
			Formula formula50 = formula;
			iFormulaBody = "Formula.10";
			formula50.Rename(ref iFormulaBody);
			parameters = part.Parameters;
			Parameters parameters65 = parameters;
			iFormulaBody = "";
			iPartNumber = "LENGTH";
			length = (Length)parameters65.CreateDimension(ref iFormulaBody, ref iPartNumber, 0.0);
			Length length29 = length;
			iFormulaBody = "bore diameter";
			length29.Rename(ref iFormulaBody);
			length.Value = MeowFoundations.ParseDouble(MyProject.Forms.SPF1.borediameterSpureTextBox.Text);
			Length length30 = length;
			iFormulaBody = "Bore Diameter";
			length30.Rename(ref iFormulaBody);
			part = partDocument.Part;
			hybridShapeFactory = part.HybridShapeFactory;
			hybridShapePointCoord = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 0.0, 0.0, 0.0 }, null, null, null);
			bodies = part.Bodies;
			Bodies bodies8 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies8, ref iIndex);
			body.InsertHybridShape(hybridShapePointCoord);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord, "Point");
			part.InWorkObject = hybridShapePointCoord;
			iObject = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 0.0, 0.0, 10.0 }, null, null, null);
			body.InsertHybridShape(iObject);
			CatiaCompat.NormalizeFeature(iObject, "Point");
			part.InWorkObject = iObject;
			part = partDocument.Part;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters66 = parameters;
			iIndex = "PartBody\\Point.2\\Y";
			length = (Length)CatiaCompat.GetParameter(parameters66, ref iIndex);
			Relations relations53 = relations;
			iFormulaBody = "Formula.10";
			iPartNumber = "";
			Length iOutputParameter44 = length;
			docType = "Relations\\Yd .Evaluate (0)";
			formula = CatiaCompat.CreateFormula(relations53, ref iFormulaBody, ref iPartNumber, iOutputParameter44, ref docType);
			Formula formula51 = formula;
			iFormulaBody = "Formula.10";
			formula51.Rename(ref iFormulaBody);
			relations3 = part.Relations;
			parameters3 = part.Parameters;
			Parameters parameters67 = parameters3;
			iIndex = "PartBody\\Point.2\\Z";
			length5 = (Length)CatiaCompat.GetParameter(parameters67, ref iIndex);
			Relations relations54 = relations3;
			iFormulaBody = "Formula.11";
			iPartNumber = "";
			Length iOutputParameter45 = length5;
			docType = "Relations\\zd .Evaluate(0)";
			formula3 = CatiaCompat.CreateFormula(relations54, ref iFormulaBody, ref iPartNumber, iOutputParameter45, ref docType);
			Formula formula52 = formula3;
			iFormulaBody = "Formula.11";
			formula52.Rename(ref iFormulaBody);
			HybridShapePointCoord hybridShapePointCoord2 = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 0.0, 0.125016, 12.804047 }, null, null, null);
			body.InsertHybridShape(hybridShapePointCoord2);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord2, "Point");
			part.InWorkObject = hybridShapePointCoord2;
			part = partDocument.Part;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters68 = parameters;
			iIndex = "PartBody\\Point.3\\Y";
			length = (Length)CatiaCompat.GetParameter(parameters68, ref iIndex);
			Relations relations55 = relations;
			iFormulaBody = "Formula.10";
			iPartNumber = "";
			Length iOutputParameter46 = length;
			docType = "Relations\\Yd .Evaluate (0.1)";
			formula = CatiaCompat.CreateFormula(relations55, ref iFormulaBody, ref iPartNumber, iOutputParameter46, ref docType);
			Formula formula53 = formula;
			iFormulaBody = "Formula.10";
			formula53.Rename(ref iFormulaBody);
			relations3 = part.Relations;
			parameters3 = part.Parameters;
			Parameters parameters69 = parameters3;
			iIndex = "PartBody\\Point.3\\Z";
			length5 = (Length)CatiaCompat.GetParameter(parameters69, ref iIndex);
			Relations relations56 = relations3;
			iFormulaBody = "Formula.11";
			iPartNumber = "";
			Length iOutputParameter47 = length5;
			docType = "Relations\\zd .Evaluate(0.1)";
			formula3 = CatiaCompat.CreateFormula(relations56, ref iFormulaBody, ref iPartNumber, iOutputParameter47, ref docType);
			Formula formula54 = formula3;
			iFormulaBody = "Formula.11";
			formula54.Rename(ref iFormulaBody);
			HybridShapePointCoord hybridShapePointCoord3 = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 0.0, 0.970743, 14.394525 }, null, null, null);
			body.InsertHybridShape(hybridShapePointCoord3);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord3, "Point");
			part.InWorkObject = hybridShapePointCoord3;
			part = partDocument.Part;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters70 = parameters;
			iIndex = "PartBody\\Point.4\\Y";
			length = (Length)CatiaCompat.GetParameter(parameters70, ref iIndex);
			Relations relations57 = relations;
			iFormulaBody = "Formula.10";
			iPartNumber = "";
			Length iOutputParameter48 = length;
			docType = "Relations\\Yd .Evaluate (0.2)";
			formula = CatiaCompat.CreateFormula(relations57, ref iFormulaBody, ref iPartNumber, iOutputParameter48, ref docType);
			Formula formula55 = formula;
			iFormulaBody = "Formula.10";
			formula55.Rename(ref iFormulaBody);
			relations3 = part.Relations;
			parameters3 = part.Parameters;
			Parameters parameters71 = parameters3;
			iIndex = "PartBody\\Point.4\\Z";
			length5 = (Length)CatiaCompat.GetParameter(parameters71, ref iIndex);
			Relations relations58 = relations3;
			iFormulaBody = "Formula.11";
			iPartNumber = "";
			Length iOutputParameter49 = length5;
			docType = "Relations\\zd .Evaluate(0.2)";
			formula3 = CatiaCompat.CreateFormula(relations58, ref iFormulaBody, ref iPartNumber, iOutputParameter49, ref docType);
			Formula formula56 = formula3;
			iFormulaBody = "Formula.11";
			formula56.Rename(ref iFormulaBody);
			HybridShapePointCoord hybridShapePointCoord4 = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 0.0, 3.1156, 16.494853 }, null, null, null);
			body.InsertHybridShape(hybridShapePointCoord4);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord4, "Point");
			part.InWorkObject = hybridShapePointCoord4;
			part = partDocument.Part;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters72 = parameters;
			iIndex = "PartBody\\Point.5\\Y";
			length = (Length)CatiaCompat.GetParameter(parameters72, ref iIndex);
			Relations relations59 = relations;
			iFormulaBody = "Formula.10";
			iPartNumber = "";
			Length iOutputParameter50 = length;
			docType = "Relations\\Yd .Evaluate (0.3)";
			formula = CatiaCompat.CreateFormula(relations59, ref iFormulaBody, ref iPartNumber, iOutputParameter50, ref docType);
			Formula formula57 = formula;
			iFormulaBody = "Formula.10";
			formula57.Rename(ref iFormulaBody);
			relations3 = part.Relations;
			parameters3 = part.Parameters;
			Parameters parameters73 = parameters3;
			iIndex = "PartBody\\Point.5\\Z";
			length5 = (Length)CatiaCompat.GetParameter(parameters73, ref iIndex);
			Relations relations60 = relations3;
			iFormulaBody = "Formula.11";
			iPartNumber = "";
			Length iOutputParameter51 = length5;
			docType = "Relations\\zd .Evaluate(0.3)";
			formula3 = CatiaCompat.CreateFormula(relations60, ref iFormulaBody, ref iPartNumber, iOutputParameter51, ref docType);
			Formula formula58 = formula3;
			iFormulaBody = "Formula.11";
			formula58.Rename(ref iFormulaBody);
			HybridShapePointCoord hybridShapePointCoord5 = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 0.0, 6.874365, 18.374701 }, null, null, null);
			body.InsertHybridShape(hybridShapePointCoord5);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord5, "Point");
			part.InWorkObject = hybridShapePointCoord5;
			part = partDocument.Part;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters74 = parameters;
			iIndex = "PartBody\\Point.6\\Y";
			length = (Length)CatiaCompat.GetParameter(parameters74, ref iIndex);
			Relations relations61 = relations;
			iFormulaBody = "Formula.10";
			iPartNumber = "";
			Length iOutputParameter52 = length;
			docType = "Relations\\Yd .Evaluate (0.4)";
			formula = CatiaCompat.CreateFormula(relations61, ref iFormulaBody, ref iPartNumber, iOutputParameter52, ref docType);
			Formula formula59 = formula;
			iFormulaBody = "Formula.10";
			formula59.Rename(ref iFormulaBody);
			relations3 = part.Relations;
			parameters3 = part.Parameters;
			Parameters parameters75 = parameters3;
			iIndex = "PartBody\\Point.6\\Z";
			length5 = (Length)CatiaCompat.GetParameter(parameters75, ref iIndex);
			Relations relations62 = relations3;
			iFormulaBody = "Formula.11";
			iPartNumber = "";
			Length iOutputParameter53 = length5;
			docType = "Relations\\zd .Evaluate(0.4)";
			formula3 = CatiaCompat.CreateFormula(relations62, ref iFormulaBody, ref iPartNumber, iOutputParameter53, ref docType);
			Formula formula60 = formula3;
			iFormulaBody = "Formula.11";
			formula60.Rename(ref iFormulaBody);
			HybridShapeSpline hybridShapeSpline = (HybridShapeSpline)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewSpline", new object[0], null, null, null);
			hybridShapeSpline.SetSplineType(0);
			hybridShapeSpline.SetClosing(0);
			ptRef = part.CreateReferenceFromObject(iObject);
			hybridShapeSpline.AddPointWithConstraintExplicit(ptRef, null, -1.0, 1, null, 0.0);
			reference = part.CreateReferenceFromObject(hybridShapePointCoord2);
			hybridShapeSpline.AddPointWithConstraintExplicit(reference, null, -1.0, 1, null, 0.0);
			reference2 = part.CreateReferenceFromObject(hybridShapePointCoord3);
			hybridShapeSpline.AddPointWithConstraintExplicit(reference2, null, -1.0, 1, null, 0.0);
			reference3 = part.CreateReferenceFromObject(hybridShapePointCoord4);
			hybridShapeSpline.AddPointWithConstraintExplicit(reference3, null, -1.0, 1, null, 0.0);
			reference4 = part.CreateReferenceFromObject(hybridShapePointCoord5);
			hybridShapeSpline.AddPointWithConstraintExplicit(reference4, null, -1.0, 1, null, 0.0);
			body.InsertHybridShape(hybridShapeSpline);
			CatiaCompat.NormalizeFeature(hybridShapeSpline, "Spline");
			part.InWorkObject = hybridShapeSpline;
			reference5 = part.CreateReferenceFromObject(iObject);
			reference6 = part.CreateReferenceFromObject(hybridShapeSpline);
			Factory instance51 = hybridShapeFactory;
			array3 = new object[3] { reference5, reference6, 20.0 };
			object[] arguments51 = array3;
			array2 = new bool[3] { true, true, false };
			object obj47 = NewLateBinding.LateGet(instance51, null, "AddNewExtrapolLength", arguments51, null, null, array2);
			if (array2[0])
			{
				reference5 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference6 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeExtrapol = (HybridShapeExtrapol)obj47;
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
			HybridShapePointCoord hybridShapePointCoord6 = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 0.0, 0.0, 0.0 }, null, null, null);
			body.InsertHybridShape(hybridShapePointCoord6);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord6, "Point");
			part.InWorkObject = hybridShapePointCoord6;
			part = partDocument.Part;
			HybridShapePointCoord hybridShapePointCoord7 = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 10.0, 0.0, 0.0 }, null, null, null);
			body.InsertHybridShape(hybridShapePointCoord7);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord7, "Point");
			part.InWorkObject = hybridShapePointCoord7;
			part = partDocument.Part;
			ptRef = part.CreateReferenceFromObject(hybridShapePointCoord6);
			reference = part.CreateReferenceFromObject(hybridShapePointCoord7);
			Factory instance52 = hybridShapeFactory;
			array3 = new object[2] { ptRef, reference };
			object[] arguments52 = array3;
			array2 = new bool[2] { true, true };
			object obj48 = NewLateBinding.LateGet(instance52, null, "AddNewLinePtPt", arguments52, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeLinePtPt = (HybridShapeLinePtPt)obj48;
			body.InsertHybridShape(hybridShapeLinePtPt);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt, "Line");
			part.InWorkObject = hybridShapeLinePtPt;
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapeRotate hybridShapeRotate = (HybridShapeRotate)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewEmptyRotate", new object[0], null, null, null);
			Reference elemToRotate = part.CreateReferenceFromObject(hybridShapeExtrapol);
			hybridShapeRotate.ElemToRotate = elemToRotate;
			hybridShapeRotate.VolumeResult = false;
			hybridShapeRotate.RotationType = 0;
			reference3 = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			hybridShapeRotate.Axis = reference3;
			hybridShapeRotate.AngleValue = 7.777035;
			body.InsertHybridShape(hybridShapeRotate);
			CatiaCompat.NormalizeFeature(hybridShapeRotate, "Rotate");
			part.InWorkObject = hybridShapeRotate;
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes67 = hybridShapes;
			iIndex = "Rotate.1";
			hybridShapeRotate = (HybridShapeRotate)CatiaCompat.GetHybridShape(hybridShapes67, ref iIndex);
			dimension = hybridShapeRotate.Angle;
			Relations relations63 = relations;
			iFormulaBody = "Formula.23";
			iPartNumber = "";
			Dimension iOutputParameter54 = dimension;
			docType = "phi ";
			formula = CatiaCompat.CreateFormula(relations63, ref iFormulaBody, ref iPartNumber, iOutputParameter54, ref docType);
			Formula formula61 = formula;
			iFormulaBody = "Formula.23";
			formula61.Rename(ref iFormulaBody);
			Reference reference8 = part.CreateReferenceFromObject(hybridShapePointCoord);
			originElements = part.OriginElements;
			iObject2 = (HybridShapePlaneExplicit)originElements.PlaneYZ;
			Reference reference9 = part.CreateReferenceFromObject(iObject2);
			Factory instance53 = hybridShapeFactory;
			array3 = new object[6] { reference8, reference9, false, 10.5, 0.0, 180.0 };
			object[] arguments53 = array3;
			array2 = new bool[6] { true, true, false, false, false, false };
			object obj49 = NewLateBinding.LateGet(instance53, null, "AddNewCircleCtrRadWithAngles", arguments53, null, null, array2);
			if (array2[0])
			{
				reference8 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference9 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeCircleCtrRad hybridShapeCircleCtrRad = (HybridShapeCircleCtrRad)obj49;
			CatiaCompat.SetLimitation(hybridShapeCircleCtrRad, 0);
			body.InsertHybridShape(hybridShapeCircleCtrRad);
			CatiaCompat.NormalizeFeature(hybridShapeCircleCtrRad, "Circle");
			part.InWorkObject = hybridShapeCircleCtrRad;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters76 = parameters;
			iIndex = "PartBody\\Circle.1\\Radius";
			length = (Length)CatiaCompat.GetParameter(parameters76, ref iIndex);
			Relations relations64 = relations;
			iFormulaBody = "Formula.21";
			iPartNumber = "";
			Length iOutputParameter55 = length;
			docType = "rf ";
			formula = CatiaCompat.CreateFormula(relations64, ref iFormulaBody, ref iPartNumber, iOutputParameter55, ref docType);
			Formula formula62 = formula;
			iFormulaBody = "Formula.21";
			formula62.Rename(ref iFormulaBody);
			Reference reference10 = part.CreateReferenceFromObject(hybridShapePointCoord);
			Reference reference11 = part.CreateReferenceFromObject(iObject2);
			Factory instance54 = hybridShapeFactory;
			array3 = new object[6] { reference10, reference11, false, 15.0, 0.0, 180.0 };
			object[] arguments54 = array3;
			array2 = new bool[6] { true, true, false, false, false, false };
			object obj50 = NewLateBinding.LateGet(instance54, null, "AddNewCircleCtrRadWithAngles", arguments54, null, null, array2);
			if (array2[0])
			{
				reference10 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference11 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeCircleCtrRad hybridShapeCircleCtrRad2 = (HybridShapeCircleCtrRad)obj50;
			CatiaCompat.SetLimitation(hybridShapeCircleCtrRad2, 0);
			body.InsertHybridShape(hybridShapeCircleCtrRad2);
			CatiaCompat.NormalizeFeature(hybridShapeCircleCtrRad2, "Circle");
			part.InWorkObject = hybridShapeCircleCtrRad2;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters77 = parameters;
			iIndex = "PartBody\\Circle.2\\Radius";
			length = (Length)CatiaCompat.GetParameter(parameters77, ref iIndex);
			Relations relations65 = relations;
			iFormulaBody = "Formula.23";
			iPartNumber = "";
			Length iOutputParameter56 = length;
			docType = "ra ";
			formula = CatiaCompat.CreateFormula(relations65, ref iFormulaBody, ref iPartNumber, iOutputParameter56, ref docType);
			Formula formula63 = formula;
			iFormulaBody = "Formula.23";
			formula63.Rename(ref iFormulaBody);
			part.Update();
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes68 = hybridShapes;
			iIndex = "Rotate.1";
			hybridShapeRotate = (HybridShapeRotate)CatiaCompat.GetHybridShape(hybridShapes68, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapeRotate);
			HybridShapes hybridShapes69 = hybridShapes;
			iIndex = "Circle.1";
			hybridShapeCircleCtrRad = (HybridShapeCircleCtrRad)CatiaCompat.GetHybridShape(hybridShapes69, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeCircleCtrRad);
			originElements = part.OriginElements;
			iObject2 = (HybridShapePlaneExplicit)originElements.PlaneYZ;
			reference2 = part.CreateReferenceFromObject(iObject2);
			hybridShapeFactory = part.HybridShapeFactory;
			Factory instance55 = hybridShapeFactory;
			array3 = new object[7] { ptRef, reference, reference2, 1.0, 1, -1, false };
			object[] arguments55 = array3;
			array2 = new bool[7] { true, true, true, false, false, false, false };
			object obj51 = NewLateBinding.LateGet(instance55, null, "AddNewCorner", arguments55, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			if (array2[2])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
			}
			hybridShapeCorner = (HybridShapeCorner)obj51;
			hybridShapeCorner.DiscriminationIndex = 1;
			hybridShapeCorner.BeginOfCorner = 2;
			hybridShapeCorner.FirstTangentOrientation = 1;
			hybridShapeCorner.SecondTangentOrientation = -1;
			body.InsertHybridShape(hybridShapeCorner);
			CatiaCompat.NormalizeFeature(hybridShapeCorner, "Corner");
			part.InWorkObject = hybridShapeCorner;
			relations = part.Relations;
			HybridShapes hybridShapes70 = hybridShapes;
			iIndex = "Corner.1";
			hybridShapeCorner = (HybridShapeCorner)CatiaCompat.GetHybridShape(hybridShapes70, ref iIndex);
			length = hybridShapeCorner.Radius;
			Relations relations66 = relations;
			iFormulaBody = "Formula.25";
			iPartNumber = "";
			Length iOutputParameter57 = length;
			docType = "rc ";
			formula = CatiaCompat.CreateFormula(relations66, ref iFormulaBody, ref iPartNumber, iOutputParameter57, ref docType);
			Formula formula64 = formula;
			iFormulaBody = "Formula.25";
			formula64.Rename(ref iFormulaBody);
			originElements = part.OriginElements;
			iObject2 = (HybridShapePlaneExplicit)originElements.PlaneZX;
			Reference reference12 = part.CreateReferenceFromObject(iObject2);
			HybridShapes hybridShapes71 = hybridShapes;
			iIndex = "Line.1";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes71, ref iIndex);
			Reference reference13 = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			hybridShapeFactory = part.HybridShapeFactory;
			Factory instance56 = hybridShapeFactory;
			array3 = new object[4] { reference12, reference13, 13.0, false };
			object[] arguments56 = array3;
			array2 = new bool[4] { true, true, false, false };
			object obj52 = NewLateBinding.LateGet(instance56, null, "AddNewPlaneAngle", arguments56, null, null, array2);
			if (array2[0])
			{
				reference12 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference13 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapePlaneAngle hybridShapePlaneAngle = (HybridShapePlaneAngle)obj52;
			hybridShapePlaneAngle.ProjectionMode = false;
			body.InsertHybridShape(hybridShapePlaneAngle);
			CatiaCompat.NormalizeFeature(hybridShapePlaneAngle, "Plane");
			part.InWorkObject = hybridShapePlaneAngle;
			part = partDocument.Part;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters78 = parameters;
			iIndex = "PartBody\\Plane.1\\Angle";
			Dimension iOutputParameter58 = (Dimension)CatiaCompat.GetParameter(parameters78, ref iIndex);
			Relations relations67 = relations;
			iFormulaBody = "Formula.10";
			iPartNumber = "";
			docType = "plane1angle ";
			formula = CatiaCompat.CreateFormula(relations67, ref iFormulaBody, ref iPartNumber, iOutputParameter58, ref docType);
			Formula formula65 = formula;
			iFormulaBody = "Formula.10";
			formula65.Rename(ref iFormulaBody);
			Reference reference14 = part.CreateReferenceFromObject(hybridShapeCorner);
			Reference reference15 = part.CreateReferenceFromObject(hybridShapePlaneAngle);
			Factory instance57 = hybridShapeFactory;
			array3 = new object[2] { reference14, reference15 };
			object[] arguments57 = array3;
			array2 = new bool[2] { true, true };
			object obj53 = NewLateBinding.LateGet(instance57, null, "AddNewSymmetry", arguments57, null, null, array2);
			if (array2[0])
			{
				reference14 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference15 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeSymmetry = (HybridShapeSymmetry)obj53;
			hybridShapeSymmetry.VolumeResult = false;
			body.InsertHybridShape(hybridShapeSymmetry);
			CatiaCompat.NormalizeFeature(hybridShapeSymmetry, "Symmetry");
			part.InWorkObject = hybridShapeSymmetry;
			Reference reference16 = part.CreateReferenceFromObject(hybridShapeRotate);
			Reference reference17 = part.CreateReferenceFromObject(hybridShapeCircleCtrRad2);
			Factory instance58 = hybridShapeFactory;
			array3 = new object[3] { reference16, reference17, 1 };
			object[] arguments58 = array3;
			array2 = new bool[3] { true, true, false };
			object obj54 = NewLateBinding.LateGet(instance58, null, "AddNewHybridSplit", arguments58, null, null, array2);
			if (array2[0])
			{
				reference16 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference17 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeSplit = (HybridShapeSplit)obj54;
			Factory instance59 = hybridShapeFactory;
			array3 = new object[2] { reference16, 0 };
			object[] arguments59 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance59, null, "GSMVisibility", arguments59, null, null, array2, true);
			if (array2[0])
			{
				reference16 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			body.InsertHybridShape(hybridShapeSplit);
			CatiaCompat.NormalizeFeature(hybridShapeSplit, "Split");
			part.InWorkObject = hybridShapeSplit;
			HybridShapes hybridShapes72 = hybridShapes;
			iIndex = "Split.1";
			hybridShapeSplit = (HybridShapeSplit)CatiaCompat.GetHybridShape(hybridShapes72, ref iIndex);
			Reference reference18 = part.CreateReferenceFromObject(hybridShapeSplit);
			HybridShapes hybridShapes73 = hybridShapes;
			iIndex = "Corner.1";
			hybridShapeCorner = (HybridShapeCorner)CatiaCompat.GetHybridShape(hybridShapes73, ref iIndex);
			Reference reference19 = part.CreateReferenceFromObject(hybridShapeCorner);
			Factory instance60 = hybridShapeFactory;
			array3 = new object[3] { reference18, reference19, -1 };
			object[] arguments60 = array3;
			array2 = new bool[3] { true, true, false };
			object obj55 = NewLateBinding.LateGet(instance60, null, "AddNewHybridSplit", arguments60, null, null, array2);
			if (array2[0])
			{
				reference18 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference19 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeSplit hybridShapeSplit2 = (HybridShapeSplit)obj55;
			Factory instance61 = hybridShapeFactory;
			array3 = new object[2] { ptRef, 0 };
			object[] arguments61 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance61, null, "GSMVisibility", arguments61, null, null, array2, true);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			body.InsertHybridShape(hybridShapeSplit2);
			CatiaCompat.NormalizeFeature(hybridShapeSplit2, "Split");
			part.InWorkObject = hybridShapeSplit2;
			HybridShapes hybridShapes74 = hybridShapes;
			iIndex = "Split.1";
			hybridShapeSplit = (HybridShapeSplit)CatiaCompat.GetHybridShape(hybridShapes74, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapeSplit.Parent;
			HybridShapes hybridShapes75 = hybridShapes;
			iIndex = "Split.2";
			hybridShapeSplit = (HybridShapeSplit)CatiaCompat.GetHybridShape(hybridShapes75, ref iIndex);
			Reference reference20 = part.CreateReferenceFromObject(hybridShapeSplit);
			originElements = part.OriginElements;
			iObject2 = (HybridShapePlaneExplicit)originElements.PlaneZX;
			Reference reference21 = part.CreateReferenceFromObject(iObject2);
			Factory instance62 = hybridShapeFactory;
			array3 = new object[2] { reference20, reference21 };
			object[] arguments62 = array3;
			array2 = new bool[2] { true, true };
			object obj56 = NewLateBinding.LateGet(instance62, null, "AddNewSymmetry", arguments62, null, null, array2);
			if (array2[0])
			{
				reference20 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference21 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeSymmetry = (HybridShapeSymmetry)obj56;
			hybridShapeSymmetry.VolumeResult = false;
			body.InsertHybridShape(hybridShapeSymmetry);
			CatiaCompat.NormalizeFeature(hybridShapeSymmetry, "Symmetry");
			part.InWorkObject = hybridShapeSymmetry;
			originElements = part.OriginElements;
			iObject2 = (HybridShapePlaneExplicit)originElements.PlaneYZ;
			Reference reference22 = part.CreateReferenceFromObject(iObject2);
			HybridShapes hybridShapes76 = hybridShapes;
			iIndex = "Split.1";
			hybridShapeSplit = (HybridShapeSplit)CatiaCompat.GetHybridShape(hybridShapes76, ref iIndex);
			Part part9 = part;
			iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMSplit.1;(Brp:(GSMRotate.1;(Brp:(GSMCurve.1)));Brp:(GSMCircle.2)));None:(Limits1:();Limits2:();-1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			Reference reference23 = part9.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeSplit);
			HybridShapes hybridShapes77 = hybridShapes;
			iIndex = "Symmetry.2";
			hybridShapeSymmetry = (HybridShapeSymmetry)CatiaCompat.GetHybridShape(hybridShapes77, ref iIndex);
			Part part10 = part;
			iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMSymmetry.2;(Brp:(GSMSplit.1;(Brp:(GSMRotate.1;(Brp:(GSMCurve.1)));Brp:(GSMCircle.2)))));None:(Limits1:();Limits2:();-1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			Reference reference24 = part10.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeSymmetry);
			Factory instance63 = hybridShapeFactory;
			array3 = new object[6] { reference22, reference23, reference24, false, 15.0, 1 };
			object[] arguments63 = array3;
			array2 = new bool[6] { true, true, true, false, false, false };
			object obj57 = NewLateBinding.LateGet(instance63, null, "AddNewCircle2PointsRad", arguments63, null, null, array2);
			if (array2[0])
			{
				reference22 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference23 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			if (array2[2])
			{
				reference24 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
			}
			HybridShapeCircle2PointsRad hybridShapeCircle2PointsRad = (HybridShapeCircle2PointsRad)obj57;
			CatiaCompat.SetLimitation(hybridShapeCircle2PointsRad, 2);
			body.InsertHybridShape(hybridShapeCircle2PointsRad);
			CatiaCompat.NormalizeFeature(hybridShapeCircle2PointsRad, "Circle");
			part.InWorkObject = hybridShapeCircle2PointsRad;
			originElements = part.OriginElements;
			iObject2 = (HybridShapePlaneExplicit)originElements.PlaneYZ;
			ptRef = part.CreateReferenceFromObject(iObject2);
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapes hybridShapes78 = hybridShapes;
			iIndex = "Corner.1";
			hybridShapeCorner = (HybridShapeCorner)CatiaCompat.GetHybridShape(hybridShapes78, ref iIndex);
			Part part11 = part;
			iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMCorner.1;1);None:(Limits1:();Limits2:();+1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			reference = part11.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeCorner);
			HybridShapes hybridShapes79 = hybridShapes;
			iIndex = "Symmetry.1";
			hybridShapeSymmetry = (HybridShapeSymmetry)CatiaCompat.GetHybridShape(hybridShapes79, ref iIndex);
			Part part12 = part;
			iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMSymmetry.1;(Brp:(GSMCorner.1;1)));None:(Limits1:();Limits2:();+1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			reference2 = part12.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeSymmetry);
			Factory instance64 = hybridShapeFactory;
			array3 = new object[6] { reference, reference2, ptRef, false, 8.0, 1 };
			object[] arguments64 = array3;
			array2 = new bool[6] { true, true, true, false, false, false };
			object obj58 = NewLateBinding.LateGet(instance64, null, "AddNewCircle2PointsRad", arguments64, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			if (array2[2])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
			}
			hybridShapeCircle2PointsRad = (HybridShapeCircle2PointsRad)obj58;
			CatiaCompat.SetLimitation(hybridShapeCircle2PointsRad, 2);
			body.InsertHybridShape(hybridShapeCircle2PointsRad);
			CatiaCompat.NormalizeFeature(hybridShapeCircle2PointsRad, "Circle");
			part.InWorkObject = hybridShapeCircle2PointsRad;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters79 = parameters;
			iIndex = "PartBody\\Circle.3\\Radius";
			length = (Length)CatiaCompat.GetParameter(parameters79, ref iIndex);
			Relations relations68 = relations;
			iFormulaBody = "Formula.28";
			iPartNumber = "";
			Length iOutputParameter59 = length;
			docType = "ra ";
			formula = CatiaCompat.CreateFormula(relations68, ref iFormulaBody, ref iPartNumber, iOutputParameter59, ref docType);
			Formula formula66 = formula;
			iFormulaBody = "Formula.28";
			formula66.Rename(ref iFormulaBody);
			relations3 = part.Relations;
			parameters3 = part.Parameters;
			Parameters parameters80 = parameters3;
			iIndex = "PartBody\\Circle.4\\Radius";
			length5 = (Length)CatiaCompat.GetParameter(parameters80, ref iIndex);
			Relations relations69 = relations3;
			iFormulaBody = "Formula.29";
			iPartNumber = "";
			Length iOutputParameter60 = length5;
			docType = "rf ";
			formula3 = CatiaCompat.CreateFormula(relations69, ref iFormulaBody, ref iPartNumber, iOutputParameter60, ref docType);
			Formula formula67 = formula3;
			iFormulaBody = "Formula.29";
			formula67.Rename(ref iFormulaBody);
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapes hybridShapes80 = hybridShapes;
			iIndex = "Symmetry.2";
			hybridShapeSymmetry = (HybridShapeSymmetry)CatiaCompat.GetHybridShape(hybridShapes80, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapeSymmetry);
			HybridShapes hybridShapes81 = hybridShapes;
			iIndex = "Circle.3";
			hybridShapeCircle2PointsRad = (HybridShapeCircle2PointsRad)CatiaCompat.GetHybridShape(hybridShapes81, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeCircle2PointsRad);
			Factory instance65 = hybridShapeFactory;
			array3 = new object[2] { ptRef, reference };
			object[] arguments65 = array3;
			array2 = new bool[2] { true, true };
			object obj59 = NewLateBinding.LateGet(instance65, null, "AddNewJoin", arguments65, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeAssemble = (HybridShapeAssemble)obj59;
			HybridShapes hybridShapes82 = hybridShapes;
			iIndex = "Split.2";
			hybridShapeSplit = (HybridShapeSplit)CatiaCompat.GetHybridShape(hybridShapes82, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapeSplit);
			hybridShapeAssemble.AddElement(reference2);
			HybridShapes hybridShapes83 = hybridShapes;
			iIndex = "Corner.1";
			hybridShapeCorner = (HybridShapeCorner)CatiaCompat.GetHybridShape(hybridShapes83, ref iIndex);
			reference3 = part.CreateReferenceFromObject(hybridShapeCorner);
			hybridShapeAssemble.AddElement(reference3);
			HybridShapes hybridShapes84 = hybridShapes;
			iIndex = "Circle.4";
			HybridShapeCircle2PointsRad iObject6 = (HybridShapeCircle2PointsRad)CatiaCompat.GetHybridShape(hybridShapes84, ref iIndex);
			reference4 = part.CreateReferenceFromObject(iObject6);
			hybridShapeAssemble.AddElement(reference4);
			HybridShapes hybridShapes85 = hybridShapes;
			iIndex = "Symmetry.1";
			iObjectContext = (HybridShapeSymmetry)CatiaCompat.GetHybridShape(hybridShapes85, ref iIndex);
			reference5 = part.CreateReferenceFromObject(iObjectContext);
			hybridShapeAssemble.AddElement(reference5);
			hybridShapeAssemble.SetConnex(true);
			hybridShapeAssemble.SetManifold(true);
			hybridShapeAssemble.SetSimplify(false);
			hybridShapeAssemble.SetSuppressMode(false);
			hybridShapeAssemble.SetDeviation(0.1);
			hybridShapeAssemble.SetAngularToleranceMode(false);
			hybridShapeAssemble.SetAngularTolerance(0.5);
			hybridShapeAssemble.SetFederationPropagation(0);
			body.InsertHybridShape(hybridShapeAssemble);
			CatiaCompat.NormalizeFeature(hybridShapeAssemble, "Join");
			part.InWorkObject = hybridShapeAssemble;
			shapeFactory = (ShapeFactory)part.ShapeFactory;
			HybridShapes hybridShapes86 = hybridShapes;
			iIndex = "Join.1";
			hybridShapeAssemble = (HybridShapeAssemble)CatiaCompat.GetHybridShape(hybridShapes86, ref iIndex);
			Part part13 = part;
			iFormulaBody = "";
			ptRef = part13.CreateReferenceFromName(ref iFormulaBody);
			Part part14 = part;
			iFormulaBody = "";
			reference = part14.CreateReferenceFromName(ref iFormulaBody);
			CircPattern circPattern = shapeFactory.AddNewSurfacicCircPattern(hybridShapeAssemble, 1, 2, 20.0, 45.0, 1, 1, ptRef, reference, true, 0.0, true, false);
			CatiaCompat.NormalizeFeature(circPattern, "CircPattern");
			circPattern.CircularPatternParameters = CatCircularPatternParameters.catInstancesandAngularSpacing;
			relations = part.Relations;
			AngularRepartition angularRepartition = circPattern.AngularRepartition;
			intParam = angularRepartition.InstancesCount;
			Relations relations70 = relations;
			iFormulaBody = "Formula.12";
			iPartNumber = "";
			IntParam iOutputParameter61 = intParam;
			docType = "Z";
			formula = CatiaCompat.CreateFormula(relations70, ref iFormulaBody, ref iPartNumber, iOutputParameter61, ref docType);
			Formula formula68 = formula;
			iFormulaBody = "Formula.12";
			formula68.Rename(ref iFormulaBody);
			relations3 = part.Relations;
			AngularRepartition angularRepartition2 = circPattern.AngularRepartition;
			dimension = angularRepartition2.AngularSpacing;
			Relations relations71 = relations3;
			iFormulaBody = "Formula.13";
			iPartNumber = "";
			Dimension iOutputParameter62 = dimension;
			docType = "360/Z";
			formula3 = CatiaCompat.CreateFormula(relations71, ref iFormulaBody, ref iPartNumber, iOutputParameter62, ref docType);
			Formula formula69 = formula3;
			iFormulaBody = "Formula.13";
			formula69.Rename(ref iFormulaBody);
			Formula formula70 = formula3;
			iFormulaBody = "360deg/Z";
			formula70.Modify(ref iFormulaBody);
			Formula formula71 = formula3;
			iFormulaBody = "Formula.13";
			formula71.Rename(ref iFormulaBody);
			HybridShapes hybridShapes87 = hybridShapes;
			iIndex = "Line.1";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes87, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			circPattern.SetRotationAxis(reference2);
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapes hybridShapes88 = hybridShapes;
			iIndex = "CircPattern.1";
			circPattern = (CircPattern)CatiaCompat.GetHybridShape(hybridShapes88, ref iIndex);
			ptRef = part.CreateReferenceFromObject(circPattern);
			HybridShapes hybridShapes89 = hybridShapes;
			iIndex = "Join.1";
			hybridShapeAssemble = (HybridShapeAssemble)CatiaCompat.GetHybridShape(hybridShapes89, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeAssemble);
			Factory instance66 = hybridShapeFactory;
			array3 = new object[2] { ptRef, reference };
			object[] arguments66 = array3;
			array2 = new bool[2] { true, true };
			object obj60 = NewLateBinding.LateGet(instance66, null, "AddNewJoin", arguments66, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeAssemble hybridShapeAssemble2 = (HybridShapeAssemble)obj60;
			hybridShapeAssemble2.SetConnex(true);
			hybridShapeAssemble2.SetManifold(true);
			hybridShapeAssemble2.SetSimplify(false);
			hybridShapeAssemble2.SetSuppressMode(false);
			hybridShapeAssemble2.SetDeviation(0.1);
			hybridShapeAssemble2.SetAngularToleranceMode(false);
			hybridShapeAssemble2.SetAngularTolerance(0.5);
			hybridShapeAssemble2.SetFederationPropagation(0);
			body.InsertHybridShape(hybridShapeAssemble2);
			CatiaCompat.NormalizeFeature(hybridShapeAssemble2, "Join");
			part.InWorkObject = hybridShapeAssemble2;
			pad = shapeFactory.AddNewPadFromRef(ptRef, 20.0);
			CatiaCompat.NormalizeFeature(pad, "Pad");
			HybridShapes hybridShapes90 = hybridShapes;
			iIndex = "Join.2";
			hybridShapeAssemble = (HybridShapeAssemble)CatiaCompat.GetHybridShape(hybridShapes90, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeAssemble);
			pad.SetProfileElement(reference);
			reference2 = part.CreateReferenceFromObject(hybridShapeAssemble);
			pad.SetProfileElement(reference2);
			relations = part.Relations;
			Limit firstLimit = pad.FirstLimit;
			length = firstLimit.Dimension;
			Relations relations72 = relations;
			iFormulaBody = "Formula.15";
			iPartNumber = "";
			Length iOutputParameter63 = length;
			docType = "thick ";
			formula = CatiaCompat.CreateFormula(relations72, ref iFormulaBody, ref iPartNumber, iOutputParameter63, ref docType);
			Formula formula72 = formula;
			iFormulaBody = "Formula.15";
			formula72.Rename(ref iFormulaBody);
			HybridShapes hybridShapes91 = hybridShapes;
			iIndex = "Point.1";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes91, ref iIndex);
			ptRef = part.CreateReferenceFromObject(hybridShapePointCoord);
			originElements = part.OriginElements;
			iObject2 = (HybridShapePlaneExplicit)originElements.PlaneYZ;
			reference = part.CreateReferenceFromObject(iObject2);
			Factory instance67 = hybridShapeFactory;
			array3 = new object[4] { ptRef, reference, false, 5.0 };
			object[] arguments67 = array3;
			array2 = new bool[4] { true, true, false, false };
			object obj61 = NewLateBinding.LateGet(instance67, null, "AddNewCircleCtrRad", arguments67, null, null, array2);
			if (array2[0])
			{
				ptRef = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeCircleCtrRad = (HybridShapeCircleCtrRad)obj61;
			CatiaCompat.SetLimitation(hybridShapeCircleCtrRad, 1);
			bodies = part.Bodies;
			Bodies bodies9 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies9, ref iIndex);
			body.InsertHybridShape(hybridShapeCircleCtrRad);
			CatiaCompat.NormalizeFeature(hybridShapeCircleCtrRad, "Circle");
			part.InWorkObject = hybridShapeCircleCtrRad;
			part = partDocument.Part;
			shapeFactory = (ShapeFactory)part.ShapeFactory;
			Part part15 = part;
			iFormulaBody = "";
			ptRef = part15.CreateReferenceFromName(ref iFormulaBody);
			Pocket pocket = shapeFactory.AddNewPocketFromRef(ptRef, 20.0);
			CatiaCompat.NormalizeFeature(pocket, "Pocket");
			bodies = part.Bodies;
			Bodies bodies10 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies10, ref iIndex);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes92 = hybridShapes;
			iIndex = "Circle.5";
			hybridShapeCircleCtrRad = (HybridShapeCircleCtrRad)CatiaCompat.GetHybridShape(hybridShapes92, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeCircleCtrRad);
			pocket.SetProfileElement(reference);
			reference2 = part.CreateReferenceFromObject(hybridShapeCircleCtrRad);
			pocket.SetProfileElement(reference2);
			pocket.IsSymmetric = true;
			pocket.IsSymmetric = false;
			pocket.IsThin = true;
			pocket.IsThin = false;
			pocket.DirectionOrientation = CatPrismOrientation.catRegularOrientation;
			firstLimit = pocket.FirstLimit;
			firstLimit.LimitMode = CatLimitMode.catUpThruNextLimit;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters81 = parameters;
			iIndex = "SpureGear\\PartBody\\Circle.5\\Radius";
			length = (Length)CatiaCompat.GetParameter(parameters81, ref iIndex);
			Relations relations73 = relations;
			iFormulaBody = "Formula.34";
			iPartNumber = "";
			Length iOutputParameter64 = length;
			docType = "`Bore Diameter` /2";
			formula = CatiaCompat.CreateFormula(relations73, ref iFormulaBody, ref iPartNumber, iOutputParameter64, ref docType);
			Formula formula73 = formula;
			iFormulaBody = "Formula.34";
			formula73.Rename(ref iFormulaBody);
			Formula formula74 = formula;
			iFormulaBody = "Formula.34";
			formula74.Rename(ref iFormulaBody);
			PartDocument partDocument5 = partDocument;
			iFormulaBody = "SpureGear";
			product = (Product)partDocument5.GetItem(ref iFormulaBody);
			Product product7 = product;
			iFormulaBody = "SpureGear-m=" + MyProject.Forms.SPF1.TextBoxRackm.Text + "-Z=" + MyProject.Forms.SPF1.TextBoxRackZ1.Text;
			product7.set_PartNumber(ref iFormulaBody);
			part.Update();
			Parameters parameters82 = parameters;
			iIndex = "m";
			length = (Length)CatiaCompat.GetParameter(parameters82, ref iIndex);
			length.Value = MeowFoundations.ParseDouble(MyProject.Forms.SPF1.TextBoxRackm.Text);
			part.Update();
			productDocument = (ProductDocument)application.ActiveDocument;
			Selection selection = productDocument.Selection;
			iFormulaBody = "(CATPrtSearch.AxisSystem.Visibility=Visible + (CATPrtSearch.Surface.Visibility=Visible + (CATPrtSearch.Wireframe.Visibility=Visible + CATPrtSearch.Sketch.Visibility=Visible))),all";
			selection.Search(ref iFormulaBody);
			VisPropertySet visProperties = selection.VisProperties;
			visProperties.SetShow(CatVisPropertyShow.catVisPropertyNoShowAttr);
			selection.Clear();
			part.Update();
			AnyObject instance68 = (AnyObject)NewLateBinding.LateGet(application.ActiveDocument, null, "Product", new object[0], null, null, null);
			Product fixedPart = (Product)NewLateBinding.LateGet(NewLateBinding.LateGet(instance68, null, "Products", new object[0], null, null, null), null, "Item", new object[1] { 1 }, null, null, null);
			NewLateBinding.LateCall(instance68, null, "ApplyWorkMode", new object[1] { 2 }, null, null, null, true);
			string text = "Rack & Pinion/Center Distance.1/!Line.7";
			array3 = new object[1] { text };
			object[] arguments68 = array3;
			array2 = new bool[1] { true };
			object obj62 = CatiaCompat.CreateReferenceFromName(instance68, ref text);
			if (array2[0])
			{
				text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(string));
			}
			Reference reference25 = (Reference)obj62;
			text = "Rack & Pinion/Part1.2/!Line.1";
			array3 = new object[1] { text };
			object[] arguments69 = array3;
			array2 = new bool[1] { true };
			object obj63 = CatiaCompat.CreateReferenceFromName(instance68, ref text);
			if (array2[0])
			{
				text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(string));
			}
			Reference reference26 = (Reference)obj63;
			text = "Rack & Pinion/Center Distance.1/!Plane.3";
			array3 = new object[1] { text };
			object[] arguments70 = array3;
			array2 = new bool[1] { true };
			object obj64 = CatiaCompat.CreateReferenceFromName(instance68, ref text);
			if (array2[0])
			{
				text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(string));
			}
			Reference reference27 = (Reference)obj64;
			text = "Rack & Pinion/Part1.2/!Plane.2";
			array3 = new object[1] { text };
			object[] arguments71 = array3;
			array2 = new bool[1] { true };
			object obj65 = CatiaCompat.CreateReferenceFromName(instance68, ref text);
			if (array2[0])
			{
				text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(string));
			}
			Reference reference28 = (Reference)obj65;
			text = "Rack & Pinion/Center Distance.1/!Line.6";
			array3 = new object[1] { text };
			object[] arguments72 = array3;
			array2 = new bool[1] { true };
			object obj66 = CatiaCompat.CreateReferenceFromName(instance68, ref text);
			if (array2[0])
			{
				text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(string));
			}
			Reference reference29 = (Reference)obj66;
			text = "Rack & Pinion/Part1.1/!Line.6";
			array3 = new object[1] { text };
			object[] arguments73 = array3;
			array2 = new bool[1] { true };
			object obj67 = CatiaCompat.CreateReferenceFromName(instance68, ref text);
			if (array2[0])
			{
				text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(string));
			}
			Reference reference30 = (Reference)obj67;
			text = "Rack & Pinion/Center Distance.1/!Plane.4";
			array3 = new object[1] { text };
			object[] arguments74 = array3;
			array2 = new bool[1] { true };
			object obj68 = CatiaCompat.CreateReferenceFromName(instance68, ref text);
			if (array2[0])
			{
				text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(string));
			}
			Reference reference31 = (Reference)obj68;
			text = "Rack & Pinion/Part1.1/!Plane.3";
			array3 = new object[1] { text };
			object[] arguments75 = array3;
			array2 = new bool[1] { true };
			object obj69 = CatiaCompat.CreateReferenceFromName(instance68, ref text);
			if (array2[0])
			{
				text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(string));
			}
			Reference reference32 = (Reference)obj69;
			Mechanisms mechanisms;
			try
			{
				string workbenchName = "KinematicsWorkbench";
				Workbench workbench = application.ActiveDocument.GetWorkbench(ref workbenchName);
				mechanisms = (Mechanisms)NewLateBinding.LateGet(workbench, null, "Mechanisms", new object[0], null, null, null);
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				mechanisms = (Mechanisms)NewLateBinding.LateGet(instance68, null, "GetTechnologicalObject", new object[1] { "Mechanisms" }, null, null, null);
				ProjectData.ClearProjectError();
			}
			Mechanism mechanism = mechanisms.Add();
			CatiaCompat.NormalizeMechanism(mechanism);
			int count = mechanisms.Count;
			string name = mechanism.Name;
			mechanism.FixedPart = fixedPart;
			object[] iListElem = new object[4] { reference25, reference26, reference27, reference28 };
			object[] iListElem2 = new object[4] { reference29, reference30, reference31, reference32 };
			iFormulaBody = "CATKinRevoluteJoint";
			Joint iJoint = mechanism.AddJoint(ref iFormulaBody, iListElem);
			iFormulaBody = "CATKinPrismaticJoint";
			Joint iJoint2 = mechanism.AddJoint(ref iFormulaBody, iListElem2);
			int nbJoints = mechanism.NbJoints;
			iFormulaBody = "CATKinAngleCmd";
			MechanismCommand mechanismCommand = mechanism.AddCommand(ref iFormulaBody, iJoint);
			iFormulaBody = "CATKinLengthCmd";
			MechanismCommand mechanismCommand2 = mechanism.AddCommand(ref iFormulaBody, iJoint2);
			Publications publications = (Publications)NewLateBinding.LateGet(instance68, null, "Publications", new object[0], null, null, null);
			parameters = (Parameters)NewLateBinding.LateGet(instance68, null, "Parameters", new object[0], null, null, null);
			Parameters parameters83 = parameters;
			iIndex = "Mechanism.1\\KINTime";
			Dimension dimension10 = (Dimension)CatiaCompat.GetParameter(parameters83, ref iIndex);
			dimension10.Value = 10.0;
			relations = (Relations)NewLateBinding.LateGet(instance68, null, "Relations", new object[0], null, null, null);
			parameters3 = (Parameters)NewLateBinding.LateGet(instance68, null, "Parameters", new object[0], null, null, null);
			Parameters parameters84 = parameters3;
			iIndex = "Mechanism.1\\Commands\\Command.1\\Angle";
			dimension = (Dimension)CatiaCompat.GetParameter(parameters84, ref iIndex);
			Relations relations74 = relations;
			iFormulaBody = "Formula.1";
			iPartNumber = "";
			Dimension iOutputParameter65 = dimension;
			docType = "Mechanism.1\\KINTime *-36deg/1s";
			formula = CatiaCompat.CreateFormula(relations74, ref iFormulaBody, ref iPartNumber, iOutputParameter65, ref docType);
			Formula formula75 = formula;
			iFormulaBody = "Formula.1";
			formula75.Rename(ref iFormulaBody);
			relations3 = (Relations)NewLateBinding.LateGet(instance68, null, "Relations", new object[0], null, null, null);
			parameters5 = (Parameters)NewLateBinding.LateGet(instance68, null, "Parameters", new object[0], null, null, null);
			Parameters parameters85 = parameters3;
			iIndex = "Mechanism.1\\Commands\\Command.2\\Length";
			length = (Length)CatiaCompat.GetParameter(parameters85, ref iIndex);
			Relations relations75 = relations3;
			iFormulaBody = "Formula.2";
			iPartNumber = "";
			Length iOutputParameter66 = length;
			docType = "Mechanism.1\\KINTime*" + MyProject.Forms.SPF1.TextBoxRackm.Text + "*" + MyProject.Forms.SPF1.TextBoxRackZ1.Text + "*PI/10*1mm/1s";
			formula3 = CatiaCompat.CreateFormula(relations75, ref iFormulaBody, ref iPartNumber, iOutputParameter66, ref docType);
			Formula formula76 = formula3;
			iFormulaBody = "Formula.2";
			formula76.Rename(ref iFormulaBody);
			productDocument = (ProductDocument)application.ActiveDocument;
			product = productDocument.Product;
			Product product8 = product;
			iFormulaBody = "Rack And Pinion-Z";
			product8.set_PartNumber(ref iFormulaBody);
		}
	}
}
