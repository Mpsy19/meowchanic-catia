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
	internal sealed class ModuleSprocket1Creator
	{
		public static void Sprocket1Creator()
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
			Document activeDocument = application.ActiveDocument;
			Product product = (Product)NewLateBinding.LateGet(activeDocument, null, "Product", new object[0], null, null, null);
			Products products = product.Products;
			string iDocumenType = "Part";
			string iPartNumber = "";
			Product product2 = products.AddNewComponent(ref iDocumenType, ref iPartNumber);
			Documents documents = application.Documents;
			Documents documents2 = documents;
			object iIndex = "Part1.CATPart";
			Document document = documents2.Item(ref iIndex);
			Document document2 = document;
			iPartNumber = "Part1";
			product = (Product)document2.GetItem(ref iPartNumber);
			Product product3 = product;
			iPartNumber = "Sprocket-1";
			product3.set_PartNumber(ref iPartNumber);
			documents = application.Documents;
			Documents documents3 = documents;
			iIndex = "Sprocket-1.CATPart";
			document = documents3.Item(ref iIndex);
			documents = application.Documents;
			Part part = (Part)NewLateBinding.LateGet(document, null, "Part", new object[0], null, null, null);
			Parameters parameters = part.Parameters;
			Parameters parameters2 = parameters;
			iPartNumber = "";
			iDocumenType = "LENGTH";
			Length length = (Length)parameters2.CreateDimension(ref iPartNumber, ref iDocumenType, 0.0);
			Length length2 = length;
			iPartNumber = "P";
			length2.Rename(ref iPartNumber);
			length.Value = Convert.ToDouble(Conversions.ToDecimal(MyProject.Forms.SPF1.TextBoxSprocketMechanismPitch.Text));
			Parameters parameters3 = part.Parameters;
			Parameters parameters4 = parameters3;
			iPartNumber = "";
			iDocumenType = "LENGTH";
			Length length3 = (Length)parameters4.CreateDimension(ref iPartNumber, ref iDocumenType, 0.0);
			Length length4 = length3;
			iPartNumber = "Dr";
			length4.Rename(ref iPartNumber);
			length3.Value = Conversions.ToDouble(MyProject.Forms.SPF1.TextBoxRollDia.Text);
			Parameters parameters5 = part.Parameters;
			iPartNumber = "";
			iDocumenType = "LENGTH";
			Length length5 = (Length)parameters5.CreateDimension(ref iPartNumber, ref iDocumenType, 0.0);
			iPartNumber = "B";
			length5.Rename(ref iPartNumber);
			length5.Value = Conversions.ToDouble(MyProject.Forms.SPF1.TextBoxThick.Text);
			Parameters parameters6 = part.Parameters;
			iPartNumber = "";
			IntParam intParam = parameters6.CreateInteger(ref iPartNumber, 0);
			IntParam intParam2 = intParam;
			iPartNumber = "Z";
			intParam2.Rename(ref iPartNumber);
			intParam.Value = Conversions.ToInteger(MyProject.Forms.SPF1.TextBoxSprocket1teethNo.Text);
			part = (Part)NewLateBinding.LateGet(document, null, "Part", new object[0], null, null, null);
			parameters = part.Parameters;
			Parameters parameters7 = parameters;
			iPartNumber = "";
			iDocumenType = "LENGTH";
			length = (Length)parameters7.CreateDimension(ref iPartNumber, ref iDocumenType, 0.0);
			Length length6 = length;
			iPartNumber = "BoreDia";
			length6.Rename(ref iPartNumber);
			length.Value = Conversions.ToDouble(MyProject.Forms.SPF1.TextBoxBoreDiaZ1.Text);
			Parameters parameters8 = part.Parameters;
			iPartNumber = "";
			iDocumenType = "ANGLE";
			Angle angle = (Angle)parameters8.CreateDimension(ref iPartNumber, ref iDocumenType, 0.0);
			Angle angle2 = angle;
			iPartNumber = "delta";
			angle2.Rename(ref iPartNumber);
			Relations relations = part.Relations;
			Relations relations2 = relations;
			iPartNumber = "Formula.1";
			iDocumenType = "";
			Angle iOutputParameter = angle;
			string iFormulaBody = "140deg-90deg/Z ";
			Formula formula = CatiaCompat.CreateFormula(relations2, ref iPartNumber, ref iDocumenType, iOutputParameter, ref iFormulaBody);
			Formula formula2 = formula;
			iFormulaBody = "Formula.1";
			formula2.Rename(ref iFormulaBody);
			Parameters parameters9 = part.Parameters;
			iFormulaBody = "";
			iPartNumber = "LENGTH";
			Length length7 = (Length)parameters9.CreateDimension(ref iFormulaBody, ref iPartNumber, 0.0);
			iFormulaBody = "Dd";
			length7.Rename(ref iFormulaBody);
			Relations relations3 = part.Relations;
			Relations relations4 = relations3;
			iFormulaBody = "Formula.2";
			iPartNumber = "";
			iDocumenType = "P /sin(180deg/Z )";
			Formula formula3 = CatiaCompat.CreateFormula(relations4, ref iFormulaBody, ref iPartNumber, length7, ref iDocumenType);
			Formula formula4 = formula3;
			iFormulaBody = "Formula.2";
			formula4.Rename(ref iFormulaBody);
			Parameters parameters10 = part.Parameters;
			iFormulaBody = "";
			iPartNumber = "LENGTH";
			Length length8 = (Length)parameters10.CreateDimension(ref iFormulaBody, ref iPartNumber, 0.0);
			iFormulaBody = "Di";
			length8.Rename(ref iFormulaBody);
			Relations relations5 = part.Relations;
			iFormulaBody = "Formula.3";
			iPartNumber = "";
			iDocumenType = "Dd -Dr ";
			Formula formula5 = CatiaCompat.CreateFormula(relations5, ref iFormulaBody, ref iPartNumber, length8, ref iDocumenType);
			iFormulaBody = "Formula.3";
			formula5.Rename(ref iFormulaBody);
			Parameters parameters11 = part.Parameters;
			iFormulaBody = "";
			iPartNumber = "LENGTH";
			Length length9 = (Length)parameters11.CreateDimension(ref iFormulaBody, ref iPartNumber, 0.0);
			iFormulaBody = "De";
			length9.Rename(ref iFormulaBody);
			Relations relations6 = part.Relations;
			iFormulaBody = "Formula.4";
			iPartNumber = "";
			iDocumenType = "Dd +1.25*P -Dr ";
			Formula formula6 = CatiaCompat.CreateFormula(relations6, ref iFormulaBody, ref iPartNumber, length9, ref iDocumenType);
			iFormulaBody = "Formula.4";
			formula6.Rename(ref iFormulaBody);
			Parameters parameters12 = part.Parameters;
			iFormulaBody = "";
			iPartNumber = "LENGTH";
			Length length10 = (Length)parameters12.CreateDimension(ref iFormulaBody, ref iPartNumber, 0.0);
			iFormulaBody = "R1";
			length10.Rename(ref iFormulaBody);
			Relations relations7 = part.Relations;
			iFormulaBody = "Formula.5";
			iPartNumber = "";
			iDocumenType = "0.505*Dr ";
			Formula formula7 = CatiaCompat.CreateFormula(relations7, ref iFormulaBody, ref iPartNumber, length10, ref iDocumenType);
			iFormulaBody = "Formula.5";
			formula7.Rename(ref iFormulaBody);
			Parameters parameters13 = part.Parameters;
			iFormulaBody = "";
			iPartNumber = "LENGTH";
			Length length11 = (Length)parameters13.CreateDimension(ref iFormulaBody, ref iPartNumber, 0.0);
			iFormulaBody = "R2";
			length11.Rename(ref iFormulaBody);
			Relations relations8 = part.Relations;
			iFormulaBody = "Formula.6";
			iPartNumber = "";
			iDocumenType = "0.12*Dr *(Z +2)";
			Formula formula8 = CatiaCompat.CreateFormula(relations8, ref iFormulaBody, ref iPartNumber, length11, ref iDocumenType);
			iFormulaBody = "Formula.6";
			formula8.Rename(ref iFormulaBody);
			Parameters parameters14 = part.Parameters;
			iFormulaBody = "";
			iPartNumber = "LENGTH";
			Length length12 = (Length)parameters14.CreateDimension(ref iFormulaBody, ref iPartNumber, 0.0);
			iFormulaBody = "R3";
			length12.Rename(ref iFormulaBody);
			Relations relations9 = part.Relations;
			iFormulaBody = "Formula.7";
			iPartNumber = "";
			iDocumenType = "P ";
			Formula formula9 = CatiaCompat.CreateFormula(relations9, ref iFormulaBody, ref iPartNumber, length12, ref iDocumenType);
			iFormulaBody = "Formula.7";
			formula9.Rename(ref iFormulaBody);
			Parameters parameters15 = part.Parameters;
			iFormulaBody = "";
			iPartNumber = "LENGTH";
			Length length13 = (Length)parameters15.CreateDimension(ref iFormulaBody, ref iPartNumber, 0.0);
			iFormulaBody = "f";
			length13.Rename(ref iFormulaBody);
			Relations relations10 = part.Relations;
			iFormulaBody = "Formula.9";
			iPartNumber = "";
			iDocumenType = "0.12*P ";
			Formula formula10 = CatiaCompat.CreateFormula(relations10, ref iFormulaBody, ref iPartNumber, length13, ref iDocumenType);
			iFormulaBody = "Formula.9";
			formula10.Rename(ref iFormulaBody);
			part = (Part)NewLateBinding.LateGet(document, null, "Part", new object[0], null, null, null);
			Factory hybridShapeFactory = part.HybridShapeFactory;
			HybridShapePointCoord hybridShapePointCoord = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 0.0, 0.0, 0.0 }, null, null, null);
			Bodies bodies = part.Bodies;
			Bodies bodies2 = bodies;
			iIndex = "PartBody";
			Body body = CatiaCompat.GetBody(bodies2, ref iIndex);
			body.InsertHybridShape(hybridShapePointCoord);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord, "Point");
			part.InWorkObject = hybridShapePointCoord;
			Reference reference = part.CreateReferenceFromObject(hybridShapePointCoord);
			OriginElements originElements = part.OriginElements;
			AnyObject planeXY = originElements.PlaneXY;
			Reference reference2 = part.CreateReferenceFromObject(planeXY);
			Factory instance = hybridShapeFactory;
			object[] array = new object[4] { reference, reference2, false, 20.0 };
			object[] arguments = array;
			bool[] array2 = new bool[4] { true, true, false, false };
			object obj = NewLateBinding.LateGet(instance, null, "AddNewCircleCtrRad", arguments, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(Reference));
			}
			HybridShapeCircleCtrRad hybridShapeCircleCtrRad = (HybridShapeCircleCtrRad)obj;
			CatiaCompat.SetLimitation(hybridShapeCircleCtrRad, 1);
			body.InsertHybridShape(hybridShapeCircleCtrRad);
			CatiaCompat.NormalizeFeature(hybridShapeCircleCtrRad, "Circle");
			part.InWorkObject = hybridShapeCircleCtrRad;
			document = application.ActiveDocument;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters16 = parameters;
			iIndex = "PartBody\\Circle.1\\Radius";
			length = (Length)CatiaCompat.GetParameter(parameters16, ref iIndex);
			Relations relations11 = relations;
			iFormulaBody = "Formula.10";
			iPartNumber = "";
			Length iOutputParameter2 = length;
			iDocumenType = "De /2 ";
			formula = CatiaCompat.CreateFormula(relations11, ref iFormulaBody, ref iPartNumber, iOutputParameter2, ref iDocumenType);
			Formula formula11 = formula;
			iFormulaBody = "Formula.10";
			formula11.Rename(ref iFormulaBody);
			Factory shapeFactory = part.ShapeFactory;
			bodies = part.Bodies;
			Bodies bodies3 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies3, ref iIndex);
			HybridShapes hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes2 = hybridShapes;
			iIndex = "Circle.1";
			hybridShapeCircleCtrRad = (HybridShapeCircleCtrRad)CatiaCompat.GetHybridShape(hybridShapes2, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeCircleCtrRad);
			Factory instance2 = shapeFactory;
			object[] array3 = new object[2] { reference, 20.0 };
			object[] arguments2 = array3;
			array2 = new bool[2] { true, false };
			object obj2 = NewLateBinding.LateGet(instance2, null, "AddNewPadFromRef", arguments2, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			Pad pad = (Pad)obj2;
			CatiaCompat.NormalizeFeature(pad, "Pad");
			pad.IsSymmetric = true;
			relations3 = part.Relations;
			Limit firstLimit = pad.FirstLimit;
			length3 = firstLimit.Dimension;
			Relations relations12 = relations3;
			iFormulaBody = "Formula.11";
			iPartNumber = "";
			Length iOutputParameter3 = length3;
			iDocumenType = "B /2";
			formula3 = CatiaCompat.CreateFormula(relations12, ref iFormulaBody, ref iPartNumber, iOutputParameter3, ref iDocumenType);
			Formula formula12 = formula3;
			iFormulaBody = "Formula.11";
			formula12.Rename(ref iFormulaBody);
			hybridShapeFactory = part.HybridShapeFactory;
			hybridShapePointCoord = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 0.0, 0.0, 0.0 }, null, null, null);
			bodies = part.Bodies;
			Bodies bodies4 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies4, ref iIndex);
			body.InsertHybridShape(hybridShapePointCoord);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord, "Point");
			part.InWorkObject = hybridShapePointCoord;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters17 = parameters;
			iIndex = "PartBody\\Point.2\\X";
			length = (Length)CatiaCompat.GetParameter(parameters17, ref iIndex);
			Relations relations13 = relations;
			iFormulaBody = "Formula.12";
			iPartNumber = "";
			Length iOutputParameter4 = length;
			iDocumenType = "Dd /2";
			formula = CatiaCompat.CreateFormula(relations13, ref iFormulaBody, ref iPartNumber, iOutputParameter4, ref iDocumenType);
			Formula formula13 = formula;
			iFormulaBody = "Formula.12";
			formula13.Rename(ref iFormulaBody);
			reference = part.CreateReferenceFromObject(hybridShapePointCoord);
			originElements = part.OriginElements;
			planeXY = originElements.PlaneXY;
			reference2 = part.CreateReferenceFromObject(planeXY);
			Factory instance3 = hybridShapeFactory;
			array3 = new object[6] { reference, reference2, false, 20.0, 112.8125, 247.1875 };
			object[] arguments3 = array3;
			array2 = new bool[6] { true, true, false, false, false, false };
			object obj3 = NewLateBinding.LateGet(instance3, null, "AddNewCircleCtrRadWithAngles", arguments3, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeCircleCtrRad = (HybridShapeCircleCtrRad)obj3;
			CatiaCompat.SetLimitation(hybridShapeCircleCtrRad, 0);
			body.InsertHybridShape(hybridShapeCircleCtrRad);
			CatiaCompat.NormalizeFeature(hybridShapeCircleCtrRad, "Circle");
			part.InWorkObject = hybridShapeCircleCtrRad;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters18 = parameters;
			iIndex = "PartBody\\Circle.2\\Radius";
			length = (Length)CatiaCompat.GetParameter(parameters18, ref iIndex);
			Relations relations14 = relations;
			iFormulaBody = "Formula.14";
			iPartNumber = "";
			Length iOutputParameter5 = length;
			iDocumenType = "Dr /2 ";
			formula = CatiaCompat.CreateFormula(relations14, ref iFormulaBody, ref iPartNumber, iOutputParameter5, ref iDocumenType);
			Formula formula14 = formula;
			iFormulaBody = "Formula.14";
			formula14.Rename(ref iFormulaBody);
			HybridShapes hybridShapes3 = hybridShapes;
			iIndex = "Point.1";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes3, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapePointCoord);
			originElements = part.OriginElements;
			planeXY = originElements.PlaneXY;
			reference2 = part.CreateReferenceFromObject(planeXY);
			Factory instance4 = hybridShapeFactory;
			array3 = new object[4] { reference, reference2, false, 20.0 };
			object[] arguments4 = array3;
			array2 = new bool[4] { true, true, false, false };
			object obj4 = NewLateBinding.LateGet(instance4, null, "AddNewCircleCtrRad", arguments4, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeCircleCtrRad = (HybridShapeCircleCtrRad)obj4;
			CatiaCompat.SetLimitation(hybridShapeCircleCtrRad, 1);
			body.InsertHybridShape(hybridShapeCircleCtrRad);
			CatiaCompat.NormalizeFeature(hybridShapeCircleCtrRad, "Circle");
			part.InWorkObject = hybridShapeCircleCtrRad;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters19 = parameters;
			iIndex = "PartBody\\Circle.3\\Radius";
			length = (Length)CatiaCompat.GetParameter(parameters19, ref iIndex);
			Relations relations15 = relations;
			iFormulaBody = "Formula.15";
			iPartNumber = "";
			Length iOutputParameter6 = length;
			iDocumenType = "De/2 ";
			formula = CatiaCompat.CreateFormula(relations15, ref iFormulaBody, ref iPartNumber, iOutputParameter6, ref iDocumenType);
			Formula formula15 = formula;
			iFormulaBody = "Formula.15";
			formula15.Rename(ref iFormulaBody);
			hybridShapeFactory = part.HybridShapeFactory;
			bodies = part.Bodies;
			Bodies bodies5 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies5, ref iIndex);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes4 = hybridShapes;
			iIndex = "Circle.2";
			hybridShapeCircleCtrRad = (HybridShapeCircleCtrRad)CatiaCompat.GetHybridShape(hybridShapes4, ref iIndex);
			Part part2 = part;
			iFormulaBody = "BorderFVertex:(BEdge:(Brp:(GSMCircle.2;1);None:(Limits1:();Limits2:();+1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			reference = part2.CreateReferenceFromBRepName(ref iFormulaBody, hybridShapeCircleCtrRad);
			reference2 = part.CreateReferenceFromObject(hybridShapeCircleCtrRad);
			originElements = part.OriginElements;
			planeXY = originElements.PlaneXY;
			Reference reference3 = part.CreateReferenceFromObject(planeXY);
			Factory instance5 = hybridShapeFactory;
			array3 = new object[6] { reference, reference2, reference3, 22.248, -1, -1 };
			object[] arguments5 = array3;
			array2 = new bool[6] { true, true, true, false, false, false };
			object obj5 = NewLateBinding.LateGet(instance5, null, "AddNewCircleBitangentRadius", arguments5, null, null, array2);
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
			HybridShapeCircleBitangentRadius hybridShapeCircleBitangentRadius = (HybridShapeCircleBitangentRadius)obj5;
			CatiaCompat.SafeLateSet(hybridShapeCircleBitangentRadius, "DiscriminationIndex", 1);
			CatiaCompat.SafeLateSet(hybridShapeCircleBitangentRadius, "BeginOfCircle", 1);
			CatiaCompat.SafeLateSet(hybridShapeCircleBitangentRadius, "TangentOrientation1", -1);
			CatiaCompat.SafeLateSet(hybridShapeCircleBitangentRadius, "TangentOrientation2", -1);
			CatiaCompat.SetLimitation(hybridShapeCircleBitangentRadius, 1);
			CatiaCompat.SafeLateSet(hybridShapeCircleBitangentRadius, "TrimMode", 0);
			body.InsertHybridShape(hybridShapeCircleBitangentRadius);
			CatiaCompat.NormalizeFeature(hybridShapeCircleBitangentRadius, "Circle");
			part.InWorkObject = hybridShapeCircleBitangentRadius;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters20 = parameters;
			iIndex = "PartBody\\Circle.4\\Radius";
			length = (Length)CatiaCompat.GetParameter(parameters20, ref iIndex);
			Relations relations16 = relations;
			iFormulaBody = "Formula.26";
			iPartNumber = "";
			Length iOutputParameter7 = length;
			iDocumenType = "R2 ";
			formula = CatiaCompat.CreateFormula(relations16, ref iFormulaBody, ref iPartNumber, iOutputParameter7, ref iDocumenType);
			Formula formula16 = formula;
			iFormulaBody = "Formula.26";
			formula16.Rename(ref iFormulaBody);
			hybridShapeFactory = part.HybridShapeFactory;
			bodies = part.Bodies;
			Bodies bodies6 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies6, ref iIndex);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes5 = hybridShapes;
			iIndex = "Circle.4";
			hybridShapeCircleBitangentRadius = (HybridShapeCircleBitangentRadius)CatiaCompat.GetHybridShape(hybridShapes5, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeCircleBitangentRadius);
			HybridShapes hybridShapes6 = hybridShapes;
			iIndex = "Circle.3";
			hybridShapeCircleCtrRad = (HybridShapeCircleCtrRad)CatiaCompat.GetHybridShape(hybridShapes6, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapeCircleCtrRad);
			HybridShapeSplit hybridShapeSplit;
			if (CatiaCompat.GetCatiaRelease(application) >= 28)
			{
				Factory instance6 = hybridShapeFactory;
				array3 = new object[3] { reference, reference2, -1 };
				object[] arguments6 = array3;
				array2 = new bool[3] { true, true, false };
				object obj6 = NewLateBinding.LateGet(instance6, null, "AddNewHybridSplit", arguments6, null, null, array2);
				if (array2[0])
				{
					reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
				}
				if (array2[1])
				{
					reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
				}
				hybridShapeSplit = (HybridShapeSplit)obj6;
			}
			else
			{
				Factory instance7 = hybridShapeFactory;
				array3 = new object[3] { reference, reference2, 1 };
				object[] arguments7 = array3;
				array2 = new bool[3] { true, true, false };
				object obj7 = NewLateBinding.LateGet(instance7, null, "AddNewHybridSplit", arguments7, null, null, array2);
				if (array2[0])
				{
					reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
				}
				if (array2[1])
				{
					reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
				}
				hybridShapeSplit = (HybridShapeSplit)obj7;
			}
			Factory instance8 = hybridShapeFactory;
			array3 = new object[2] { reference, 0 };
			object[] arguments8 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance8, null, "GSMVisibility", arguments8, null, null, array2, true);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			body.InsertHybridShape(hybridShapeSplit);
			CatiaCompat.NormalizeFeature(hybridShapeSplit, "Split");
			part.InWorkObject = hybridShapeSplit;
			reference3 = part.CreateReferenceFromObject(hybridShapeSplit);
			HybridShapes hybridShapes7 = hybridShapes;
			iIndex = "Circle.2";
			HybridShapeCircleCtrRad iObject = (HybridShapeCircleCtrRad)CatiaCompat.GetHybridShape(hybridShapes7, ref iIndex);
			Reference reference4 = part.CreateReferenceFromObject(iObject);
			Factory instance9 = hybridShapeFactory;
			array3 = new object[3] { reference3, reference4, -1 };
			object[] arguments9 = array3;
			array2 = new bool[3] { true, true, false };
			object obj8 = NewLateBinding.LateGet(instance9, null, "AddNewHybridSplit", arguments9, null, null, array2);
			if (array2[0])
			{
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference4 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeSplit hybridShapeSplit2 = (HybridShapeSplit)obj8;
			Factory instance10 = hybridShapeFactory;
			array3 = new object[2] { reference3, 0 };
			object[] arguments10 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance10, null, "GSMVisibility", arguments10, null, null, array2, true);
			if (array2[0])
			{
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			body.InsertHybridShape(hybridShapeSplit2);
			CatiaCompat.NormalizeFeature(hybridShapeSplit2, "Split");
			part.InWorkObject = hybridShapeSplit2;
			Reference reference5 = part.CreateReferenceFromObject(hybridShapeSplit2);
			originElements = part.OriginElements;
			planeXY = originElements.PlaneZX;
			Reference reference6 = part.CreateReferenceFromObject(planeXY);
			Factory instance11 = hybridShapeFactory;
			array3 = new object[2] { reference5, reference6 };
			object[] arguments11 = array3;
			array2 = new bool[2] { true, true };
			object obj9 = NewLateBinding.LateGet(instance11, null, "AddNewSymmetry", arguments11, null, null, array2);
			if (array2[0])
			{
				reference5 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference6 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeSymmetry hybridShapeSymmetry = (HybridShapeSymmetry)obj9;
			hybridShapeSymmetry.VolumeResult = false;
			body.InsertHybridShape(hybridShapeSymmetry);
			CatiaCompat.NormalizeFeature(hybridShapeSymmetry, "Symmetry");
			part.InWorkObject = hybridShapeSymmetry;
			Reference reference7 = part.CreateReferenceFromObject(hybridShapeSplit2);
			Reference reference8 = part.CreateReferenceFromObject(iObject);
			Factory instance12 = hybridShapeFactory;
			array3 = new object[2] { reference7, reference8 };
			object[] arguments12 = array3;
			array2 = new bool[2] { true, true };
			object obj10 = NewLateBinding.LateGet(instance12, null, "AddNewJoin", arguments12, null, null, array2);
			if (array2[0])
			{
				reference7 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference8 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeAssemble hybridShapeAssemble = (HybridShapeAssemble)obj10;
			Reference iElement = part.CreateReferenceFromObject(hybridShapeSymmetry);
			hybridShapeAssemble.AddElement(iElement);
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
			Reference reference9 = part.CreateReferenceFromObject(hybridShapeCircleCtrRad);
			Reference reference10 = part.CreateReferenceFromObject(hybridShapeAssemble);
			Factory instance13 = hybridShapeFactory;
			array3 = new object[3] { reference9, reference10, 1 };
			object[] arguments13 = array3;
			array2 = new bool[3] { true, true, false };
			object obj11 = NewLateBinding.LateGet(instance13, null, "AddNewHybridSplit", arguments13, null, null, array2);
			if (array2[0])
			{
				reference9 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference10 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeSplit hybridShapeSplit3 = (HybridShapeSplit)obj11;
			Factory instance14 = hybridShapeFactory;
			array3 = new object[2] { reference9, 0 };
			object[] arguments14 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance14, null, "GSMVisibility", arguments14, null, null, array2, true);
			if (array2[0])
			{
				reference9 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			body.InsertHybridShape(hybridShapeSplit3);
			CatiaCompat.NormalizeFeature(hybridShapeSplit3, "Split");
			part.InWorkObject = hybridShapeSplit3;
			Reference reference11 = part.CreateReferenceFromObject(hybridShapeSplit3);
			Reference reference12 = part.CreateReferenceFromObject(hybridShapeAssemble);
			Factory instance15 = hybridShapeFactory;
			array3 = new object[2] { reference11, reference12 };
			object[] arguments15 = array3;
			array2 = new bool[2] { true, true };
			object obj12 = NewLateBinding.LateGet(instance15, null, "AddNewJoin", arguments15, null, null, array2);
			if (array2[0])
			{
				reference11 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference12 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeAssemble hybridShapeAssemble2 = (HybridShapeAssemble)obj12;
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
			hybridShapeFactory = part.HybridShapeFactory;
			hybridShapePointCoord = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 0.0, 0.0, 0.0 }, null, null, null);
			bodies = part.Bodies;
			Bodies bodies7 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies7, ref iIndex);
			body.InsertHybridShape(hybridShapePointCoord);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord, "Point");
			part.InWorkObject = hybridShapePointCoord;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters21 = parameters;
			iIndex = "PartBody\\Point.3\\Z";
			length = (Length)CatiaCompat.GetParameter(parameters21, ref iIndex);
			Relations relations17 = relations;
			iFormulaBody = "Formula.18";
			iPartNumber = "";
			Length iOutputParameter8 = length;
			iDocumenType = "B /2";
			formula = CatiaCompat.CreateFormula(relations17, ref iFormulaBody, ref iPartNumber, iOutputParameter8, ref iDocumenType);
			Formula formula17 = formula;
			iFormulaBody = "Formula.18";
			formula17.Rename(ref iFormulaBody);
			reference = part.CreateReferenceFromObject(hybridShapePointCoord);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes8 = hybridShapes;
			iIndex = "Point.1";
			HybridShapePointCoord iObject2 = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes8, ref iIndex);
			reference2 = part.CreateReferenceFromObject(iObject2);
			Factory instance16 = hybridShapeFactory;
			array3 = new object[2] { reference, reference2 };
			object[] arguments16 = array3;
			array2 = new bool[2] { true, true };
			object obj13 = NewLateBinding.LateGet(instance16, null, "AddNewLinePtPt", arguments16, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeLinePtPt hybridShapeLinePtPt = (HybridShapeLinePtPt)obj13;
			body.InsertHybridShape(hybridShapeLinePtPt);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt, "Line");
			part.InWorkObject = hybridShapeLinePtPt;
			shapeFactory = part.ShapeFactory;
			Part part3 = part;
			iFormulaBody = "";
			reference3 = part3.CreateReferenceFromName(ref iFormulaBody);
			Factory instance17 = shapeFactory;
			array3 = new object[2] { reference3, 20.0 };
			object[] arguments17 = array3;
			array2 = new bool[2] { true, false };
			object obj14 = NewLateBinding.LateGet(instance17, null, "AddNewPocketFromRef", arguments17, null, null, array2);
			if (array2[0])
			{
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			Pocket pocket = (Pocket)obj14;
			CatiaCompat.NormalizeFeature(pocket, "Pocket");
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes9 = hybridShapes;
			iIndex = "Join.2";
			hybridShapeAssemble = (HybridShapeAssemble)CatiaCompat.GetHybridShape(hybridShapes9, ref iIndex);
			reference4 = part.CreateReferenceFromObject(hybridShapeAssemble);
			pocket.SetProfileElement(reference4);
			reference5 = part.CreateReferenceFromObject(hybridShapeAssemble);
			pocket.SetProfileElement(reference5);
			firstLimit = pocket.FirstLimit;
			firstLimit.LimitMode = CatLimitMode.catUpToLastLimit;
			Limit secondLimit = pocket.SecondLimit;
			secondLimit.LimitMode = CatLimitMode.catUpToLastLimit;
			shapeFactory = part.ShapeFactory;
			Shapes shapes = body.Shapes;
			Shapes shapes2 = shapes;
			iIndex = "Pocket.1";
			pocket = (Pocket)CatiaCompat.GetShape(shapes2, ref iIndex);
			Part part4 = part;
			iFormulaBody = "";
			reference = part4.CreateReferenceFromName(ref iFormulaBody);
			Part part5 = part;
			iFormulaBody = "";
			reference2 = part5.CreateReferenceFromName(ref iFormulaBody);
			Factory instance18 = shapeFactory;
			array3 = new object[12]
			{
				pocket, 1, 2, 20.0, 45.0, 1, 1, reference, reference2, true,
				0.0, true
			};
			object[] arguments18 = array3;
			array2 = new bool[12]
			{
				true, false, false, false, false, false, false, true, true, false,
				false, false
			};
			object obj15 = NewLateBinding.LateGet(instance18, null, "AddNewCircPattern", arguments18, null, null, array2);
			if (array2[0])
			{
				pocket = (Pocket)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Pocket));
			}
			if (array2[7])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[7]), typeof(Reference));
			}
			if (array2[8])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[8]), typeof(Reference));
			}
			CircPattern circPattern = (CircPattern)obj15;
			CatiaCompat.NormalizeFeature(circPattern, "CircPattern");
			CatCircularPatternParameters circularPatternParameters = default(CatCircularPatternParameters);
			circPattern.CircularPatternParameters = circularPatternParameters;
			bodies = part.Bodies;
			Bodies bodies8 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies8, ref iIndex);
			shapes = body.Shapes;
			Shapes shapes3 = shapes;
			iIndex = "Pocket.1";
			pocket = (Pocket)CatiaCompat.GetShape(shapes3, ref iIndex);
			circPattern.ItemToCopy = pocket;
			relations = part.Relations;
			AngularRepartition angularRepartition = circPattern.AngularRepartition;
			intParam = angularRepartition.InstancesCount;
			Relations relations18 = relations;
			iFormulaBody = "Formula.19";
			iPartNumber = "";
			IntParam iOutputParameter9 = intParam;
			iDocumenType = "Z ";
			formula = CatiaCompat.CreateFormula(relations18, ref iFormulaBody, ref iPartNumber, iOutputParameter9, ref iDocumenType);
			Formula formula18 = formula;
			iFormulaBody = "Formula.19";
			formula18.Rename(ref iFormulaBody);
			relations3 = part.Relations;
			AngularRepartition angularRepartition2 = circPattern.AngularRepartition;
			angle = angularRepartition2.AngularSpacing;
			Relations relations19 = relations3;
			iFormulaBody = "Formula.20";
			iPartNumber = "";
			Angle iOutputParameter10 = angle;
			iDocumenType = "360deg/Z ";
			formula3 = CatiaCompat.CreateFormula(relations19, ref iFormulaBody, ref iPartNumber, iOutputParameter10, ref iDocumenType);
			Formula formula19 = formula3;
			iFormulaBody = "Formula.20";
			formula19.Rename(ref iFormulaBody);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes10 = hybridShapes;
			iIndex = "Line.1";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes10, ref iIndex);
			reference3 = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			circPattern.SetRotationAxis(reference3);
			hybridShapeFactory = part.HybridShapeFactory;
			hybridShapePointCoord = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 0.0, 0.0, 0.0 }, null, null, null);
			bodies = part.Bodies;
			Bodies bodies9 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies9, ref iIndex);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes11 = hybridShapes;
			iIndex = "Point.3";
			iObject2 = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes11, ref iIndex);
			reference = part.CreateReferenceFromObject(iObject2);
			hybridShapePointCoord.PtRef = reference;
			body.InsertHybridShape(hybridShapePointCoord);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord, "Point");
			part.InWorkObject = hybridShapePointCoord;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters22 = parameters;
			iIndex = "PartBody\\Point.4\\X";
			length = (Length)CatiaCompat.GetParameter(parameters22, ref iIndex);
			Relations relations20 = relations;
			iFormulaBody = "Formula.21";
			iPartNumber = "";
			Length iOutputParameter11 = length;
			iDocumenType = "De /2";
			formula = CatiaCompat.CreateFormula(relations20, ref iFormulaBody, ref iPartNumber, iOutputParameter11, ref iDocumenType);
			Formula formula20 = formula;
			iFormulaBody = "Formula.21";
			formula20.Rename(ref iFormulaBody);
			HybridShapePointCoord hybridShapePointCoord2 = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 0.0, 0.0, 0.0 }, null, null, null);
			reference2 = part.CreateReferenceFromObject(hybridShapePointCoord);
			hybridShapePointCoord2.PtRef = reference2;
			body.InsertHybridShape(hybridShapePointCoord2);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord2, "Point");
			part.InWorkObject = hybridShapePointCoord2;
			relations3 = part.Relations;
			parameters3 = part.Parameters;
			Parameters parameters23 = parameters3;
			iIndex = "PartBody\\Point.5\\Z";
			length3 = (Length)CatiaCompat.GetParameter(parameters23, ref iIndex);
			Relations relations21 = relations3;
			iFormulaBody = "Formula.22";
			iPartNumber = "";
			Length iOutputParameter12 = length3;
			iDocumenType = "-f ";
			formula3 = CatiaCompat.CreateFormula(relations21, ref iFormulaBody, ref iPartNumber, iOutputParameter12, ref iDocumenType);
			Formula formula21 = formula3;
			iFormulaBody = "Formula.22";
			formula21.Rename(ref iFormulaBody);
			reference3 = part.CreateReferenceFromObject(hybridShapePointCoord2);
			reference4 = part.CreateReferenceFromObject(hybridShapePointCoord);
			Factory instance19 = hybridShapeFactory;
			array3 = new object[2] { reference3, reference4 };
			object[] arguments19 = array3;
			array2 = new bool[2] { true, true };
			object obj16 = NewLateBinding.LateGet(instance19, null, "AddNewLinePtPt", arguments19, null, null, array2);
			if (array2[0])
			{
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference4 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeLinePtPt = (HybridShapeLinePtPt)obj16;
			body.InsertHybridShape(hybridShapeLinePtPt);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt, "Line");
			part.InWorkObject = hybridShapeLinePtPt;
			reference5 = part.CreateReferenceFromObject(hybridShapePointCoord);
			reference6 = part.CreateReferenceFromObject(iObject2);
			Factory instance20 = hybridShapeFactory;
			array3 = new object[2] { reference5, reference6 };
			object[] arguments20 = array3;
			array2 = new bool[2] { true, true };
			object obj17 = NewLateBinding.LateGet(instance20, null, "AddNewLinePtPt", arguments20, null, null, array2);
			if (array2[0])
			{
				reference5 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference6 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeLinePtPt hybridShapeLinePtPt2 = (HybridShapeLinePtPt)obj17;
			body.InsertHybridShape(hybridShapeLinePtPt2);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt2, "Line");
			part.InWorkObject = hybridShapeLinePtPt2;
			reference7 = part.CreateReferenceFromObject(hybridShapeLinePtPt2);
			reference8 = part.CreateReferenceFromObject(hybridShapePointCoord2);
			originElements = part.OriginElements;
			planeXY = originElements.PlaneZX;
			iElement = part.CreateReferenceFromObject(planeXY);
			Factory instance21 = hybridShapeFactory;
			array3 = new object[6] { reference7, reference8, iElement, 15.875, -1, 1 };
			object[] arguments21 = array3;
			array2 = new bool[6] { true, true, true, false, false, false };
			object obj18 = NewLateBinding.LateGet(instance21, null, "AddNewCircleBitangentRadius", arguments21, null, null, array2);
			if (array2[0])
			{
				reference7 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference8 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			if (array2[2])
			{
				iElement = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
			}
			hybridShapeCircleBitangentRadius = (HybridShapeCircleBitangentRadius)obj18;
			CatiaCompat.SafeLateSet(hybridShapeCircleBitangentRadius, "DiscriminationIndex", 1);
			CatiaCompat.SafeLateSet(hybridShapeCircleBitangentRadius, "BeginOfCircle", 2);
			CatiaCompat.SafeLateSet(hybridShapeCircleBitangentRadius, "TangentOrientation1", -1);
			CatiaCompat.SafeLateSet(hybridShapeCircleBitangentRadius, "TangentOrientation2", 1);
			CatiaCompat.SetLimitation(hybridShapeCircleBitangentRadius, 2);
			CatiaCompat.SafeLateSet(hybridShapeCircleBitangentRadius, "TrimMode", 0);
			body.InsertHybridShape(hybridShapeCircleBitangentRadius);
			CatiaCompat.NormalizeFeature(hybridShapeCircleBitangentRadius, "Circle");
			part.InWorkObject = hybridShapeCircleBitangentRadius;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters24 = parameters;
			iIndex = "PartBody\\Circle.5\\Radius";
			length = (Length)CatiaCompat.GetParameter(parameters24, ref iIndex);
			Relations relations22 = relations;
			iFormulaBody = "Formula.26";
			iPartNumber = "";
			Length iOutputParameter13 = length;
			iDocumenType = "P ";
			formula = CatiaCompat.CreateFormula(relations22, ref iFormulaBody, ref iPartNumber, iOutputParameter13, ref iDocumenType);
			Formula formula22 = formula;
			iFormulaBody = "Formula.26";
			formula22.Rename(ref iFormulaBody);
			document = application.ActiveDocument;
			hybridShapeFactory = part.HybridShapeFactory;
			bodies = part.Bodies;
			Bodies bodies10 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies10, ref iIndex);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes12 = hybridShapes;
			iIndex = "Circle.5";
			hybridShapeCircleBitangentRadius = (HybridShapeCircleBitangentRadius)CatiaCompat.GetHybridShape(hybridShapes12, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeCircleBitangentRadius);
			HybridShapes hybridShapes13 = hybridShapes;
			iIndex = "Line.1";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes13, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			Factory instance22 = hybridShapeFactory;
			array3 = new object[4] { reference, 360.0, 0.0, reference2 };
			object[] arguments22 = array3;
			array2 = new bool[4] { true, false, false, true };
			object obj19 = NewLateBinding.LateGet(instance22, null, "AddNewRevol", arguments22, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[3])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[3]), typeof(Reference));
			}
			HybridShapeRevol hybridShapeRevol = (HybridShapeRevol)obj19;
			body.InsertHybridShape(hybridShapeRevol);
			CatiaCompat.NormalizeFeature(hybridShapeRevol, "Revol");
			part.InWorkObject = hybridShapeRevol;
			reference3 = part.CreateReferenceFromObject(hybridShapeRevol);
			originElements = part.OriginElements;
			planeXY = originElements.PlaneXY;
			reference4 = part.CreateReferenceFromObject(planeXY);
			Factory instance23 = hybridShapeFactory;
			array3 = new object[2] { reference3, reference4 };
			object[] arguments23 = array3;
			array2 = new bool[2] { true, true };
			object obj20 = NewLateBinding.LateGet(instance23, null, "AddNewSymmetry", arguments23, null, null, array2);
			if (array2[0])
			{
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference4 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeSymmetry = (HybridShapeSymmetry)obj20;
			hybridShapeSymmetry.VolumeResult = false;
			body.InsertHybridShape(hybridShapeSymmetry);
			CatiaCompat.NormalizeFeature(hybridShapeSymmetry, "Symmetry");
			part.InWorkObject = hybridShapeSymmetry;
			shapeFactory = part.ShapeFactory;
			Part part6 = part;
			iFormulaBody = "";
			reference5 = part6.CreateReferenceFromName(ref iFormulaBody);
			Factory instance24 = shapeFactory;
			CatSplitSide catSplitSide = default(CatSplitSide);
			array3 = new object[2] { reference5, catSplitSide };
			object[] arguments24 = array3;
			array2 = new bool[2] { true, true };
			object obj21 = NewLateBinding.LateGet(instance24, null, "AddNewSplit", arguments24, null, null, array2);
			if (array2[0])
			{
				reference5 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				catSplitSide = (CatSplitSide)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(CatSplitSide));
			}
			Split split = (Split)obj21;
			CatiaCompat.NormalizeFeature(split, "Split");
			reference6 = part.CreateReferenceFromObject(hybridShapeRevol);
			split.Surface = reference6;
			Part part7 = part;
			iFormulaBody = "";
			reference7 = part7.CreateReferenceFromName(ref iFormulaBody);
			Factory instance25 = shapeFactory;
			array3 = new object[2] { reference7, catSplitSide };
			object[] arguments25 = array3;
			array2 = new bool[2] { true, true };
			object obj22 = NewLateBinding.LateGet(instance25, null, "AddNewSplit", arguments25, null, null, array2);
			if (array2[0])
			{
				reference7 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				catSplitSide = (CatSplitSide)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(CatSplitSide));
			}
			Split split2 = (Split)obj22;
			CatiaCompat.NormalizeFeature(split2, "Split");
			reference8 = part.CreateReferenceFromObject(hybridShapeSymmetry);
			split2.Surface = reference8;
			hybridShapeFactory = part.HybridShapeFactory;
			bodies = part.Bodies;
			Bodies bodies11 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies11, ref iIndex);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes14 = hybridShapes;
			iIndex = "Point.1";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes14, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapePointCoord);
			originElements = part.OriginElements;
			planeXY = originElements.PlaneXY;
			reference2 = part.CreateReferenceFromObject(planeXY);
			Factory instance26 = hybridShapeFactory;
			array3 = new object[4] { reference, reference2, false, 15.0 };
			object[] arguments26 = array3;
			array2 = new bool[4] { true, true, false, false };
			object obj23 = NewLateBinding.LateGet(instance26, null, "AddNewCircleCtrRad", arguments26, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeCircleCtrRad = (HybridShapeCircleCtrRad)obj23;
			CatiaCompat.SetLimitation(hybridShapeCircleCtrRad, 1);
			body.InsertHybridShape(hybridShapeCircleCtrRad);
			CatiaCompat.NormalizeFeature(hybridShapeCircleCtrRad, "Circle");
			part.InWorkObject = hybridShapeCircleCtrRad;
			relations = part.Relations;
			parameters3 = part.Parameters;
			Parameters parameters25 = parameters3;
			iIndex = "PartBody\\Circle.6\\Radius";
			length3 = (Length)CatiaCompat.GetParameter(parameters25, ref iIndex);
			Relations relations23 = relations;
			iFormulaBody = "Formula.24";
			iPartNumber = "";
			Length iOutputParameter14 = length3;
			iDocumenType = "BoreDia/2 ";
			formula = CatiaCompat.CreateFormula(relations23, ref iFormulaBody, ref iPartNumber, iOutputParameter14, ref iDocumenType);
			Formula formula23 = formula;
			iFormulaBody = "Formula.24";
			formula23.Rename(ref iFormulaBody);
			shapeFactory = part.ShapeFactory;
			Part part8 = part;
			iFormulaBody = "";
			reference3 = part8.CreateReferenceFromName(ref iFormulaBody);
			Factory instance27 = shapeFactory;
			array3 = new object[2] { reference3, 20.0 };
			object[] arguments27 = array3;
			array2 = new bool[2] { true, false };
			object obj24 = NewLateBinding.LateGet(instance27, null, "AddNewPocketFromRef", arguments27, null, null, array2);
			if (array2[0])
			{
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			pocket = (Pocket)obj24;
			CatiaCompat.NormalizeFeature(pocket, "Pocket");
			firstLimit = pocket.FirstLimit;
			firstLimit.LimitMode = CatLimitMode.catUpToLastLimit;
			reference4 = part.CreateReferenceFromObject(hybridShapeCircleCtrRad);
			pocket.SetProfileElement(reference4);
			reference5 = part.CreateReferenceFromObject(hybridShapeCircleCtrRad);
			pocket.SetProfileElement(reference5);
			secondLimit = pocket.SecondLimit;
			secondLimit.LimitMode = CatLimitMode.catUpToLastLimit;
			document = application.ActiveDocument;
			Selection selection = document.Selection;
			VisPropertySet visProperties = selection.VisProperties;
			bodies = part.Bodies;
			Bodies bodies12 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies12, ref iIndex);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes15 = hybridShapes;
			iIndex = "Symmetry.2";
			hybridShapeSymmetry = (HybridShapeSymmetry)CatiaCompat.GetHybridShape(hybridShapes15, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapeSymmetry.Parent;
			string name = hybridShapeSymmetry.Name;
			selection.Add(hybridShapeSymmetry);
			HybridShapes hybridShapes16 = hybridShapes;
			iIndex = "Revolute.1";
			hybridShapeRevol = (HybridShapeRevol)CatiaCompat.GetHybridShape(hybridShapes16, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapeRevol.Parent;
			string name2 = hybridShapeRevol.Name;
			selection.Add(hybridShapeRevol);
			HybridShapes hybridShapes17 = hybridShapes;
			iIndex = "Point.2";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes17, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapePointCoord.Parent;
			string name3 = hybridShapePointCoord.Name;
			selection.Add(hybridShapePointCoord);
			HybridShapes hybridShapes18 = hybridShapes;
			iIndex = "Point.4";
			iObject2 = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes18, ref iIndex);
			hybridShapes = (HybridShapes)iObject2.Parent;
			string name4 = iObject2.Name;
			selection.Add(iObject2);
			HybridShapes hybridShapes19 = hybridShapes;
			iIndex = "Line.3";
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes19, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapeLinePtPt.Parent;
			string name5 = hybridShapeLinePtPt.Name;
			selection.Add(hybridShapeLinePtPt);
			HybridShapes hybridShapes20 = hybridShapes;
			iIndex = "Circle.5";
			hybridShapeCircleBitangentRadius = (HybridShapeCircleBitangentRadius)CatiaCompat.GetHybridShape(hybridShapes20, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapeCircleBitangentRadius.Parent;
			string name6 = hybridShapeCircleBitangentRadius.Name;
			selection.Add(hybridShapeCircleBitangentRadius);
			HybridShapes hybridShapes21 = hybridShapes;
			iIndex = "Line.2";
			hybridShapeLinePtPt2 = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes21, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapeLinePtPt2.Parent;
			string name7 = hybridShapeLinePtPt2.Name;
			selection.Add(hybridShapeLinePtPt2);
			HybridShapes hybridShapes22 = hybridShapes;
			iIndex = "Point.5";
			hybridShapePointCoord2 = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes22, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapePointCoord2.Parent;
			string name8 = hybridShapePointCoord2.Name;
			selection.Add(hybridShapePointCoord2);
			HybridShapes hybridShapes23 = hybridShapes;
			iIndex = "Point.3";
			HybridShapePointCoord hybridShapePointCoord3 = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes23, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapePointCoord3.Parent;
			string name9 = hybridShapePointCoord3.Name;
			selection.Add(hybridShapePointCoord3);
			HybridShapes hybridShapes24 = hybridShapes;
			iIndex = "Line.1";
			HybridShapeLinePtPt hybridShapeLinePtPt3 = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes24, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapeLinePtPt3.Parent;
			string name10 = hybridShapeLinePtPt3.Name;
			selection.Add(hybridShapeLinePtPt3);
			HybridShapes hybridShapes25 = hybridShapes;
			iIndex = "Point.1";
			HybridShapePointCoord hybridShapePointCoord4 = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes25, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapePointCoord4.Parent;
			string name11 = hybridShapePointCoord4.Name;
			selection.Add(hybridShapePointCoord4);
			originElements = part.OriginElements;
			planeXY = originElements.PlaneXY;
			selection.Add(planeXY);
			HybridShapePlaneExplicit iObject3 = (HybridShapePlaneExplicit)originElements.PlaneYZ;
			selection.Add(iObject3);
			HybridShapePlaneExplicit iObject4 = (HybridShapePlaneExplicit)originElements.PlaneZX;
			selection.Add(iObject4);
			visProperties = (VisPropertySet)visProperties.Parent;
			string name12 = visProperties.Name;
			string name13 = visProperties.Name;
			visProperties.SetShow(CatVisPropertyShow.catVisPropertyNoShowAttr);
			selection.Clear();
			part.Update();
		}
	}
}
