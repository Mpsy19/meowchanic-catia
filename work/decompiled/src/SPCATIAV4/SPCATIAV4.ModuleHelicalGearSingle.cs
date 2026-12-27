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
	internal sealed class ModuleHelicalGearSingle
	{
		public static void HelicalGearSingle()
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
			string docType = "Part";
			Document document = CatiaCompat.AddDocument(documents2, ref docType);
			Part part = (Part)NewLateBinding.LateGet(document, null, "Part", new object[0], null, null, null);
			documents = application.Documents;
			docType = "Part1";
			Product product = (Product)document.GetItem(ref docType);
			if (Operators.CompareString(MyProject.Forms.SPF1.ComboBoxHelicalDirection.Text, "Right Hand", false) == 0)
			{
				docType = "Helical Gear-" + MyProject.Forms.SPF1.TextBoxHelicalModule.Text + "-" + MyProject.Forms.SPF1.TextBoxHelicalZ.Text + "-" + MyProject.Forms.SPF1.psiHelicalTextBox.Text + "-Right Hand";
				product.set_PartNumber(ref docType);
			}
			if (Operators.CompareString(MyProject.Forms.SPF1.ComboBoxHelicalDirection.Text, "Left Hand", false) == 0)
			{
				docType = "Helical Gear-" + MyProject.Forms.SPF1.TextBoxHelicalModule.Text + "-" + MyProject.Forms.SPF1.TextBoxHelicalZ.Text + "-" + MyProject.Forms.SPF1.psiHelicalTextBox.Text + "-Left Hand";
				product.set_PartNumber(ref docType);
			}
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
			dimension.Value = MeowFoundations.ParseDouble(MyProject.Forms.SPF1.TextBoxHelicalPressureAngle.Text);
			Parameters parameters5 = part.Parameters;
			iMagnitude = "";
			IntParam intParam = parameters5.CreateInteger(ref iMagnitude, 0);
			IntParam intParam2 = intParam;
			iMagnitude = "Z";
			intParam2.Rename(ref iMagnitude);
			intParam.Value = MeowFoundations.ParseInt(MyProject.Forms.SPF1.TextBoxHelicalZ.Text);
			Parameters parameters6 = part.Parameters;
			Parameters parameters7 = parameters6;
			iMagnitude = "";
			docType = "ANGLE";
			dimension = parameters7.CreateDimension(ref iMagnitude, ref docType, 0.0);
			Dimension dimension3 = dimension;
			iMagnitude = "psi";
			dimension3.Rename(ref iMagnitude);
			if (Operators.CompareString(MyProject.Forms.SPF1.ComboBoxHelicalDirection.Text, "Right Hand", false) == 0)
			{
				dimension.Value = MeowFoundations.ParseDouble(MyProject.Forms.SPF1.psiHelicalTextBox.Text);
			}
			if (Operators.CompareString(MyProject.Forms.SPF1.ComboBoxHelicalDirection.Text, "Left Hand", false) == 0)
			{
				dimension.Value = Convert.ToDouble(decimal.Multiply(MeowFoundations.ParseDecimal(MyProject.Forms.SPF1.psiHelicalTextBox.Text), -1m));
			}
			Parameters parameters8 = part.Parameters;
			iMagnitude = "";
			docType = "LENGTH";
			Length length3 = (Length)parameters8.CreateDimension(ref iMagnitude, ref docType, MeowFoundations.ParseDouble(MyProject.Forms.SPF1.TextBoxHelicalTick.Text));
			iMagnitude = "thick";
			length3.Rename(ref iMagnitude);
			parameters6 = part.Parameters;
			Parameters parameters9 = parameters6;
			iMagnitude = "";
			docType = "LENGTH";
			Length length4 = (Length)parameters9.CreateDimension(ref iMagnitude, ref docType, 0.0);
			Length length5 = length4;
			iMagnitude = "rp";
			length5.Rename(ref iMagnitude);
			Relations relations = part.Relations;
			Relations relations2 = relations;
			iMagnitude = "Formula.1";
			docType = "";
			Length iOutputParameter = length4;
			string iFormulaBody = "m *Z /2";
			Formula formula = CatiaCompat.CreateFormula(relations2, ref iMagnitude, ref docType, iOutputParameter, ref iFormulaBody);
			Formula formula2 = formula;
			iFormulaBody = "Formula.1";
			formula2.Rename(ref iFormulaBody);
			Parameters parameters10 = part.Parameters;
			iFormulaBody = "";
			iMagnitude = "LENGTH";
			Length length6 = (Length)parameters10.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			iFormulaBody = "ra";
			length6.Rename(ref iFormulaBody);
			Relations relations3 = part.Relations;
			Relations relations4 = relations3;
			iFormulaBody = "Formula.2";
			iMagnitude = "";
			docType = "rp +m ";
			Formula formula3 = CatiaCompat.CreateFormula(relations4, ref iFormulaBody, ref iMagnitude, length6, ref docType);
			Formula formula4 = formula3;
			iFormulaBody = "Formula.2";
			formula4.Rename(ref iFormulaBody);
			Parameters parameters11 = part.Parameters;
			iFormulaBody = "";
			iMagnitude = "LENGTH";
			Length length7 = (Length)parameters11.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			iFormulaBody = "rb";
			length7.Rename(ref iFormulaBody);
			Relations relations5 = part.Relations;
			iFormulaBody = "Formula.3";
			iMagnitude = "";
			docType = "rp *cos(a )";
			Formula formula5 = CatiaCompat.CreateFormula(relations5, ref iFormulaBody, ref iMagnitude, length7, ref docType);
			iFormulaBody = "Formula.3";
			formula5.Rename(ref iFormulaBody);
			Parameters parameters12 = part.Parameters;
			iFormulaBody = "";
			iMagnitude = "LENGTH";
			Length length8 = (Length)parameters12.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			iFormulaBody = "rf";
			length8.Rename(ref iFormulaBody);
			Relations relations6 = part.Relations;
			iFormulaBody = "Formula.4";
			iMagnitude = "";
			docType = "rp -1.25*m ";
			Formula formula6 = CatiaCompat.CreateFormula(relations6, ref iFormulaBody, ref iMagnitude, length8, ref docType);
			iFormulaBody = "Formula.4";
			formula6.Rename(ref iFormulaBody);
			Parameters parameters13 = part.Parameters;
			iFormulaBody = "";
			iMagnitude = "LENGTH";
			Length length9 = (Length)parameters13.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			iFormulaBody = "rc";
			length9.Rename(ref iFormulaBody);
			Relations relations7 = part.Relations;
			iFormulaBody = "Formula.5";
			iMagnitude = "";
			docType = "m *0.38";
			Formula formula7 = CatiaCompat.CreateFormula(relations7, ref iFormulaBody, ref iMagnitude, length9, ref docType);
			iFormulaBody = "Formula.5";
			formula7.Rename(ref iFormulaBody);
			Parameters parameters14 = part.Parameters;
			iFormulaBody = "";
			RealParam realParam = parameters14.CreateReal(ref iFormulaBody, 0.0);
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
			Parameters parameters15 = parameters;
			iFormulaBody = "";
			iMagnitude = "ANGLE";
			Dimension dimension4 = parameters15.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			iFormulaBody = "phi";
			dimension4.Rename(ref iFormulaBody);
			relations = part.Relations;
			Relations relations11 = relations;
			iFormulaBody = "Formula.10";
			iMagnitude = "";
			docType = "atan((Relations\\Yd .Evaluate(c))/(Relations\\zd.Evaluate(c)))+90deg/Z";
			formula = CatiaCompat.CreateFormula(relations11, ref iFormulaBody, ref iMagnitude, dimension4, ref docType);
			Formula formula9 = formula;
			iFormulaBody = "Formula.10";
			formula9.Rename(ref iFormulaBody);
			parameters = part.Parameters;
			Parameters parameters16 = parameters;
			iFormulaBody = "";
			iMagnitude = "ANGLE";
			Dimension dimension5 = parameters16.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			iFormulaBody = "plane1angle";
			dimension5.Rename(ref iFormulaBody);
			relations = part.Relations;
			Relations relations12 = relations;
			iFormulaBody = "Formula.10";
			iMagnitude = "";
			docType = "180deg/Z";
			formula = CatiaCompat.CreateFormula(relations12, ref iFormulaBody, ref iMagnitude, dimension5, ref docType);
			Formula formula10 = formula;
			iFormulaBody = "Formula.10";
			formula10.Rename(ref iFormulaBody);
			parameters = part.Parameters;
			Parameters parameters17 = parameters;
			iFormulaBody = "";
			iMagnitude = "LENGTH";
			length = (Length)parameters17.CreateDimension(ref iFormulaBody, ref iMagnitude, 0.0);
			Length length10 = length;
			iFormulaBody = "bore diameter";
			length10.Rename(ref iFormulaBody);
			length.Value = MeowFoundations.ParseDouble(MyProject.Forms.SPF1.TextBoxHelicalBoreDia.Text);
			Length length11 = length;
			iFormulaBody = "Bore Diameter";
			length11.Rename(ref iFormulaBody);
			part = (Part)NewLateBinding.LateGet(document, null, "Part", new object[0], null, null, null);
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
			Parameters parameters18 = parameters;
			iIndex = "PartBody\\Point.2\\Y";
			length = (Length)CatiaCompat.GetParameter(parameters18, ref iIndex);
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
			Parameters parameters19 = parameters3;
			iIndex = "PartBody\\Point.2\\Z";
			length4 = (Length)CatiaCompat.GetParameter(parameters19, ref iIndex);
			Relations relations14 = relations3;
			iFormulaBody = "Formula.11";
			iMagnitude = "";
			Length iOutputParameter3 = length4;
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
			Parameters parameters20 = parameters;
			iIndex = "PartBody\\Point.3\\Y";
			length = (Length)CatiaCompat.GetParameter(parameters20, ref iIndex);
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
			Parameters parameters21 = parameters3;
			iIndex = "PartBody\\Point.3\\Z";
			length4 = (Length)CatiaCompat.GetParameter(parameters21, ref iIndex);
			Relations relations16 = relations3;
			iFormulaBody = "Formula.11";
			iMagnitude = "";
			Length iOutputParameter5 = length4;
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
			Parameters parameters22 = parameters;
			iIndex = "PartBody\\Point.4\\Y";
			length = (Length)CatiaCompat.GetParameter(parameters22, ref iIndex);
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
			Parameters parameters23 = parameters3;
			iIndex = "PartBody\\Point.4\\Z";
			length4 = (Length)CatiaCompat.GetParameter(parameters23, ref iIndex);
			Relations relations18 = relations3;
			iFormulaBody = "Formula.11";
			iMagnitude = "";
			Length iOutputParameter7 = length4;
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
			Parameters parameters24 = parameters;
			iIndex = "PartBody\\Point.5\\Y";
			length = (Length)CatiaCompat.GetParameter(parameters24, ref iIndex);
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
			Parameters parameters25 = parameters3;
			iIndex = "PartBody\\Point.5\\Z";
			length4 = (Length)CatiaCompat.GetParameter(parameters25, ref iIndex);
			Relations relations20 = relations3;
			iFormulaBody = "Formula.11";
			iMagnitude = "";
			Length iOutputParameter9 = length4;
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
			Parameters parameters26 = parameters;
			iIndex = "PartBody\\Point.6\\Y";
			length = (Length)CatiaCompat.GetParameter(parameters26, ref iIndex);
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
			Parameters parameters27 = parameters3;
			iIndex = "PartBody\\Point.6\\Z";
			length4 = (Length)CatiaCompat.GetParameter(parameters27, ref iIndex);
			Relations relations22 = relations3;
			iFormulaBody = "Formula.11";
			iMagnitude = "";
			Length iOutputParameter11 = length4;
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
			Parameters parameters28 = parameters;
			iIndex = "PartBody\\Circle.1\\Radius";
			length = (Length)CatiaCompat.GetParameter(parameters28, ref iIndex);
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
			Parameters parameters29 = parameters;
			iIndex = "PartBody\\Circle.2\\Radius";
			length = (Length)CatiaCompat.GetParameter(parameters29, ref iIndex);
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
			hybridShapeCorner.TrimMode = 2;
			Factory instance6 = hybridShapeFactory;
			array3 = new object[2] { ipIAPoint, 0 };
			object[] arguments6 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance6, null, "GSMVisibility", arguments6, null, null, array2, true);
			if (array2[0])
			{
				ipIAPoint = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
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
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes6 = hybridShapes;
			iIndex = "Corner.1";
			hybridShapeCorner = (HybridShapeCorner)CatiaCompat.GetHybridShape(hybridShapes6, ref iIndex);
			ipIAPoint = part.CreateReferenceFromObject(hybridShapeCorner);
			originElements = part.OriginElements;
			iObject = (HybridShapePlaneExplicit)originElements.PlaneZX;
			ipIAPoint2 = part.CreateReferenceFromObject(iObject);
			Factory instance7 = hybridShapeFactory;
			array3 = new object[2] { ipIAPoint, ipIAPoint2 };
			object[] arguments7 = array3;
			array2 = new bool[2] { true, true };
			object obj6 = NewLateBinding.LateGet(instance7, null, "AddNewSymmetry", arguments7, null, null, array2);
			if (array2[0])
			{
				ipIAPoint = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				ipIAPoint2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeSymmetry hybridShapeSymmetry = (HybridShapeSymmetry)obj6;
			hybridShapeSymmetry.VolumeResult = false;
			body.InsertHybridShape(hybridShapeSymmetry);
			CatiaCompat.NormalizeFeature(hybridShapeSymmetry, "Symmetry");
			part.InWorkObject = hybridShapeSymmetry;
			ipIAPoint3 = part.CreateReferenceFromObject(hybridShapeCorner);
			HybridShapes hybridShapes7 = hybridShapes;
			iIndex = "Circle.2";
			hybridShapeCircleCtrRad = (HybridShapeCircleCtrRad)CatiaCompat.GetHybridShape(hybridShapes7, ref iIndex);
			ipIAPoint4 = part.CreateReferenceFromObject(hybridShapeCircleCtrRad);
			Factory instance8 = hybridShapeFactory;
			array3 = new object[4] { ipIAPoint3, 1, ipIAPoint4, 1 };
			object[] arguments8 = array3;
			array2 = new bool[4] { true, false, true, false };
			object obj7 = NewLateBinding.LateGet(instance8, null, "AddNewHybridTrim", arguments8, null, null, array2);
			if (array2[0])
			{
				ipIAPoint3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[2])
			{
				ipIAPoint4 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
			}
			HybridShapeTrim hybridShapeTrim = (HybridShapeTrim)obj7;
			hybridShapeTrim.Mode = 1;
			Factory instance9 = hybridShapeFactory;
			array3 = new object[2] { ipIAPoint3, 0 };
			object[] arguments9 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance9, null, "GSMVisibility", arguments9, null, null, array2, true);
			if (array2[0])
			{
				ipIAPoint3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			Factory instance10 = hybridShapeFactory;
			array3 = new object[2] { ipIAPoint4, 0 };
			object[] arguments10 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance10, null, "GSMVisibility", arguments10, null, null, array2, true);
			if (array2[0])
			{
				ipIAPoint4 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			ipIAPoint5 = part.CreateReferenceFromObject(hybridShapeSymmetry);
			hybridShapeTrim.SetElem(0, ipIAPoint5);
			Factory instance11 = hybridShapeFactory;
			array3 = new object[2] { ipIAPoint5, 0 };
			object[] arguments11 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance11, null, "GSMVisibility", arguments11, null, null, array2, true);
			if (array2[0])
			{
				ipIAPoint5 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			hybridShapeTrim.SetPreviousOrientation(2, 1);
			hybridShapeTrim.SetNextOrientation(2, 1);
			HybridShapes hybridShapes8 = hybridShapes;
			iIndex = "Circle.1";
			hybridShapeCircleCtrRad2 = (HybridShapeCircleCtrRad)CatiaCompat.GetHybridShape(hybridShapes8, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeCircleCtrRad2);
			hybridShapeTrim.SetElem(0, reference);
			Factory instance12 = hybridShapeFactory;
			array3 = new object[2] { reference, 0 };
			object[] arguments12 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance12, null, "GSMVisibility", arguments12, null, null, array2, true);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			hybridShapeTrim.SetPreviousOrientation(3, -1);
			hybridShapeTrim.SetNextOrientation(3, -1);
			body.InsertHybridShape(hybridShapeTrim);
			CatiaCompat.NormalizeFeature(hybridShapeTrim, "Trim");
			part.InWorkObject = hybridShapeTrim;
			Factory instance13 = hybridShapeFactory;
			array3 = new object[2] { hybridShapeTrim, 1 };
			object[] arguments13 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance13, null, "GSMVisibility", arguments13, null, null, array2, true);
			if (array2[0])
			{
				hybridShapeTrim = (HybridShapeTrim)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(HybridShapeTrim));
			}
			HybridShapes hybridShapes9 = hybridShapes;
			iIndex = "Line.1";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes9, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			Factory instance14 = hybridShapeFactory;
			array3 = new object[1] { reference2 };
			object[] arguments14 = array3;
			array2 = new bool[1] { true };
			object obj8 = NewLateBinding.LateGet(instance14, null, "AddNewDirection", arguments14, null, null, array2);
			if (array2[0])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			HybridShapeDirection direction = (HybridShapeDirection)obj8;
			HybridShapeTranslate hybridShapeTranslate = (HybridShapeTranslate)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewEmptyTranslate", new object[0], null, null, null);
			Reference elemToTranslate = part.CreateReferenceFromObject(hybridShapeTrim);
			hybridShapeTranslate.ElemToTranslate = elemToTranslate;
			hybridShapeTranslate.VectorType = 0;
			hybridShapeTranslate.Direction = direction;
			hybridShapeTranslate.DistanceValue = 10.0;
			hybridShapeTranslate.VolumeResult = false;
			body.InsertHybridShape(hybridShapeTranslate);
			CatiaCompat.NormalizeFeature(hybridShapeTranslate, "Translate");
			part.InWorkObject = hybridShapeTranslate;
			part.Update();
			relations = part.Relations;
			length = hybridShapeTranslate.Distance;
			Relations relations27 = relations;
			iFormulaBody = "Formula.30";
			iMagnitude = "";
			Length iOutputParameter16 = length;
			docType = "thick ";
			formula = CatiaCompat.CreateFormula(relations27, ref iFormulaBody, ref iMagnitude, iOutputParameter16, ref docType);
			Formula formula25 = formula;
			iFormulaBody = "Formula.30";
			formula25.Rename(ref iFormulaBody);
			hybridShapeFactory = part.HybridShapeFactory;
			hybridShapeRotate = (HybridShapeRotate)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewEmptyRotate", new object[0], null, null, null);
			HybridBodies hybridBodies = part.HybridBodies;
			HybridShapes hybridShapes10 = hybridShapes;
			iIndex = "Translate.1";
			hybridShapeTranslate = (HybridShapeTranslate)CatiaCompat.GetHybridShape(hybridShapes10, ref iIndex);
			ipIAPoint = part.CreateReferenceFromObject(hybridShapeTranslate);
			hybridShapeRotate.ElemToRotate = ipIAPoint;
			hybridShapeRotate.VolumeResult = false;
			hybridShapeRotate.RotationType = 0;
			HybridShapes hybridShapes11 = hybridShapes;
			iIndex = "Line.1";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes11, ref iIndex);
			ipIAPoint2 = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			hybridShapeRotate.Axis = ipIAPoint2;
			hybridShapeRotate.AngleValue = 5.0;
			body.InsertHybridShape(hybridShapeRotate);
			CatiaCompat.NormalizeFeature(hybridShapeRotate, "Rotate");
			part.InWorkObject = hybridShapeRotate;
			relations = part.Relations;
			dimension = hybridShapeRotate.Angle;
			Relations relations28 = relations;
			iFormulaBody = "Formula.32";
			iMagnitude = "";
			Dimension iOutputParameter17 = dimension;
			docType = "180deg / PI * tan( psi ) * thick  / rp";
			formula = CatiaCompat.CreateFormula(relations28, ref iFormulaBody, ref iMagnitude, iOutputParameter17, ref docType);
			Formula formula26 = formula;
			iFormulaBody = "Formula.32";
			formula26.Rename(ref iFormulaBody);
			reference3 = part.CreateReferenceFromObject(hybridShapePointCoord);
			originElements = part.OriginElements;
			iObject = (HybridShapePlaneExplicit)originElements.PlaneYZ;
			reference4 = part.CreateReferenceFromObject(iObject);
			Factory instance15 = hybridShapeFactory;
			array3 = new object[6] { reference3, reference4, false, 10.5, 0.0, 360.0 };
			object[] arguments15 = array3;
			array2 = new bool[6] { true, true, false, false, false, false };
			object obj9 = NewLateBinding.LateGet(instance15, null, "AddNewCircleCtrRadWithAngles", arguments15, null, null, array2);
			if (array2[0])
			{
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference4 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeCircleCtrRad = (HybridShapeCircleCtrRad)obj9;
			CatiaCompat.SetLimitation(hybridShapeCircleCtrRad, 0);
			body.InsertHybridShape(hybridShapeCircleCtrRad);
			CatiaCompat.NormalizeFeature(hybridShapeCircleCtrRad, "Circle");
			part.InWorkObject = hybridShapeCircleCtrRad;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters30 = parameters;
			iIndex = "PartBody\\Circle.3\\Radius";
			length = (Length)CatiaCompat.GetParameter(parameters30, ref iIndex);
			Relations relations29 = relations;
			iFormulaBody = "Formula.21";
			iMagnitude = "";
			Length iOutputParameter18 = length;
			docType = "rf ";
			formula = CatiaCompat.CreateFormula(relations29, ref iFormulaBody, ref iMagnitude, iOutputParameter18, ref docType);
			Formula formula27 = formula;
			iFormulaBody = "Formula.21";
			formula27.Rename(ref iFormulaBody);
			reference3 = part.CreateReferenceFromObject(hybridShapePointCoord);
			originElements = part.OriginElements;
			iObject = (HybridShapePlaneExplicit)originElements.PlaneYZ;
			reference4 = part.CreateReferenceFromObject(iObject);
			Factory instance16 = hybridShapeFactory;
			array3 = new object[6] { reference3, reference4, false, 10.5, 0.0, 360.0 };
			object[] arguments16 = array3;
			array2 = new bool[6] { true, true, false, false, false, false };
			object obj10 = NewLateBinding.LateGet(instance16, null, "AddNewCircleCtrRadWithAngles", arguments16, null, null, array2);
			if (array2[0])
			{
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference4 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeCircleCtrRad = (HybridShapeCircleCtrRad)obj10;
			CatiaCompat.SetLimitation(hybridShapeCircleCtrRad, 0);
			body.InsertHybridShape(hybridShapeCircleCtrRad);
			CatiaCompat.NormalizeFeature(hybridShapeCircleCtrRad, "Circle");
			part.InWorkObject = hybridShapeCircleCtrRad;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters31 = parameters;
			iIndex = "PartBody\\Circle.4\\Radius";
			length = (Length)CatiaCompat.GetParameter(parameters31, ref iIndex);
			Relations relations30 = relations;
			iFormulaBody = "Formula.21";
			iMagnitude = "";
			Length iOutputParameter19 = length;
			docType = "`Bore Diameter`/2  ";
			formula = CatiaCompat.CreateFormula(relations30, ref iFormulaBody, ref iMagnitude, iOutputParameter19, ref docType);
			Formula formula28 = formula;
			iFormulaBody = "Formula.21";
			formula28.Rename(ref iFormulaBody);
			Factory shapeFactory = part.ShapeFactory;
			AnyObject instance17 = (AnyObject)NewLateBinding.LateGet(shapeFactory, null, "AddNewLoft", new object[0], null, null, null);
			HybridShape hybridShape = (HybridShape)NewLateBinding.LateGet(instance17, null, "HybridShape", new object[0], null, null, null);
			NewLateBinding.LateSet(hybridShape, null, "SectionCoupling", new object[1] { 3 }, null, null);
			NewLateBinding.LateSet(hybridShape, null, "Relimitation", new object[1] { 1 }, null, null);
			NewLateBinding.LateSet(hybridShape, null, "CanonicalDetection", new object[1] { 2 }, null, null);
			bodies = part.Bodies;
			Bodies bodies3 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies3, ref iIndex);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes12 = hybridShapes;
			iIndex = "Trim.1";
			hybridShapeTrim = (HybridShapeTrim)CatiaCompat.GetHybridShape(hybridShapes12, ref iIndex);
			ipIAPoint = part.CreateReferenceFromObject(hybridShapeTrim);
			Part part2 = part;
			iFormulaBody = "WireFVertex:(Vertex:(Neighbours:(Face:(Brp:(GSMCircle.1);None:();Cf11:());Face:(Brp:(GSMCorner.1;(Brp:(GSMCircle.1);Brp:(GSMRotate.1;(Brp:(GSMCurve.1)));Brp:(yz-plane)));None:();Cf11:()));Cf11:());WithPermanentBody;WithoutBuildError;WithInitialFeatureSupport;MFBRepVersion_CXR15)";
			ipIAPoint2 = part2.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeTrim);
			array3 = new object[3] { ipIAPoint, 1, ipIAPoint2 };
			object[] arguments17 = array3;
			array2 = new bool[3] { true, false, true };
			NewLateBinding.LateCall(hybridShape, null, "AddSectionToLoft", arguments17, null, null, array2, true);
			if (array2[0])
			{
				ipIAPoint = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[2])
			{
				ipIAPoint2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
			}
			HybridShapes hybridShapes13 = hybridShapes;
			iIndex = "Rotate.2";
			hybridShapeRotate = (HybridShapeRotate)CatiaCompat.GetHybridShape(hybridShapes13, ref iIndex);
			ipIAPoint3 = part.CreateReferenceFromObject(hybridShapeRotate);
			Part part3 = part;
			iFormulaBody = "WireFVertex:(Vertex:(Neighbours:(Face:(Brp:(GSMRotate.2;(Brp:(GSMTranslate.1;(Brp:(GSMCircle.1)))));None:();Cf11:());Face:(Brp:(GSMRotate.2;(Brp:(GSMTranslate.1;(Brp:(GSMCorner.1;(Brp:(GSMCircle.1);Brp:(GSMRotate.1;(Brp:(GSMCurve.1)));Brp:(yz-plane)))))));None:();Cf11:()));Cf11:());WithPermanentBody;WithoutBuildError;WithInitialFeatureSupport;MFBRepVersion_CXR15)";
			ipIAPoint4 = part3.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeRotate);
			array3 = new object[3] { ipIAPoint3, 1, ipIAPoint4 };
			object[] arguments18 = array3;
			array2 = new bool[3] { true, false, true };
			NewLateBinding.LateCall(hybridShape, null, "AddSectionToLoft", arguments18, null, null, array2, true);
			if (array2[0])
			{
				ipIAPoint3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[2])
			{
				ipIAPoint4 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
			}
			part.InWorkObject = hybridShape;
			part.Update();
			Part part4 = part;
			iFormulaBody = "";
			ipIAPoint5 = part4.CreateReferenceFromName(ref iFormulaBody);
			Part part5 = part;
			iFormulaBody = "";
			reference = part5.CreateReferenceFromName(ref iFormulaBody);
			bodies = part.Bodies;
			Bodies bodies4 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies4, ref iIndex);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes14 = hybridShapes;
			iIndex = "Line.1";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes14, ref iIndex);
			ipIAPoint3 = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			HybridShapes hybridShapes15 = hybridShapes;
			iIndex = "Multi-sections Solid.1";
			HybridShape hybridShape2 = CatiaCompat.GetHybridShape(hybridShapes15, ref iIndex);
			Factory instance18 = shapeFactory;
			array3 = new object[12]
			{
				hybridShape2, 1, 2, 20.0, 45.0, 1, 1, ipIAPoint5, ipIAPoint3, true,
				0.0, true
			};
			object[] arguments19 = array3;
			array2 = new bool[12]
			{
				true, false, false, false, false, false, false, true, true, false,
				false, false
			};
			object obj11 = NewLateBinding.LateGet(instance18, null, "AddNewCircPattern", arguments19, null, null, array2);
			if (array2[0])
			{
				hybridShape2 = (HybridShape)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(HybridShape));
			}
			if (array2[7])
			{
				ipIAPoint5 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[7]), typeof(Reference));
			}
			if (array2[8])
			{
				ipIAPoint3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[8]), typeof(Reference));
			}
			CircPattern circPattern = (CircPattern)obj11;
			CatiaCompat.NormalizeFeature(circPattern, "CircPattern");
			circPattern.CircularPatternParameters = CatCircularPatternParameters.catInstancesandAngularSpacing;
			relations = part.Relations;
			AngularRepartition angularRepartition = circPattern.AngularRepartition;
			intParam = angularRepartition.InstancesCount;
			Relations relations31 = relations;
			iFormulaBody = "Formula.34";
			iMagnitude = "";
			IntParam iOutputParameter20 = intParam;
			docType = "Z ";
			formula = CatiaCompat.CreateFormula(relations31, ref iFormulaBody, ref iMagnitude, iOutputParameter20, ref docType);
			Formula formula29 = formula;
			iFormulaBody = "Formula.34";
			formula29.Rename(ref iFormulaBody);
			relations3 = part.Relations;
			AngularRepartition angularRepartition2 = circPattern.AngularRepartition;
			dimension = angularRepartition2.AngularSpacing;
			Relations relations32 = relations3;
			iFormulaBody = "Formula.35";
			iMagnitude = "";
			Dimension iOutputParameter21 = dimension;
			docType = "360deg/Z ";
			formula3 = CatiaCompat.CreateFormula(relations32, ref iFormulaBody, ref iMagnitude, iOutputParameter21, ref docType);
			Formula formula30 = formula3;
			iFormulaBody = "Formula.35";
			formula30.Rename(ref iFormulaBody);
			part = (Part)NewLateBinding.LateGet(document, null, "Part", new object[0], null, null, null);
			shapeFactory = part.ShapeFactory;
			Part part6 = part;
			iFormulaBody = "";
			ipIAPoint = part6.CreateReferenceFromName(ref iFormulaBody);
			Factory instance19 = shapeFactory;
			array3 = new object[2] { ipIAPoint, 20.0 };
			object[] arguments20 = array3;
			array2 = new bool[2] { true, false };
			object obj12 = NewLateBinding.LateGet(instance19, null, "AddNewPadFromRef", arguments20, null, null, array2);
			if (array2[0])
			{
				ipIAPoint = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			Pad pad = (Pad)obj12;
			CatiaCompat.NormalizeFeature(pad, "Pad");
			HybridShapes hybridShapes16 = hybridShapes;
			iIndex = "Circle.3";
			hybridShapeCircleCtrRad = (HybridShapeCircleCtrRad)CatiaCompat.GetHybridShape(hybridShapes16, ref iIndex);
			ipIAPoint2 = part.CreateReferenceFromObject(hybridShapeCircleCtrRad);
			pad.SetProfileElement(ipIAPoint2);
			ipIAPoint3 = part.CreateReferenceFromObject(hybridShapeCircleCtrRad);
			pad.SetProfileElement(ipIAPoint3);
			pad.DirectionOrientation = CatPrismOrientation.catInverseOrientation;
			relations = part.Relations;
			Limit firstLimit = pad.FirstLimit;
			length = firstLimit.Dimension;
			Relations relations33 = relations;
			iFormulaBody = "Formula.37";
			iMagnitude = "";
			Length iOutputParameter22 = length;
			docType = "thick ";
			formula = CatiaCompat.CreateFormula(relations33, ref iFormulaBody, ref iMagnitude, iOutputParameter22, ref docType);
			Formula formula31 = formula;
			iFormulaBody = "Formula.37";
			formula31.Rename(ref iFormulaBody);
			part = (Part)NewLateBinding.LateGet(document, null, "Part", new object[0], null, null, null);
			shapeFactory = part.ShapeFactory;
			Part part7 = part;
			iFormulaBody = "";
			ipIAPoint = part7.CreateReferenceFromName(ref iFormulaBody);
			Factory instance20 = shapeFactory;
			array3 = new object[2] { ipIAPoint, 20.0 };
			object[] arguments21 = array3;
			array2 = new bool[2] { true, false };
			object obj13 = NewLateBinding.LateGet(instance20, null, "AddNewPocketFromRef", arguments21, null, null, array2);
			if (array2[0])
			{
				ipIAPoint = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			Pocket pocket = (Pocket)obj13;
			CatiaCompat.NormalizeFeature(pocket, "Pocket");
			hybridBodies = part.HybridBodies;
			HybridShapes hybridShapes17 = hybridShapes;
			iIndex = "Circle.4";
			hybridShapeCircleCtrRad = (HybridShapeCircleCtrRad)CatiaCompat.GetHybridShape(hybridShapes17, ref iIndex);
			ipIAPoint2 = part.CreateReferenceFromObject(hybridShapeCircleCtrRad);
			pocket.SetProfileElement(ipIAPoint2);
			ipIAPoint3 = part.CreateReferenceFromObject(hybridShapeCircleCtrRad);
			pocket.SetProfileElement(ipIAPoint3);
			relations = part.Relations;
			firstLimit = pocket.FirstLimit;
			length = firstLimit.Dimension;
			Relations relations34 = relations;
			iFormulaBody = "Formula.39";
			iMagnitude = "";
			Length iOutputParameter23 = length;
			docType = "thick ";
			formula = CatiaCompat.CreateFormula(relations34, ref iFormulaBody, ref iMagnitude, iOutputParameter23, ref docType);
			Formula formula32 = formula;
			iFormulaBody = "Formula.39";
			formula32.Rename(ref iFormulaBody);
			Parameters parameters32 = parameters;
			iIndex = "m";
			length = (Length)CatiaCompat.GetParameter(parameters32, ref iIndex);
			length.Value = MeowFoundations.ParseDouble(MyProject.Forms.SPF1.TextBoxHelicalModule.Text);
			part.Update();
			Selection selection = document.Selection;
			iFormulaBody = "(CATPrtSearch.AxisSystem.Visibility=Visible + (CATPrtSearch.Surface.Visibility=Visible + (CATPrtSearch.Wireframe.Visibility=Visible + CATPrtSearch.Sketch.Visibility=Visible))),all";
			selection.Search(ref iFormulaBody);
			VisPropertySet visProperties = selection.VisProperties;
			visProperties.SetShow(CatVisPropertyShow.catVisPropertyNoShowAttr);
			selection.Clear();
			Shapes shapes = body.Shapes;
			Shapes shapes2 = shapes;
			iIndex = "Pocket.1";
			pocket = (Pocket)CatiaCompat.GetShape(shapes2, ref iIndex);
			shapes = (Shapes)pocket.Parent;
			string name = pocket.Name;
			selection.Add(pocket);
			VisPropertySet visProperties2 = selection.VisProperties;
			visProperties2 = (VisPropertySet)visProperties2.Parent;
			string name2 = visProperties2.Name;
			string name3 = visProperties2.Name;
			visProperties2.SetShow(CatVisPropertyShow.catVisPropertyShowAttr);
			selection.Clear();
		}
	}
}
