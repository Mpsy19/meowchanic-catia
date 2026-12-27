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
	internal sealed class RectangularSpring
	{
		public static void recspring()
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
			int index = MyProject.Forms.SPF1.DataGridViewMoldSpring.CurrentRow.Index;
			string text = MyProject.Forms.SPF1.TextBoxPartNumber.Text;
			string text2 = MyProject.Forms.SPF1.TextBoxDh.Text;
			string text3 = MyProject.Forms.SPF1.TextBoxDd.Text;
			string text4 = MyProject.Forms.SPF1.TextBoxL0.Text;
			string text5 = MyProject.Forms.SPF1.TextBoxb.Text;
			string text6 = MyProject.Forms.SPF1.TextBoxh.Text;
			Documents documents = application.Documents;
			string docType = "Part";
			Document document = CatiaCompat.AddDocument(documents, ref docType);
			Part part = (Part)NewLateBinding.LateGet(document, null, "Part", new object[0], null, null, null);
			Parameters parameters = part.Parameters;
			docType = "";
			string iMagnitude = "LENGTH";
			Dimension dimension = parameters.CreateDimension(ref docType, ref iMagnitude, 0.0);
			iMagnitude = "Dd";
			dimension.Rename(ref iMagnitude);
			dimension.Value = Conversions.ToDouble(text3);
			Parameters parameters2 = part.Parameters;
			iMagnitude = "";
			docType = "LENGTH";
			Dimension dimension2 = parameters2.CreateDimension(ref iMagnitude, ref docType, 0.0);
			iMagnitude = "Dh";
			dimension2.Rename(ref iMagnitude);
			dimension2.Value = Conversions.ToDouble(text2);
			Parameters parameters3 = part.Parameters;
			iMagnitude = "";
			docType = "LENGTH";
			Dimension dimension3 = parameters3.CreateDimension(ref iMagnitude, ref docType, 0.0);
			iMagnitude = "L0";
			dimension3.Rename(ref iMagnitude);
			dimension3.Value = Conversions.ToDouble(text4);
			Parameters parameters4 = part.Parameters;
			iMagnitude = "";
			docType = "LENGTH";
			Dimension dimension4 = parameters4.CreateDimension(ref iMagnitude, ref docType, 0.0);
			iMagnitude = "";
			dimension4.Rename(ref iMagnitude);
			dimension4.Value = Conversions.ToDouble(text5);
			Parameters parameters5 = part.Parameters;
			iMagnitude = "";
			docType = "LENGTH";
			Dimension dimension5 = parameters5.CreateDimension(ref iMagnitude, ref docType, 0.0);
			iMagnitude = "h";
			dimension5.Rename(ref iMagnitude);
			dimension5.Value = Conversions.ToDouble(text6);
			part.Update();
			Factory hybridShapeFactory = part.HybridShapeFactory;
			HybridShapePointCoord hybridShapePointCoord = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 0.0, 0.0, 0.0 }, null, null, null);
			Bodies bodies = part.Bodies;
			Bodies bodies2 = bodies;
			object iIndex = "PartBody";
			Body body = CatiaCompat.GetBody(bodies2, ref iIndex);
			body.InsertHybridShape(hybridShapePointCoord);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord, "Point");
			part.InWorkObject = hybridShapePointCoord;
			part.Update();
			Reference reference = part.CreateReferenceFromObject(hybridShapePointCoord);
			OriginElements originElements = part.OriginElements;
			AnyObject planeXY = originElements.PlaneXY;
			Reference reference2 = part.CreateReferenceFromObject(planeXY);
			object[] array = new object[1] { reference2 };
			object[] arguments = array;
			bool[] array2 = new bool[1] { true };
			object obj = NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewDirection", arguments, null, null, array2);
			if (array2[0])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(Reference));
			}
			HybridShapeDirection hybridShapeDirection = (HybridShapeDirection)obj;
			object[] array3 = new object[5] { reference, hybridShapeDirection, 0.0, 20.0, false };
			object[] arguments2 = array3;
			array2 = new bool[5] { true, true, false, false, false };
			object obj2 = NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewLinePtDir", arguments2, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				hybridShapeDirection = (HybridShapeDirection)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(HybridShapeDirection));
			}
			HybridShapeLinePtDir hybridShapeLinePtDir = (HybridShapeLinePtDir)obj2;
			body.InsertHybridShape(hybridShapeLinePtDir);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtDir, "Line");
			part.InWorkObject = hybridShapeLinePtDir;
			part.Update();
			HybridShapePointCoord hybridShapePointCoord2 = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 10.0, 0.0, 0.0 }, null, null, null);
			body.InsertHybridShape(hybridShapePointCoord2);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord2, "Point");
			part.InWorkObject = hybridShapePointCoord2;
			part.Update();
			Relations relations = part.Relations;
			Parameters parameters6 = part.Parameters;
			iIndex = "PartBody\\Point.2\\X";
			Parameter iOutputParameter = CatiaCompat.GetParameter(parameters6, ref iIndex);
			iMagnitude = "Formula.1";
			docType = "";
			string iFormulaBody = "(((Dh -Dd )/2)+Dd )/2";
			Formula formula = CatiaCompat.CreateFormula(relations, ref iMagnitude, ref docType, iOutputParameter, ref iFormulaBody);
			iFormulaBody = "Formula.1";
			formula.Rename(ref iFormulaBody);
			part.Update();
			iFormulaBody = "b";
			dimension4.Rename(ref iFormulaBody);
			Reference reference3 = part.CreateReferenceFromObject(hybridShapeLinePtDir);
			Reference reference4 = part.CreateReferenceFromObject(hybridShapePointCoord2);
			array3 = new object[9] { reference3, false, reference4, 1.0, 10.0, false, 0.0, 0.0, false };
			object[] arguments3 = array3;
			array2 = new bool[9] { true, false, true, false, false, false, false, false, false };
			object obj3 = NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewHelix", arguments3, null, null, array2);
			if (array2[0])
			{
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[2])
			{
				reference4 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
			}
			HybridShapeHelix hybridShapeHelix = (HybridShapeHelix)obj3;
			hybridShapeHelix.PitchLawType = 0;
			hybridShapeHelix.SetStartingAngle(0.0);
			hybridShapeHelix.SetHeight(10.0);
			body.InsertHybridShape(hybridShapeHelix);
			CatiaCompat.NormalizeFeature(hybridShapeHelix, "Helix");
			part.InWorkObject = hybridShapeHelix;
			part.Update();
			Relations relations2 = part.Relations;
			Parameters parameters7 = part.Parameters;
			iIndex = "PartBody\\Helix.1\\Pitch";
			Parameter iOutputParameter2 = CatiaCompat.GetParameter(parameters7, ref iIndex);
			iFormulaBody = "Formula.2";
			iMagnitude = "";
			docType = "2*h ";
			Formula formula2 = CatiaCompat.CreateFormula(relations2, ref iFormulaBody, ref iMagnitude, iOutputParameter2, ref docType);
			iFormulaBody = "Formula.2";
			formula2.Rename(ref iFormulaBody);
			part.Update();
			Relations relations3 = part.Relations;
			Parameters parameters8 = part.Parameters;
			iIndex = "PartBody\\Helix.1\\Height";
			Parameter iOutputParameter3 = CatiaCompat.GetParameter(parameters8, ref iIndex);
			iFormulaBody = "Formula.3";
			iMagnitude = "";
			docType = "L0 /2-h ";
			Formula formula3 = CatiaCompat.CreateFormula(relations3, ref iFormulaBody, ref iMagnitude, iOutputParameter3, ref docType);
			iFormulaBody = "Formula.3";
			formula3.Rename(ref iFormulaBody);
			part.Update();
			Reference reference5 = part.CreateReferenceFromObject(hybridShapeLinePtDir);
			Part part2 = part;
			iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMHelix.1;2);None:(Limits1:();Limits2:();-1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			Reference reference6 = part2.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeHelix);
			array3 = new object[9] { reference5, false, reference6, 1.0, 10.0, false, 0.0, 0.0, false };
			object[] arguments4 = array3;
			array2 = new bool[9] { true, false, true, false, false, false, false, false, false };
			object obj4 = NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewHelix", arguments4, null, null, array2);
			if (array2[0])
			{
				reference5 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[2])
			{
				reference6 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
			}
			HybridShapeHelix hybridShapeHelix2 = (HybridShapeHelix)obj4;
			hybridShapeHelix2.PitchLawType = 0;
			hybridShapeHelix2.SetStartingAngle(0.0);
			hybridShapeHelix2.SetHeight(10.0);
			body.InsertHybridShape(hybridShapeHelix2);
			CatiaCompat.NormalizeFeature(hybridShapeHelix2, "Helix");
			part.InWorkObject = hybridShapeHelix2;
			part.Update();
			Relations relations4 = part.Relations;
			Parameters parameters9 = part.Parameters;
			iIndex = "PartBody\\Helix.2\\Pitch";
			Parameter iOutputParameter4 = CatiaCompat.GetParameter(parameters9, ref iIndex);
			iFormulaBody = "Formula.4";
			iMagnitude = "";
			docType = "h ";
			Formula formula4 = CatiaCompat.CreateFormula(relations4, ref iFormulaBody, ref iMagnitude, iOutputParameter4, ref docType);
			iFormulaBody = "Formula.4";
			formula4.Rename(ref iFormulaBody);
			part.Update();
			Relations relations5 = part.Relations;
			Parameters parameters10 = part.Parameters;
			iIndex = "PartBody\\Helix.2\\Height";
			Parameter iOutputParameter5 = CatiaCompat.GetParameter(parameters10, ref iIndex);
			iFormulaBody = "Formula.5";
			iMagnitude = "";
			docType = "h *2";
			Formula formula5 = CatiaCompat.CreateFormula(relations5, ref iFormulaBody, ref iMagnitude, iOutputParameter5, ref docType);
			iFormulaBody = "Formula.5";
			formula5.Rename(ref iFormulaBody);
			part.Update();
			Reference reference7 = part.CreateReferenceFromObject(hybridShapeLinePtDir);
			Reference reference8 = part.CreateReferenceFromObject(hybridShapePointCoord2);
			array3 = new object[9] { reference7, true, reference8, 1.0, 10.0, false, 0.0, 0.0, false };
			object[] arguments5 = array3;
			array2 = new bool[9] { true, false, true, false, false, false, false, false, false };
			object obj5 = NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewHelix", arguments5, null, null, array2);
			if (array2[0])
			{
				reference7 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[2])
			{
				reference8 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
			}
			HybridShapeHelix hybridShapeHelix3 = (HybridShapeHelix)obj5;
			hybridShapeHelix3.PitchLawType = 0;
			hybridShapeHelix3.SetStartingAngle(0.0);
			hybridShapeHelix3.SetHeight(10.0);
			body.InsertHybridShape(hybridShapeHelix3);
			CatiaCompat.NormalizeFeature(hybridShapeHelix3, "Helix");
			part.InWorkObject = hybridShapeHelix3;
			part.Update();
			Relations relations6 = part.Relations;
			Parameters parameters11 = part.Parameters;
			iIndex = "PartBody\\Helix.3\\Pitch";
			Parameter iOutputParameter6 = CatiaCompat.GetParameter(parameters11, ref iIndex);
			iFormulaBody = "Formula.6";
			iMagnitude = "";
			docType = "2*h ";
			Formula formula6 = CatiaCompat.CreateFormula(relations6, ref iFormulaBody, ref iMagnitude, iOutputParameter6, ref docType);
			iFormulaBody = "Formula.6";
			formula6.Rename(ref iFormulaBody);
			part.Update();
			Relations relations7 = part.Relations;
			Parameters parameters12 = part.Parameters;
			iIndex = "PartBody\\Helix.3\\Height";
			Parameter iOutputParameter7 = CatiaCompat.GetParameter(parameters12, ref iIndex);
			iFormulaBody = "Formula.7";
			iMagnitude = "";
			docType = "L0 /2-h ";
			Formula formula7 = CatiaCompat.CreateFormula(relations7, ref iFormulaBody, ref iMagnitude, iOutputParameter7, ref docType);
			iFormulaBody = "Formula.7";
			formula7.Rename(ref iFormulaBody);
			part.Update();
			Reference reference9 = part.CreateReferenceFromObject(hybridShapeLinePtDir);
			Part part3 = part;
			iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMHelix.3;2);None:(Limits1:();Limits2:();-1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			Reference reference10 = part3.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeHelix3);
			array3 = new object[9] { reference9, true, reference10, 1.0, 10.0, false, 0.0, 0.0, false };
			object[] arguments6 = array3;
			array2 = new bool[9] { true, false, true, false, false, false, false, false, false };
			object obj6 = NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewHelix", arguments6, null, null, array2);
			if (array2[0])
			{
				reference9 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[2])
			{
				reference10 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
			}
			HybridShapeHelix hybridShapeHelix4 = (HybridShapeHelix)obj6;
			hybridShapeHelix4.PitchLawType = 0;
			hybridShapeHelix4.SetStartingAngle(0.0);
			hybridShapeHelix4.SetHeight(10.0);
			body.InsertHybridShape(hybridShapeHelix4);
			CatiaCompat.NormalizeFeature(hybridShapeHelix4, "Helix");
			part.InWorkObject = hybridShapeHelix4;
			part.Update();
			Relations relations8 = part.Relations;
			Parameters parameters13 = part.Parameters;
			iIndex = "PartBody\\Helix.4\\Pitch";
			Parameter iOutputParameter8 = CatiaCompat.GetParameter(parameters13, ref iIndex);
			iFormulaBody = "Formula.8";
			iMagnitude = "";
			docType = "h ";
			Formula formula8 = CatiaCompat.CreateFormula(relations8, ref iFormulaBody, ref iMagnitude, iOutputParameter8, ref docType);
			iFormulaBody = "Formula.8";
			formula8.Rename(ref iFormulaBody);
			part.Update();
			Relations relations9 = part.Relations;
			Parameters parameters14 = part.Parameters;
			iIndex = "PartBody\\Helix.4\\Height";
			Parameter iOutputParameter9 = CatiaCompat.GetParameter(parameters14, ref iIndex);
			iFormulaBody = "Formula.9";
			iMagnitude = "";
			docType = "2*h ";
			Formula formula9 = CatiaCompat.CreateFormula(relations9, ref iFormulaBody, ref iMagnitude, iOutputParameter9, ref docType);
			iFormulaBody = "Formula.9";
			formula9.Rename(ref iFormulaBody);
			part.Update();
			HybridShapePointCoord hybridShapePointCoord3 = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 2.0, 0.0, 2.0 }, null, null, null);
			Reference ptRef = part.CreateReferenceFromObject(hybridShapePointCoord2);
			hybridShapePointCoord3.PtRef = ptRef;
			body.InsertHybridShape(hybridShapePointCoord3);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord3, "Point");
			part.InWorkObject = hybridShapePointCoord3;
			part.Update();
			Relations relations10 = part.Relations;
			Parameters parameters15 = part.Parameters;
			iIndex = "PartBody\\Point.3\\X";
			Parameter iOutputParameter10 = CatiaCompat.GetParameter(parameters15, ref iIndex);
			iFormulaBody = "Formula.10";
			iMagnitude = "";
			docType = "b /2";
			Formula formula10 = CatiaCompat.CreateFormula(relations10, ref iFormulaBody, ref iMagnitude, iOutputParameter10, ref docType);
			iFormulaBody = "Formula.10";
			formula10.Rename(ref iFormulaBody);
			part.Update();
			Relations relations11 = part.Relations;
			Parameters parameters16 = part.Parameters;
			iIndex = "PartBody\\Point.3\\Z";
			Parameter iOutputParameter11 = CatiaCompat.GetParameter(parameters16, ref iIndex);
			iFormulaBody = "Formula.11";
			iMagnitude = "";
			docType = "h /2";
			Formula formula11 = CatiaCompat.CreateFormula(relations11, ref iFormulaBody, ref iMagnitude, iOutputParameter11, ref docType);
			iFormulaBody = "Formula.11";
			formula11.Rename(ref iFormulaBody);
			part.Update();
			HybridShapePointCoord hybridShapePointCoord4 = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 2.0, 0.0, 2.0 }, null, null, null);
			Reference ptRef2 = part.CreateReferenceFromObject(hybridShapePointCoord2);
			hybridShapePointCoord4.PtRef = ptRef2;
			body.InsertHybridShape(hybridShapePointCoord4);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord4, "Point");
			part.InWorkObject = hybridShapePointCoord4;
			part.Update();
			Relations relations12 = part.Relations;
			Parameters parameters17 = part.Parameters;
			iIndex = "PartBody\\Point.4\\X";
			Parameter iOutputParameter12 = CatiaCompat.GetParameter(parameters17, ref iIndex);
			iFormulaBody = "Formula.12";
			iMagnitude = "";
			docType = "b /2";
			Formula formula12 = CatiaCompat.CreateFormula(relations12, ref iFormulaBody, ref iMagnitude, iOutputParameter12, ref docType);
			iFormulaBody = "Formula.12";
			formula12.Rename(ref iFormulaBody);
			part.Update();
			Relations relations13 = part.Relations;
			Parameters parameters18 = part.Parameters;
			iIndex = "PartBody\\Point.4\\Z";
			Parameter iOutputParameter13 = CatiaCompat.GetParameter(parameters18, ref iIndex);
			iFormulaBody = "Formula.13";
			iMagnitude = "";
			docType = "-h /2";
			Formula formula13 = CatiaCompat.CreateFormula(relations13, ref iFormulaBody, ref iMagnitude, iOutputParameter13, ref docType);
			iFormulaBody = "Formula.13";
			formula13.Rename(ref iFormulaBody);
			part.Update();
			HybridShapePointCoord hybridShapePointCoord5 = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 2.0, 0.0, 2.0 }, null, null, null);
			Reference ptRef3 = part.CreateReferenceFromObject(hybridShapePointCoord2);
			hybridShapePointCoord5.PtRef = ptRef3;
			body.InsertHybridShape(hybridShapePointCoord5);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord5, "Point");
			part.InWorkObject = hybridShapePointCoord5;
			part.Update();
			Relations relations14 = part.Relations;
			Parameters parameters19 = part.Parameters;
			iIndex = "PartBody\\Point.5\\X";
			Parameter iOutputParameter14 = CatiaCompat.GetParameter(parameters19, ref iIndex);
			iFormulaBody = "Formula.14";
			iMagnitude = "";
			docType = "-b /2";
			Formula formula14 = CatiaCompat.CreateFormula(relations14, ref iFormulaBody, ref iMagnitude, iOutputParameter14, ref docType);
			iFormulaBody = "Formula.14";
			formula14.Rename(ref iFormulaBody);
			part.Update();
			Relations relations15 = part.Relations;
			Parameters parameters20 = part.Parameters;
			iIndex = "PartBody\\Point.5\\Z";
			Parameter iOutputParameter15 = CatiaCompat.GetParameter(parameters20, ref iIndex);
			iFormulaBody = "Formula.15";
			iMagnitude = "";
			docType = "-h /2";
			Formula formula15 = CatiaCompat.CreateFormula(relations15, ref iFormulaBody, ref iMagnitude, iOutputParameter15, ref docType);
			iFormulaBody = "Formula.15";
			formula15.Rename(ref iFormulaBody);
			part.Update();
			HybridShapePointCoord hybridShapePointCoord6 = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 2.0, 0.0, 2.0 }, null, null, null);
			Reference ptRef4 = part.CreateReferenceFromObject(hybridShapePointCoord2);
			hybridShapePointCoord6.PtRef = ptRef4;
			body.InsertHybridShape(hybridShapePointCoord6);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord6, "Point");
			part.InWorkObject = hybridShapePointCoord6;
			part.Update();
			Relations relations16 = part.Relations;
			Parameters parameters21 = part.Parameters;
			iIndex = "PartBody\\Point.6\\X";
			Parameter iOutputParameter16 = CatiaCompat.GetParameter(parameters21, ref iIndex);
			iFormulaBody = "Formula.16";
			iMagnitude = "";
			docType = "-b /2";
			Formula formula16 = CatiaCompat.CreateFormula(relations16, ref iFormulaBody, ref iMagnitude, iOutputParameter16, ref docType);
			iFormulaBody = "Formula.16";
			formula16.Rename(ref iFormulaBody);
			part.Update();
			Relations relations17 = part.Relations;
			Parameters parameters22 = part.Parameters;
			iIndex = "PartBody\\Point.6\\Z";
			Parameter iOutputParameter17 = CatiaCompat.GetParameter(parameters22, ref iIndex);
			iFormulaBody = "Formula.17";
			iMagnitude = "";
			docType = "h /2";
			Formula formula17 = CatiaCompat.CreateFormula(relations17, ref iFormulaBody, ref iMagnitude, iOutputParameter17, ref docType);
			iFormulaBody = "Formula.17";
			formula17.Rename(ref iFormulaBody);
			part.Update();
			Reference reference11 = part.CreateReferenceFromObject(hybridShapePointCoord3);
			Reference reference12 = part.CreateReferenceFromObject(hybridShapePointCoord4);
			array3 = new object[2] { reference11, reference12 };
			object[] arguments7 = array3;
			array2 = new bool[2] { true, true };
			object obj7 = NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewLinePtPt", arguments7, null, null, array2);
			if (array2[0])
			{
				reference11 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference12 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeLinePtPt hybridShapeLinePtPt = (HybridShapeLinePtPt)obj7;
			body.InsertHybridShape(hybridShapeLinePtPt);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt, "Line");
			part.InWorkObject = hybridShapeLinePtPt;
			part.Update();
			Reference reference13 = part.CreateReferenceFromObject(hybridShapePointCoord4);
			Reference reference14 = part.CreateReferenceFromObject(hybridShapePointCoord5);
			array3 = new object[2] { reference13, reference14 };
			object[] arguments8 = array3;
			array2 = new bool[2] { true, true };
			object obj8 = NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewLinePtPt", arguments8, null, null, array2);
			if (array2[0])
			{
				reference13 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference14 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeLinePtPt hybridShapeLinePtPt2 = (HybridShapeLinePtPt)obj8;
			body.InsertHybridShape(hybridShapeLinePtPt2);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt2, "Line");
			part.InWorkObject = hybridShapeLinePtPt2;
			part.Update();
			Reference reference15 = part.CreateReferenceFromObject(hybridShapePointCoord5);
			Reference reference16 = part.CreateReferenceFromObject(hybridShapePointCoord6);
			array3 = new object[2] { reference15, reference16 };
			object[] arguments9 = array3;
			array2 = new bool[2] { true, true };
			object obj9 = NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewLinePtPt", arguments9, null, null, array2);
			if (array2[0])
			{
				reference15 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference16 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeLinePtPt hybridShapeLinePtPt3 = (HybridShapeLinePtPt)obj9;
			body.InsertHybridShape(hybridShapeLinePtPt3);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt3, "Line");
			part.InWorkObject = hybridShapeLinePtPt3;
			part.Update();
			Reference reference17 = part.CreateReferenceFromObject(hybridShapePointCoord6);
			Reference reference18 = part.CreateReferenceFromObject(hybridShapePointCoord3);
			array3 = new object[2] { reference17, reference18 };
			object[] arguments10 = array3;
			array2 = new bool[2] { true, true };
			object obj10 = NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewLinePtPt", arguments10, null, null, array2);
			if (array2[0])
			{
				reference17 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference18 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeLinePtPt hybridShapeLinePtPt4 = (HybridShapeLinePtPt)obj10;
			body.InsertHybridShape(hybridShapeLinePtPt4);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt4, "Line");
			part.InWorkObject = hybridShapeLinePtPt4;
			part.Update();
			Reference reference19 = part.CreateReferenceFromObject(hybridShapeHelix);
			Reference reference20 = part.CreateReferenceFromObject(hybridShapeHelix2);
			array3 = new object[2] { reference19, reference20 };
			object[] arguments11 = array3;
			array2 = new bool[2] { true, true };
			object obj11 = NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewJoin", arguments11, null, null, array2);
			if (array2[0])
			{
				reference19 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference20 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeAssemble hybridShapeAssemble = (HybridShapeAssemble)obj11;
			Reference iElement = part.CreateReferenceFromObject(hybridShapeHelix3);
			hybridShapeAssemble.AddElement(iElement);
			Reference iElement2 = part.CreateReferenceFromObject(hybridShapeHelix4);
			hybridShapeAssemble.AddElement(iElement2);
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
			part.Update();
			part.Update();
			Reference reference21 = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			Reference reference22 = part.CreateReferenceFromObject(hybridShapeLinePtPt2);
			array3 = new object[2] { reference21, reference22 };
			object[] arguments12 = array3;
			array2 = new bool[2] { true, true };
			object obj12 = NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewJoin", arguments12, null, null, array2);
			if (array2[0])
			{
				reference21 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference22 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeAssemble hybridShapeAssemble2 = (HybridShapeAssemble)obj12;
			Reference iElement3 = part.CreateReferenceFromObject(hybridShapeLinePtPt3);
			hybridShapeAssemble2.AddElement(iElement3);
			Reference iElement4 = part.CreateReferenceFromObject(hybridShapeLinePtPt4);
			hybridShapeAssemble2.AddElement(iElement4);
			hybridShapeAssemble2.SetConnex(true);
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
			part.Update();
			part.Update();
			Reference reference23 = part.CreateReferenceFromObject(planeXY);
			array3 = new object[3] { reference23, 20.0, false };
			object[] arguments13 = array3;
			array2 = new bool[3] { true, false, false };
			object obj13 = NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPlaneOffset", arguments13, null, null, array2);
			if (array2[0])
			{
				reference23 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			HybridShapePlaneOffset hybridShapePlaneOffset = (HybridShapePlaneOffset)obj13;
			body.InsertHybridShape(hybridShapePlaneOffset);
			CatiaCompat.NormalizeFeature(hybridShapePlaneOffset, "Plane");
			part.InWorkObject = hybridShapePlaneOffset;
			part.Update();
			Relations relations18 = part.Relations;
			Parameters parameters23 = part.Parameters;
			iIndex = "PartBody\\Plane.1\\Offset";
			Parameter iOutputParameter18 = CatiaCompat.GetParameter(parameters23, ref iIndex);
			iFormulaBody = "Formula.18";
			iMagnitude = "";
			docType = "L0 /2";
			Formula formula18 = CatiaCompat.CreateFormula(relations18, ref iFormulaBody, ref iMagnitude, iOutputParameter18, ref docType);
			iFormulaBody = "Formula.18";
			formula18.Rename(ref iFormulaBody);
			part.Update();
			Reference reference24 = part.CreateReferenceFromObject(planeXY);
			array3 = new object[3] { reference24, 20.0, true };
			object[] arguments14 = array3;
			array2 = new bool[3] { true, false, false };
			object obj14 = NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPlaneOffset", arguments14, null, null, array2);
			if (array2[0])
			{
				reference24 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			HybridShapePlaneOffset hybridShapePlaneOffset2 = (HybridShapePlaneOffset)obj14;
			body.InsertHybridShape(hybridShapePlaneOffset2);
			CatiaCompat.NormalizeFeature(hybridShapePlaneOffset2, "Plane");
			part.InWorkObject = hybridShapePlaneOffset2;
			part.Update();
			Relations relations19 = part.Relations;
			Parameters parameters24 = part.Parameters;
			iIndex = "PartBody\\Plane.2\\Offset";
			Parameter iOutputParameter19 = CatiaCompat.GetParameter(parameters24, ref iIndex);
			iFormulaBody = "Formula.19";
			iMagnitude = "";
			docType = "L0 /2";
			Formula formula19 = CatiaCompat.CreateFormula(relations19, ref iFormulaBody, ref iMagnitude, iOutputParameter19, ref docType);
			iFormulaBody = "Formula.19";
			formula19.Rename(ref iFormulaBody);
			part.Update();
			Factory shapeFactory = part.ShapeFactory;
			Reference reference25 = part.CreateReferenceFromObject(hybridShapeAssemble2);
			Reference reference26 = part.CreateReferenceFromObject(hybridShapeAssemble2);
			array3 = new object[2] { reference25, reference26 };
			object[] arguments15 = array3;
			array2 = new bool[2] { true, true };
			object obj15 = NewLateBinding.LateGet(shapeFactory, null, "AddNewRibFromRef", arguments15, null, null, array2);
			if (array2[0])
			{
				reference25 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference26 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			Rib rib = (Rib)obj15;
			CatiaCompat.NormalizeFeature(rib, "Rib");
			rib.SetProfileElement(reference25);
			rib.SetProfileElement(reference26);
			Reference centerCurveElement = part.CreateReferenceFromObject(hybridShapeAssemble);
			rib.CenterCurveElement = centerCurveElement;
			Reference pullingDirElement = part.CreateReferenceFromObject(planeXY);
			rib.PullingDirElement = pullingDirElement;
			part.Update();
			Part part4 = part;
			iFormulaBody = "";
			Reference reference27 = part4.CreateReferenceFromName(ref iFormulaBody);
			array3 = new object[2] { reference27, 1 };
			object[] arguments16 = array3;
			array2 = new bool[2] { true, false };
			object obj16 = NewLateBinding.LateGet(shapeFactory, null, "AddNewSplit", arguments16, null, null, array2);
			if (array2[0])
			{
				reference27 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			Split split = (Split)obj16;
			CatiaCompat.NormalizeFeature(split, "Split");
			Reference surface = part.CreateReferenceFromObject(hybridShapePlaneOffset);
			split.Surface = surface;
			part.Update();
			Part part5 = part;
			iFormulaBody = "";
			Reference reference28 = part5.CreateReferenceFromName(ref iFormulaBody);
			array3 = new object[2] { reference28, 0 };
			object[] arguments17 = array3;
			array2 = new bool[2] { true, false };
			object obj17 = NewLateBinding.LateGet(shapeFactory, null, "AddNewSplit", arguments17, null, null, array2);
			if (array2[0])
			{
				reference28 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			Split split2 = (Split)obj17;
			CatiaCompat.NormalizeFeature(split2, "Split");
			Reference surface2 = part.CreateReferenceFromObject(hybridShapePlaneOffset2);
			split2.Surface = surface2;
			part.Update();
			Selection selection = document.Selection;
			VisPropertySet visProperties = selection.VisProperties;
			part = (Part)NewLateBinding.LateGet(document, null, "Part", new object[0], null, null, null);
			originElements = part.OriginElements;
			planeXY = originElements.PlaneXY;
			selection.Add(planeXY);
			AnyObject planeYZ = originElements.PlaneYZ;
			selection.Add(planeYZ);
			AnyObject planeZX = originElements.PlaneZX;
			selection.Add(planeZX);
			bodies = part.Bodies;
			Bodies bodies3 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies3, ref iIndex);
			HybridShapes hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes2 = hybridShapes;
			iIndex = "Point.1";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes2, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapePointCoord.Parent;
			string name = hybridShapePointCoord.Name;
			selection.Add(hybridShapePointCoord);
			HybridShapes hybridShapes3 = hybridShapes;
			iIndex = "Line.1";
			hybridShapeLinePtDir = (HybridShapeLinePtDir)CatiaCompat.GetHybridShape(hybridShapes3, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapeLinePtDir.Parent;
			string name2 = hybridShapeLinePtDir.Name;
			selection.Add(hybridShapeLinePtDir);
			HybridShapes hybridShapes4 = hybridShapes;
			iIndex = "Point.2";
			hybridShapePointCoord2 = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes4, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapePointCoord2.Parent;
			string name3 = hybridShapePointCoord2.Name;
			selection.Add(hybridShapePointCoord2);
			HybridShapes hybridShapes5 = hybridShapes;
			iIndex = "Helix.2";
			hybridShapeHelix = (HybridShapeHelix)CatiaCompat.GetHybridShape(hybridShapes5, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapeHelix.Parent;
			string name4 = hybridShapeHelix.Name;
			selection.Add(hybridShapeHelix);
			HybridShapes hybridShapes6 = hybridShapes;
			iIndex = "Helix.3";
			hybridShapeHelix2 = (HybridShapeHelix)CatiaCompat.GetHybridShape(hybridShapes6, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapeHelix2.Parent;
			string name5 = hybridShapeHelix2.Name;
			selection.Add(hybridShapeHelix2);
			HybridShapes hybridShapes7 = hybridShapes;
			iIndex = "Helix.4";
			hybridShapeHelix3 = (HybridShapeHelix)CatiaCompat.GetHybridShape(hybridShapes7, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapeHelix3.Parent;
			string name6 = hybridShapeHelix3.Name;
			selection.Add(hybridShapeHelix3);
			HybridShapes hybridShapes8 = hybridShapes;
			iIndex = "Point.3";
			hybridShapePointCoord3 = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes8, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapePointCoord3.Parent;
			string name7 = hybridShapePointCoord3.Name;
			selection.Add(hybridShapePointCoord3);
			HybridShapes hybridShapes9 = hybridShapes;
			iIndex = "Point.4";
			hybridShapePointCoord4 = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes9, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapePointCoord4.Parent;
			string name8 = hybridShapePointCoord4.Name;
			selection.Add(hybridShapePointCoord4);
			HybridShapes hybridShapes10 = hybridShapes;
			iIndex = "Point.5";
			hybridShapePointCoord5 = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes10, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapePointCoord5.Parent;
			string name9 = hybridShapePointCoord5.Name;
			selection.Add(hybridShapePointCoord5);
			HybridShapes hybridShapes11 = hybridShapes;
			iIndex = "Point.6";
			hybridShapePointCoord6 = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes11, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapePointCoord6.Parent;
			string name10 = hybridShapePointCoord6.Name;
			selection.Add(hybridShapePointCoord6);
			HybridShapes hybridShapes12 = hybridShapes;
			iIndex = "Line.2";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes12, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapeLinePtPt.Parent;
			string name11 = hybridShapeLinePtPt.Name;
			selection.Add(hybridShapeLinePtPt);
			HybridShapes hybridShapes13 = hybridShapes;
			iIndex = "Line.3";
			hybridShapeLinePtPt2 = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes13, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapeLinePtPt2.Parent;
			string name12 = hybridShapeLinePtPt2.Name;
			selection.Add(hybridShapeLinePtPt2);
			HybridShapes hybridShapes14 = hybridShapes;
			iIndex = "Line.4";
			hybridShapeLinePtPt3 = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes14, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapeLinePtPt3.Parent;
			string name13 = hybridShapeLinePtPt3.Name;
			selection.Add(hybridShapeLinePtPt3);
			HybridShapes hybridShapes15 = hybridShapes;
			iIndex = "Line.5";
			hybridShapeLinePtPt4 = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes15, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapeLinePtPt4.Parent;
			string name14 = hybridShapeLinePtPt4.Name;
			selection.Add(hybridShapeLinePtPt4);
			HybridShapes hybridShapes16 = hybridShapes;
			iIndex = "Join.2";
			hybridShapeAssemble = (HybridShapeAssemble)CatiaCompat.GetHybridShape(hybridShapes16, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapeAssemble.Parent;
			string name15 = hybridShapeAssemble.Name;
			selection.Add(hybridShapeAssemble);
			HybridShapes hybridShapes17 = hybridShapes;
			iIndex = "Plane.1";
			hybridShapePlaneOffset = (HybridShapePlaneOffset)CatiaCompat.GetHybridShape(hybridShapes17, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapePlaneOffset.Parent;
			string name16 = hybridShapePlaneOffset.Name;
			selection.Add(hybridShapePlaneOffset);
			HybridShapes hybridShapes18 = hybridShapes;
			iIndex = "Plane.2";
			hybridShapePlaneOffset2 = (HybridShapePlaneOffset)CatiaCompat.GetHybridShape(hybridShapes18, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapePlaneOffset2.Parent;
			string name17 = hybridShapePlaneOffset2.Name;
			selection.Add(hybridShapePlaneOffset2);
			visProperties = (VisPropertySet)visProperties.Parent;
			string name18 = visProperties.Name;
			string name19 = visProperties.Name;
			visProperties.SetShow(CatVisPropertyShow.catVisPropertyNoShowAttr);
			selection.Clear();
			iFormulaBody = "Part1";
			CATBaseDispatch item = document.GetItem(ref iFormulaBody);
			NewLateBinding.LateSet(item, null, "PartNumber", new object[1] { text }, null, null);
			Selection selection2 = application.ActiveDocument.Selection;
			iFormulaBody = "Name='PartBody',all";
			selection2.Search(ref iFormulaBody);
			string left = text.Split(' ')[0];
			if (Operators.CompareString(left, "VL", false) == 0)
			{
				selection2.VisProperties.SetVisibleColor(50, 200, 50, 0);
			}
			if (Operators.CompareString(left, "V", false) == 0)
			{
				selection2.VisProperties.SetVisibleColor(0, 100, 0, 0);
			}
			if (Operators.CompareString(left, "B", false) == 0)
			{
				selection2.VisProperties.SetVisibleColor(0, 0, 200, 0);
			}
			if (Operators.CompareString(left, "R", false) == 0)
			{
				selection2.VisProperties.SetVisibleColor(200, 0, 0, 0);
			}
			if (Operators.CompareString(left, "G", false) == 0)
			{
				selection2.VisProperties.SetVisibleColor(100, 100, 0, 0);
			}
			if (Operators.CompareString(left, "A", false) == 0)
			{
				selection2.VisProperties.SetVisibleColor(100, 100, 100, 0);
			}
		}
	}
}
