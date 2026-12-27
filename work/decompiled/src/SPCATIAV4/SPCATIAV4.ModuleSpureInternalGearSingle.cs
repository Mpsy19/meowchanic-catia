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
	internal sealed class ModuleSpureInternalGearSingle
	{
		public static void SpurinternalGearSingle()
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
			Document document2 = document;
			docType = "Part1";
			Product product = (Product)document2.GetItem(ref docType);
			docType = "InternalSpureGear-m=" + MyProject.Forms.SPF1.TextBoxInternalm.Text + "-Z=" + MyProject.Forms.SPF1.TextBoxInternalZ.Text + "-a=" + MyProject.Forms.SPF1.aSpureTextBox.Text;
			product.set_PartNumber(ref docType);
			part = (Part)NewLateBinding.LateGet(document, null, "Part", new object[0], null, null, null);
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
			Dimension dimension = parameters4.CreateDimension(ref iMagnitude, ref docType, 0.0);
			Dimension dimension2 = dimension;
			iMagnitude = "a";
			dimension2.Rename(ref iMagnitude);
			dimension.Value = MeowFoundations.ParseDouble(MyProject.Forms.SPF1.aSpureTextBox.Text);
			Parameters parameters5 = part.Parameters;
			iMagnitude = "";
			IntParam intParam = parameters5.CreateInteger(ref iMagnitude, 0);
			IntParam intParam2 = intParam;
			iMagnitude = "Z";
			intParam2.Rename(ref iMagnitude);
			intParam.Value = MeowFoundations.ParseInt(MyProject.Forms.SPF1.TextBoxInternalZ.Text);
			Parameters parameters6 = part.Parameters;
			iMagnitude = "";
			docType = "LENGTH";
			Length length3 = (Length)parameters6.CreateDimension(ref iMagnitude, ref docType, MeowFoundations.ParseDouble(MyProject.Forms.SPF1.TextBoxInternalThick.Text));
			iMagnitude = "thick";
			length3.Rename(ref iMagnitude);
			parameters = part.Parameters;
			Parameters parameters7 = parameters;
			iMagnitude = "";
			docType = "LENGTH";
			length = (Length)parameters7.CreateDimension(ref iMagnitude, ref docType, 0.0);
			Length length4 = length;
			iMagnitude = "outer thick from ra";
			length4.Rename(ref iMagnitude);
			length.Value = MeowFoundations.ParseDouble(MyProject.Forms.SPF1.outerInternalTextBox.Text);
			part = (Part)NewLateBinding.LateGet(document, null, "Part", new object[0], null, null, null);
			Parameters parameters8 = part.Parameters;
			iMagnitude = "";
			docType = "LENGTH";
			Length length5 = (Length)parameters8.CreateDimension(ref iMagnitude, ref docType, 0.0);
			Length length6 = length5;
			iMagnitude = "rp";
			length6.Rename(ref iMagnitude);
			Relations relations = part.Relations;
			Relations relations2 = relations;
			iMagnitude = "Formula.1";
			docType = "";
			Length iOutputParameter = length5;
			string iFormulaBody = "m *Z /2";
			Formula formula = CatiaCompat.CreateFormula(relations2, ref iMagnitude, ref docType, iOutputParameter, ref iFormulaBody);
			Formula formula2 = formula;
			iFormulaBody = "Formula.1";
			formula2.Rename(ref iFormulaBody);
			Parameters parameters9 = part.Parameters;
			iFormulaBody = "";
			iMagnitude = "LENGTH";
			Length length7 = (Length)parameters9.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			iFormulaBody = "ra";
			length7.Rename(ref iFormulaBody);
			Relations relations3 = part.Relations;
			Relations relations4 = relations3;
			iFormulaBody = "Formula.2";
			iMagnitude = "";
			docType = "rp +m ";
			Formula formula3 = CatiaCompat.CreateFormula(relations4, ref iFormulaBody, ref iMagnitude, length7, ref docType);
			Formula formula4 = formula3;
			iFormulaBody = "Formula.2";
			formula4.Rename(ref iFormulaBody);
			Parameters parameters10 = part.Parameters;
			iFormulaBody = "";
			iMagnitude = "LENGTH";
			Length length8 = (Length)parameters10.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			iFormulaBody = "rb";
			length8.Rename(ref iFormulaBody);
			Relations relations5 = part.Relations;
			iFormulaBody = "Formula.3";
			iMagnitude = "";
			docType = "rp *cos(a )";
			Formula formula5 = CatiaCompat.CreateFormula(relations5, ref iFormulaBody, ref iMagnitude, length8, ref docType);
			iFormulaBody = "Formula.3";
			formula5.Rename(ref iFormulaBody);
			Parameters parameters11 = part.Parameters;
			iFormulaBody = "";
			iMagnitude = "LENGTH";
			Length length9 = (Length)parameters11.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			iFormulaBody = "rf";
			length9.Rename(ref iFormulaBody);
			Relations relations6 = part.Relations;
			iFormulaBody = "Formula.4";
			iMagnitude = "";
			docType = "rp -1.25*m ";
			Formula formula6 = CatiaCompat.CreateFormula(relations6, ref iFormulaBody, ref iMagnitude, length9, ref docType);
			iFormulaBody = "Formula.4";
			formula6.Rename(ref iFormulaBody);
			Parameters parameters12 = part.Parameters;
			iFormulaBody = "";
			iMagnitude = "LENGTH";
			Length length10 = (Length)parameters12.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			iFormulaBody = "rc";
			length10.Rename(ref iFormulaBody);
			Relations relations7 = part.Relations;
			iFormulaBody = "Formula.5";
			iMagnitude = "";
			docType = "m *0.38";
			Formula formula7 = CatiaCompat.CreateFormula(relations7, ref iFormulaBody, ref iMagnitude, length10, ref docType);
			iFormulaBody = "Formula.5";
			formula7.Rename(ref iFormulaBody);
			Parameters parameters13 = part.Parameters;
			iFormulaBody = "";
			RealParam realParam = parameters13.CreateReal(ref iFormulaBody, 0.0);
			iFormulaBody = "c";
			realParam.Rename(ref iFormulaBody);
			Relations relations8 = part.Relations;
			iFormulaBody = "Formula.19";
			iMagnitude = "";
			docType = "sqrt(1/(cos(a)*cos(a))-1)/PI";
			Formula formula8 = CatiaCompat.CreateFormula(relations8, ref iFormulaBody, ref iMagnitude, realParam, ref docType);
			iFormulaBody = "Formula.19";
			formula8.Rename(ref iFormulaBody);
			Relations relations9 = part.Relations;
			iFormulaBody = "Yd";
			iMagnitude = "/*Law created by ehsan 11/29/2014*/";
			docType = "";
			Law law = relations9.CreateLaw(ref iFormulaBody, ref iMagnitude, ref docType);
			iFormulaBody = "yd";
			iMagnitude = "LENGTH";
			law.AddFormalParameter(ref iFormulaBody, ref iMagnitude);
			iFormulaBody = "t";
			iMagnitude = "Real";
			law.AddFormalParameter(ref iFormulaBody, ref iMagnitude);
			iFormulaBody = "yd = rb * ( sin( t * PI * 1rad ) - cos( t * PI * 1rad ) * t * PI )";
			law.Modify(ref iFormulaBody);
			iFormulaBody = "Yd";
			law.Rename(ref iFormulaBody);
			Relations relations10 = part.Relations;
			iFormulaBody = "zd";
			iMagnitude = "/*Law created by ehsan 11/29/2014*/";
			docType = "";
			Law law2 = relations10.CreateLaw(ref iFormulaBody, ref iMagnitude, ref docType);
			iFormulaBody = "zd";
			iMagnitude = "LENGTH";
			law2.AddFormalParameter(ref iFormulaBody, ref iMagnitude);
			iFormulaBody = "t";
			iMagnitude = "Real";
			law2.AddFormalParameter(ref iFormulaBody, ref iMagnitude);
			iFormulaBody = "zd = rb * ( cos( t * PI * 1rad ) + sin( t * PI * 1rad ) * t * PI )";
			law2.Modify(ref iFormulaBody);
			iFormulaBody = "zd";
			law2.Rename(ref iFormulaBody);
			Parameters parameters14 = parameters;
			iFormulaBody = "";
			iMagnitude = "ANGLE";
			Dimension dimension3 = parameters14.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			iFormulaBody = "phi";
			dimension3.Rename(ref iFormulaBody);
			relations = part.Relations;
			Relations relations11 = relations;
			iFormulaBody = "Formula.10";
			iMagnitude = "";
			docType = "atan((Relations\\Yd .Evaluate(c))/(Relations\\zd.Evaluate(c)))+90deg/Z";
			formula = CatiaCompat.CreateFormula(relations11, ref iFormulaBody, ref iMagnitude, dimension3, ref docType);
			Formula formula9 = formula;
			iFormulaBody = "Formula.10";
			formula9.Rename(ref iFormulaBody);
			parameters = part.Parameters;
			Parameters parameters15 = parameters;
			iFormulaBody = "";
			iMagnitude = "ANGLE";
			Dimension dimension4 = parameters15.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			iFormulaBody = "plane1angle";
			dimension4.Rename(ref iFormulaBody);
			relations = part.Relations;
			Relations relations12 = relations;
			iFormulaBody = "Formula.10";
			iMagnitude = "";
			docType = "180deg/Z";
			formula = CatiaCompat.CreateFormula(relations12, ref iFormulaBody, ref iMagnitude, dimension4, ref docType);
			Formula formula10 = formula;
			iFormulaBody = "Formula.10";
			formula10.Rename(ref iFormulaBody);
			Factory hybridShapeFactory = part.HybridShapeFactory;
			HybridShapePointCoord hybridShapePointCoord = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 0.0, 0.0, 0.0 }, null, null, null);
			Bodies bodies = part.Bodies;
			Bodies bodies2 = bodies;
			object iIndex = "PartBody";
			Body body = CatiaCompat.GetBody(bodies2, ref iIndex);
			body.InsertHybridShape(hybridShapePointCoord);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord, "Point");
			part.InWorkObject = hybridShapePointCoord;
			HybridShapePointCoord hybridShapePointCoord2 = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 0.0, 0.0, 10.0 }, null, null, null);
			body.InsertHybridShape(hybridShapePointCoord2);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord2, "Point");
			part.InWorkObject = hybridShapePointCoord2;
			part = (Part)NewLateBinding.LateGet(document, null, "Part", new object[0], null, null, null);
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters16 = parameters;
			iIndex = "PartBody\\Point.2\\Y";
			length = (Length)CatiaCompat.GetParameter(parameters16, ref iIndex);
			Relations relations13 = relations;
			iFormulaBody = "Formula.10";
			iMagnitude = "";
			Length iOutputParameter2 = length;
			docType = "Relations\\Yd .Evaluate (0)";
			formula = CatiaCompat.CreateFormula(relations13, ref iFormulaBody, ref iMagnitude, iOutputParameter2, ref docType);
			Formula formula11 = formula;
			iFormulaBody = "Formula.10";
			formula11.Rename(ref iFormulaBody);
			relations3 = part.Relations;
			parameters3 = part.Parameters;
			Parameters parameters17 = parameters3;
			iIndex = "PartBody\\Point.2\\Z";
			length5 = (Length)CatiaCompat.GetParameter(parameters17, ref iIndex);
			Relations relations14 = relations3;
			iFormulaBody = "Formula.11";
			iMagnitude = "";
			Length iOutputParameter3 = length5;
			docType = "Relations\\zd .Evaluate(0)";
			formula3 = CatiaCompat.CreateFormula(relations14, ref iFormulaBody, ref iMagnitude, iOutputParameter3, ref docType);
			Formula formula12 = formula3;
			iFormulaBody = "Formula.11";
			formula12.Rename(ref iFormulaBody);
			HybridShapePointCoord hybridShapePointCoord3 = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 0.0, 0.125016, 12.804047 }, null, null, null);
			body.InsertHybridShape(hybridShapePointCoord3);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord3, "Point");
			part.InWorkObject = hybridShapePointCoord3;
			part = (Part)NewLateBinding.LateGet(document, null, "Part", new object[0], null, null, null);
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters18 = parameters;
			iIndex = "PartBody\\Point.3\\Y";
			length = (Length)CatiaCompat.GetParameter(parameters18, ref iIndex);
			Relations relations15 = relations;
			iFormulaBody = "Formula.10";
			iMagnitude = "";
			Length iOutputParameter4 = length;
			docType = "Relations\\Yd .Evaluate (0.1)";
			formula = CatiaCompat.CreateFormula(relations15, ref iFormulaBody, ref iMagnitude, iOutputParameter4, ref docType);
			Formula formula13 = formula;
			iFormulaBody = "Formula.10";
			formula13.Rename(ref iFormulaBody);
			relations3 = part.Relations;
			parameters3 = part.Parameters;
			Parameters parameters19 = parameters3;
			iIndex = "PartBody\\Point.3\\Z";
			length5 = (Length)CatiaCompat.GetParameter(parameters19, ref iIndex);
			Relations relations16 = relations3;
			iFormulaBody = "Formula.11";
			iMagnitude = "";
			Length iOutputParameter5 = length5;
			docType = "Relations\\zd .Evaluate(0.1)";
			formula3 = CatiaCompat.CreateFormula(relations16, ref iFormulaBody, ref iMagnitude, iOutputParameter5, ref docType);
			Formula formula14 = formula3;
			iFormulaBody = "Formula.11";
			formula14.Rename(ref iFormulaBody);
			HybridShapePointCoord hybridShapePointCoord4 = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 0.0, 0.970743, 14.394525 }, null, null, null);
			body.InsertHybridShape(hybridShapePointCoord4);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord4, "Point");
			part.InWorkObject = hybridShapePointCoord4;
			part = (Part)NewLateBinding.LateGet(document, null, "Part", new object[0], null, null, null);
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters20 = parameters;
			iIndex = "PartBody\\Point.4\\Y";
			length = (Length)CatiaCompat.GetParameter(parameters20, ref iIndex);
			Relations relations17 = relations;
			iFormulaBody = "Formula.10";
			iMagnitude = "";
			Length iOutputParameter6 = length;
			docType = "Relations\\Yd .Evaluate (0.2)";
			formula = CatiaCompat.CreateFormula(relations17, ref iFormulaBody, ref iMagnitude, iOutputParameter6, ref docType);
			Formula formula15 = formula;
			iFormulaBody = "Formula.10";
			formula15.Rename(ref iFormulaBody);
			relations3 = part.Relations;
			parameters3 = part.Parameters;
			Parameters parameters21 = parameters3;
			iIndex = "PartBody\\Point.4\\Z";
			length5 = (Length)CatiaCompat.GetParameter(parameters21, ref iIndex);
			Relations relations18 = relations3;
			iFormulaBody = "Formula.11";
			iMagnitude = "";
			Length iOutputParameter7 = length5;
			docType = "Relations\\zd .Evaluate(0.2)";
			formula3 = CatiaCompat.CreateFormula(relations18, ref iFormulaBody, ref iMagnitude, iOutputParameter7, ref docType);
			Formula formula16 = formula3;
			iFormulaBody = "Formula.11";
			formula16.Rename(ref iFormulaBody);
			HybridShapePointCoord hybridShapePointCoord5 = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 0.0, 3.1156, 16.494853 }, null, null, null);
			body.InsertHybridShape(hybridShapePointCoord5);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord5, "Point");
			part.InWorkObject = hybridShapePointCoord5;
			part = (Part)NewLateBinding.LateGet(document, null, "Part", new object[0], null, null, null);
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters22 = parameters;
			iIndex = "PartBody\\Point.5\\Y";
			length = (Length)CatiaCompat.GetParameter(parameters22, ref iIndex);
			Relations relations19 = relations;
			iFormulaBody = "Formula.10";
			iMagnitude = "";
			Length iOutputParameter8 = length;
			docType = "Relations\\Yd .Evaluate (0.3)";
			formula = CatiaCompat.CreateFormula(relations19, ref iFormulaBody, ref iMagnitude, iOutputParameter8, ref docType);
			Formula formula17 = formula;
			iFormulaBody = "Formula.10";
			formula17.Rename(ref iFormulaBody);
			relations3 = part.Relations;
			parameters3 = part.Parameters;
			Parameters parameters23 = parameters3;
			iIndex = "PartBody\\Point.5\\Z";
			length5 = (Length)CatiaCompat.GetParameter(parameters23, ref iIndex);
			Relations relations20 = relations3;
			iFormulaBody = "Formula.11";
			iMagnitude = "";
			Length iOutputParameter9 = length5;
			docType = "Relations\\zd .Evaluate(0.3)";
			formula3 = CatiaCompat.CreateFormula(relations20, ref iFormulaBody, ref iMagnitude, iOutputParameter9, ref docType);
			Formula formula18 = formula3;
			iFormulaBody = "Formula.11";
			formula18.Rename(ref iFormulaBody);
			HybridShapePointCoord hybridShapePointCoord6 = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 0.0, 6.874365, 18.374701 }, null, null, null);
			body.InsertHybridShape(hybridShapePointCoord6);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord6, "Point");
			part.InWorkObject = hybridShapePointCoord6;
			part = (Part)NewLateBinding.LateGet(document, null, "Part", new object[0], null, null, null);
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters24 = parameters;
			iIndex = "PartBody\\Point.6\\Y";
			length = (Length)CatiaCompat.GetParameter(parameters24, ref iIndex);
			Relations relations21 = relations;
			iFormulaBody = "Formula.10";
			iMagnitude = "";
			Length iOutputParameter10 = length;
			docType = "Relations\\Yd .Evaluate (0.4)";
			formula = CatiaCompat.CreateFormula(relations21, ref iFormulaBody, ref iMagnitude, iOutputParameter10, ref docType);
			Formula formula19 = formula;
			iFormulaBody = "Formula.10";
			formula19.Rename(ref iFormulaBody);
			relations3 = part.Relations;
			parameters3 = part.Parameters;
			Parameters parameters25 = parameters3;
			iIndex = "PartBody\\Point.6\\Z";
			length5 = (Length)CatiaCompat.GetParameter(parameters25, ref iIndex);
			Relations relations22 = relations3;
			iFormulaBody = "Formula.11";
			iMagnitude = "";
			Length iOutputParameter11 = length5;
			docType = "Relations\\zd .Evaluate(0.4)";
			formula3 = CatiaCompat.CreateFormula(relations22, ref iFormulaBody, ref iMagnitude, iOutputParameter11, ref docType);
			Formula formula20 = formula3;
			iFormulaBody = "Formula.11";
			formula20.Rename(ref iFormulaBody);
			HybridShapeSpline hybridShapeSpline = (HybridShapeSpline)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewSpline", new object[0], null, null, null);
			hybridShapeSpline.SetSplineType(0);
			hybridShapeSpline.SetClosing(0);
			Reference ipIAPoint = part.CreateReferenceFromObject(hybridShapePointCoord2);
			hybridShapeSpline.AddPointWithConstraintExplicit(ipIAPoint, null, -1.0, 1, null, 0.0);
			Reference ipIAPoint2 = part.CreateReferenceFromObject(hybridShapePointCoord3);
			hybridShapeSpline.AddPointWithConstraintExplicit(ipIAPoint2, null, -1.0, 1, null, 0.0);
			Reference ipIAPoint3 = part.CreateReferenceFromObject(hybridShapePointCoord4);
			hybridShapeSpline.AddPointWithConstraintExplicit(ipIAPoint3, null, -1.0, 1, null, 0.0);
			Reference ipIAPoint4 = part.CreateReferenceFromObject(hybridShapePointCoord5);
			hybridShapeSpline.AddPointWithConstraintExplicit(ipIAPoint4, null, -1.0, 1, null, 0.0);
			Reference ipIAPoint5 = part.CreateReferenceFromObject(hybridShapePointCoord6);
			hybridShapeSpline.AddPointWithConstraintExplicit(ipIAPoint5, null, -1.0, 1, null, 0.0);
			body.InsertHybridShape(hybridShapeSpline);
			CatiaCompat.NormalizeFeature(hybridShapeSpline, "Spline");
			part.InWorkObject = hybridShapeSpline;
			Reference reference = part.CreateReferenceFromObject(hybridShapePointCoord2);
			Reference reference2 = part.CreateReferenceFromObject(hybridShapeSpline);
			Factory instance = hybridShapeFactory;
			object[] array = new object[3] { reference, reference2, 20.0 };
			object[] arguments = array;
			bool[] array2 = new bool[3] { true, true, false };
			object obj = NewLateBinding.LateGet(instance, null, "AddNewExtrapolLength", arguments, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(Reference));
			}
			HybridShapeExtrapol hybridShapeExtrapol = (HybridShapeExtrapol)obj;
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
			HybridShapePointCoord hybridShapePointCoord7 = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 0.0, 0.0, 0.0 }, null, null, null);
			body.InsertHybridShape(hybridShapePointCoord7);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord7, "Point");
			part.InWorkObject = hybridShapePointCoord7;
			part = (Part)NewLateBinding.LateGet(document, null, "Part", new object[0], null, null, null);
			HybridShapePointCoord hybridShapePointCoord8 = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 10.0, 0.0, 0.0 }, null, null, null);
			body.InsertHybridShape(hybridShapePointCoord8);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord8, "Point");
			part.InWorkObject = hybridShapePointCoord8;
			part = (Part)NewLateBinding.LateGet(document, null, "Part", new object[0], null, null, null);
			ipIAPoint = part.CreateReferenceFromObject(hybridShapePointCoord7);
			ipIAPoint2 = part.CreateReferenceFromObject(hybridShapePointCoord8);
			Factory instance2 = hybridShapeFactory;
			object[] array3 = new object[2] { ipIAPoint, ipIAPoint2 };
			object[] arguments2 = array3;
			array2 = new bool[2] { true, true };
			object obj2 = NewLateBinding.LateGet(instance2, null, "AddNewLinePtPt", arguments2, null, null, array2);
			if (array2[0])
			{
				ipIAPoint = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ipIAPoint2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeLinePtPt hybridShapeLinePtPt = (HybridShapeLinePtPt)obj2;
			body.InsertHybridShape(hybridShapeLinePtPt);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt, "Line");
			part.InWorkObject = hybridShapeLinePtPt;
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapeRotate hybridShapeRotate = (HybridShapeRotate)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewEmptyRotate", new object[0], null, null, null);
			Reference elemToRotate = part.CreateReferenceFromObject(hybridShapeExtrapol);
			hybridShapeRotate.ElemToRotate = elemToRotate;
			hybridShapeRotate.VolumeResult = false;
			hybridShapeRotate.RotationType = 0;
			ipIAPoint4 = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			hybridShapeRotate.Axis = ipIAPoint4;
			hybridShapeRotate.AngleValue = 7.777035;
			body.InsertHybridShape(hybridShapeRotate);
			CatiaCompat.NormalizeFeature(hybridShapeRotate, "Rotate");
			part.InWorkObject = hybridShapeRotate;
			HybridShapes hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes2 = hybridShapes;
			iIndex = "Rotate.1";
			hybridShapeRotate = (HybridShapeRotate)CatiaCompat.GetHybridShape(hybridShapes2, ref iIndex);
			dimension = hybridShapeRotate.Angle;
			Relations relations23 = relations;
			iFormulaBody = "Formula.23";
			iMagnitude = "";
			Dimension iOutputParameter12 = dimension;
			docType = "phi ";
			formula = CatiaCompat.CreateFormula(relations23, ref iFormulaBody, ref iMagnitude, iOutputParameter12, ref docType);
			Formula formula21 = formula;
			iFormulaBody = "Formula.23";
			formula21.Rename(ref iFormulaBody);
			Reference reference3 = part.CreateReferenceFromObject(hybridShapePointCoord);
			OriginElements originElements = part.OriginElements;
			HybridShapePlaneExplicit iObject = (HybridShapePlaneExplicit)originElements.PlaneYZ;
			Reference reference4 = part.CreateReferenceFromObject(iObject);
			Factory instance3 = hybridShapeFactory;
			array3 = new object[6] { reference3, reference4, false, 10.5, 0.0, 180.0 };
			object[] arguments3 = array3;
			array2 = new bool[6] { true, true, false, false, false, false };
			object obj3 = NewLateBinding.LateGet(instance3, null, "AddNewCircleCtrRadWithAngles", arguments3, null, null, array2);
			if (array2[0])
			{
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference4 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeCircleCtrRad hybridShapeCircleCtrRad = (HybridShapeCircleCtrRad)obj3;
			CatiaCompat.SetLimitation(hybridShapeCircleCtrRad, 0);
			body.InsertHybridShape(hybridShapeCircleCtrRad);
			CatiaCompat.NormalizeFeature(hybridShapeCircleCtrRad, "Circle");
			part.InWorkObject = hybridShapeCircleCtrRad;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters26 = parameters;
			iIndex = "PartBody\\Circle.1\\Radius";
			length = (Length)CatiaCompat.GetParameter(parameters26, ref iIndex);
			Relations relations24 = relations;
			iFormulaBody = "Formula.21";
			iMagnitude = "";
			Length iOutputParameter13 = length;
			docType = "rf ";
			formula = CatiaCompat.CreateFormula(relations24, ref iFormulaBody, ref iMagnitude, iOutputParameter13, ref docType);
			Formula formula22 = formula;
			iFormulaBody = "Formula.21";
			formula22.Rename(ref iFormulaBody);
			Reference reference5 = part.CreateReferenceFromObject(hybridShapePointCoord);
			Reference reference6 = part.CreateReferenceFromObject(iObject);
			Factory instance4 = hybridShapeFactory;
			array3 = new object[6] { reference5, reference6, false, 15.0, 0.0, 180.0 };
			object[] arguments4 = array3;
			array2 = new bool[6] { true, true, false, false, false, false };
			object obj4 = NewLateBinding.LateGet(instance4, null, "AddNewCircleCtrRadWithAngles", arguments4, null, null, array2);
			if (array2[0])
			{
				reference5 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference6 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeCircleCtrRad hybridShapeCircleCtrRad2 = (HybridShapeCircleCtrRad)obj4;
			CatiaCompat.SetLimitation(hybridShapeCircleCtrRad2, 0);
			body.InsertHybridShape(hybridShapeCircleCtrRad2);
			CatiaCompat.NormalizeFeature(hybridShapeCircleCtrRad2, "Circle");
			part.InWorkObject = hybridShapeCircleCtrRad2;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters27 = parameters;
			iIndex = "PartBody\\Circle.2\\Radius";
			length = (Length)CatiaCompat.GetParameter(parameters27, ref iIndex);
			Relations relations25 = relations;
			iFormulaBody = "Formula.23";
			iMagnitude = "";
			Length iOutputParameter14 = length;
			docType = "ra ";
			formula = CatiaCompat.CreateFormula(relations25, ref iFormulaBody, ref iMagnitude, iOutputParameter14, ref docType);
			Formula formula23 = formula;
			iFormulaBody = "Formula.23";
			formula23.Rename(ref iFormulaBody);
			part.Update();
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes3 = hybridShapes;
			iIndex = "Rotate.1";
			hybridShapeRotate = (HybridShapeRotate)CatiaCompat.GetHybridShape(hybridShapes3, ref iIndex);
			ipIAPoint = part.CreateReferenceFromObject(hybridShapeRotate);
			HybridShapes hybridShapes4 = hybridShapes;
			iIndex = "Circle.1";
			hybridShapeCircleCtrRad = (HybridShapeCircleCtrRad)CatiaCompat.GetHybridShape(hybridShapes4, ref iIndex);
			ipIAPoint2 = part.CreateReferenceFromObject(hybridShapeCircleCtrRad);
			originElements = part.OriginElements;
			iObject = (HybridShapePlaneExplicit)originElements.PlaneYZ;
			ipIAPoint3 = part.CreateReferenceFromObject(iObject);
			hybridShapeFactory = part.HybridShapeFactory;
			Factory instance5 = hybridShapeFactory;
			array3 = new object[7] { ipIAPoint, ipIAPoint2, ipIAPoint3, 1.0, 1, -1, false };
			object[] arguments5 = array3;
			array2 = new bool[7] { true, true, true, false, false, false, false };
			object obj5 = NewLateBinding.LateGet(instance5, null, "AddNewCorner", arguments5, null, null, array2);
			if (array2[0])
			{
				ipIAPoint = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ipIAPoint2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			if (array2[2])
			{
				ipIAPoint3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
			}
			HybridShapeCorner hybridShapeCorner = (HybridShapeCorner)obj5;
			hybridShapeCorner.DiscriminationIndex = 1;
			hybridShapeCorner.BeginOfCorner = 2;
			hybridShapeCorner.FirstTangentOrientation = 1;
			hybridShapeCorner.SecondTangentOrientation = -1;
			body.InsertHybridShape(hybridShapeCorner);
			CatiaCompat.NormalizeFeature(hybridShapeCorner, "Corner");
			part.InWorkObject = hybridShapeCorner;
			relations = part.Relations;
			HybridShapes hybridShapes5 = hybridShapes;
			iIndex = "Corner.1";
			hybridShapeCorner = (HybridShapeCorner)CatiaCompat.GetHybridShape(hybridShapes5, ref iIndex);
			length = hybridShapeCorner.Radius;
			Relations relations26 = relations;
			iFormulaBody = "Formula.25";
			iMagnitude = "";
			Length iOutputParameter15 = length;
			docType = "rc ";
			formula = CatiaCompat.CreateFormula(relations26, ref iFormulaBody, ref iMagnitude, iOutputParameter15, ref docType);
			Formula formula24 = formula;
			iFormulaBody = "Formula.25";
			formula24.Rename(ref iFormulaBody);
			originElements = part.OriginElements;
			iObject = (HybridShapePlaneExplicit)originElements.PlaneZX;
			Reference reference7 = part.CreateReferenceFromObject(iObject);
			HybridShapes hybridShapes6 = hybridShapes;
			iIndex = "Line.1";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes6, ref iIndex);
			Reference reference8 = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			hybridShapeFactory = part.HybridShapeFactory;
			Factory instance6 = hybridShapeFactory;
			array3 = new object[4] { reference7, reference8, 13.0, false };
			object[] arguments6 = array3;
			array2 = new bool[4] { true, true, false, false };
			object obj6 = NewLateBinding.LateGet(instance6, null, "AddNewPlaneAngle", arguments6, null, null, array2);
			if (array2[0])
			{
				reference7 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference8 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapePlaneAngle hybridShapePlaneAngle = (HybridShapePlaneAngle)obj6;
			hybridShapePlaneAngle.ProjectionMode = false;
			body.InsertHybridShape(hybridShapePlaneAngle);
			CatiaCompat.NormalizeFeature(hybridShapePlaneAngle, "Plane");
			part.InWorkObject = hybridShapePlaneAngle;
			document = application.ActiveDocument;
			part = (Part)NewLateBinding.LateGet(document, null, "Part", new object[0], null, null, null);
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters28 = parameters;
			iIndex = "PartBody\\Plane.1\\Angle";
			Dimension iOutputParameter16 = (Dimension)CatiaCompat.GetParameter(parameters28, ref iIndex);
			Relations relations27 = relations;
			iFormulaBody = "Formula.10";
			iMagnitude = "";
			docType = "plane1angle ";
			formula = CatiaCompat.CreateFormula(relations27, ref iFormulaBody, ref iMagnitude, iOutputParameter16, ref docType);
			Formula formula25 = formula;
			iFormulaBody = "Formula.10";
			formula25.Rename(ref iFormulaBody);
			Reference reference9 = part.CreateReferenceFromObject(hybridShapeCorner);
			Reference reference10 = part.CreateReferenceFromObject(hybridShapePlaneAngle);
			Factory instance7 = hybridShapeFactory;
			array3 = new object[2] { reference9, reference10 };
			object[] arguments7 = array3;
			array2 = new bool[2] { true, true };
			object obj7 = NewLateBinding.LateGet(instance7, null, "AddNewSymmetry", arguments7, null, null, array2);
			if (array2[0])
			{
				reference9 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference10 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeSymmetry hybridShapeSymmetry = (HybridShapeSymmetry)obj7;
			hybridShapeSymmetry.VolumeResult = false;
			body.InsertHybridShape(hybridShapeSymmetry);
			CatiaCompat.NormalizeFeature(hybridShapeSymmetry, "Symmetry");
			part.InWorkObject = hybridShapeSymmetry;
			Reference reference11 = part.CreateReferenceFromObject(hybridShapeRotate);
			Reference reference12 = part.CreateReferenceFromObject(hybridShapeCircleCtrRad2);
			Factory instance8 = hybridShapeFactory;
			array3 = new object[3] { reference11, reference12, 1 };
			object[] arguments8 = array3;
			array2 = new bool[3] { true, true, false };
			object obj8 = NewLateBinding.LateGet(instance8, null, "AddNewHybridSplit", arguments8, null, null, array2);
			if (array2[0])
			{
				reference11 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference12 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeSplit hybridShapeSplit = (HybridShapeSplit)obj8;
			Factory instance9 = hybridShapeFactory;
			array3 = new object[2] { reference11, 0 };
			object[] arguments9 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance9, null, "GSMVisibility", arguments9, null, null, array2, true);
			if (array2[0])
			{
				reference11 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			body.InsertHybridShape(hybridShapeSplit);
			CatiaCompat.NormalizeFeature(hybridShapeSplit, "Split");
			part.InWorkObject = hybridShapeSplit;
			HybridShapes hybridShapes7 = hybridShapes;
			iIndex = "Split.1";
			hybridShapeSplit = (HybridShapeSplit)CatiaCompat.GetHybridShape(hybridShapes7, ref iIndex);
			Reference reference13 = part.CreateReferenceFromObject(hybridShapeSplit);
			HybridShapes hybridShapes8 = hybridShapes;
			iIndex = "Corner.1";
			hybridShapeCorner = (HybridShapeCorner)CatiaCompat.GetHybridShape(hybridShapes8, ref iIndex);
			Reference reference14 = part.CreateReferenceFromObject(hybridShapeCorner);
			Factory instance10 = hybridShapeFactory;
			array3 = new object[3] { reference13, reference14, -1 };
			object[] arguments10 = array3;
			array2 = new bool[3] { true, true, false };
			object obj9 = NewLateBinding.LateGet(instance10, null, "AddNewHybridSplit", arguments10, null, null, array2);
			if (array2[0])
			{
				reference13 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference14 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeSplit hybridShapeSplit2 = (HybridShapeSplit)obj9;
			Factory instance11 = hybridShapeFactory;
			array3 = new object[2] { ipIAPoint, 0 };
			object[] arguments11 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance11, null, "GSMVisibility", arguments11, null, null, array2, true);
			if (array2[0])
			{
				ipIAPoint = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			body.InsertHybridShape(hybridShapeSplit2);
			CatiaCompat.NormalizeFeature(hybridShapeSplit2, "Split");
			part.InWorkObject = hybridShapeSplit2;
			HybridShapes hybridShapes9 = hybridShapes;
			iIndex = "Split.1";
			hybridShapeSplit = (HybridShapeSplit)CatiaCompat.GetHybridShape(hybridShapes9, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapeSplit.Parent;
			HybridShapes hybridShapes10 = hybridShapes;
			iIndex = "Split.2";
			hybridShapeSplit = (HybridShapeSplit)CatiaCompat.GetHybridShape(hybridShapes10, ref iIndex);
			Reference reference15 = part.CreateReferenceFromObject(hybridShapeSplit);
			originElements = part.OriginElements;
			iObject = (HybridShapePlaneExplicit)originElements.PlaneZX;
			Reference reference16 = part.CreateReferenceFromObject(iObject);
			Factory instance12 = hybridShapeFactory;
			array3 = new object[2] { reference15, reference16 };
			object[] arguments12 = array3;
			array2 = new bool[2] { true, true };
			object obj10 = NewLateBinding.LateGet(instance12, null, "AddNewSymmetry", arguments12, null, null, array2);
			if (array2[0])
			{
				reference15 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference16 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeSymmetry = (HybridShapeSymmetry)obj10;
			hybridShapeSymmetry.VolumeResult = false;
			body.InsertHybridShape(hybridShapeSymmetry);
			CatiaCompat.NormalizeFeature(hybridShapeSymmetry, "Symmetry");
			part.InWorkObject = hybridShapeSymmetry;
			originElements = part.OriginElements;
			iObject = (HybridShapePlaneExplicit)originElements.PlaneYZ;
			Reference reference17 = part.CreateReferenceFromObject(iObject);
			HybridShapes hybridShapes11 = hybridShapes;
			iIndex = "Split.1";
			hybridShapeSplit = (HybridShapeSplit)CatiaCompat.GetHybridShape(hybridShapes11, ref iIndex);
			Part part2 = part;
			iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMSplit.1;(Brp:(GSMRotate.1;(Brp:(GSMCurve.1)));Brp:(GSMCircle.2)));None:(Limits1:();Limits2:();-1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			Reference reference18 = part2.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeSplit);
			HybridShapes hybridShapes12 = hybridShapes;
			iIndex = "Symmetry.2";
			hybridShapeSymmetry = (HybridShapeSymmetry)CatiaCompat.GetHybridShape(hybridShapes12, ref iIndex);
			Part part3 = part;
			iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMSymmetry.2;(Brp:(GSMSplit.1;(Brp:(GSMRotate.1;(Brp:(GSMCurve.1)));Brp:(GSMCircle.2)))));None:(Limits1:();Limits2:();-1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			Reference reference19 = part3.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeSymmetry);
			Factory instance13 = hybridShapeFactory;
			array3 = new object[6] { reference17, reference18, reference19, false, 15.0, 1 };
			object[] arguments13 = array3;
			array2 = new bool[6] { true, true, true, false, false, false };
			object obj11 = NewLateBinding.LateGet(instance13, null, "AddNewCircle2PointsRad", arguments13, null, null, array2);
			if (array2[0])
			{
				reference17 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference18 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			if (array2[2])
			{
				reference19 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
			}
			HybridShapeCircle2PointsRad hybridShapeCircle2PointsRad = (HybridShapeCircle2PointsRad)obj11;
			CatiaCompat.SetLimitation(hybridShapeCircle2PointsRad, 2);
			body.InsertHybridShape(hybridShapeCircle2PointsRad);
			CatiaCompat.NormalizeFeature(hybridShapeCircle2PointsRad, "Circle");
			part.InWorkObject = hybridShapeCircle2PointsRad;
			originElements = part.OriginElements;
			iObject = (HybridShapePlaneExplicit)originElements.PlaneYZ;
			ipIAPoint = part.CreateReferenceFromObject(iObject);
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapes hybridShapes13 = hybridShapes;
			iIndex = "Corner.1";
			hybridShapeCorner = (HybridShapeCorner)CatiaCompat.GetHybridShape(hybridShapes13, ref iIndex);
			Part part4 = part;
			iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMCorner.1;1);None:(Limits1:();Limits2:();+1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			ipIAPoint2 = part4.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeCorner);
			HybridShapes hybridShapes14 = hybridShapes;
			iIndex = "Symmetry.1";
			hybridShapeSymmetry = (HybridShapeSymmetry)CatiaCompat.GetHybridShape(hybridShapes14, ref iIndex);
			Part part5 = part;
			iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMSymmetry.1;(Brp:(GSMCorner.1;1)));None:(Limits1:();Limits2:();+1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			ipIAPoint3 = part5.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeSymmetry);
			Factory instance14 = hybridShapeFactory;
			array3 = new object[6] { ipIAPoint2, ipIAPoint3, ipIAPoint, false, 8.0, 1 };
			object[] arguments14 = array3;
			array2 = new bool[6] { true, true, true, false, false, false };
			object obj12 = NewLateBinding.LateGet(instance14, null, "AddNewCircle2PointsRad", arguments14, null, null, array2);
			if (array2[0])
			{
				ipIAPoint2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ipIAPoint3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			if (array2[2])
			{
				ipIAPoint = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
			}
			hybridShapeCircle2PointsRad = (HybridShapeCircle2PointsRad)obj12;
			CatiaCompat.SetLimitation(hybridShapeCircle2PointsRad, 2);
			body.InsertHybridShape(hybridShapeCircle2PointsRad);
			CatiaCompat.NormalizeFeature(hybridShapeCircle2PointsRad, "Circle");
			part.InWorkObject = hybridShapeCircle2PointsRad;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters29 = parameters;
			iIndex = "PartBody\\Circle.3\\Radius";
			length = (Length)CatiaCompat.GetParameter(parameters29, ref iIndex);
			Relations relations28 = relations;
			iFormulaBody = "Formula.28";
			iMagnitude = "";
			Length iOutputParameter17 = length;
			docType = "ra ";
			formula = CatiaCompat.CreateFormula(relations28, ref iFormulaBody, ref iMagnitude, iOutputParameter17, ref docType);
			Formula formula26 = formula;
			iFormulaBody = "Formula.28";
			formula26.Rename(ref iFormulaBody);
			relations3 = part.Relations;
			parameters3 = part.Parameters;
			Parameters parameters30 = parameters3;
			iIndex = "PartBody\\Circle.4\\Radius";
			length5 = (Length)CatiaCompat.GetParameter(parameters30, ref iIndex);
			Relations relations29 = relations3;
			iFormulaBody = "Formula.29";
			iMagnitude = "";
			Length iOutputParameter18 = length5;
			docType = "rf ";
			formula3 = CatiaCompat.CreateFormula(relations29, ref iFormulaBody, ref iMagnitude, iOutputParameter18, ref docType);
			Formula formula27 = formula3;
			iFormulaBody = "Formula.29";
			formula27.Rename(ref iFormulaBody);
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapes hybridShapes15 = hybridShapes;
			iIndex = "Symmetry.2";
			hybridShapeSymmetry = (HybridShapeSymmetry)CatiaCompat.GetHybridShape(hybridShapes15, ref iIndex);
			ipIAPoint = part.CreateReferenceFromObject(hybridShapeSymmetry);
			HybridShapes hybridShapes16 = hybridShapes;
			iIndex = "Circle.3";
			hybridShapeCircle2PointsRad = (HybridShapeCircle2PointsRad)CatiaCompat.GetHybridShape(hybridShapes16, ref iIndex);
			ipIAPoint2 = part.CreateReferenceFromObject(hybridShapeCircle2PointsRad);
			Factory instance15 = hybridShapeFactory;
			array3 = new object[2] { ipIAPoint, ipIAPoint2 };
			object[] arguments15 = array3;
			array2 = new bool[2] { true, true };
			object obj13 = NewLateBinding.LateGet(instance15, null, "AddNewJoin", arguments15, null, null, array2);
			if (array2[0])
			{
				ipIAPoint = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ipIAPoint2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeAssemble hybridShapeAssemble = (HybridShapeAssemble)obj13;
			HybridShapes hybridShapes17 = hybridShapes;
			iIndex = "Split.2";
			hybridShapeSplit = (HybridShapeSplit)CatiaCompat.GetHybridShape(hybridShapes17, ref iIndex);
			ipIAPoint3 = part.CreateReferenceFromObject(hybridShapeSplit);
			hybridShapeAssemble.AddElement(ipIAPoint3);
			HybridShapes hybridShapes18 = hybridShapes;
			iIndex = "Corner.1";
			hybridShapeCorner = (HybridShapeCorner)CatiaCompat.GetHybridShape(hybridShapes18, ref iIndex);
			ipIAPoint4 = part.CreateReferenceFromObject(hybridShapeCorner);
			hybridShapeAssemble.AddElement(ipIAPoint4);
			HybridShapes hybridShapes19 = hybridShapes;
			iIndex = "Circle.4";
			HybridShapeCircle2PointsRad iObject2 = (HybridShapeCircle2PointsRad)CatiaCompat.GetHybridShape(hybridShapes19, ref iIndex);
			ipIAPoint5 = part.CreateReferenceFromObject(iObject2);
			hybridShapeAssemble.AddElement(ipIAPoint5);
			HybridShapes hybridShapes20 = hybridShapes;
			iIndex = "Symmetry.1";
			HybridShapeSymmetry iObject3 = (HybridShapeSymmetry)CatiaCompat.GetHybridShape(hybridShapes20, ref iIndex);
			reference = part.CreateReferenceFromObject(iObject3);
			hybridShapeAssemble.AddElement(reference);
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
			ShapeFactory shapeFactory = (ShapeFactory)part.ShapeFactory;
			HybridShapes hybridShapes21 = hybridShapes;
			iIndex = "Join.1";
			hybridShapeAssemble = (HybridShapeAssemble)CatiaCompat.GetHybridShape(hybridShapes21, ref iIndex);
			Part part6 = part;
			iFormulaBody = "";
			ipIAPoint = part6.CreateReferenceFromName(ref iFormulaBody);
			Part part7 = part;
			iFormulaBody = "";
			ipIAPoint2 = part7.CreateReferenceFromName(ref iFormulaBody);
			CircPattern circPattern = shapeFactory.AddNewSurfacicCircPattern(hybridShapeAssemble, 1, 2, 20.0, 45.0, 1, 1, ipIAPoint, ipIAPoint2, true, 0.0, true, false);
			CatiaCompat.NormalizeFeature(circPattern, "CircPattern");
			circPattern.CircularPatternParameters = CatCircularPatternParameters.catInstancesandAngularSpacing;
			relations = part.Relations;
			AngularRepartition angularRepartition = circPattern.AngularRepartition;
			intParam = angularRepartition.InstancesCount;
			Relations relations30 = relations;
			iFormulaBody = "Formula.12";
			iMagnitude = "";
			IntParam iOutputParameter19 = intParam;
			docType = "Z";
			formula = CatiaCompat.CreateFormula(relations30, ref iFormulaBody, ref iMagnitude, iOutputParameter19, ref docType);
			Formula formula28 = formula;
			iFormulaBody = "Formula.12";
			formula28.Rename(ref iFormulaBody);
			relations3 = part.Relations;
			AngularRepartition angularRepartition2 = circPattern.AngularRepartition;
			dimension = angularRepartition2.AngularSpacing;
			Relations relations31 = relations3;
			iFormulaBody = "Formula.13";
			iMagnitude = "";
			Dimension iOutputParameter20 = dimension;
			docType = "360/Z";
			formula3 = CatiaCompat.CreateFormula(relations31, ref iFormulaBody, ref iMagnitude, iOutputParameter20, ref docType);
			Formula formula29 = formula3;
			iFormulaBody = "Formula.13";
			formula29.Rename(ref iFormulaBody);
			Formula formula30 = formula3;
			iFormulaBody = "360deg/Z";
			formula30.Modify(ref iFormulaBody);
			Formula formula31 = formula3;
			iFormulaBody = "Formula.13";
			formula31.Rename(ref iFormulaBody);
			HybridShapes hybridShapes22 = hybridShapes;
			iIndex = "Line.1";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes22, ref iIndex);
			ipIAPoint3 = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			circPattern.SetRotationAxis(ipIAPoint3);
			hybridShapeFactory = part.HybridShapeFactory;
			HybridShapes hybridShapes23 = hybridShapes;
			iIndex = "CircPattern.1";
			circPattern = (CircPattern)CatiaCompat.GetHybridShape(hybridShapes23, ref iIndex);
			ipIAPoint = part.CreateReferenceFromObject(circPattern);
			HybridShapes hybridShapes24 = hybridShapes;
			iIndex = "Join.1";
			hybridShapeAssemble = (HybridShapeAssemble)CatiaCompat.GetHybridShape(hybridShapes24, ref iIndex);
			ipIAPoint2 = part.CreateReferenceFromObject(hybridShapeAssemble);
			Factory instance16 = hybridShapeFactory;
			array3 = new object[2] { ipIAPoint, ipIAPoint2 };
			object[] arguments16 = array3;
			array2 = new bool[2] { true, true };
			object obj14 = NewLateBinding.LateGet(instance16, null, "AddNewJoin", arguments16, null, null, array2);
			if (array2[0])
			{
				ipIAPoint = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ipIAPoint2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeAssemble hybridShapeAssemble2 = (HybridShapeAssemble)obj14;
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
			HybridShapes hybridShapes25 = hybridShapes;
			iIndex = "Point.1";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes25, ref iIndex);
			ipIAPoint = part.CreateReferenceFromObject(hybridShapePointCoord);
			originElements = part.OriginElements;
			iObject = (HybridShapePlaneExplicit)originElements.PlaneYZ;
			ipIAPoint2 = part.CreateReferenceFromObject(iObject);
			Factory instance17 = hybridShapeFactory;
			array3 = new object[4] { ipIAPoint, ipIAPoint2, false, 5.0 };
			object[] arguments17 = array3;
			array2 = new bool[4] { true, true, false, false };
			object obj15 = NewLateBinding.LateGet(instance17, null, "AddNewCircleCtrRad", arguments17, null, null, array2);
			if (array2[0])
			{
				ipIAPoint = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ipIAPoint2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeCircleCtrRad = (HybridShapeCircleCtrRad)obj15;
			CatiaCompat.SetLimitation(hybridShapeCircleCtrRad, 1);
			bodies = part.Bodies;
			Bodies bodies3 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies3, ref iIndex);
			body.InsertHybridShape(hybridShapeCircleCtrRad);
			CatiaCompat.NormalizeFeature(hybridShapeCircleCtrRad, "Circle");
			part.InWorkObject = hybridShapeCircleCtrRad;
			Parameters parameters31 = parameters;
			iIndex = "PartBody\\Circle.5\\Radius";
			length = (Length)CatiaCompat.GetParameter(parameters31, ref iIndex);
			Relations relations32 = relations;
			iFormulaBody = "Formula.33";
			iMagnitude = "";
			Length iOutputParameter21 = length;
			docType = "ra +`outer thick from ra`";
			formula = CatiaCompat.CreateFormula(relations32, ref iFormulaBody, ref iMagnitude, iOutputParameter21, ref docType);
			Formula formula32 = formula;
			iFormulaBody = "Formula.33";
			formula32.Rename(ref iFormulaBody);
			hybridShapeFactory = part.HybridShapeFactory;
			bodies = part.Bodies;
			Bodies bodies4 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies4, ref iIndex);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes26 = hybridShapes;
			iIndex = "Join.2";
			hybridShapeAssemble = (HybridShapeAssemble)CatiaCompat.GetHybridShape(hybridShapes26, ref iIndex);
			ipIAPoint = part.CreateReferenceFromObject(hybridShapeAssemble);
			HybridShapes hybridShapes27 = hybridShapes;
			iIndex = "Circle.5";
			hybridShapeCircleCtrRad = (HybridShapeCircleCtrRad)CatiaCompat.GetHybridShape(hybridShapes27, ref iIndex);
			ipIAPoint2 = part.CreateReferenceFromObject(hybridShapeCircleCtrRad);
			Factory instance18 = hybridShapeFactory;
			array3 = new object[2] { ipIAPoint, ipIAPoint2 };
			object[] arguments18 = array3;
			array2 = new bool[2] { true, true };
			object obj16 = NewLateBinding.LateGet(instance18, null, "AddNewJoin", arguments18, null, null, array2);
			if (array2[0])
			{
				ipIAPoint = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ipIAPoint2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeAssemble2 = (HybridShapeAssemble)obj16;
			hybridShapeAssemble2.SetConnex(false);
			hybridShapeAssemble2.SetManifold(true);
			hybridShapeAssemble2.SetSimplify(false);
			hybridShapeAssemble2.SetSuppressMode(false);
			hybridShapeAssemble2.SetDeviation(0.001);
			hybridShapeAssemble2.SetAngularToleranceMode(false);
			hybridShapeAssemble2.SetAngularTolerance(0.5);
			hybridShapeAssemble2.SetFederationPropagation(0);
			body.InsertHybridShape(hybridShapeAssemble2);
			CatiaCompat.NormalizeFeature(hybridShapeAssemble2, "Join");
			part.InWorkObject = hybridShapeAssemble2;
			shapeFactory = (ShapeFactory)part.ShapeFactory;
			Part part8 = part;
			iFormulaBody = "";
			ipIAPoint3 = part8.CreateReferenceFromName(ref iFormulaBody);
			Pad pad = shapeFactory.AddNewPadFromRef(ipIAPoint3, 20.0);
			CatiaCompat.NormalizeFeature(pad, "Pad");
			ipIAPoint4 = part.CreateReferenceFromObject(hybridShapeAssemble2);
			pad.SetProfileElement(ipIAPoint4);
			ipIAPoint5 = part.CreateReferenceFromObject(hybridShapeAssemble2);
			pad.SetProfileElement(ipIAPoint5);
			part.Update();
			relations3 = part.Relations;
			Limit firstLimit = pad.FirstLimit;
			length5 = firstLimit.Dimension;
			Relations relations33 = relations3;
			iFormulaBody = "Formula.34";
			iMagnitude = "";
			Length iOutputParameter22 = length5;
			docType = "thick ";
			formula3 = CatiaCompat.CreateFormula(relations33, ref iFormulaBody, ref iMagnitude, iOutputParameter22, ref docType);
			Formula formula33 = formula3;
			iFormulaBody = "Formula.34";
			formula33.Rename(ref iFormulaBody);
			part.Update();
			Parameters parameters32 = parameters;
			iIndex = "m";
			length = (Length)CatiaCompat.GetParameter(parameters32, ref iIndex);
			length.Value = MeowFoundations.ParseDouble(MyProject.Forms.SPF1.TextBoxInternalm.Text);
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
