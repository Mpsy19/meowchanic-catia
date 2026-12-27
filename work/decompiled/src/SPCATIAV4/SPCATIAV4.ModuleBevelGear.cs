using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using HybridShapeTypeLib;
using INFITF;
using KnowledgewareTypeLib;
using MECMOD;
using Microsoft.VisualBasic.CompilerServices;
using PARTITF;
using ProductStructureTypeLib;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class ModuleBevelGear
	{
		public static void BevelGearSingle()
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
			PartDocument partDocument = (PartDocument)CatiaCompat.AddDocument(documents, ref docType);
			PartDocument partDocument2 = partDocument;
			docType = "Part1";
			Product product = (Product)partDocument2.GetItem(ref docType);
			Product product2 = product;
			docType = "bevelGear";
			product2.set_PartNumber(ref docType);
			Part part = partDocument.Part;
			Parameters parameters = part.Parameters;
			Parameters parameters2 = parameters;
			docType = "";
			string iMagnitude = "LENGTH";
			Length length = (Length)parameters2.CreateDimension(ref docType, ref iMagnitude, 0.0);
			Length length2 = length;
			iMagnitude = "m";
			length2.Rename(ref iMagnitude);
			length.Value = 2.0;
			Parameters parameters3 = part.Parameters;
			Parameters parameters4 = parameters3;
			iMagnitude = "";
			docType = "ANGLE";
			Angle angle = (Angle)parameters4.CreateDimension(ref iMagnitude, ref docType, 0.0);
			Angle angle2 = angle;
			iMagnitude = "a";
			angle2.Rename(ref iMagnitude);
			angle.Value = MeowFoundations.ParseDouble(MyProject.Forms.SPF1.TextBoxBevelPressureAngle.Text);
			Parameters parameters5 = part.Parameters;
			Parameters parameters6 = parameters5;
			iMagnitude = "";
			IntParam intParam = parameters6.CreateInteger(ref iMagnitude, 0);
			IntParam intParam2 = intParam;
			iMagnitude = "Z1";
			intParam2.Rename(ref iMagnitude);
			intParam.Value = MeowFoundations.ParseInt(MyProject.Forms.SPF1.Z1BevelTextBox.Text);
			parameters5 = part.Parameters;
			Parameters parameters7 = parameters5;
			iMagnitude = "";
			intParam = parameters7.CreateInteger(ref iMagnitude, 0);
			IntParam intParam3 = intParam;
			iMagnitude = "Z2";
			intParam3.Rename(ref iMagnitude);
			intParam.Value = MeowFoundations.ParseInt(MyProject.Forms.SPF1.Z2BevelTextBox.Text);
			Parameters parameters8 = parameters;
			iMagnitude = "";
			docType = "LENGTH";
			length = (Length)parameters8.CreateDimension(ref iMagnitude, ref docType, 0.0);
			Length length3 = length;
			iMagnitude = "id";
			length3.Rename(ref iMagnitude);
			length.Value = MeowFoundations.ParseDouble(MyProject.Forms.SPF1.idTextBox.Text);
			Parameters parameters9 = parameters;
			iMagnitude = "";
			docType = "LENGTH";
			length = (Length)parameters9.CreateDimension(ref iMagnitude, ref docType, 0.0);
			Length length4 = length;
			iMagnitude = "dZ";
			length4.Rename(ref iMagnitude);
			length.Value = MeowFoundations.ParseDouble(MyProject.Forms.SPF1.dzTextBox.Text);
			parameters = part.Parameters;
			Parameters parameters10 = parameters;
			iMagnitude = "";
			docType = "ANGLE";
			angle = (Angle)parameters10.CreateDimension(ref iMagnitude, ref docType, 0.0);
			Angle angle3 = angle;
			iMagnitude = "delta";
			angle3.Rename(ref iMagnitude);
			Relations relations = part.Relations;
			Relations relations2 = relations;
			iMagnitude = "Formula.5";
			docType = "";
			Angle iOutputParameter = angle;
			string iFormulaBody = "atan (Z1 /Z2 )";
			Formula formula = CatiaCompat.CreateFormula(relations2, ref iMagnitude, ref docType, iOutputParameter, ref iFormulaBody);
			Formula formula2 = formula;
			iFormulaBody = "Formula.5";
			formula2.Rename(ref iFormulaBody);
			Parameters parameters11 = part.Parameters;
			Parameters parameters12 = parameters11;
			iFormulaBody = "";
			iMagnitude = "LENGTH";
			Length length5 = (Length)parameters12.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			Length length6 = length5;
			iFormulaBody = "p";
			length6.Rename(ref iFormulaBody);
			relations = part.Relations;
			Relations relations3 = relations;
			iFormulaBody = "Formula.1";
			iMagnitude = "";
			Length iOutputParameter2 = length5;
			docType = "m *PI";
			formula = CatiaCompat.CreateFormula(relations3, ref iFormulaBody, ref iMagnitude, iOutputParameter2, ref docType);
			Formula formula3 = formula;
			iFormulaBody = "Formula.1";
			formula3.Rename(ref iFormulaBody);
			parameters11 = part.Parameters;
			Parameters parameters13 = parameters11;
			iFormulaBody = "";
			iMagnitude = "LENGTH";
			length5 = (Length)parameters13.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			Length length7 = length5;
			iFormulaBody = "rp";
			length7.Rename(ref iFormulaBody);
			relations = part.Relations;
			Relations relations4 = relations;
			iFormulaBody = "Formula.1";
			iMagnitude = "";
			Length iOutputParameter3 = length5;
			docType = "m *Z1 /2";
			formula = CatiaCompat.CreateFormula(relations4, ref iFormulaBody, ref iMagnitude, iOutputParameter3, ref docType);
			Formula formula4 = formula;
			iFormulaBody = "Formula.1";
			formula4.Rename(ref iFormulaBody);
			parameters11 = part.Parameters;
			Parameters parameters14 = parameters11;
			iFormulaBody = "";
			iMagnitude = "LENGTH";
			length5 = (Length)parameters14.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			Length length8 = length5;
			iFormulaBody = "rc";
			length8.Rename(ref iFormulaBody);
			relations = part.Relations;
			Relations relations5 = relations;
			iFormulaBody = "Formula.1";
			iMagnitude = "";
			Length iOutputParameter4 = length5;
			docType = "rp / cos( delta )";
			formula = CatiaCompat.CreateFormula(relations5, ref iFormulaBody, ref iMagnitude, iOutputParameter4, ref docType);
			Formula formula5 = formula;
			iFormulaBody = "Formula.1";
			formula5.Rename(ref iFormulaBody);
			parameters11 = part.Parameters;
			Parameters parameters15 = parameters11;
			iFormulaBody = "";
			iMagnitude = "LENGTH";
			length5 = (Length)parameters15.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			Length length9 = length5;
			iFormulaBody = "rb";
			length9.Rename(ref iFormulaBody);
			relations = part.Relations;
			Relations relations6 = relations;
			iFormulaBody = "Formula.1";
			iMagnitude = "";
			Length iOutputParameter5 = length5;
			docType = "rc * cos( a )";
			formula = CatiaCompat.CreateFormula(relations6, ref iFormulaBody, ref iMagnitude, iOutputParameter5, ref docType);
			Formula formula6 = formula;
			iFormulaBody = "Formula.1";
			formula6.Rename(ref iFormulaBody);
			parameters11 = part.Parameters;
			Parameters parameters16 = parameters11;
			iFormulaBody = "";
			iMagnitude = "LENGTH";
			length5 = (Length)parameters16.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			Length length10 = length5;
			iFormulaBody = "lc";
			length10.Rename(ref iFormulaBody);
			relations = part.Relations;
			Relations relations7 = relations;
			iFormulaBody = "Formula.1";
			iMagnitude = "";
			Length iOutputParameter6 = length5;
			docType = "rc / sin( delta )";
			formula = CatiaCompat.CreateFormula(relations7, ref iFormulaBody, ref iMagnitude, iOutputParameter6, ref docType);
			Formula formula7 = formula;
			iFormulaBody = "Formula.1";
			formula7.Rename(ref iFormulaBody);
			parameters11 = part.Parameters;
			Parameters parameters17 = parameters11;
			iFormulaBody = "";
			iMagnitude = "LENGTH";
			length5 = (Length)parameters17.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			Length length11 = length5;
			iFormulaBody = "ha";
			length11.Rename(ref iFormulaBody);
			relations = part.Relations;
			Relations relations8 = relations;
			iFormulaBody = "Formula.1";
			iMagnitude = "";
			Length iOutputParameter7 = length5;
			docType = "m";
			formula = CatiaCompat.CreateFormula(relations8, ref iFormulaBody, ref iMagnitude, iOutputParameter7, ref docType);
			Formula formula8 = formula;
			iFormulaBody = "Formula.1";
			formula8.Rename(ref iFormulaBody);
			parameters11 = part.Parameters;
			Parameters parameters18 = parameters11;
			iFormulaBody = "";
			iMagnitude = "LENGTH";
			length5 = (Length)parameters18.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			Length length12 = length5;
			iFormulaBody = "hf";
			length12.Rename(ref iFormulaBody);
			relations = part.Relations;
			Relations relations9 = relations;
			iFormulaBody = "Formula.1";
			iMagnitude = "";
			Length iOutputParameter8 = length5;
			docType = "m *1.25";
			formula = CatiaCompat.CreateFormula(relations9, ref iFormulaBody, ref iMagnitude, iOutputParameter8, ref docType);
			Formula formula9 = formula;
			iFormulaBody = "Formula.1";
			formula9.Rename(ref iFormulaBody);
			parameters = part.Parameters;
			Parameters parameters19 = parameters;
			iFormulaBody = "";
			RealParam realParam = parameters19.CreateReal(ref iFormulaBody, 0.0);
			RealParam realParam2 = realParam;
			iFormulaBody = "ratio";
			realParam2.Rename(ref iFormulaBody);
			relations = part.Relations;
			Relations relations10 = relations;
			iFormulaBody = "Formula.10";
			iMagnitude = "";
			RealParam iOutputParameter9 = realParam;
			docType = "1 - id / lc / cos( delta )";
			formula = CatiaCompat.CreateFormula(relations10, ref iFormulaBody, ref iMagnitude, iOutputParameter9, ref docType);
			Formula formula10 = formula;
			iFormulaBody = "Formula.10";
			formula10.Rename(ref iFormulaBody);
			Parameters parameters20 = part.Parameters;
			iFormulaBody = "";
			iMagnitude = "LENGTH";
			Length length13 = (Length)parameters20.CreateDimension(ref iFormulaBody, ref iMagnitude, 15.0);
			iFormulaBody = "thick";
			length13.Rename(ref iFormulaBody);
			Relations relations11 = part.Relations;
			iFormulaBody = "Yd";
			iMagnitude = "/*Law created by ehsan 11/29/2014*/";
			docType = "";
			Law law = relations11.CreateLaw(ref iFormulaBody, ref iMagnitude, ref docType);
			iFormulaBody = "yd";
			iMagnitude = "LENGTH";
			law.AddFormalParameter(ref iFormulaBody, ref iMagnitude);
			iFormulaBody = "t";
			iMagnitude = "Real";
			law.AddFormalParameter(ref iFormulaBody, ref iMagnitude);
			iFormulaBody = "yd = rb * ( sin( t * PI * 1rad ) - cos( t * PI * 1rad ) * t * PI )";
			law.Modify(ref iFormulaBody);
			iFormulaBody = "yd";
			law.Rename(ref iFormulaBody);
			Relations relations12 = part.Relations;
			iFormulaBody = "zd";
			iMagnitude = "/*Law created by ehsan 11/29/2014*/";
			docType = "";
			Law law2 = relations12.CreateLaw(ref iFormulaBody, ref iMagnitude, ref docType);
			iFormulaBody = "xd";
			iMagnitude = "LENGTH";
			law2.AddFormalParameter(ref iFormulaBody, ref iMagnitude);
			iFormulaBody = "t";
			iMagnitude = "Real";
			law2.AddFormalParameter(ref iFormulaBody, ref iMagnitude);
			iFormulaBody = "xd = rb * ( cos( t * PI * 1rad ) + sin( t * PI * 1rad ) * t * PI )";
			law2.Modify(ref iFormulaBody);
			iFormulaBody = "xd";
			law2.Rename(ref iFormulaBody);
			parameters = part.Parameters;
			Parameters parameters21 = parameters;
			iFormulaBody = "";
			iMagnitude = "ANGLE";
			angle = (Angle)parameters21.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			Angle angle4 = angle;
			iFormulaBody = "tc";
			angle4.Rename(ref iFormulaBody);
			relations = part.Relations;
			Relations relations13 = relations;
			iFormulaBody = "Formula.5";
			iMagnitude = "";
			Angle iOutputParameter10 = angle;
			docType = "-atan( Relations\\yd.Evaluate( a / 180deg ) / Relations\\xd.Evaluate( a / 180deg ) )";
			formula = CatiaCompat.CreateFormula(relations13, ref iFormulaBody, ref iMagnitude, iOutputParameter10, ref docType);
			Formula formula11 = formula;
			iFormulaBody = "Formula.5";
			formula11.Rename(ref iFormulaBody);
			parameters = part.Parameters;
			Parameters parameters22 = parameters;
			iFormulaBody = "";
			iMagnitude = "LENGTH";
			length = (Length)parameters22.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			Length length14 = length;
			iFormulaBody = "bore diameter";
			length14.Rename(ref iFormulaBody);
			length.Value = 5.0;
			Length length15 = length;
			iFormulaBody = "Bore Diameter";
			length15.Rename(ref iFormulaBody);
			part = partDocument.Part;
			Factory hybridShapeFactory = part.HybridShapeFactory;
			HybridShapePointCoord hybridShapePointCoord = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 0.0, 0.0, 0.0 }, null, null, null);
			Bodies bodies = part.Bodies;
			Bodies bodies2 = bodies;
			object iIndex = "PartBody";
			Body body = CatiaCompat.GetBody(bodies2, ref iIndex);
			body.InsertHybridShape(hybridShapePointCoord);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord, "Point");
			part.InWorkObject = hybridShapePointCoord;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters23 = parameters;
			iIndex = "PartBody\\Point.1\\Z";
			length = (Length)CatiaCompat.GetParameter(parameters23, ref iIndex);
			Relations relations14 = relations;
			iFormulaBody = "Formula.13";
			iMagnitude = "";
			Length iOutputParameter11 = length;
			docType = "dZ - rp * tan( delta )";
			formula = CatiaCompat.CreateFormula(relations14, ref iFormulaBody, ref iMagnitude, iOutputParameter11, ref docType);
			Formula formula12 = formula;
			iFormulaBody = "Formula.13";
			formula12.Rename(ref iFormulaBody);
			HybridShapePointCoord hybridShapePointCoord2 = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 0.0, 0.0, 50.0 }, null, null, null);
			body.InsertHybridShape(hybridShapePointCoord2);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord2, "Point");
			part.InWorkObject = hybridShapePointCoord2;
			Parameters parameters24 = parameters;
			iIndex = "PartBody\\Point.2\\Z";
			length = (Length)CatiaCompat.GetParameter(parameters24, ref iIndex);
			Relations relations15 = relations;
			iFormulaBody = "Formula.14";
			iMagnitude = "";
			Length iOutputParameter12 = length;
			docType = "dZ - rp * tan( delta ) + lc";
			formula = CatiaCompat.CreateFormula(relations15, ref iFormulaBody, ref iMagnitude, iOutputParameter12, ref docType);
			Formula formula13 = formula;
			iFormulaBody = "Formula.14";
			formula13.Rename(ref iFormulaBody);
			HybridShapes hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes2 = hybridShapes;
			iIndex = "Point.1";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes2, ref iIndex);
			Reference reference = part.CreateReferenceFromObject(hybridShapePointCoord);
			HybridShapes hybridShapes3 = hybridShapes;
			iIndex = "Point.2";
			hybridShapePointCoord2 = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes3, ref iIndex);
			Reference reference2 = part.CreateReferenceFromObject(hybridShapePointCoord2);
			Factory instance = hybridShapeFactory;
			object[] array = new object[2] { reference, reference2 };
			object[] arguments = array;
			bool[] array2 = new bool[2] { true, true };
			object obj = NewLateBinding.LateGet(instance, null, "AddNewLinePtPt", arguments, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(Reference));
			}
			HybridShapeLinePtPt hybridShapeLinePtPt = (HybridShapeLinePtPt)obj;
			body.InsertHybridShape(hybridShapeLinePtPt);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt, "Line");
			part.InWorkObject = hybridShapeLinePtPt;
			HybridShapes hybridShapes4 = hybridShapes;
			iIndex = "Line.1";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes4, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			OriginElements originElements = part.OriginElements;
			HybridShapePlaneExplicit iObject = (HybridShapePlaneExplicit)originElements.PlaneYZ;
			reference2 = part.CreateReferenceFromObject(iObject);
			HybridShapes hybridShapes5 = hybridShapes;
			iIndex = "Point.2";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes5, ref iIndex);
			Reference reference3 = part.CreateReferenceFromObject(hybridShapePointCoord);
			Factory instance2 = hybridShapeFactory;
			object[] array3 = new object[8] { reference, reference2, reference3, false, 0.0, 20.0, -45.0, true };
			object[] arguments2 = array3;
			array2 = new bool[8] { true, true, true, false, false, false, false, false };
			object obj2 = NewLateBinding.LateGet(instance2, null, "AddNewLineAngle", arguments2, null, null, array2);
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
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
			}
			HybridShapeLineAngle hybridShapeLineAngle = (HybridShapeLineAngle)obj2;
			body.InsertHybridShape(hybridShapeLineAngle);
			CatiaCompat.NormalizeFeature(hybridShapeLineAngle, "Line");
			part.InWorkObject = hybridShapeLineAngle;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters25 = parameters;
			iIndex = "PartBody\\Line.2\\End";
			length = (Length)CatiaCompat.GetParameter(parameters25, ref iIndex);
			Relations relations16 = relations;
			iFormulaBody = "Formula.16";
			iMagnitude = "";
			Length iOutputParameter13 = length;
			docType = "lc * cos( delta )";
			formula = CatiaCompat.CreateFormula(relations16, ref iFormulaBody, ref iMagnitude, iOutputParameter13, ref docType);
			Formula formula14 = formula;
			iFormulaBody = "Formula.16";
			formula14.Rename(ref iFormulaBody);
			Relations relations17 = part.Relations;
			parameters3 = part.Parameters;
			Parameters parameters26 = parameters3;
			iIndex = "PartBody\\Line.2\\Angle";
			angle = (Angle)CatiaCompat.GetParameter(parameters26, ref iIndex);
			Relations relations18 = relations17;
			iFormulaBody = "Formula.17";
			iMagnitude = "";
			Angle iOutputParameter14 = angle;
			docType = "-delta ";
			Formula formula15 = CatiaCompat.CreateFormula(relations18, ref iFormulaBody, ref iMagnitude, iOutputParameter14, ref docType);
			Formula formula16 = formula15;
			iFormulaBody = "Formula.17";
			formula16.Rename(ref iFormulaBody);
			HybridShapes hybridShapes6 = hybridShapes;
			iIndex = "Point.1";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes6, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapePointCoord);
			HybridShapes hybridShapes7 = hybridShapes;
			iIndex = "Line.2";
			hybridShapeLineAngle = (HybridShapeLineAngle)CatiaCompat.GetHybridShape(hybridShapes7, ref iIndex);
			Part part2 = part;
			iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMLine.2;1);None:(Limits1:();Limits2:();+1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			reference2 = part2.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeLineAngle);
			Factory instance3 = hybridShapeFactory;
			array3 = new object[2] { reference, reference2 };
			object[] arguments3 = array3;
			array2 = new bool[2] { true, true };
			object obj3 = NewLateBinding.LateGet(instance3, null, "AddNewLinePtPt", arguments3, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeLinePtPt = (HybridShapeLinePtPt)obj3;
			body.InsertHybridShape(hybridShapeLinePtPt);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt, "Line");
			part.InWorkObject = hybridShapeLinePtPt;
			iObject = (HybridShapePlaneExplicit)originElements.PlaneXY;
			reference = part.CreateReferenceFromObject(iObject);
			HybridShapes hybridShapes8 = hybridShapes;
			iIndex = "Line.2";
			hybridShapeLineAngle = (HybridShapeLineAngle)CatiaCompat.GetHybridShape(hybridShapes8, ref iIndex);
			Part part3 = part;
			iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMLine.2;1);None:(Limits1:();Limits2:();+1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			reference2 = part3.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeLineAngle);
			Factory instance4 = hybridShapeFactory;
			array3 = new object[2] { reference, reference2 };
			object[] arguments4 = array3;
			array2 = new bool[2] { true, true };
			object obj4 = NewLateBinding.LateGet(instance4, null, "AddNewPlaneOffsetPt", arguments4, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapePlaneOffsetPt hybridShapePlaneOffsetPt = (HybridShapePlaneOffsetPt)obj4;
			body.InsertHybridShape(hybridShapePlaneOffsetPt);
			CatiaCompat.NormalizeFeature(hybridShapePlaneOffsetPt, "Plane");
			part.InWorkObject = hybridShapePlaneOffsetPt;
			HybridShapes hybridShapes9 = hybridShapes;
			iIndex = "Line.1";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes9, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			HybridShapes hybridShapes10 = hybridShapes;
			iIndex = "Plane.1";
			hybridShapePlaneOffsetPt = (HybridShapePlaneOffsetPt)CatiaCompat.GetHybridShape(hybridShapes10, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapePlaneOffsetPt);
			Factory instance5 = hybridShapeFactory;
			array3 = new object[2] { reference, reference2 };
			object[] arguments5 = array3;
			array2 = new bool[2] { true, true };
			object obj5 = NewLateBinding.LateGet(instance5, null, "AddNewIntersection", arguments5, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeIntersection hybridShapeIntersection = (HybridShapeIntersection)obj5;
			hybridShapeIntersection.PointType = 0;
			body.InsertHybridShape(hybridShapeIntersection);
			CatiaCompat.NormalizeFeature(hybridShapeIntersection, "Intersect");
			part.InWorkObject = hybridShapeIntersection;
			HybridShapes hybridShapes11 = hybridShapes;
			iIndex = "Intersect.1";
			hybridShapeIntersection = (HybridShapeIntersection)CatiaCompat.GetHybridShape(hybridShapes11, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeIntersection);
			HybridShapes hybridShapes12 = hybridShapes;
			iIndex = "Plane.1";
			hybridShapePlaneOffsetPt = (HybridShapePlaneOffsetPt)CatiaCompat.GetHybridShape(hybridShapes12, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapePlaneOffsetPt);
			Factory instance6 = hybridShapeFactory;
			array3 = new object[4] { reference, reference2, false, 20.0 };
			object[] arguments6 = array3;
			array2 = new bool[4] { true, true, false, false };
			object obj6 = NewLateBinding.LateGet(instance6, null, "AddNewCircleCtrRad", arguments6, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeCircleCtrRad hybridShapeCircleCtrRad = (HybridShapeCircleCtrRad)obj6;
			CatiaCompat.SetLimitation(hybridShapeCircleCtrRad, 1);
			body.InsertHybridShape(hybridShapeCircleCtrRad);
			CatiaCompat.NormalizeFeature(hybridShapeCircleCtrRad, "Circle");
			part.InWorkObject = hybridShapeCircleCtrRad;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters27 = parameters;
			iIndex = "PartBody\\Circle.1\\Radius";
			length = (Length)CatiaCompat.GetParameter(parameters27, ref iIndex);
			Relations relations19 = relations;
			iFormulaBody = "Formula.21";
			iMagnitude = "";
			Length iOutputParameter15 = length;
			docType = "rp ";
			formula = CatiaCompat.CreateFormula(relations19, ref iFormulaBody, ref iMagnitude, iOutputParameter15, ref docType);
			Formula formula17 = formula;
			iFormulaBody = "Formula.21";
			formula17.Rename(ref iFormulaBody);
			HybridShapes hybridShapes13 = hybridShapes;
			iIndex = "Intersect.1";
			hybridShapeIntersection = (HybridShapeIntersection)CatiaCompat.GetHybridShape(hybridShapes13, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeIntersection);
			HybridShapes hybridShapes14 = hybridShapes;
			iIndex = "Line.2";
			hybridShapeLineAngle = (HybridShapeLineAngle)CatiaCompat.GetHybridShape(hybridShapes14, ref iIndex);
			Part part4 = part;
			iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMLine.2;1);None:(Limits1:();Limits2:();+1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			reference2 = part4.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeLineAngle);
			HybridShapes hybridShapes15 = hybridShapes;
			iIndex = "Plane.1";
			hybridShapePlaneOffsetPt = (HybridShapePlaneOffsetPt)CatiaCompat.GetHybridShape(hybridShapes15, ref iIndex);
			reference3 = part.CreateReferenceFromObject(hybridShapePlaneOffsetPt);
			Factory instance7 = hybridShapeFactory;
			array3 = new object[6] { reference, reference2, reference3, false, 0.0, 30.0 };
			object[] arguments7 = array3;
			array2 = new bool[6] { true, true, true, false, false, false };
			object obj7 = NewLateBinding.LateGet(instance7, null, "AddNewCircleCtrPtWithAngles", arguments7, null, null, array2);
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
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
			}
			HybridShapeCircleCtrPt hybridShapeCircleCtrPt = (HybridShapeCircleCtrPt)obj7;
			CatiaCompat.SetLimitation(hybridShapeCircleCtrPt, 0);
			body.InsertHybridShape(hybridShapeCircleCtrPt);
			CatiaCompat.NormalizeFeature(hybridShapeCircleCtrPt, "Circle");
			part.InWorkObject = hybridShapeCircleCtrPt;
			HybridShapes hybridShapes16 = hybridShapes;
			iIndex = "Line.2";
			hybridShapeLineAngle = (HybridShapeLineAngle)CatiaCompat.GetHybridShape(hybridShapes16, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeLineAngle);
			HybridShapes hybridShapes17 = hybridShapes;
			iIndex = "Point.1";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes17, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapePointCoord);
			Factory instance8 = hybridShapeFactory;
			array3 = new object[2] { reference, reference2 };
			object[] arguments8 = array3;
			array2 = new bool[2] { true, true };
			object obj8 = NewLateBinding.LateGet(instance8, null, "AddNewPlaneNormal", arguments8, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapePlaneNormal hybridShapePlaneNormal = (HybridShapePlaneNormal)obj8;
			body.InsertHybridShape(hybridShapePlaneNormal);
			CatiaCompat.NormalizeFeature(hybridShapePlaneNormal, "Plane");
			part.InWorkObject = hybridShapePlaneNormal;
			HybridShapes hybridShapes18 = hybridShapes;
			iIndex = "Plane.2";
			hybridShapePlaneNormal = (HybridShapePlaneNormal)CatiaCompat.GetHybridShape(hybridShapes18, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapePlaneNormal);
			HybridShapes hybridShapes19 = hybridShapes;
			iIndex = "Point.1";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes19, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapePointCoord);
			Factory instance9 = hybridShapeFactory;
			array3 = new object[4] { reference, reference2, -1.806, 16.034 };
			object[] arguments9 = array3;
			array2 = new bool[4] { true, true, false, false };
			object obj9 = NewLateBinding.LateGet(instance9, null, "AddNewPointOnPlaneWithReference", arguments9, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapePointOnPlane hybridShapePointOnPlane = (HybridShapePointOnPlane)obj9;
			body.InsertHybridShape(hybridShapePointOnPlane);
			CatiaCompat.NormalizeFeature(hybridShapePointOnPlane, "Point");
			part.InWorkObject = hybridShapePointOnPlane;
			Parameters parameters28 = parameters;
			iIndex = "PartBody\\Point.3\\H";
			length = (Length)CatiaCompat.GetParameter(parameters28, ref iIndex);
			Relations relations20 = relations;
			iFormulaBody = "Formula.20";
			iMagnitude = "";
			Length iOutputParameter16 = length;
			docType = "Relations\\xd.Evaluate( 0 )";
			formula = CatiaCompat.CreateFormula(relations20, ref iFormulaBody, ref iMagnitude, iOutputParameter16, ref docType);
			Formula formula18 = formula;
			iFormulaBody = "Formula.20";
			formula18.Rename(ref iFormulaBody);
			relations17 = part.Relations;
			parameters3 = part.Parameters;
			Parameters parameters29 = parameters3;
			iIndex = "PartBody\\Point.3\\V";
			length5 = (Length)CatiaCompat.GetParameter(parameters29, ref iIndex);
			Relations relations21 = relations17;
			iFormulaBody = "Formula.21";
			iMagnitude = "";
			Length iOutputParameter17 = length5;
			docType = "Relations\\yd.Evaluate( 0 )";
			formula15 = CatiaCompat.CreateFormula(relations21, ref iFormulaBody, ref iMagnitude, iOutputParameter17, ref docType);
			Formula formula19 = formula15;
			iFormulaBody = "Formula.21";
			formula19.Rename(ref iFormulaBody);
			HybridShapes hybridShapes20 = hybridShapes;
			iIndex = "Plane.2";
			hybridShapePlaneNormal = (HybridShapePlaneNormal)CatiaCompat.GetHybridShape(hybridShapes20, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapePlaneNormal);
			HybridShapes hybridShapes21 = hybridShapes;
			iIndex = "Point.1";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes21, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapePointCoord);
			Factory instance10 = hybridShapeFactory;
			array3 = new object[4] { reference, reference2, -1.806, 16.034 };
			object[] arguments10 = array3;
			array2 = new bool[4] { true, true, false, false };
			object obj10 = NewLateBinding.LateGet(instance10, null, "AddNewPointOnPlaneWithReference", arguments10, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapePointOnPlane = (HybridShapePointOnPlane)obj10;
			body.InsertHybridShape(hybridShapePointOnPlane);
			CatiaCompat.NormalizeFeature(hybridShapePointOnPlane, "Point");
			part.InWorkObject = hybridShapePointOnPlane;
			Parameters parameters30 = parameters;
			iIndex = "PartBody\\Point.4\\H";
			length = (Length)CatiaCompat.GetParameter(parameters30, ref iIndex);
			Relations relations22 = relations;
			iFormulaBody = "Formula.20";
			iMagnitude = "";
			Length iOutputParameter18 = length;
			docType = "Relations\\xd.Evaluate( 0.1 )";
			formula = CatiaCompat.CreateFormula(relations22, ref iFormulaBody, ref iMagnitude, iOutputParameter18, ref docType);
			Formula formula20 = formula;
			iFormulaBody = "Formula.20";
			formula20.Rename(ref iFormulaBody);
			Parameters parameters31 = parameters3;
			iIndex = "PartBody\\Point.4\\V";
			length5 = (Length)CatiaCompat.GetParameter(parameters31, ref iIndex);
			Relations relations23 = relations17;
			iFormulaBody = "Formula.21";
			iMagnitude = "";
			Length iOutputParameter19 = length5;
			docType = "Relations\\yd.Evaluate( 0.1 )";
			formula15 = CatiaCompat.CreateFormula(relations23, ref iFormulaBody, ref iMagnitude, iOutputParameter19, ref docType);
			Formula formula21 = formula15;
			iFormulaBody = "Formula.21";
			formula21.Rename(ref iFormulaBody);
			HybridShapes hybridShapes22 = hybridShapes;
			iIndex = "Plane.2";
			hybridShapePlaneNormal = (HybridShapePlaneNormal)CatiaCompat.GetHybridShape(hybridShapes22, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapePlaneNormal);
			HybridShapes hybridShapes23 = hybridShapes;
			iIndex = "Point.1";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes23, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapePointCoord);
			Factory instance11 = hybridShapeFactory;
			array3 = new object[4] { reference, reference2, -1.806, 16.034 };
			object[] arguments11 = array3;
			array2 = new bool[4] { true, true, false, false };
			object obj11 = NewLateBinding.LateGet(instance11, null, "AddNewPointOnPlaneWithReference", arguments11, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapePointOnPlane = (HybridShapePointOnPlane)obj11;
			body.InsertHybridShape(hybridShapePointOnPlane);
			CatiaCompat.NormalizeFeature(hybridShapePointOnPlane, "Point");
			part.InWorkObject = hybridShapePointOnPlane;
			Parameters parameters32 = parameters;
			iIndex = "PartBody\\Point.5\\H";
			length = (Length)CatiaCompat.GetParameter(parameters32, ref iIndex);
			Relations relations24 = relations;
			iFormulaBody = "Formula.20";
			iMagnitude = "";
			Length iOutputParameter20 = length;
			docType = "Relations\\xd.Evaluate( 0.2 )";
			formula = CatiaCompat.CreateFormula(relations24, ref iFormulaBody, ref iMagnitude, iOutputParameter20, ref docType);
			Formula formula22 = formula;
			iFormulaBody = "Formula.20";
			formula22.Rename(ref iFormulaBody);
			Parameters parameters33 = parameters3;
			iIndex = "PartBody\\Point.5\\V";
			length5 = (Length)CatiaCompat.GetParameter(parameters33, ref iIndex);
			Relations relations25 = relations17;
			iFormulaBody = "Formula.21";
			iMagnitude = "";
			Length iOutputParameter21 = length5;
			docType = "Relations\\yd.Evaluate( 0.2 )";
			formula15 = CatiaCompat.CreateFormula(relations25, ref iFormulaBody, ref iMagnitude, iOutputParameter21, ref docType);
			Formula formula23 = formula15;
			iFormulaBody = "Formula.21";
			formula23.Rename(ref iFormulaBody);
			HybridShapes hybridShapes24 = hybridShapes;
			iIndex = "Plane.2";
			hybridShapePlaneNormal = (HybridShapePlaneNormal)CatiaCompat.GetHybridShape(hybridShapes24, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapePlaneNormal);
			HybridShapes hybridShapes25 = hybridShapes;
			iIndex = "Point.1";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes25, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapePointCoord);
			Factory instance12 = hybridShapeFactory;
			array3 = new object[4] { reference, reference2, -1.806, 16.034 };
			object[] arguments12 = array3;
			array2 = new bool[4] { true, true, false, false };
			object obj12 = NewLateBinding.LateGet(instance12, null, "AddNewPointOnPlaneWithReference", arguments12, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapePointOnPlane = (HybridShapePointOnPlane)obj12;
			body.InsertHybridShape(hybridShapePointOnPlane);
			CatiaCompat.NormalizeFeature(hybridShapePointOnPlane, "Point");
			part.InWorkObject = hybridShapePointOnPlane;
			Parameters parameters34 = parameters;
			iIndex = "PartBody\\Point.6\\H";
			length = (Length)CatiaCompat.GetParameter(parameters34, ref iIndex);
			Relations relations26 = relations;
			iFormulaBody = "Formula.20";
			iMagnitude = "";
			Length iOutputParameter22 = length;
			docType = "Relations\\xd.Evaluate( 0.3 )";
			formula = CatiaCompat.CreateFormula(relations26, ref iFormulaBody, ref iMagnitude, iOutputParameter22, ref docType);
			Formula formula24 = formula;
			iFormulaBody = "Formula.20";
			formula24.Rename(ref iFormulaBody);
			Parameters parameters35 = parameters3;
			iIndex = "PartBody\\Point.6\\V";
			length5 = (Length)CatiaCompat.GetParameter(parameters35, ref iIndex);
			Relations relations27 = relations17;
			iFormulaBody = "Formula.21";
			iMagnitude = "";
			Length iOutputParameter23 = length5;
			docType = "Relations\\yd.Evaluate( 0.3 )";
			formula15 = CatiaCompat.CreateFormula(relations27, ref iFormulaBody, ref iMagnitude, iOutputParameter23, ref docType);
			Formula formula25 = formula15;
			iFormulaBody = "Formula.21";
			formula25.Rename(ref iFormulaBody);
			reference = part.CreateReferenceFromObject(hybridShapePointCoord);
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapes hybridShapes26 = hybridShapes;
			iIndex = "Plane.2";
			hybridShapePlaneNormal = (HybridShapePlaneNormal)CatiaCompat.GetHybridShape(hybridShapes26, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapePlaneNormal);
			Factory instance13 = hybridShapeFactory;
			array3 = new object[1] { reference2 };
			object[] arguments13 = array3;
			array2 = new bool[1] { true };
			object obj13 = NewLateBinding.LateGet(instance13, null, "AddNewDirection", arguments13, null, null, array2);
			if (array2[0])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			HybridShapeDirection hybridShapeDirection = (HybridShapeDirection)obj13;
			Factory instance14 = hybridShapeFactory;
			array3 = new object[5] { reference, hybridShapeDirection, 0.0, 20.0, false };
			object[] arguments14 = array3;
			array2 = new bool[5] { true, true, false, false, false };
			object obj14 = NewLateBinding.LateGet(instance14, null, "AddNewLinePtDir", arguments14, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				hybridShapeDirection = (HybridShapeDirection)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(HybridShapeDirection));
			}
			HybridShapeLinePtDir hybridShapeLinePtDir = (HybridShapeLinePtDir)obj14;
			body.InsertHybridShape(hybridShapeLinePtDir);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtDir, "Line");
			part.InWorkObject = hybridShapeLinePtDir;
			HybridShapeRotate hybridShapeRotate = (HybridShapeRotate)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewEmptyRotate", new object[0], null, null, null);
			HybridShapes hybridShapes27 = hybridShapes;
			iIndex = "Point.3";
			hybridShapePointOnPlane = (HybridShapePointOnPlane)CatiaCompat.GetHybridShape(hybridShapes27, ref iIndex);
			reference3 = part.CreateReferenceFromObject(hybridShapePointOnPlane);
			hybridShapeRotate.ElemToRotate = reference3;
			hybridShapeRotate.VolumeResult = false;
			hybridShapeRotate.RotationType = 0;
			Reference axis = part.CreateReferenceFromObject(hybridShapeLinePtDir);
			hybridShapeRotate.Axis = axis;
			hybridShapeRotate.AngleValue = 90.0;
			body.InsertHybridShape(hybridShapeRotate);
			CatiaCompat.NormalizeFeature(hybridShapeRotate, "Rotate");
			part.InWorkObject = hybridShapeRotate;
			HybridShapeRotate hybridShapeRotate2 = (HybridShapeRotate)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewEmptyRotate", new object[0], null, null, null);
			HybridShapes hybridShapes28 = hybridShapes;
			iIndex = "Point.4";
			HybridShapePointOnPlane iObject2 = (HybridShapePointOnPlane)CatiaCompat.GetHybridShape(hybridShapes28, ref iIndex);
			Reference elemToRotate = part.CreateReferenceFromObject(iObject2);
			hybridShapeRotate2.ElemToRotate = elemToRotate;
			hybridShapeRotate2.VolumeResult = false;
			hybridShapeRotate2.RotationType = 0;
			Reference axis2 = part.CreateReferenceFromObject(hybridShapeLinePtDir);
			hybridShapeRotate2.Axis = axis2;
			hybridShapeRotate2.AngleValue = 90.0;
			body.InsertHybridShape(hybridShapeRotate2);
			CatiaCompat.NormalizeFeature(hybridShapeRotate2, "Rotate");
			part.InWorkObject = hybridShapeRotate2;
			HybridShapeRotate hybridShapeRotate3 = (HybridShapeRotate)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewEmptyRotate", new object[0], null, null, null);
			HybridShapes hybridShapes29 = hybridShapes;
			iIndex = "Point.5";
			HybridShapePointOnPlane iObject3 = (HybridShapePointOnPlane)CatiaCompat.GetHybridShape(hybridShapes29, ref iIndex);
			Reference elemToRotate2 = part.CreateReferenceFromObject(iObject3);
			hybridShapeRotate3.ElemToRotate = elemToRotate2;
			hybridShapeRotate3.VolumeResult = false;
			hybridShapeRotate3.RotationType = 0;
			Reference axis3 = part.CreateReferenceFromObject(hybridShapeLinePtDir);
			hybridShapeRotate3.Axis = axis3;
			hybridShapeRotate3.AngleValue = 90.0;
			body.InsertHybridShape(hybridShapeRotate3);
			CatiaCompat.NormalizeFeature(hybridShapeRotate3, "Rotate");
			part.InWorkObject = hybridShapeRotate3;
			HybridShapeRotate hybridShapeRotate4 = (HybridShapeRotate)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewEmptyRotate", new object[0], null, null, null);
			HybridShapes hybridShapes30 = hybridShapes;
			iIndex = "Point.6";
			HybridShapePointOnPlane iObject4 = (HybridShapePointOnPlane)CatiaCompat.GetHybridShape(hybridShapes30, ref iIndex);
			Reference elemToRotate3 = part.CreateReferenceFromObject(iObject4);
			hybridShapeRotate4.ElemToRotate = elemToRotate3;
			hybridShapeRotate4.VolumeResult = false;
			hybridShapeRotate4.RotationType = 0;
			Reference axis4 = part.CreateReferenceFromObject(hybridShapeLinePtDir);
			hybridShapeRotate4.Axis = axis4;
			hybridShapeRotate4.AngleValue = 90.0;
			body.InsertHybridShape(hybridShapeRotate4);
			CatiaCompat.NormalizeFeature(hybridShapeRotate4, "Rotate");
			part.InWorkObject = hybridShapeRotate4;
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapeSpline hybridShapeSpline = (HybridShapeSpline)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewSpline", new object[0], null, null, null);
			hybridShapeSpline.SetSplineType(0);
			hybridShapeSpline.SetClosing(0);
			HybridShapes hybridShapes31 = hybridShapes;
			iIndex = "Rotate.1";
			hybridShapeRotate = (HybridShapeRotate)CatiaCompat.GetHybridShape(hybridShapes31, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeRotate);
			hybridShapeSpline.AddPointWithConstraintExplicit(reference, null, -1.0, 1, null, 0.0);
			HybridShapes hybridShapes32 = hybridShapes;
			iIndex = "Rotate.2";
			hybridShapeRotate2 = (HybridShapeRotate)CatiaCompat.GetHybridShape(hybridShapes32, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapeRotate2);
			hybridShapeSpline.AddPointWithConstraintExplicit(reference2, null, -1.0, 1, null, 0.0);
			HybridShapes hybridShapes33 = hybridShapes;
			iIndex = "Rotate.3";
			hybridShapeRotate3 = (HybridShapeRotate)CatiaCompat.GetHybridShape(hybridShapes33, ref iIndex);
			reference3 = part.CreateReferenceFromObject(hybridShapeRotate3);
			hybridShapeSpline.AddPointWithConstraintExplicit(reference3, null, -1.0, 1, null, 0.0);
			HybridShapes hybridShapes34 = hybridShapes;
			iIndex = "Rotate.4";
			hybridShapeRotate4 = (HybridShapeRotate)CatiaCompat.GetHybridShape(hybridShapes34, ref iIndex);
			axis = part.CreateReferenceFromObject(hybridShapeRotate4);
			hybridShapeSpline.AddPointWithConstraintExplicit(axis, null, -1.0, 1, null, 0.0);
			body.InsertHybridShape(hybridShapeSpline);
			CatiaCompat.NormalizeFeature(hybridShapeSpline, "Spline");
			part.InWorkObject = hybridShapeSpline;
			HybridShapes hybridShapes35 = hybridShapes;
			iIndex = "Rotate.1";
			hybridShapeRotate = (HybridShapeRotate)CatiaCompat.GetHybridShape(hybridShapes35, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeRotate);
			HybridShapes hybridShapes36 = hybridShapes;
			iIndex = "Spline.1";
			hybridShapeSpline = (HybridShapeSpline)CatiaCompat.GetHybridShape(hybridShapes36, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapeSpline);
			Factory instance15 = hybridShapeFactory;
			array3 = new object[3] { reference, reference2, 2.0 };
			object[] arguments15 = array3;
			array2 = new bool[3] { true, true, false };
			object obj15 = NewLateBinding.LateGet(instance15, null, "AddNewExtrapolLength", arguments15, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeExtrapol hybridShapeExtrapol = (HybridShapeExtrapol)obj15;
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
			HybridShapes hybridShapes37 = hybridShapes;
			iIndex = "Extrapol.1";
			hybridShapeExtrapol = (HybridShapeExtrapol)CatiaCompat.GetHybridShape(hybridShapes37, ref iIndex);
			length = CatiaCompat.GetExtrapolLength(hybridShapeExtrapol);
			Relations relations28 = relations;
			iFormulaBody = "Formula.29";
			iMagnitude = "";
			Length iOutputParameter24 = length;
			docType = "3*m ";
			formula = CatiaCompat.CreateFormula(relations28, ref iFormulaBody, ref iMagnitude, iOutputParameter24, ref docType);
			Formula formula26 = formula;
			iFormulaBody = "Formula.29";
			formula26.Rename(ref iFormulaBody);
			HybridShapes hybridShapes38 = hybridShapes;
			iIndex = "Point.1";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes38, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapePointCoord);
			HybridShapes hybridShapes39 = hybridShapes;
			iIndex = "Line.2";
			hybridShapeLineAngle = (HybridShapeLineAngle)CatiaCompat.GetHybridShape(hybridShapes39, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapeLineAngle);
			Factory instance16 = hybridShapeFactory;
			array3 = new object[2] { reference, reference2 };
			object[] arguments16 = array3;
			array2 = new bool[2] { true, true };
			object obj16 = NewLateBinding.LateGet(instance16, null, "AddNewSymmetry", arguments16, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeSymmetry hybridShapeSymmetry = (HybridShapeSymmetry)obj16;
			hybridShapeSymmetry.VolumeResult = false;
			body.InsertHybridShape(hybridShapeSymmetry);
			CatiaCompat.NormalizeFeature(hybridShapeSymmetry, "Symmetry");
			part.InWorkObject = hybridShapeSymmetry;
			HybridShapes hybridShapes40 = hybridShapes;
			iIndex = "Point.1";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes40, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapePointCoord);
			HybridShapes hybridShapes41 = hybridShapes;
			iIndex = "Symmetry.1";
			hybridShapeSymmetry = (HybridShapeSymmetry)CatiaCompat.GetHybridShape(hybridShapes41, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapeSymmetry);
			Factory instance17 = hybridShapeFactory;
			array3 = new object[2] { reference, reference2 };
			object[] arguments17 = array3;
			array2 = new bool[2] { true, true };
			object obj17 = NewLateBinding.LateGet(instance17, null, "AddNewLinePtPt", arguments17, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeLinePtPt = (HybridShapeLinePtPt)obj17;
			body.InsertHybridShape(hybridShapeLinePtPt);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt, "Line");
			part.InWorkObject = hybridShapeLinePtPt;
			reference3 = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			Factory instance18 = hybridShapeFactory;
			array3 = new object[3] { reference3, 0.25, false };
			object[] arguments18 = array3;
			array2 = new bool[3] { true, false, false };
			object obj18 = NewLateBinding.LateGet(instance18, null, "AddNewPointOnCurveFromPercent", arguments18, null, null, array2);
			if (array2[0])
			{
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			HybridShapePointOnCurve hybridShapePointOnCurve = (HybridShapePointOnCurve)obj18;
			body.InsertHybridShape(hybridShapePointOnCurve);
			CatiaCompat.NormalizeFeature(hybridShapePointOnCurve, "Point");
			part.InWorkObject = hybridShapePointOnCurve;
			reference = part.CreateReferenceFromObject(hybridShapePointOnCurve);
			reference2 = part.CreateReferenceFromObject(hybridShapeSymmetry);
			Factory instance19 = hybridShapeFactory;
			array3 = new object[2] { reference, reference2 };
			object[] arguments19 = array3;
			array2 = new bool[2] { true, true };
			object obj19 = NewLateBinding.LateGet(instance19, null, "AddNewLinePtPt", arguments19, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeLinePtPt = (HybridShapeLinePtPt)obj19;
			body.InsertHybridShape(hybridShapeLinePtPt);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt, "Line");
			part.InWorkObject = hybridShapeLinePtPt;
			reference3 = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			HybridShapes hybridShapes42 = hybridShapes;
			iIndex = "Line.1";
			HybridShapeLinePtPt iObject5 = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes42, ref iIndex);
			axis = part.CreateReferenceFromObject(iObject5);
			Factory instance20 = hybridShapeFactory;
			array3 = new object[4] { reference3, 360.0, 0.0, axis };
			object[] arguments20 = array3;
			array2 = new bool[4] { true, false, false, true };
			object obj20 = NewLateBinding.LateGet(instance20, null, "AddNewRevol", arguments20, null, null, array2);
			if (array2[0])
			{
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[3])
			{
				axis = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[3]), typeof(Reference));
			}
			HybridShapeRevol hybridShapeRevol = (HybridShapeRevol)obj20;
			body.InsertHybridShape(hybridShapeRevol);
			CatiaCompat.NormalizeFeature(hybridShapeRevol, "Revol");
			part.InWorkObject = hybridShapeRevol;
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapes hybridShapes43 = hybridShapes;
			iIndex = "Extrapol.1";
			hybridShapeExtrapol = (HybridShapeExtrapol)CatiaCompat.GetHybridShape(hybridShapes43, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeExtrapol);
			HybridShapes hybridShapes44 = hybridShapes;
			iIndex = "Revolute.1";
			hybridShapeRevol = (HybridShapeRevol)CatiaCompat.GetHybridShape(hybridShapes44, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapeRevol);
			Factory instance21 = hybridShapeFactory;
			array3 = new object[2] { reference, reference2 };
			object[] arguments21 = array3;
			array2 = new bool[2] { true, true };
			object obj21 = NewLateBinding.LateGet(instance21, null, "AddNewProject", arguments21, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeProject hybridShapeProject = (HybridShapeProject)obj21;
			hybridShapeProject.SolutionType = 0;
			hybridShapeProject.Normal = false;
			hybridShapeProject.SmoothingType = 0;
			HybridShapes hybridShapes45 = hybridShapes;
			iIndex = "Line.2";
			hybridShapeLineAngle = (HybridShapeLineAngle)CatiaCompat.GetHybridShape(hybridShapes45, ref iIndex);
			reference3 = part.CreateReferenceFromObject(hybridShapeLineAngle);
			Factory instance22 = hybridShapeFactory;
			array3 = new object[1] { reference3 };
			object[] arguments22 = array3;
			array2 = new bool[1] { true };
			object obj22 = NewLateBinding.LateGet(instance22, null, "AddNewDirection", arguments22, null, null, array2);
			if (array2[0])
			{
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			hybridShapeDirection = (HybridShapeDirection)obj22;
			hybridShapeProject.Direction = hybridShapeDirection;
			body.InsertHybridShape(hybridShapeProject);
			CatiaCompat.NormalizeFeature(hybridShapeProject, "Project");
			part.InWorkObject = hybridShapeProject;
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapes hybridShapes46 = hybridShapes;
			iIndex = "Project.1";
			hybridShapeProject = (HybridShapeProject)CatiaCompat.GetHybridShape(hybridShapes46, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeProject);
			HybridShapes hybridShapes47 = hybridShapes;
			iIndex = "Circle.2";
			hybridShapeCircleCtrPt = (HybridShapeCircleCtrPt)CatiaCompat.GetHybridShape(hybridShapes47, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapeCircleCtrPt);
			Factory instance23 = hybridShapeFactory;
			array3 = new object[2] { reference, reference2 };
			object[] arguments23 = array3;
			array2 = new bool[2] { true, true };
			object obj23 = NewLateBinding.LateGet(instance23, null, "AddNewIntersection", arguments23, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeIntersection = (HybridShapeIntersection)obj23;
			hybridShapeIntersection.PointType = 0;
			body.InsertHybridShape(hybridShapeIntersection);
			CatiaCompat.NormalizeFeature(hybridShapeIntersection, "Intersect");
			part.InWorkObject = hybridShapeIntersection;
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapes hybridShapes48 = hybridShapes;
			iIndex = "Line.1";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes48, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			HybridShapes hybridShapes49 = hybridShapes;
			iIndex = "Intersect.2";
			hybridShapeIntersection = (HybridShapeIntersection)CatiaCompat.GetHybridShape(hybridShapes49, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapeIntersection);
			Factory instance24 = hybridShapeFactory;
			array3 = new object[2] { reference, reference2 };
			object[] arguments24 = array3;
			array2 = new bool[2] { true, true };
			object obj24 = NewLateBinding.LateGet(instance24, null, "AddNewPlane1Line1Pt", arguments24, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapePlane1Line1Pt hybridShapePlane1Line1Pt = (HybridShapePlane1Line1Pt)obj24;
			body.InsertHybridShape(hybridShapePlane1Line1Pt);
			CatiaCompat.NormalizeFeature(hybridShapePlane1Line1Pt, "Plane");
			part.InWorkObject = hybridShapePlane1Line1Pt;
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapes hybridShapes50 = hybridShapes;
			iIndex = "Intersect.1";
			hybridShapeIntersection = (HybridShapeIntersection)CatiaCompat.GetHybridShape(hybridShapes50, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeIntersection);
			HybridShapes hybridShapes51 = hybridShapes;
			iIndex = "Intersect.2";
			HybridShapeIntersection iObject6 = (HybridShapeIntersection)CatiaCompat.GetHybridShape(hybridShapes51, ref iIndex);
			reference2 = part.CreateReferenceFromObject(iObject6);
			HybridShapes hybridShapes52 = hybridShapes;
			iIndex = "Plane.1";
			hybridShapePlaneOffsetPt = (HybridShapePlaneOffsetPt)CatiaCompat.GetHybridShape(hybridShapes52, ref iIndex);
			reference3 = part.CreateReferenceFromObject(hybridShapePlaneOffsetPt);
			Factory instance25 = hybridShapeFactory;
			array3 = new object[6] { reference, reference2, reference3, false, 0.0, 180.0 };
			object[] arguments25 = array3;
			array2 = new bool[6] { true, true, true, false, false, false };
			object obj25 = NewLateBinding.LateGet(instance25, null, "AddNewCircleCtrPtWithAngles", arguments25, null, null, array2);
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
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
			}
			hybridShapeCircleCtrPt = (HybridShapeCircleCtrPt)obj25;
			CatiaCompat.SetLimitation(hybridShapeCircleCtrPt, 0);
			body.InsertHybridShape(hybridShapeCircleCtrPt);
			CatiaCompat.NormalizeFeature(hybridShapeCircleCtrPt, "Circle");
			part.InWorkObject = hybridShapeCircleCtrPt;
			relations = part.Relations;
			angle = CatiaCompat.GetStartAngle(hybridShapeCircleCtrPt);
			Relations relations29 = relations;
			iFormulaBody = "Formula.31";
			iMagnitude = "";
			Angle iOutputParameter25 = angle;
			docType = "90deg/Z1";
			formula = CatiaCompat.CreateFormula(relations29, ref iFormulaBody, ref iMagnitude, iOutputParameter25, ref docType);
			Formula formula27 = formula;
			iFormulaBody = "Formula.31";
			formula27.Rename(ref iFormulaBody);
			relations17 = part.Relations;
			Angle endAngle = CatiaCompat.GetEndAngle(hybridShapeCircleCtrPt);
			Relations relations30 = relations17;
			iFormulaBody = "Formula.32";
			iMagnitude = "";
			docType = "-90deg/Z1";
			formula15 = CatiaCompat.CreateFormula(relations30, ref iFormulaBody, ref iMagnitude, endAngle, ref docType);
			Formula formula28 = formula15;
			iFormulaBody = "Formula.32";
			formula28.Rename(ref iFormulaBody);
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapes hybridShapes53 = hybridShapes;
			iIndex = "Line.1";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes53, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			HybridShapes hybridShapes54 = hybridShapes;
			iIndex = "Circle.3";
			hybridShapeCircleCtrPt = (HybridShapeCircleCtrPt)CatiaCompat.GetHybridShape(hybridShapes54, ref iIndex);
			Part part5 = part;
			iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMCircle.3;2);None:(Limits1:();Limits2:();-1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			reference2 = part5.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeCircleCtrPt);
			Factory instance26 = hybridShapeFactory;
			array3 = new object[2] { reference, reference2 };
			object[] arguments26 = array3;
			array2 = new bool[2] { true, true };
			object obj26 = NewLateBinding.LateGet(instance26, null, "AddNewPlane1Line1Pt", arguments26, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapePlane1Line1Pt = (HybridShapePlane1Line1Pt)obj26;
			body.InsertHybridShape(hybridShapePlane1Line1Pt);
			CatiaCompat.NormalizeFeature(hybridShapePlane1Line1Pt, "Plane");
			part.InWorkObject = hybridShapePlane1Line1Pt;
			HybridShapes hybridShapes55 = hybridShapes;
			iIndex = "Point.1";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes55, ref iIndex);
			reference3 = part.CreateReferenceFromObject(hybridShapePointCoord);
			Part part6 = part;
			iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMCircle.3;1);None:(Limits1:();Limits2:();+1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			axis = part6.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeCircleCtrPt);
			Factory instance27 = hybridShapeFactory;
			array3 = new object[2] { reference3, axis };
			object[] arguments27 = array3;
			array2 = new bool[2] { true, true };
			object obj27 = NewLateBinding.LateGet(instance27, null, "AddNewLinePtPt", arguments27, null, null, array2);
			if (array2[0])
			{
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				axis = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			iObject5 = (HybridShapeLinePtPt)obj27;
			body.InsertHybridShape(iObject5);
			CatiaCompat.NormalizeFeature(iObject5, "Line");
			part.InWorkObject = iObject5;
			HybridShapes hybridShapes56 = hybridShapes;
			iIndex = "Line.7";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes56, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapes hybridShapes57 = hybridShapes;
			iIndex = "Circle.3";
			hybridShapeCircleCtrPt = (HybridShapeCircleCtrPt)CatiaCompat.GetHybridShape(hybridShapes57, ref iIndex);
			Part part7 = part;
			iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMCircle.3;1);None:(Limits1:();Limits2:();+1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			reference2 = part7.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeCircleCtrPt);
			Factory instance28 = hybridShapeFactory;
			array3 = new object[4] { reference, reference2, 2.5, true };
			object[] arguments28 = array3;
			array2 = new bool[4] { true, true, false, false };
			object obj28 = NewLateBinding.LateGet(instance28, null, "AddNewPointOnCurveWithReferenceFromDistance", arguments28, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapePointOnCurve = (HybridShapePointOnCurve)obj28;
			hybridShapePointOnCurve.DistanceType = 1;
			body.InsertHybridShape(hybridShapePointOnCurve);
			CatiaCompat.NormalizeFeature(hybridShapePointOnCurve, "Point");
			part.InWorkObject = hybridShapePointOnCurve;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters36 = parameters;
			iIndex = "Length";
			length = (Length)CatiaCompat.GetParameter(parameters36, ref iIndex);
			Relations relations31 = relations;
			iFormulaBody = "Formula.34";
			iMagnitude = "";
			Length iOutputParameter26 = length;
			docType = "hf ";
			formula = CatiaCompat.CreateFormula(relations31, ref iFormulaBody, ref iMagnitude, iOutputParameter26, ref docType);
			Formula formula29 = formula;
			iFormulaBody = "Formula.34";
			formula29.Rename(ref iFormulaBody);
			hybridShapeFactory = part.HybridShapeFactory;
			originElements = part.OriginElements;
			iObject = (HybridShapePlaneExplicit)originElements.PlaneXY;
			reference = part.CreateReferenceFromObject(iObject);
			HybridShapes hybridShapes58 = hybridShapes;
			iIndex = "Point.8";
			hybridShapePointOnCurve = (HybridShapePointOnCurve)CatiaCompat.GetHybridShape(hybridShapes58, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapePointOnCurve);
			Factory instance29 = hybridShapeFactory;
			array3 = new object[2] { reference, reference2 };
			object[] arguments29 = array3;
			array2 = new bool[2] { true, true };
			object obj29 = NewLateBinding.LateGet(instance29, null, "AddNewPlaneOffsetPt", arguments29, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapePlaneOffsetPt = (HybridShapePlaneOffsetPt)obj29;
			body.InsertHybridShape(hybridShapePlaneOffsetPt);
			CatiaCompat.NormalizeFeature(hybridShapePlaneOffsetPt, "Plane");
			part.InWorkObject = hybridShapePlaneOffsetPt;
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapes hybridShapes59 = hybridShapes;
			iIndex = "Plane.5";
			hybridShapePlaneOffsetPt = (HybridShapePlaneOffsetPt)CatiaCompat.GetHybridShape(hybridShapes59, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapePlaneOffsetPt);
			HybridShapes hybridShapes60 = hybridShapes;
			iIndex = "Line.1";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes60, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			Factory instance30 = hybridShapeFactory;
			array3 = new object[2] { reference, reference2 };
			object[] arguments30 = array3;
			array2 = new bool[2] { true, true };
			object obj30 = NewLateBinding.LateGet(instance30, null, "AddNewIntersection", arguments30, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeIntersection = (HybridShapeIntersection)obj30;
			hybridShapeIntersection.PointType = 0;
			body.InsertHybridShape(hybridShapeIntersection);
			CatiaCompat.NormalizeFeature(hybridShapeIntersection, "Intersect");
			part.InWorkObject = hybridShapeIntersection;
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapes hybridShapes61 = hybridShapes;
			iIndex = "Intersect.3";
			hybridShapeIntersection = (HybridShapeIntersection)CatiaCompat.GetHybridShape(hybridShapes61, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeIntersection);
			HybridShapes hybridShapes62 = hybridShapes;
			iIndex = "Point.8";
			hybridShapePointOnCurve = (HybridShapePointOnCurve)CatiaCompat.GetHybridShape(hybridShapes62, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapePointOnCurve);
			HybridShapes hybridShapes63 = hybridShapes;
			iIndex = "Plane.5";
			hybridShapePlaneOffsetPt = (HybridShapePlaneOffsetPt)CatiaCompat.GetHybridShape(hybridShapes63, ref iIndex);
			reference3 = part.CreateReferenceFromObject(hybridShapePlaneOffsetPt);
			Factory instance31 = hybridShapeFactory;
			array3 = new object[6] { reference, reference2, reference3, false, 0.0, 30.0 };
			object[] arguments31 = array3;
			array2 = new bool[6] { true, true, true, false, false, false };
			object obj31 = NewLateBinding.LateGet(instance31, null, "AddNewCircleCtrPtWithAngles", arguments31, null, null, array2);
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
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
			}
			hybridShapeCircleCtrPt = (HybridShapeCircleCtrPt)obj31;
			CatiaCompat.SetLimitation(hybridShapeCircleCtrPt, 0);
			body.InsertHybridShape(hybridShapeCircleCtrPt);
			CatiaCompat.NormalizeFeature(hybridShapeCircleCtrPt, "Circle");
			part.InWorkObject = hybridShapeCircleCtrPt;
			HybridShapes hybridShapes64 = hybridShapes;
			iIndex = "Line.7";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes64, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapes hybridShapes65 = hybridShapes;
			iIndex = "Circle.3";
			hybridShapeCircleCtrPt = (HybridShapeCircleCtrPt)CatiaCompat.GetHybridShape(hybridShapes65, ref iIndex);
			Part part8 = part;
			iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMCircle.3;1);None:(Limits1:();Limits2:();+1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			reference2 = part8.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeCircleCtrPt);
			Factory instance32 = hybridShapeFactory;
			array3 = new object[4] { reference, reference2, 2.5, true };
			object[] arguments32 = array3;
			array2 = new bool[4] { true, true, false, false };
			object obj32 = NewLateBinding.LateGet(instance32, null, "AddNewPointOnCurveWithReferenceFromDistance", arguments32, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapePointOnCurve = (HybridShapePointOnCurve)obj32;
			hybridShapePointOnCurve.DistanceType = 1;
			body.InsertHybridShape(hybridShapePointOnCurve);
			CatiaCompat.NormalizeFeature(hybridShapePointOnCurve, "Point");
			part.InWorkObject = hybridShapePointOnCurve;
			part = partDocument.Part;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters37 = parameters;
			iIndex = "PartBody\\Point.9\\Length";
			length = (Length)CatiaCompat.GetParameter(parameters37, ref iIndex);
			Relations relations32 = relations;
			iFormulaBody = "Formula.37";
			iMagnitude = "";
			Length iOutputParameter27 = length;
			docType = "-ha ";
			formula = CatiaCompat.CreateFormula(relations32, ref iFormulaBody, ref iMagnitude, iOutputParameter27, ref docType);
			Formula formula30 = formula;
			iFormulaBody = "Formula.37";
			formula30.Rename(ref iFormulaBody);
			hybridShapeFactory = part.HybridShapeFactory;
			originElements = part.OriginElements;
			iObject = (HybridShapePlaneExplicit)originElements.PlaneXY;
			reference = part.CreateReferenceFromObject(iObject);
			HybridShapes hybridShapes66 = hybridShapes;
			iIndex = "Point.9";
			hybridShapePointOnCurve = (HybridShapePointOnCurve)CatiaCompat.GetHybridShape(hybridShapes66, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapePointOnCurve);
			Factory instance33 = hybridShapeFactory;
			array3 = new object[2] { reference, reference2 };
			object[] arguments33 = array3;
			array2 = new bool[2] { true, true };
			object obj33 = NewLateBinding.LateGet(instance33, null, "AddNewPlaneOffsetPt", arguments33, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapePlaneOffsetPt = (HybridShapePlaneOffsetPt)obj33;
			body.InsertHybridShape(hybridShapePlaneOffsetPt);
			CatiaCompat.NormalizeFeature(hybridShapePlaneOffsetPt, "Plane");
			part.InWorkObject = hybridShapePlaneOffsetPt;
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapes hybridShapes67 = hybridShapes;
			iIndex = "Plane.6";
			hybridShapePlaneOffsetPt = (HybridShapePlaneOffsetPt)CatiaCompat.GetHybridShape(hybridShapes67, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapePlaneOffsetPt);
			HybridShapes hybridShapes68 = hybridShapes;
			iIndex = "Line.1";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes68, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			Factory instance34 = hybridShapeFactory;
			array3 = new object[2] { reference, reference2 };
			object[] arguments34 = array3;
			array2 = new bool[2] { true, true };
			object obj34 = NewLateBinding.LateGet(instance34, null, "AddNewIntersection", arguments34, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeIntersection = (HybridShapeIntersection)obj34;
			hybridShapeIntersection.PointType = 0;
			body.InsertHybridShape(hybridShapeIntersection);
			CatiaCompat.NormalizeFeature(hybridShapeIntersection, "Intersect");
			part.InWorkObject = hybridShapeIntersection;
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapes hybridShapes69 = hybridShapes;
			iIndex = "Intersect.4";
			hybridShapeIntersection = (HybridShapeIntersection)CatiaCompat.GetHybridShape(hybridShapes69, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeIntersection);
			HybridShapes hybridShapes70 = hybridShapes;
			iIndex = "Point.9";
			hybridShapePointOnCurve = (HybridShapePointOnCurve)CatiaCompat.GetHybridShape(hybridShapes70, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapePointOnCurve);
			HybridShapes hybridShapes71 = hybridShapes;
			iIndex = "Plane.6";
			hybridShapePlaneOffsetPt = (HybridShapePlaneOffsetPt)CatiaCompat.GetHybridShape(hybridShapes71, ref iIndex);
			reference3 = part.CreateReferenceFromObject(hybridShapePlaneOffsetPt);
			Factory instance35 = hybridShapeFactory;
			array3 = new object[6] { reference, reference2, reference3, false, 0.0, 30.0 };
			object[] arguments35 = array3;
			array2 = new bool[6] { true, true, true, false, false, false };
			object obj35 = NewLateBinding.LateGet(instance35, null, "AddNewCircleCtrPtWithAngles", arguments35, null, null, array2);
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
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
			}
			hybridShapeCircleCtrPt = (HybridShapeCircleCtrPt)obj35;
			CatiaCompat.SetLimitation(hybridShapeCircleCtrPt, 0);
			body.InsertHybridShape(hybridShapeCircleCtrPt);
			CatiaCompat.NormalizeFeature(hybridShapeCircleCtrPt, "Circle");
			part.InWorkObject = hybridShapeCircleCtrPt;
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapes hybridShapes72 = hybridShapes;
			iIndex = "Project.1";
			hybridShapeProject = (HybridShapeProject)CatiaCompat.GetHybridShape(hybridShapes72, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeProject);
			HybridShapes hybridShapes73 = hybridShapes;
			iIndex = "Circle.4";
			hybridShapeCircleCtrPt = (HybridShapeCircleCtrPt)CatiaCompat.GetHybridShape(hybridShapes73, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapeCircleCtrPt);
			Factory instance36 = hybridShapeFactory;
			array3 = new object[2] { reference, reference2 };
			object[] arguments36 = array3;
			array2 = new bool[2] { true, true };
			object obj36 = NewLateBinding.LateGet(instance36, null, "AddNewIntersection", arguments36, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeIntersection = (HybridShapeIntersection)obj36;
			hybridShapeIntersection.PointType = 0;
			body.InsertHybridShape(hybridShapeIntersection);
			CatiaCompat.NormalizeFeature(hybridShapeIntersection, "Intersect");
			part.InWorkObject = hybridShapeIntersection;
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapes hybridShapes74 = hybridShapes;
			iIndex = "Project.1";
			hybridShapeProject = (HybridShapeProject)CatiaCompat.GetHybridShape(hybridShapes74, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeProject);
			HybridShapes hybridShapes75 = hybridShapes;
			iIndex = "Plane.5";
			hybridShapePlaneOffsetPt = (HybridShapePlaneOffsetPt)CatiaCompat.GetHybridShape(hybridShapes75, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapePlaneOffsetPt);
			Factory instance37 = hybridShapeFactory;
			array3 = new object[3] { reference, reference2, -1 };
			object[] arguments37 = array3;
			array2 = new bool[3] { true, true, false };
			object obj37 = NewLateBinding.LateGet(instance37, null, "AddNewHybridSplit", arguments37, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeSplit hybridShapeSplit = (HybridShapeSplit)obj37;
			Factory instance38 = hybridShapeFactory;
			array3 = new object[2] { reference, 0 };
			object[] arguments38 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance38, null, "GSMVisibility", arguments38, null, null, array2, true);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			body.InsertHybridShape(hybridShapeSplit);
			CatiaCompat.NormalizeFeature(hybridShapeSplit, "Split");
			part.InWorkObject = hybridShapeSplit;
			HybridShapes hybridShapes76 = hybridShapes;
			iIndex = "Circle.4";
			hybridShapeCircleCtrPt = (HybridShapeCircleCtrPt)CatiaCompat.GetHybridShape(hybridShapes76, ref iIndex);
			reference3 = part.CreateReferenceFromObject(hybridShapeCircleCtrPt);
			axis = part.CreateReferenceFromObject(hybridShapeSplit);
			Factory instance39 = hybridShapeFactory;
			array3 = new object[3] { reference3, axis, 1 };
			object[] arguments39 = array3;
			array2 = new bool[3] { true, true, false };
			object obj38 = NewLateBinding.LateGet(instance39, null, "AddNewHybridSplit", arguments39, null, null, array2);
			if (array2[0])
			{
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				axis = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeSplit hybridShapeSplit2 = (HybridShapeSplit)obj38;
			Factory instance40 = hybridShapeFactory;
			array3 = new object[2] { reference3, 0 };
			object[] arguments40 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance40, null, "GSMVisibility", arguments40, null, null, array2, true);
			if (array2[0])
			{
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			body.InsertHybridShape(hybridShapeSplit2);
			CatiaCompat.NormalizeFeature(hybridShapeSplit2, "Split");
			part.InWorkObject = hybridShapeSplit2;
			HybridShapes hybridShapes77 = hybridShapes;
			iIndex = "Point.8";
			hybridShapePointOnCurve = (HybridShapePointOnCurve)CatiaCompat.GetHybridShape(hybridShapes77, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapePointOnCurve);
			HybridShapes hybridShapes78 = hybridShapes;
			iIndex = "Intersect.5";
			hybridShapeIntersection = (HybridShapeIntersection)CatiaCompat.GetHybridShape(hybridShapes78, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapeIntersection);
			Constraints constraints = part.Constraints;
			Constraint constraint = constraints.AddBiEltCst(CatConstraintType.catCstTypeDistance, reference, reference2);
			constraint.Mode = CatConstraintMode.catCstModeDrivenDimension;
			constraint.SetConstraintVisuLocation(-0.6982, -11.200693, -2.445488);
			HybridShapes hybridShapes79 = hybridShapes;
			iIndex = "Split.1";
			hybridShapeSplit = (HybridShapeSplit)CatiaCompat.GetHybridShape(hybridShapes79, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeSplit);
			HybridShapes hybridShapes80 = hybridShapes;
			iIndex = "Split.2";
			hybridShapeSplit2 = (HybridShapeSplit)CatiaCompat.GetHybridShape(hybridShapes80, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapeSplit2);
			HybridShapes hybridShapes81 = hybridShapes;
			iIndex = "Revolute.1";
			hybridShapeRevol = (HybridShapeRevol)CatiaCompat.GetHybridShape(hybridShapes81, ref iIndex);
			reference3 = part.CreateReferenceFromObject(hybridShapeRevol);
			hybridShapeFactory = part.HybridShapeFactory;
			Factory instance41 = hybridShapeFactory;
			array3 = new object[7] { reference, reference2, reference3, 0.716036, -1, -1, true };
			object[] arguments41 = array3;
			array2 = new bool[7] { true, true, true, false, false, false, false };
			object obj39 = NewLateBinding.LateGet(instance41, null, "AddNewCorner", arguments41, null, null, array2);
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
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
			}
			HybridShapeCorner hybridShapeCorner = (HybridShapeCorner)obj39;
			hybridShapeCorner.DiscriminationIndex = 1;
			hybridShapeCorner.BeginOfCorner = 1;
			hybridShapeCorner.FirstTangentOrientation = -1;
			hybridShapeCorner.SecondTangentOrientation = -1;
			Factory instance42 = hybridShapeFactory;
			array3 = new object[2] { reference, 0 };
			object[] arguments42 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance42, null, "GSMVisibility", arguments42, null, null, array2, true);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			Factory instance43 = hybridShapeFactory;
			array3 = new object[2] { reference2, 0 };
			object[] arguments43 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance43, null, "GSMVisibility", arguments43, null, null, array2, true);
			if (array2[0])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			body.InsertHybridShape(hybridShapeCorner);
			CatiaCompat.NormalizeFeature(hybridShapeCorner, "Corner");
			part.InWorkObject = hybridShapeCorner;
			relations = part.Relations;
			HybridShapes hybridShapes82 = hybridShapes;
			iIndex = "Corner.1";
			hybridShapeCorner = (HybridShapeCorner)CatiaCompat.GetHybridShape(hybridShapes82, ref iIndex);
			length = hybridShapeCorner.Radius;
			Relations relations33 = relations;
			iFormulaBody = "Formula.37";
			iMagnitude = "";
			Length iOutputParameter28 = length;
			docType = "`Geometrical Set.2\\Offset.1\\Offset` *0.76";
			formula = CatiaCompat.CreateFormula(relations33, ref iFormulaBody, ref iMagnitude, iOutputParameter28, ref docType);
			Formula formula31 = formula;
			iFormulaBody = "Formula.37";
			formula31.Rename(ref iFormulaBody);
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapes hybridShapes83 = hybridShapes;
			iIndex = "Corner.1";
			hybridShapeCorner = (HybridShapeCorner)CatiaCompat.GetHybridShape(hybridShapes83, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeCorner);
			HybridShapes hybridShapes84 = hybridShapes;
			iIndex = "Plane.4";
			hybridShapePlane1Line1Pt = (HybridShapePlane1Line1Pt)CatiaCompat.GetHybridShape(hybridShapes84, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapePlane1Line1Pt);
			Factory instance44 = hybridShapeFactory;
			array3 = new object[2] { reference, reference2 };
			object[] arguments44 = array3;
			array2 = new bool[2] { true, true };
			object obj40 = NewLateBinding.LateGet(instance44, null, "AddNewSymmetry", arguments44, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeSymmetry = (HybridShapeSymmetry)obj40;
			hybridShapeSymmetry.VolumeResult = false;
			body.InsertHybridShape(hybridShapeSymmetry);
			CatiaCompat.NormalizeFeature(hybridShapeSymmetry, "Symmetry");
			part.InWorkObject = hybridShapeSymmetry;
			HybridShapes hybridShapes85 = hybridShapes;
			iIndex = "Corner.1";
			hybridShapeCorner = (HybridShapeCorner)CatiaCompat.GetHybridShape(hybridShapes85, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeCorner);
			HybridShapes hybridShapes86 = hybridShapes;
			iIndex = "Circle.5";
			hybridShapeCircleCtrPt = (HybridShapeCircleCtrPt)CatiaCompat.GetHybridShape(hybridShapes86, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapeCircleCtrPt);
			Factory instance45 = hybridShapeFactory;
			array3 = new object[4] { reference, 1, reference2, -1 };
			object[] arguments45 = array3;
			array2 = new bool[4] { true, false, true, false };
			object obj41 = NewLateBinding.LateGet(instance45, null, "AddNewHybridTrim", arguments45, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[2])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
			}
			HybridShapeTrim hybridShapeTrim = (HybridShapeTrim)obj41;
			hybridShapeTrim.Mode = 1;
			Factory instance46 = hybridShapeFactory;
			array3 = new object[2] { reference, 0 };
			object[] arguments46 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance46, null, "GSMVisibility", arguments46, null, null, array2, true);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			Factory instance47 = hybridShapeFactory;
			array3 = new object[2] { reference2, 0 };
			object[] arguments47 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance47, null, "GSMVisibility", arguments47, null, null, array2, true);
			if (array2[0])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			body.InsertHybridShape(hybridShapeTrim);
			CatiaCompat.NormalizeFeature(hybridShapeTrim, "Trim");
			part.InWorkObject = hybridShapeTrim;
			Factory instance48 = hybridShapeFactory;
			array3 = new object[2] { hybridShapeTrim, 1 };
			object[] arguments48 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance48, null, "GSMVisibility", arguments48, null, null, array2, true);
			if (array2[0])
			{
				hybridShapeTrim = (HybridShapeTrim)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(HybridShapeTrim));
			}
			HybridShapes hybridShapes87 = hybridShapes;
			iIndex = "Symmetry.2";
			hybridShapeSymmetry = (HybridShapeSymmetry)CatiaCompat.GetHybridShape(hybridShapes87, ref iIndex);
			reference3 = part.CreateReferenceFromObject(hybridShapeSymmetry);
			axis = part.CreateReferenceFromObject(hybridShapeTrim);
			Factory instance49 = hybridShapeFactory;
			array3 = new object[4] { reference3, 1, axis, 1 };
			object[] arguments49 = array3;
			array2 = new bool[4] { true, false, true, false };
			object obj42 = NewLateBinding.LateGet(instance49, null, "AddNewHybridTrim", arguments49, null, null, array2);
			if (array2[0])
			{
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[2])
			{
				axis = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
			}
			HybridShapeTrim hybridShapeTrim2 = (HybridShapeTrim)obj42;
			hybridShapeTrim2.Mode = 1;
			Factory instance50 = hybridShapeFactory;
			array3 = new object[2] { reference3, 0 };
			object[] arguments50 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance50, null, "GSMVisibility", arguments50, null, null, array2, true);
			if (array2[0])
			{
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			Factory instance51 = hybridShapeFactory;
			array3 = new object[2] { axis, 0 };
			object[] arguments51 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance51, null, "GSMVisibility", arguments51, null, null, array2, true);
			if (array2[0])
			{
				axis = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			body.InsertHybridShape(hybridShapeTrim2);
			CatiaCompat.NormalizeFeature(hybridShapeTrim2, "Trim");
			part.InWorkObject = hybridShapeTrim2;
			reference = part.CreateReferenceFromObject(hybridShapeLineAngle);
			hybridShapeFactory = part.HybridShapeFactory;
			Factory instance52 = hybridShapeFactory;
			array3 = new object[3] { reference, 8.768, false };
			object[] arguments52 = array3;
			array2 = new bool[3] { true, false, false };
			object obj43 = NewLateBinding.LateGet(instance52, null, "AddNewPointOnCurveFromDistance", arguments52, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			hybridShapePointOnCurve = (HybridShapePointOnCurve)obj43;
			hybridShapePointOnCurve.DistanceType = 1;
			body.InsertHybridShape(hybridShapePointOnCurve);
			CatiaCompat.NormalizeFeature(hybridShapePointOnCurve, "Point");
			part.InWorkObject = hybridShapePointOnCurve;
			Factory instance53 = hybridShapeFactory;
			array3 = new object[2] { hybridShapeTrim2, 1 };
			object[] arguments53 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance53, null, "GSMVisibility", arguments53, null, null, array2, true);
			if (array2[0])
			{
				hybridShapeTrim2 = (HybridShapeTrim)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(HybridShapeTrim));
			}
			part = partDocument.Part;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters38 = parameters;
			iIndex = "Length";
			length = (Length)CatiaCompat.GetParameter(parameters38, ref iIndex);
			Relations relations34 = relations;
			iFormulaBody = "Formula.39";
			iMagnitude = "";
			Length iOutputParameter29 = length;
			docType = "id ";
			formula = CatiaCompat.CreateFormula(relations34, ref iFormulaBody, ref iMagnitude, iOutputParameter29, ref docType);
			Formula formula32 = formula;
			iFormulaBody = "Formula.39";
			formula32.Rename(ref iFormulaBody);
			HybridShapes hybridShapes88 = hybridShapes;
			iIndex = "Trim.2";
			hybridShapeTrim = (HybridShapeTrim)CatiaCompat.GetHybridShape(hybridShapes88, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeTrim);
			HybridShapes hybridShapes89 = hybridShapes;
			iIndex = "Point.2";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes89, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapePointCoord);
			Factory instance54 = hybridShapeFactory;
			array3 = new object[3] { reference, reference2, 0.4 };
			object[] arguments54 = array3;
			array2 = new bool[3] { true, true, false };
			object obj44 = NewLateBinding.LateGet(instance54, null, "AddNewHybridScaling", arguments54, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeScaling hybridShapeScaling = (HybridShapeScaling)obj44;
			hybridShapeScaling.VolumeResult = false;
			body.InsertHybridShape(hybridShapeScaling);
			CatiaCompat.NormalizeFeature(hybridShapeScaling, "Scaling");
			part.InWorkObject = hybridShapeScaling;
			relations = part.Relations;
			realParam = hybridShapeScaling.Ratio;
			Relations relations35 = relations;
			iFormulaBody = "Formula.41";
			iMagnitude = "";
			RealParam iOutputParameter30 = realParam;
			docType = "ratio ";
			formula = CatiaCompat.CreateFormula(relations35, ref iFormulaBody, ref iMagnitude, iOutputParameter30, ref docType);
			Formula formula33 = formula;
			iFormulaBody = "Formula.41";
			formula33.Rename(ref iFormulaBody);
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapes hybridShapes90 = hybridShapes;
			iIndex = "Trim.2";
			hybridShapeTrim = (HybridShapeTrim)CatiaCompat.GetHybridShape(hybridShapes90, ref iIndex);
			Part part9 = part;
			iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMSymmetry.2;(Brp:(GSMCircle.4;1)));None:(Limits1:();Limits2:();+1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			reference = part9.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeTrim);
			HybridShapes hybridShapes91 = hybridShapes;
			iIndex = "Scaling.1";
			hybridShapeScaling = (HybridShapeScaling)CatiaCompat.GetHybridShape(hybridShapes91, ref iIndex);
			Part part10 = part;
			iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMScaling.1;(Brp:(GSMSymmetry.2;(Brp:(GSMCircle.4;1)))));None:(Limits1:();Limits2:();+1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			reference2 = part10.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeScaling);
			Factory instance55 = hybridShapeFactory;
			array3 = new object[2] { reference, reference2 };
			object[] arguments55 = array3;
			array2 = new bool[2] { true, true };
			object obj45 = NewLateBinding.LateGet(instance55, null, "AddNewLinePtPt", arguments55, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeLinePtPt = (HybridShapeLinePtPt)obj45;
			body.InsertHybridShape(hybridShapeLinePtPt);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt, "Line");
			part.InWorkObject = hybridShapeLinePtPt;
			HybridShapes hybridShapes92 = hybridShapes;
			iIndex = "Point.8";
			hybridShapePointOnCurve = (HybridShapePointOnCurve)CatiaCompat.GetHybridShape(hybridShapes92, ref iIndex);
			reference3 = part.CreateReferenceFromObject(hybridShapePointOnCurve);
			Part part11 = part;
			iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMScaling.1;(Brp:(GSMCircle.4;1)));None:(Limits1:();Limits2:();-1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			axis = part11.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeScaling);
			Factory instance56 = hybridShapeFactory;
			array3 = new object[2] { reference3, axis };
			object[] arguments56 = array3;
			array2 = new bool[2] { true, true };
			object obj46 = NewLateBinding.LateGet(instance56, null, "AddNewLinePtPt", arguments56, null, null, array2);
			if (array2[0])
			{
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				axis = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			iObject5 = (HybridShapeLinePtPt)obj46;
			body.InsertHybridShape(iObject5);
			CatiaCompat.NormalizeFeature(iObject5, "Line");
			part.InWorkObject = iObject5;
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapeLoft hybridShapeLoft = (HybridShapeLoft)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewLoft", new object[0], null, null, null);
			hybridShapeLoft.SectionCoupling = 1;
			hybridShapeLoft.Relimitation = 1;
			hybridShapeLoft.CanonicalDetection = 2;
			HybridShapes hybridShapes93 = hybridShapes;
			iIndex = "Line.8";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes93, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			hybridShapeLoft.AddGuide(reference);
			HybridShapes hybridShapes94 = hybridShapes;
			iIndex = "Line.9";
			iObject5 = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes94, ref iIndex);
			reference2 = part.CreateReferenceFromObject(iObject5);
			hybridShapeLoft.AddGuide(reference2);
			HybridShapes hybridShapes95 = hybridShapes;
			iIndex = "Trim.2";
			hybridShapeTrim = (HybridShapeTrim)CatiaCompat.GetHybridShape(hybridShapes95, ref iIndex);
			reference3 = part.CreateReferenceFromObject(hybridShapeTrim);
			hybridShapeLoft.AddSectionToLoft(reference3, 1, null);
			HybridShapes hybridShapes96 = hybridShapes;
			iIndex = "Scaling.1";
			hybridShapeScaling = (HybridShapeScaling)CatiaCompat.GetHybridShape(hybridShapes96, ref iIndex);
			axis = part.CreateReferenceFromObject(hybridShapeScaling);
			hybridShapeLoft.AddSectionToLoft(axis, 1, null);
			body.InsertHybridShape(hybridShapeLoft);
			CatiaCompat.NormalizeFeature(hybridShapeLoft, "Loft");
			part.InWorkObject = hybridShapeLoft;
			ShapeFactory shapeFactory = (ShapeFactory)part.ShapeFactory;
			HybridShapes hybridShapes97 = hybridShapes;
			iIndex = "Multi-sections Surface.1";
			AnyObject iShapeToCopy = CatiaCompat.GetHybridShape(hybridShapes97, ref iIndex);
			Part part12 = part;
			iFormulaBody = "";
			reference = part12.CreateReferenceFromName(ref iFormulaBody);
			Part part13 = part;
			iFormulaBody = "";
			reference2 = part13.CreateReferenceFromName(ref iFormulaBody);
			CircPattern circPattern = shapeFactory.AddNewSurfacicCircPattern(iShapeToCopy, 1, 2, 20.0, 45.0, 1, 1, reference, reference2, true, 0.0, true, false);
			CatiaCompat.NormalizeFeature(circPattern, "CircPattern");
			circPattern.CircularPatternParameters = CatCircularPatternParameters.catInstancesandAngularSpacing;
			relations = part.Relations;
			AngularRepartition angularRepartition = circPattern.AngularRepartition;
			intParam = angularRepartition.InstancesCount;
			Relations relations36 = relations;
			iFormulaBody = "Formula.43";
			iMagnitude = "";
			IntParam iOutputParameter31 = intParam;
			docType = "Z1 ";
			formula = CatiaCompat.CreateFormula(relations36, ref iFormulaBody, ref iMagnitude, iOutputParameter31, ref docType);
			Formula formula34 = formula;
			iFormulaBody = "Formula.43";
			formula34.Rename(ref iFormulaBody);
			relations17 = part.Relations;
			AngularRepartition angularRepartition2 = circPattern.AngularRepartition;
			angle = angularRepartition2.AngularSpacing;
			Relations relations37 = relations17;
			iFormulaBody = "Formula.44";
			iMagnitude = "";
			Angle iOutputParameter32 = angle;
			docType = "360deg/Z1 ";
			formula15 = CatiaCompat.CreateFormula(relations37, ref iFormulaBody, ref iMagnitude, iOutputParameter32, ref docType);
			Formula formula35 = formula15;
			iFormulaBody = "Formula.44";
			formula35.Rename(ref iFormulaBody);
			HybridShapes hybridShapes98 = hybridShapes;
			iIndex = "Line.1";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes98, ref iIndex);
			reference3 = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			circPattern.SetRotationAxis(reference3);
			part = partDocument.Part;
			shapeFactory = (ShapeFactory)part.ShapeFactory;
			HybridShapes hybridShapes99 = hybridShapes;
			iIndex = "Trim.2";
			hybridShapeTrim = (HybridShapeTrim)CatiaCompat.GetHybridShape(hybridShapes99, ref iIndex);
			Part part14 = part;
			iFormulaBody = "";
			reference = part14.CreateReferenceFromName(ref iFormulaBody);
			Part part15 = part;
			iFormulaBody = "";
			reference2 = part15.CreateReferenceFromName(ref iFormulaBody);
			circPattern = shapeFactory.AddNewSurfacicCircPattern(hybridShapeTrim, 1, 2, 20.0, 45.0, 1, 1, reference, reference2, true, 0.0, true, false);
			CatiaCompat.NormalizeFeature(circPattern, "CircPattern");
			circPattern.CircularPatternParameters = CatCircularPatternParameters.catInstancesandAngularSpacing;
			relations = part.Relations;
			angularRepartition = circPattern.AngularRepartition;
			intParam = angularRepartition.InstancesCount;
			Relations relations38 = relations;
			iFormulaBody = "Formula.46";
			iMagnitude = "";
			IntParam iOutputParameter33 = intParam;
			docType = "Z1 ";
			formula = CatiaCompat.CreateFormula(relations38, ref iFormulaBody, ref iMagnitude, iOutputParameter33, ref docType);
			Formula formula36 = formula;
			iFormulaBody = "Formula.46";
			formula36.Rename(ref iFormulaBody);
			relations17 = part.Relations;
			angularRepartition2 = circPattern.AngularRepartition;
			angle = angularRepartition2.AngularSpacing;
			Relations relations39 = relations17;
			iFormulaBody = "Formula.47";
			iMagnitude = "";
			Angle iOutputParameter34 = angle;
			docType = "360deg/Z1 ";
			formula15 = CatiaCompat.CreateFormula(relations39, ref iFormulaBody, ref iMagnitude, iOutputParameter34, ref docType);
			Formula formula37 = formula15;
			iFormulaBody = "Formula.47";
			formula37.Rename(ref iFormulaBody);
			HybridShapes hybridShapes100 = hybridShapes;
			iIndex = "Line.1";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes100, ref iIndex);
			reference3 = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			circPattern.SetRotationAxis(reference3);
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapes hybridShapes101 = hybridShapes;
			iIndex = "Trim.2";
			hybridShapeTrim = (HybridShapeTrim)CatiaCompat.GetHybridShape(hybridShapes101, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeTrim);
			HybridShapes hybridShapes102 = hybridShapes;
			iIndex = "CircPattern.2";
			reference2 = (Reference)CatiaCompat.GetHybridShape(hybridShapes102, ref iIndex);
			Factory instance57 = hybridShapeFactory;
			array3 = new object[2] { reference, reference2 };
			object[] arguments57 = array3;
			array2 = new bool[2] { true, true };
			object obj47 = NewLateBinding.LateGet(instance57, null, "AddNewJoin", arguments57, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeAssemble hybridShapeAssemble = (HybridShapeAssemble)obj47;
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
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapes hybridShapes103 = hybridShapes;
			iIndex = "Revolute.1";
			hybridShapeRevol = (HybridShapeRevol)CatiaCompat.GetHybridShape(hybridShapes103, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeRevol);
			HybridShapes hybridShapes104 = hybridShapes;
			iIndex = "Join.1";
			hybridShapeAssemble = (HybridShapeAssemble)CatiaCompat.GetHybridShape(hybridShapes104, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapeAssemble);
			Factory instance58 = hybridShapeFactory;
			array3 = new object[3] { reference, reference2, -1 };
			object[] arguments58 = array3;
			array2 = new bool[3] { true, true, false };
			object obj48 = NewLateBinding.LateGet(instance58, null, "AddNewHybridSplit", arguments58, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeSplit = (HybridShapeSplit)obj48;
			Factory instance59 = hybridShapeFactory;
			array3 = new object[2] { reference, 0 };
			object[] arguments59 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance59, null, "GSMVisibility", arguments59, null, null, array2, true);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			body.InsertHybridShape(hybridShapeSplit);
			CatiaCompat.NormalizeFeature(hybridShapeSplit, "Split");
			part.InWorkObject = hybridShapeSplit;
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapes hybridShapes105 = hybridShapes;
			iIndex = "Split.3";
			hybridShapeSplit = (HybridShapeSplit)CatiaCompat.GetHybridShape(hybridShapes105, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeSplit);
			HybridShapes hybridShapes106 = hybridShapes;
			iIndex = "Point.2";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes106, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapePointCoord);
			Factory instance60 = hybridShapeFactory;
			array3 = new object[3] { reference, reference2, 0.456072 };
			object[] arguments60 = array3;
			array2 = new bool[3] { true, true, false };
			object obj49 = NewLateBinding.LateGet(instance60, null, "AddNewHybridScaling", arguments60, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeScaling = (HybridShapeScaling)obj49;
			hybridShapeScaling.VolumeResult = false;
			body.InsertHybridShape(hybridShapeScaling);
			CatiaCompat.NormalizeFeature(hybridShapeScaling, "Scaling");
			part.InWorkObject = hybridShapeScaling;
			relations = part.Relations;
			HybridShapes hybridShapes107 = hybridShapes;
			iIndex = "Scaling.2";
			hybridShapeScaling = (HybridShapeScaling)CatiaCompat.GetHybridShape(hybridShapes107, ref iIndex);
			realParam = hybridShapeScaling.Ratio;
			Relations relations40 = relations;
			iFormulaBody = "Formula.49";
			iMagnitude = "";
			RealParam iOutputParameter35 = realParam;
			docType = "ratio ";
			formula = CatiaCompat.CreateFormula(relations40, ref iFormulaBody, ref iMagnitude, iOutputParameter35, ref docType);
			Formula formula38 = formula;
			iFormulaBody = "Formula.49";
			formula38.Rename(ref iFormulaBody);
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapeFill hybridShapeFill = (HybridShapeFill)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewFill", new object[0], null, null, null);
			HybridShapes hybridShapes108 = hybridShapes;
			iIndex = "Scaling.2";
			hybridShapeScaling = (HybridShapeScaling)CatiaCompat.GetHybridShape(hybridShapes108, ref iIndex);
			Part part16 = part;
			iFormulaBody = "BorderREdge:(BEdge:(Brp:(GSMScaling.2;(Brp:(GSMRevol.1;0:(Brp:(GSMLine.6;1)))));None:(Limits1:();Limits2:();-1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			reference = part16.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeScaling);
			CatiaCompat.FillAddBound(hybridShapeFill, reference);
			CatiaCompat.SetFillContinuity(hybridShapeFill, 0);
			body.InsertHybridShape(hybridShapeFill);
			CatiaCompat.NormalizeFeature(hybridShapeFill, "Fill");
			part.InWorkObject = hybridShapeFill;
			hybridShapeFactory = part.HybridShapeFactory;
			hybridShapeFill = (HybridShapeFill)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewFill", new object[0], null, null, null);
			HybridShapes hybridShapes109 = hybridShapes;
			iIndex = "Split.3";
			hybridShapeSplit = (HybridShapeSplit)CatiaCompat.GetHybridShape(hybridShapes109, ref iIndex);
			Part part17 = part;
			iFormulaBody = "BorderREdge:(BEdge:(Brp:(GSMRevol.1;0:(Brp:(GSMLine.6;1)));None:(Limits1:();Limits2:();-1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			reference = part17.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeSplit);
			CatiaCompat.FillAddBound(hybridShapeFill, reference);
			CatiaCompat.SetFillContinuity(hybridShapeFill, 0);
			body.InsertHybridShape(hybridShapeFill);
			CatiaCompat.NormalizeFeature(hybridShapeFill, "Fill");
			part.InWorkObject = hybridShapeFill;
			reference2 = part.CreateReferenceFromObject(hybridShapeFill);
			HybridShapes hybridShapes110 = hybridShapes;
			iIndex = "Fill.1";
			HybridShapeFill iObject7 = (HybridShapeFill)CatiaCompat.GetHybridShape(hybridShapes110, ref iIndex);
			reference3 = part.CreateReferenceFromObject(iObject7);
			Factory instance61 = hybridShapeFactory;
			array3 = new object[2] { reference2, reference3 };
			object[] arguments61 = array3;
			array2 = new bool[2] { true, true };
			object obj50 = NewLateBinding.LateGet(instance61, null, "AddNewJoin", arguments61, null, null, array2);
			if (array2[0])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeAssemble = (HybridShapeAssemble)obj50;
			HybridShapes hybridShapes111 = hybridShapes;
			iIndex = "Scaling.2";
			hybridShapeScaling = (HybridShapeScaling)CatiaCompat.GetHybridShape(hybridShapes111, ref iIndex);
			axis = part.CreateReferenceFromObject(hybridShapeScaling);
			hybridShapeAssemble.AddElement(axis);
			elemToRotate = part.CreateReferenceFromObject(hybridShapeSplit);
			hybridShapeAssemble.AddElement(elemToRotate);
			HybridShapes hybridShapes112 = hybridShapes;
			iIndex = "CircPattern.1";
			axis2 = (Reference)CatiaCompat.GetHybridShape(hybridShapes112, ref iIndex);
			hybridShapeAssemble.AddElement(axis2);
			HybridShapes hybridShapes113 = hybridShapes;
			iIndex = "Multi-sections Surface.1";
			hybridShapeLoft = (HybridShapeLoft)CatiaCompat.GetHybridShape(hybridShapes113, ref iIndex);
			elemToRotate2 = part.CreateReferenceFromObject(hybridShapeLoft);
			hybridShapeAssemble.AddElement(elemToRotate2);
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
			part = partDocument.Part;
			bodies = part.Bodies;
			Bodies bodies3 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies3, ref iIndex);
			part.InWorkObject = body;
			shapeFactory = (ShapeFactory)part.ShapeFactory;
			Part part18 = part;
			iFormulaBody = "";
			reference = part18.CreateReferenceFromName(ref iFormulaBody);
			CloseSurface closeSurface = shapeFactory.AddNewCloseSurface(reference);
			CatiaCompat.NormalizeFeature(closeSurface, "CloseSurface");
			HybridShapes hybridShapes114 = hybridShapes;
			iIndex = "Join.2";
			hybridShapeAssemble = (HybridShapeAssemble)CatiaCompat.GetHybridShape(hybridShapes114, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapeAssemble);
			closeSurface.Surface = reference2;
			partDocument = (PartDocument)application.ActiveDocument;
			part = partDocument.Part;
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapes hybridShapes115 = hybridShapes;
			iIndex = "Point.1";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes115, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapePointCoord);
			originElements = part.OriginElements;
			iObject = (HybridShapePlaneExplicit)originElements.PlaneXY;
			reference2 = part.CreateReferenceFromObject(iObject);
			Factory instance62 = hybridShapeFactory;
			array3 = new object[4] { reference, reference2, false, 5.0 };
			object[] arguments62 = array3;
			array2 = new bool[4] { true, true, false, false };
			object obj51 = NewLateBinding.LateGet(instance62, null, "AddNewCircleCtrRad", arguments62, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeCircleCtrRad = (HybridShapeCircleCtrRad)obj51;
			CatiaCompat.SetLimitation(hybridShapeCircleCtrRad, 1);
			bodies = part.Bodies;
			Bodies bodies4 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies4, ref iIndex);
			body.InsertHybridShape(hybridShapeCircleCtrRad);
			CatiaCompat.NormalizeFeature(hybridShapeCircleCtrRad, "Circle");
			part.InWorkObject = hybridShapeCircleCtrRad;
			shapeFactory = (ShapeFactory)part.ShapeFactory;
			Part part19 = part;
			iFormulaBody = "";
			reference = part19.CreateReferenceFromName(ref iFormulaBody);
			Pocket pocket = shapeFactory.AddNewPocketFromRef(reference, 20.0);
			CatiaCompat.NormalizeFeature(pocket, "Pocket");
			bodies = part.Bodies;
			Bodies bodies5 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies5, ref iIndex);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes116 = hybridShapes;
			iIndex = "Circle.6";
			hybridShapeCircleCtrRad = (HybridShapeCircleCtrRad)CatiaCompat.GetHybridShape(hybridShapes116, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapeCircleCtrRad);
			pocket.SetProfileElement(reference2);
			reference3 = part.CreateReferenceFromObject(hybridShapeCircleCtrRad);
			pocket.SetProfileElement(reference3);
			Limit firstLimit = pocket.FirstLimit;
			firstLimit.LimitMode = CatLimitMode.catUpToLastLimit;
			partDocument = (PartDocument)application.ActiveDocument;
			PartDocument partDocument3 = partDocument;
			iFormulaBody = "bevelGear";
			product = (Product)partDocument3.GetItem(ref iFormulaBody);
			string text = "BevelGear--z" + MyProject.Forms.SPF1.Z1BevelTextBox.Text + "-m" + MyProject.Forms.SPF1.TextBoxBevelm.Text;
			Product product3 = product;
			iFormulaBody = text;
			product3.set_PartNumber(ref iFormulaBody);
			parameters = part.Parameters;
			Parameters parameters39 = parameters;
			iIndex = "Bore Diameter";
			length = (Length)CatiaCompat.GetParameter(parameters39, ref iIndex);
			length.Value = MeowFoundations.ParseDouble(MyProject.Forms.SPF1.TextBoxBevelBoreDia.Text);
			relations = part.Relations;
			parameters3 = part.Parameters;
			Parameters parameters40 = parameters3;
			iIndex = text + "\\PartBody\\Circle.6\\Radius";
			length5 = (Length)CatiaCompat.GetParameter(parameters40, ref iIndex);
			Relations relations41 = relations;
			iFormulaBody = "Formula.51";
			iMagnitude = "";
			Length iOutputParameter36 = length5;
			docType = "`Bore Diameter` / 2 ";
			formula = CatiaCompat.CreateFormula(relations41, ref iFormulaBody, ref iMagnitude, iOutputParameter36, ref docType);
			Formula formula39 = formula;
			iFormulaBody = "Formula.51";
			formula39.Rename(ref iFormulaBody);
			part.Update();
			Parameters parameters41 = parameters;
			iIndex = "m";
			length = (Length)CatiaCompat.GetParameter(parameters41, ref iIndex);
			length.Value = MeowFoundations.ParseDouble(MyProject.Forms.SPF1.TextBoxBevelm.Text);
			part.Update();
			Selection selection = partDocument.Selection;
			iFormulaBody = "(CATPrtSearch.AxisSystem.Visibility=Visible + (CATPrtSearch.Surface.Visibility=Visible + (CATPrtSearch.Wireframe.Visibility=Visible + CATPrtSearch.Sketch.Visibility=Visible))),all";
			selection.Search(ref iFormulaBody);
			VisPropertySet visProperties = selection.VisProperties;
			visProperties.SetShow(CatVisPropertyShow.catVisPropertyNoShowAttr);
			selection.Clear();
			part.Update();
		}
	}
}
