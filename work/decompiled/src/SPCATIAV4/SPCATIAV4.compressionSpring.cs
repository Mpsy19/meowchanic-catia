using System.Runtime.CompilerServices;
using HybridShapeTypeLib;
using INFITF;
using KnowledgewareTypeLib;
using MECMOD;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using PARTITF;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class compressionSpring
	{
		public static void compressionspringcreate()
		{
			Application application = (Application)Interaction.CreateObject("CATIA.application");
			string text = MyProject.Forms.SPF1.TextBoxCompspringDh.Text;
			string text2 = MyProject.Forms.SPF1.TextBoxCompspringDd.Text;
			string text3 = MyProject.Forms.SPF1.TextBoxCompspringL0.Text;
			string text4 = MyProject.Forms.SPF1.TextBoxCompspringd.Text;
			Documents documents = application.Documents;
			string docType = "Part";
			Document document = CatiaCompat.AddDocument(documents, ref docType);
			Part part = (Part)NewLateBinding.LateGet(document, null, "Part", new object[0], null, null, null);
			Parameters parameters = part.Parameters;
			Parameters parameters2 = parameters;
			docType = "";
			string iMagnitude = "LENGTH";
			Dimension dimension = parameters2.CreateDimension(ref docType, ref iMagnitude, 0.0);
			Dimension dimension2 = dimension;
			iMagnitude = "Dd";
			dimension2.Rename(ref iMagnitude);
			dimension.Value = Conversions.ToDouble(text2);
			Parameters parameters3 = part.Parameters;
			iMagnitude = "";
			docType = "LENGTH";
			Dimension dimension3 = parameters3.CreateDimension(ref iMagnitude, ref docType, 0.0);
			iMagnitude = "Dh";
			dimension3.Rename(ref iMagnitude);
			dimension3.Value = Conversions.ToDouble(text);
			Parameters parameters4 = part.Parameters;
			iMagnitude = "";
			docType = "LENGTH";
			Dimension dimension4 = parameters4.CreateDimension(ref iMagnitude, ref docType, 0.0);
			iMagnitude = "L0";
			dimension4.Rename(ref iMagnitude);
			dimension4.Value = Conversions.ToDouble(text3);
			Parameters parameters5 = part.Parameters;
			iMagnitude = "";
			docType = "LENGTH";
			Dimension dimension5 = parameters5.CreateDimension(ref iMagnitude, ref docType, 0.0);
			iMagnitude = "";
			dimension5.Rename(ref iMagnitude);
			dimension5.Value = Conversions.ToDouble(text4);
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
			Relations relations2 = relations;
			iMagnitude = "Formula.1";
			docType = "";
			string iFormulaBody = "(((Dh -Dd )/2)+Dd )/2";
			Formula formula = CatiaCompat.CreateFormula(relations2, ref iMagnitude, ref docType, iOutputParameter, ref iFormulaBody);
			Formula formula2 = formula;
			iFormulaBody = "Formula.1";
			formula2.Rename(ref iFormulaBody);
			part.Update();
			iFormulaBody = "d";
			dimension5.Rename(ref iFormulaBody);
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
			Relations relations3 = part.Relations;
			Parameters parameters7 = part.Parameters;
			iIndex = "PartBody\\Helix.1\\Pitch";
			Parameter iOutputParameter2 = CatiaCompat.GetParameter(parameters7, ref iIndex);
			iFormulaBody = "Formula.2";
			iMagnitude = "";
			docType = "2*d";
			Formula formula3 = CatiaCompat.CreateFormula(relations3, ref iFormulaBody, ref iMagnitude, iOutputParameter2, ref docType);
			iFormulaBody = "Formula.2";
			formula3.Rename(ref iFormulaBody);
			part.Update();
			Relations relations4 = part.Relations;
			Parameters parameters8 = part.Parameters;
			iIndex = "PartBody\\Helix.1\\Height";
			Parameter iOutputParameter3 = CatiaCompat.GetParameter(parameters8, ref iIndex);
			iFormulaBody = "Formula.3";
			iMagnitude = "";
			docType = "L0 /2-d ";
			Formula formula4 = CatiaCompat.CreateFormula(relations4, ref iFormulaBody, ref iMagnitude, iOutputParameter3, ref docType);
			iFormulaBody = "Formula.3";
			formula4.Rename(ref iFormulaBody);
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
			Relations relations5 = part.Relations;
			Parameters parameters9 = part.Parameters;
			iIndex = "PartBody\\Helix.2\\Pitch";
			Parameter iOutputParameter4 = CatiaCompat.GetParameter(parameters9, ref iIndex);
			iFormulaBody = "Formula.4";
			iMagnitude = "";
			docType = "d ";
			Formula formula5 = CatiaCompat.CreateFormula(relations5, ref iFormulaBody, ref iMagnitude, iOutputParameter4, ref docType);
			iFormulaBody = "Formula.4";
			formula5.Rename(ref iFormulaBody);
			part.Update();
			Relations relations6 = part.Relations;
			Parameters parameters10 = part.Parameters;
			iIndex = "PartBody\\Helix.2\\Height";
			Parameter iOutputParameter5 = CatiaCompat.GetParameter(parameters10, ref iIndex);
			iFormulaBody = "Formula.5";
			iMagnitude = "";
			docType = "d *2";
			Formula formula6 = CatiaCompat.CreateFormula(relations6, ref iFormulaBody, ref iMagnitude, iOutputParameter5, ref docType);
			iFormulaBody = "Formula.5";
			formula6.Rename(ref iFormulaBody);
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
			Relations relations7 = part.Relations;
			Parameters parameters11 = part.Parameters;
			iIndex = "PartBody\\Helix.3\\Pitch";
			Parameter iOutputParameter6 = CatiaCompat.GetParameter(parameters11, ref iIndex);
			iFormulaBody = "Formula.6";
			iMagnitude = "";
			docType = "2*d ";
			Formula formula7 = CatiaCompat.CreateFormula(relations7, ref iFormulaBody, ref iMagnitude, iOutputParameter6, ref docType);
			iFormulaBody = "Formula.6";
			formula7.Rename(ref iFormulaBody);
			part.Update();
			Relations relations8 = part.Relations;
			Parameters parameters12 = part.Parameters;
			iIndex = "PartBody\\Helix.3\\Height";
			Parameter iOutputParameter7 = CatiaCompat.GetParameter(parameters12, ref iIndex);
			iFormulaBody = "Formula.7";
			iMagnitude = "";
			docType = "L0 /2-d ";
			Formula formula8 = CatiaCompat.CreateFormula(relations8, ref iFormulaBody, ref iMagnitude, iOutputParameter7, ref docType);
			iFormulaBody = "Formula.7";
			formula8.Rename(ref iFormulaBody);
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
			Relations relations9 = part.Relations;
			Parameters parameters13 = part.Parameters;
			iIndex = "PartBody\\Helix.4\\Pitch";
			Parameter iOutputParameter8 = CatiaCompat.GetParameter(parameters13, ref iIndex);
			iFormulaBody = "Formula.8";
			iMagnitude = "";
			docType = "d ";
			Formula formula9 = CatiaCompat.CreateFormula(relations9, ref iFormulaBody, ref iMagnitude, iOutputParameter8, ref docType);
			iFormulaBody = "Formula.8";
			formula9.Rename(ref iFormulaBody);
			part.Update();
			Relations relations10 = part.Relations;
			Parameters parameters14 = part.Parameters;
			iIndex = "PartBody\\Helix.4\\Height";
			Parameter iOutputParameter9 = CatiaCompat.GetParameter(parameters14, ref iIndex);
			iFormulaBody = "Formula.9";
			iMagnitude = "";
			docType = "2*d ";
			Formula formula10 = CatiaCompat.CreateFormula(relations10, ref iFormulaBody, ref iMagnitude, iOutputParameter9, ref docType);
			iFormulaBody = "Formula.9";
			formula10.Rename(ref iFormulaBody);
			part.Update();
			Reference reference11 = part.CreateReferenceFromObject(hybridShapeHelix);
			Reference reference12 = part.CreateReferenceFromObject(hybridShapeHelix2);
			array3 = new object[2] { reference11, reference12 };
			object[] arguments7 = array3;
			array2 = new bool[2] { true, true };
			object obj7 = NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewJoin", arguments7, null, null, array2);
			if (array2[0])
			{
				reference11 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference12 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeAssemble hybridShapeAssemble = (HybridShapeAssemble)obj7;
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
			Reference reference13 = part.CreateReferenceFromObject(planeXY);
			array3 = new object[3] { reference13, 20.0, false };
			object[] arguments8 = array3;
			array2 = new bool[3] { true, false, false };
			object obj8 = NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPlaneOffset", arguments8, null, null, array2);
			if (array2[0])
			{
				reference13 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			HybridShapePlaneOffset hybridShapePlaneOffset = (HybridShapePlaneOffset)obj8;
			body.InsertHybridShape(hybridShapePlaneOffset);
			CatiaCompat.NormalizeFeature(hybridShapePlaneOffset, "Plane");
			part.InWorkObject = hybridShapePlaneOffset;
			part.Update();
			Relations relations11 = part.Relations;
			Parameters parameters15 = part.Parameters;
			iIndex = "PartBody\\Plane.1\\Offset";
			Parameter iOutputParameter10 = CatiaCompat.GetParameter(parameters15, ref iIndex);
			iFormulaBody = "Formula.18";
			iMagnitude = "";
			docType = "L0 /2";
			Formula formula11 = CatiaCompat.CreateFormula(relations11, ref iFormulaBody, ref iMagnitude, iOutputParameter10, ref docType);
			iFormulaBody = "Formula.18";
			formula11.Rename(ref iFormulaBody);
			part.Update();
			Reference reference14 = part.CreateReferenceFromObject(planeXY);
			array3 = new object[3] { reference14, 20.0, true };
			object[] arguments9 = array3;
			array2 = new bool[3] { true, false, false };
			object obj9 = NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPlaneOffset", arguments9, null, null, array2);
			if (array2[0])
			{
				reference14 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			HybridShapePlaneOffset hybridShapePlaneOffset2 = (HybridShapePlaneOffset)obj9;
			body.InsertHybridShape(hybridShapePlaneOffset2);
			CatiaCompat.NormalizeFeature(hybridShapePlaneOffset2, "Plane");
			part.InWorkObject = hybridShapePlaneOffset2;
			part.Update();
			Relations relations12 = part.Relations;
			Parameters parameters16 = part.Parameters;
			iIndex = "PartBody\\Plane.2\\Offset";
			Parameter iOutputParameter11 = CatiaCompat.GetParameter(parameters16, ref iIndex);
			iFormulaBody = "Formula.19";
			iMagnitude = "";
			docType = "L0 /2";
			Formula formula12 = CatiaCompat.CreateFormula(relations12, ref iFormulaBody, ref iMagnitude, iOutputParameter11, ref docType);
			iFormulaBody = "Formula.19";
			formula12.Rename(ref iFormulaBody);
			part.Update();
			HybridShapes hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes2 = hybridShapes;
			iIndex = "Point.2";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes2, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapePointCoord);
			originElements = part.OriginElements;
			planeXY = originElements.PlaneZX;
			reference2 = part.CreateReferenceFromObject(planeXY);
			array3 = new object[4] { reference, reference2, false, 0.1 };
			object[] arguments10 = array3;
			array2 = new bool[4] { true, true, false, false };
			object obj10 = NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewCircleCtrRad", arguments10, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeCircleCtrRad hybridShapeCircleCtrRad = (HybridShapeCircleCtrRad)obj10;
			CatiaCompat.SetLimitation(hybridShapeCircleCtrRad, 1);
			body.InsertHybridShape(hybridShapeCircleCtrRad);
			CatiaCompat.NormalizeFeature(hybridShapeCircleCtrRad, "Circle");
			part.InWorkObject = hybridShapeCircleCtrRad;
			part.Update();
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters17 = parameters;
			iIndex = "PartBody\\Circle.1\\Radius";
			dimension = (Dimension)CatiaCompat.GetParameter(parameters17, ref iIndex);
			Relations relations13 = relations;
			iFormulaBody = "Formula.13";
			iMagnitude = "";
			Dimension iOutputParameter12 = dimension;
			docType = "d /2";
			formula = CatiaCompat.CreateFormula(relations13, ref iFormulaBody, ref iMagnitude, iOutputParameter12, ref docType);
			Formula formula13 = formula;
			iFormulaBody = "Formula.13";
			formula13.Rename(ref iFormulaBody);
			part.Update();
			Factory shapeFactory = part.ShapeFactory;
			array3 = new object[2] { reference4, reference5 };
			object[] arguments11 = array3;
			array2 = new bool[2] { true, true };
			object obj11 = NewLateBinding.LateGet(shapeFactory, null, "AddNewRibFromRef", arguments11, null, null, array2);
			if (array2[0])
			{
				reference4 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference5 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			Rib rib = (Rib)obj11;
			CatiaCompat.NormalizeFeature(rib, "Rib");
			reference3 = part.CreateReferenceFromObject(hybridShapeCircleCtrRad);
			rib.SetProfileElement(reference3);
			HybridShapes hybridShapes3 = hybridShapes;
			iIndex = "Join.1";
			hybridShapeAssemble = (HybridShapeAssemble)CatiaCompat.GetHybridShape(hybridShapes3, ref iIndex);
			reference4 = part.CreateReferenceFromObject(hybridShapeAssemble);
			rib.CenterCurveElement = reference4;
			AnyObject planeXY2 = originElements.PlaneXY;
			reference5 = part.CreateReferenceFromObject(planeXY2);
			rib.PullingDirElement = reference5;
			part.Update();
			Part part4 = part;
			iFormulaBody = "";
			Reference reference15 = part4.CreateReferenceFromName(ref iFormulaBody);
			array3 = new object[2] { reference15, 1 };
			object[] arguments12 = array3;
			array2 = new bool[2] { true, false };
			object obj12 = NewLateBinding.LateGet(shapeFactory, null, "AddNewSplit", arguments12, null, null, array2);
			if (array2[0])
			{
				reference15 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			Split split = (Split)obj12;
			CatiaCompat.NormalizeFeature(split, "Split");
			Reference surface = part.CreateReferenceFromObject(hybridShapePlaneOffset);
			split.Surface = surface;
			part.Update();
			Part part5 = part;
			iFormulaBody = "";
			Reference reference16 = part5.CreateReferenceFromName(ref iFormulaBody);
			array3 = new object[2] { reference16, 0 };
			object[] arguments13 = array3;
			array2 = new bool[2] { true, false };
			object obj13 = NewLateBinding.LateGet(shapeFactory, null, "AddNewSplit", arguments13, null, null, array2);
			if (array2[0])
			{
				reference16 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			Split split2 = (Split)obj13;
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
			planeXY2 = originElements.PlaneYZ;
			selection.Add(planeXY2);
			AnyObject planeZX = originElements.PlaneZX;
			selection.Add(planeZX);
			bodies = part.Bodies;
			Bodies bodies3 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies3, ref iIndex);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes4 = hybridShapes;
			iIndex = "Point.1";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes4, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapePointCoord.Parent;
			string name = hybridShapePointCoord.Name;
			selection.Add(hybridShapePointCoord);
			HybridShapes hybridShapes5 = hybridShapes;
			iIndex = "Line.1";
			hybridShapeLinePtDir = (HybridShapeLinePtDir)CatiaCompat.GetHybridShape(hybridShapes5, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapeLinePtDir.Parent;
			string name2 = hybridShapeLinePtDir.Name;
			selection.Add(hybridShapeLinePtDir);
			HybridShapes hybridShapes6 = hybridShapes;
			iIndex = "Point.2";
			hybridShapePointCoord2 = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes6, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapePointCoord2.Parent;
			string name3 = hybridShapePointCoord2.Name;
			selection.Add(hybridShapePointCoord2);
			HybridShapes hybridShapes7 = hybridShapes;
			iIndex = "Helix.1";
			hybridShapeHelix = (HybridShapeHelix)CatiaCompat.GetHybridShape(hybridShapes7, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapeHelix.Parent;
			string name4 = hybridShapeHelix.Name;
			selection.Add(hybridShapeHelix);
			HybridShapes hybridShapes8 = hybridShapes;
			iIndex = "Helix.2";
			hybridShapeHelix2 = (HybridShapeHelix)CatiaCompat.GetHybridShape(hybridShapes8, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapeHelix2.Parent;
			string name5 = hybridShapeHelix2.Name;
			selection.Add(hybridShapeHelix2);
			HybridShapes hybridShapes9 = hybridShapes;
			iIndex = "Helix.3";
			hybridShapeHelix3 = (HybridShapeHelix)CatiaCompat.GetHybridShape(hybridShapes9, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapeHelix3.Parent;
			string name6 = hybridShapeHelix3.Name;
			selection.Add(hybridShapeHelix3);
			HybridShapes hybridShapes10 = hybridShapes;
			iIndex = "Helix.4";
			hybridShapeHelix4 = (HybridShapeHelix)CatiaCompat.GetHybridShape(hybridShapes10, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapeHelix4.Parent;
			string name7 = hybridShapeHelix4.Name;
			selection.Add(hybridShapeHelix4);
			HybridShapes hybridShapes11 = hybridShapes;
			iIndex = "Join.1";
			hybridShapeAssemble = (HybridShapeAssemble)CatiaCompat.GetHybridShape(hybridShapes11, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapeAssemble.Parent;
			string name8 = hybridShapeAssemble.Name;
			selection.Add(hybridShapeAssemble);
			HybridShapes hybridShapes12 = hybridShapes;
			iIndex = "Plane.1";
			hybridShapePlaneOffset = (HybridShapePlaneOffset)CatiaCompat.GetHybridShape(hybridShapes12, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapePlaneOffset.Parent;
			string name9 = hybridShapePlaneOffset.Name;
			selection.Add(hybridShapePlaneOffset);
			HybridShapes hybridShapes13 = hybridShapes;
			iIndex = "Plane.2";
			hybridShapePlaneOffset2 = (HybridShapePlaneOffset)CatiaCompat.GetHybridShape(hybridShapes13, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapePlaneOffset2.Parent;
			string name10 = hybridShapePlaneOffset2.Name;
			selection.Add(hybridShapePlaneOffset2);
			visProperties = (VisPropertySet)visProperties.Parent;
			string name11 = visProperties.Name;
			string name12 = visProperties.Name;
			visProperties.SetShow(CatVisPropertyShow.catVisPropertyNoShowAttr);
			selection.Clear();
		}
	}
}
