using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using HybridShapeTypeLib;
using INFITF;
using KnowledgewareTypeLib;
using MECMOD;
using Microsoft.VisualBasic.CompilerServices;
using ProductStructureTypeLib;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class ModuleChainMechanismRoot
	{
		public static void RootCreator()
		{
			int num = Conversions.ToInteger(MyProject.Forms.SPF1.TextBoxCLN.Text);
			decimal value = Conversions.ToDecimal(MyProject.Forms.SPF1.TextBoxSprocketMechanismPitch.Text);
			int value2 = Conversions.ToInteger(MyProject.Forms.SPF1.TextBoxSprocket1teethNo.Text);
			int value3 = Conversions.ToInteger(MyProject.Forms.SPF1.TextBoxSproket2teethNo.Text);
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
			string docType = "Product";
			Document instance = CatiaCompat.AddDocument(documents, ref docType);
			Product product = (Product)NewLateBinding.LateGet(instance, null, "Product", new object[0], null, null, null);
			docType = "Chain";
			product.set_PartNumber(ref docType);
			Products products = product.Products;
			docType = "Part";
			string iPartNumber = "";
			Product product2 = products.AddNewComponent(ref docType, ref iPartNumber);
			object iIndex = "Part1.CATPart";
			Document document = documents.Item(ref iIndex);
			iPartNumber = "Part1";
			CATBaseDispatch item = document.GetItem(ref iPartNumber);
			NewLateBinding.LateSet(item, null, "PartNumber", new object[1] { "Root" }, null, null);
			Part part = (Part)NewLateBinding.LateGet(document, null, "Part", new object[0], null, null, null);
			Parameters parameters = part.Parameters;
			Parameters parameters2 = parameters;
			iPartNumber = "";
			RealParam realParam = parameters2.CreateReal(ref iPartNumber, 0.0);
			iPartNumber = "Link No";
			realParam.Rename(ref iPartNumber);
			realParam.Value = num;
			Parameters parameters3 = part.Parameters;
			Parameters parameters4 = parameters3;
			iPartNumber = "";
			IntParam intParam = parameters4.CreateInteger(ref iPartNumber, 0);
			IntParam intParam2 = intParam;
			iPartNumber = "Sprocket-01 Teeth";
			intParam2.Rename(ref iPartNumber);
			intParam.Value = value2;
			IntParam intParam3 = intParam;
			iPartNumber = "Sprocket-01 Teeth No";
			intParam3.Rename(ref iPartNumber);
			parameters3 = part.Parameters;
			Parameters parameters5 = parameters3;
			iPartNumber = "";
			intParam = parameters5.CreateInteger(ref iPartNumber, 0);
			IntParam intParam4 = intParam;
			iPartNumber = "Sprocket-02 Teeth";
			intParam4.Rename(ref iPartNumber);
			intParam.Value = value3;
			IntParam intParam5 = intParam;
			iPartNumber = "Sprocket-02 Teeth No";
			intParam5.Rename(ref iPartNumber);
			Parameters parameters6 = part.Parameters;
			Parameters parameters7 = parameters6;
			iPartNumber = "";
			docType = "LENGTH";
			Length length = (Length)parameters7.CreateDimension(ref iPartNumber, ref docType, 0.0);
			Length length2 = length;
			iPartNumber = "Pitch";
			length2.Rename(ref iPartNumber);
			length.Value = Convert.ToDouble(value);
			parameters6 = part.Parameters;
			Parameters parameters8 = parameters6;
			iPartNumber = "";
			docType = "LENGTH";
			length = (Length)parameters8.CreateDimension(ref iPartNumber, ref docType, 0.0);
			Length length3 = length;
			iPartNumber = "Pitch Dia-01";
			length3.Rename(ref iPartNumber);
			length.Value = 10.0;
			Relations relations = part.Relations;
			Parameters parameters9 = parameters;
			iIndex = "Pitch Dia-01";
			length = (Length)CatiaCompat.GetParameter(parameters9, ref iIndex);
			Relations relations2 = relations;
			iPartNumber = "Formula.4";
			docType = "";
			Length iOutputParameter = length;
			string iFormulaBody = "Pitch/sin(180deg/`Sprocket-01 Teeth No`)";
			Formula formula = CatiaCompat.CreateFormula(relations2, ref iPartNumber, ref docType, iOutputParameter, ref iFormulaBody);
			Formula formula2 = formula;
			iFormulaBody = "Formula.4";
			formula2.Rename(ref iFormulaBody);
			parameters6 = part.Parameters;
			Parameters parameters10 = parameters6;
			iFormulaBody = "";
			iPartNumber = "LENGTH";
			length = (Length)parameters10.CreateDimension(ref iFormulaBody, ref iPartNumber, 0.0);
			Length length4 = length;
			iFormulaBody = "Pitch Dia-02";
			length4.Rename(ref iFormulaBody);
			length.Value = 10.0;
			relations = part.Relations;
			Parameters parameters11 = parameters;
			iIndex = "Pitch Dia-02";
			length = (Length)CatiaCompat.GetParameter(parameters11, ref iIndex);
			Relations relations3 = relations;
			iFormulaBody = "Formula.4";
			iPartNumber = "";
			Length iOutputParameter2 = length;
			docType = "Pitch/sin(180deg/`Sprocket-02 Teeth No`)";
			formula = CatiaCompat.CreateFormula(relations3, ref iFormulaBody, ref iPartNumber, iOutputParameter2, ref docType);
			Formula formula3 = formula;
			iFormulaBody = "Formula.4";
			formula3.Rename(ref iFormulaBody);
			Parameters parameters12 = part.Parameters;
			iFormulaBody = "";
			iPartNumber = "LENGTH";
			Length length5 = (Length)parameters12.CreateDimension(ref iFormulaBody, ref iPartNumber, 0.0);
			Length length6 = length5;
			iFormulaBody = "Center Distance";
			length6.Rename(ref iFormulaBody);
			relations = part.Relations;
			Relations relations4 = relations;
			iFormulaBody = "Formula.2";
			iPartNumber = "";
			Length iOutputParameter3 = length5;
			docType = "sqrt(((`Link No` -`Sprocket-01 Teeth No`/2 -`Sprocket-02 Teeth No`/2 )/2*Pitch)**2-(`Pitch Dia-01`/2-`Pitch Dia-02` /2)**2 )";
			formula = CatiaCompat.CreateFormula(relations4, ref iFormulaBody, ref iPartNumber, iOutputParameter3, ref docType);
			Formula formula4 = formula;
			iFormulaBody = "Formula.2";
			formula4.Rename(ref iFormulaBody);
			part = (Part)NewLateBinding.LateGet(document, null, "Part", new object[0], null, null, null);
			Factory hybridShapeFactory = part.HybridShapeFactory;
			HybridShapePointCoord hybridShapePointCoord = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 0.0, 0.0, 0.0 }, null, null, null);
			Bodies bodies = part.Bodies;
			iIndex = "PartBody";
			Body body = CatiaCompat.GetBody(bodies, ref iIndex);
			body.InsertHybridShape(hybridShapePointCoord);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord, "Point");
			part.InWorkObject = hybridShapePointCoord;
			hybridShapePointCoord = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 100.0, 0.0, 0.0 }, null, null, null);
			body.InsertHybridShape(hybridShapePointCoord);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord, "Point");
			part.InWorkObject = hybridShapePointCoord;
			Relations relations5 = part.Relations;
			parameters3 = part.Parameters;
			Parameters parameters13 = parameters3;
			iIndex = "Root\\PartBody\\Point.2\\X";
			length5 = (Length)CatiaCompat.GetParameter(parameters13, ref iIndex);
			iFormulaBody = "Formula.2";
			iPartNumber = "";
			Length iOutputParameter4 = length5;
			docType = "-`Center Distance` ";
			Formula formula5 = CatiaCompat.CreateFormula(relations5, ref iFormulaBody, ref iPartNumber, iOutputParameter4, ref docType);
			iFormulaBody = "Formula.2";
			formula5.Rename(ref iFormulaBody);
			HybridShapes hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes2 = hybridShapes;
			iIndex = "Point.1";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes2, ref iIndex);
			Reference reference = part.CreateReferenceFromObject(hybridShapePointCoord);
			OriginElements originElements = part.OriginElements;
			AnyObject planeZX = originElements.PlaneZX;
			Reference reference2 = part.CreateReferenceFromObject(planeZX);
			Factory instance2 = hybridShapeFactory;
			object[] array = new object[6] { reference, reference2, false, 100, 0.0, 360.0 };
			object[] arguments = array;
			bool[] array2 = new bool[6] { true, true, false, false, false, false };
			object obj = NewLateBinding.LateGet(instance2, null, "AddNewCircleCtrRadWithAngles", arguments, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(Reference));
			}
			HybridShapeCircleCtrRad hybridShapeCircleCtrRad = (HybridShapeCircleCtrRad)obj;
			CatiaCompat.SetLimitation(hybridShapeCircleCtrRad, 0);
			body.InsertHybridShape(hybridShapeCircleCtrRad);
			CatiaCompat.NormalizeFeature(hybridShapeCircleCtrRad, "Circle");
			part.InWorkObject = hybridShapeCircleCtrRad;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters14 = parameters;
			iIndex = "Root\\PartBody\\Circle.1\\Radius";
			length = (Length)CatiaCompat.GetParameter(parameters14, ref iIndex);
			Relations relations6 = relations;
			iFormulaBody = "Formula.5";
			iPartNumber = "";
			Length iOutputParameter5 = length;
			docType = "`Pitch Dia-01`/2 ";
			formula = CatiaCompat.CreateFormula(relations6, ref iFormulaBody, ref iPartNumber, iOutputParameter5, ref docType);
			Formula formula6 = formula;
			iFormulaBody = "Formula.5";
			formula6.Rename(ref iFormulaBody);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes3 = hybridShapes;
			iIndex = "Point.2";
			hybridShapePointCoord = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes3, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapePointCoord);
			originElements = part.OriginElements;
			planeZX = originElements.PlaneZX;
			reference2 = part.CreateReferenceFromObject(planeZX);
			Factory instance3 = hybridShapeFactory;
			object[] array3 = new object[6] { reference, reference2, false, 100, 0.0, 360.0 };
			object[] arguments2 = array3;
			array2 = new bool[6] { true, true, false, false, false, false };
			object obj2 = NewLateBinding.LateGet(instance3, null, "AddNewCircleCtrRadWithAngles", arguments2, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeCircleCtrRad = (HybridShapeCircleCtrRad)obj2;
			CatiaCompat.SetLimitation(hybridShapeCircleCtrRad, 0);
			body.InsertHybridShape(hybridShapeCircleCtrRad);
			CatiaCompat.NormalizeFeature(hybridShapeCircleCtrRad, "Circle");
			part.InWorkObject = hybridShapeCircleCtrRad;
			relations = part.Relations;
			parameters = part.Parameters;
			Parameters parameters15 = parameters;
			iIndex = "Root\\PartBody\\Circle.2\\Radius";
			length = (Length)CatiaCompat.GetParameter(parameters15, ref iIndex);
			Relations relations7 = relations;
			iFormulaBody = "Formula.5";
			iPartNumber = "";
			Length iOutputParameter6 = length;
			docType = "`Pitch Dia-02`/2 ";
			formula = CatiaCompat.CreateFormula(relations7, ref iFormulaBody, ref iPartNumber, iOutputParameter6, ref docType);
			Formula formula7 = formula;
			iFormulaBody = "Formula.5";
			formula7.Rename(ref iFormulaBody);
			HybridShapes hybridShapes4 = hybridShapes;
			iIndex = "Circle.2";
			hybridShapeCircleCtrRad = (HybridShapeCircleCtrRad)CatiaCompat.GetHybridShape(hybridShapes4, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeCircleCtrRad);
			HybridShapes hybridShapes5 = hybridShapes;
			iIndex = "Circle.1";
			HybridShape iObject = CatiaCompat.GetHybridShape(hybridShapes5, ref iIndex);
			reference2 = part.CreateReferenceFromObject(iObject);
			Factory instance4 = hybridShapeFactory;
			array3 = new object[3] { reference, reference2, originElements.PlaneZX };
			object[] arguments3 = array3;
			array2 = new bool[3] { true, true, false };
			object obj3 = NewLateBinding.LateGet(instance4, null, "AddNewLineBiTangent", arguments3, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeLineBiTangent hybridShapeLineBiTangent = (HybridShapeLineBiTangent)obj3;
			hybridShapeLineBiTangent.SetChoiceNo(1, 1, 1, 1, 1);
			body.InsertHybridShape(hybridShapeLineBiTangent);
			CatiaCompat.NormalizeFeature(hybridShapeLineBiTangent, "Line");
			part.InWorkObject = hybridShapeLineBiTangent;
			HybridShapes hybridShapes6 = hybridShapes;
			iIndex = "Circle.2";
			hybridShapeCircleCtrRad = (HybridShapeCircleCtrRad)CatiaCompat.GetHybridShape(hybridShapes6, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeCircleCtrRad);
			HybridShapes hybridShapes7 = hybridShapes;
			iIndex = "Circle.1";
			iObject = CatiaCompat.GetHybridShape(hybridShapes7, ref iIndex);
			reference2 = part.CreateReferenceFromObject(iObject);
			Factory instance5 = hybridShapeFactory;
			array3 = new object[3] { reference, reference2, originElements.PlaneZX };
			object[] arguments4 = array3;
			array2 = new bool[3] { true, true, false };
			object obj4 = NewLateBinding.LateGet(instance5, null, "AddNewLineBiTangent", arguments4, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeLineBiTangent = (HybridShapeLineBiTangent)obj4;
			hybridShapeLineBiTangent.SetChoiceNo(1, -1, -1, -1, -1);
			body.InsertHybridShape(hybridShapeLineBiTangent);
			CatiaCompat.NormalizeFeature(hybridShapeLineBiTangent, "Line");
			part.InWorkObject = hybridShapeLineBiTangent;
			HybridShapes hybridShapes8 = hybridShapes;
			iIndex = "Circle.1";
			hybridShapeCircleCtrRad = (HybridShapeCircleCtrRad)CatiaCompat.GetHybridShape(hybridShapes8, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeCircleCtrRad);
			HybridShapes hybridShapes9 = hybridShapes;
			iIndex = "Line.1";
			hybridShapeLineBiTangent = (HybridShapeLineBiTangent)CatiaCompat.GetHybridShape(hybridShapes9, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapeLineBiTangent);
			Factory instance6 = hybridShapeFactory;
			array3 = new object[2] { reference, reference2 };
			object[] arguments5 = array3;
			array2 = new bool[2] { true, true };
			object obj5 = NewLateBinding.LateGet(instance6, null, "AddNewIntersection", arguments5, null, null, array2);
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
			HybridShapes hybridShapes10 = hybridShapes;
			iIndex = "Line.2";
			HybridShape iObject2 = CatiaCompat.GetHybridShape(hybridShapes10, ref iIndex);
			Reference reference3 = part.CreateReferenceFromObject(iObject2);
			Reference reference4 = part.CreateReferenceFromObject(hybridShapeCircleCtrRad);
			Factory instance7 = hybridShapeFactory;
			array3 = new object[2] { reference3, reference4 };
			object[] arguments6 = array3;
			array2 = new bool[2] { true, true };
			object obj6 = NewLateBinding.LateGet(instance7, null, "AddNewIntersection", arguments6, null, null, array2);
			if (array2[0])
			{
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference4 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeIntersection hybridShapeIntersection2 = (HybridShapeIntersection)obj6;
			hybridShapeIntersection2.PointType = 0;
			body.InsertHybridShape(hybridShapeIntersection2);
			CatiaCompat.NormalizeFeature(hybridShapeIntersection2, "Intersect");
			part.InWorkObject = hybridShapeIntersection2;
			Reference reference5 = part.CreateReferenceFromObject(hybridShapeLineBiTangent);
			HybridShapes hybridShapes11 = hybridShapes;
			iIndex = "Circle.2";
			iObject = CatiaCompat.GetHybridShape(hybridShapes11, ref iIndex);
			Reference reference6 = part.CreateReferenceFromObject(iObject);
			Factory instance8 = hybridShapeFactory;
			array3 = new object[2] { reference5, reference6 };
			object[] arguments7 = array3;
			array2 = new bool[2] { true, true };
			object obj7 = NewLateBinding.LateGet(instance8, null, "AddNewIntersection", arguments7, null, null, array2);
			if (array2[0])
			{
				reference5 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference6 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeIntersection hybridShapeIntersection3 = (HybridShapeIntersection)obj7;
			hybridShapeIntersection3.PointType = 0;
			body.InsertHybridShape(hybridShapeIntersection3);
			CatiaCompat.NormalizeFeature(hybridShapeIntersection3, "Intersect");
			part.InWorkObject = hybridShapeIntersection3;
			Reference reference7 = part.CreateReferenceFromObject(iObject2);
			Reference reference8 = part.CreateReferenceFromObject(iObject);
			Factory instance9 = hybridShapeFactory;
			array3 = new object[2] { reference7, reference8 };
			object[] arguments8 = array3;
			array2 = new bool[2] { true, true };
			object obj8 = NewLateBinding.LateGet(instance9, null, "AddNewIntersection", arguments8, null, null, array2);
			if (array2[0])
			{
				reference7 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference8 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeIntersection hybridShapeIntersection4 = (HybridShapeIntersection)obj8;
			hybridShapeIntersection4.PointType = 0;
			body.InsertHybridShape(hybridShapeIntersection4);
			CatiaCompat.NormalizeFeature(hybridShapeIntersection4, "Intersect");
			part.InWorkObject = hybridShapeIntersection4;
			HybridShapes hybridShapes12 = hybridShapes;
			iIndex = "Intersect.1";
			hybridShapeIntersection = (HybridShapeIntersection)CatiaCompat.GetHybridShape(hybridShapes12, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeIntersection);
			HybridShapes hybridShapes13 = hybridShapes;
			iIndex = "Intersect.2";
			hybridShapeIntersection2 = (HybridShapeIntersection)CatiaCompat.GetHybridShape(hybridShapes13, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapeIntersection2);
			Factory instance10 = hybridShapeFactory;
			array3 = new object[2] { reference, reference2 };
			object[] arguments9 = array3;
			array2 = new bool[2] { true, true };
			object obj9 = NewLateBinding.LateGet(instance10, null, "AddNewLinePtPt", arguments9, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeLinePtPt hybridShapeLinePtPt = (HybridShapeLinePtPt)obj9;
			body.InsertHybridShape(hybridShapeLinePtPt);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt, "Line");
			part.InWorkObject = hybridShapeLinePtPt;
			HybridShapes hybridShapes14 = hybridShapes;
			iIndex = "Intersect.3";
			hybridShapeIntersection3 = (HybridShapeIntersection)CatiaCompat.GetHybridShape(hybridShapes14, ref iIndex);
			reference3 = part.CreateReferenceFromObject(hybridShapeIntersection3);
			HybridShapes hybridShapes15 = hybridShapes;
			iIndex = "Intersect.4";
			hybridShapeIntersection4 = (HybridShapeIntersection)CatiaCompat.GetHybridShape(hybridShapes15, ref iIndex);
			reference4 = part.CreateReferenceFromObject(hybridShapeIntersection4);
			Factory instance11 = hybridShapeFactory;
			array3 = new object[2] { reference3, reference4 };
			object[] arguments10 = array3;
			array2 = new bool[2] { true, true };
			object obj10 = NewLateBinding.LateGet(instance11, null, "AddNewLinePtPt", arguments10, null, null, array2);
			if (array2[0])
			{
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference4 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeLinePtPt hybridShapeLinePtPt2 = (HybridShapeLinePtPt)obj10;
			body.InsertHybridShape(hybridShapeLinePtPt2);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt2, "Line");
			part.InWorkObject = hybridShapeLinePtPt2;
			HybridShapes hybridShapes16 = hybridShapes;
			iIndex = "Circle.1";
			hybridShapeCircleCtrRad = (HybridShapeCircleCtrRad)CatiaCompat.GetHybridShape(hybridShapes16, ref iIndex);
			reference5 = part.CreateReferenceFromObject(hybridShapeCircleCtrRad);
			reference6 = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			Factory instance12 = hybridShapeFactory;
			array3 = new object[3] { reference5, reference6, -1 };
			object[] arguments11 = array3;
			array2 = new bool[3] { true, true, false };
			object obj11 = NewLateBinding.LateGet(instance12, null, "AddNewHybridSplit", arguments11, null, null, array2);
			if (array2[0])
			{
				reference5 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference6 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeSplit hybridShapeSplit = (HybridShapeSplit)obj11;
			Factory instance13 = hybridShapeFactory;
			array3 = new object[2] { reference5, 0 };
			object[] arguments12 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance13, null, "GSMVisibility", arguments12, null, null, array2, true);
			if (array2[0])
			{
				reference5 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			body.InsertHybridShape(hybridShapeSplit);
			CatiaCompat.NormalizeFeature(hybridShapeSplit, "Split");
			part.InWorkObject = hybridShapeSplit;
			HybridShapes hybridShapes17 = hybridShapes;
			iIndex = "Circle.2";
			iObject = CatiaCompat.GetHybridShape(hybridShapes17, ref iIndex);
			reference7 = part.CreateReferenceFromObject(iObject);
			reference8 = part.CreateReferenceFromObject(hybridShapeLinePtPt2);
			Factory instance14 = hybridShapeFactory;
			array3 = new object[3] { reference7, reference8, 1 };
			object[] arguments13 = array3;
			array2 = new bool[3] { true, true, false };
			object obj12 = NewLateBinding.LateGet(instance14, null, "AddNewHybridSplit", arguments13, null, null, array2);
			if (array2[0])
			{
				reference7 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference8 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeSplit hybridShapeSplit2 = (HybridShapeSplit)obj12;
			Factory instance15 = hybridShapeFactory;
			array3 = new object[2] { reference7, 0 };
			object[] arguments14 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance15, null, "GSMVisibility", arguments14, null, null, array2, true);
			if (array2[0])
			{
				reference7 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			body.InsertHybridShape(hybridShapeSplit2);
			CatiaCompat.NormalizeFeature(hybridShapeSplit2, "Split");
			part.InWorkObject = hybridShapeSplit2;
			Reference reference9 = part.CreateReferenceFromObject(hybridShapeSplit2);
			HybridShapes hybridShapes18 = hybridShapes;
			iIndex = "Line.1";
			hybridShapeLineBiTangent = (HybridShapeLineBiTangent)CatiaCompat.GetHybridShape(hybridShapes18, ref iIndex);
			Reference reference10 = part.CreateReferenceFromObject(hybridShapeLineBiTangent);
			Factory instance16 = hybridShapeFactory;
			array3 = new object[2] { reference9, reference10 };
			object[] arguments15 = array3;
			array2 = new bool[2] { true, true };
			object obj13 = NewLateBinding.LateGet(instance16, null, "AddNewJoin", arguments15, null, null, array2);
			if (array2[0])
			{
				reference9 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference10 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeAssemble hybridShapeAssemble = (HybridShapeAssemble)obj13;
			Reference iElement = part.CreateReferenceFromObject(hybridShapeSplit);
			hybridShapeAssemble.AddElement(iElement);
			HybridShapes hybridShapes19 = hybridShapes;
			iIndex = "Line.2";
			iObject2 = CatiaCompat.GetHybridShape(hybridShapes19, ref iIndex);
			Reference iElement2 = part.CreateReferenceFromObject(iObject2);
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
			HybridShapes hybridShapes20 = hybridShapes;
			iIndex = "Join.1";
			hybridShapeAssemble = (HybridShapeAssemble)CatiaCompat.GetHybridShape(hybridShapes20, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeAssemble);
			originElements = part.OriginElements;
			planeZX = originElements.PlaneYZ;
			reference2 = part.CreateReferenceFromObject(planeZX);
			Factory instance17 = hybridShapeFactory;
			array3 = new object[2] { reference, reference2 };
			object[] arguments16 = array3;
			array2 = new bool[2] { true, true };
			object obj14 = NewLateBinding.LateGet(instance17, null, "AddNewIntersection", arguments16, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeIntersection = (HybridShapeIntersection)obj14;
			hybridShapeIntersection.PointType = 0;
			body.InsertHybridShape(hybridShapeIntersection);
			CatiaCompat.NormalizeFeature(hybridShapeIntersection, "Intersect");
			part.InWorkObject = hybridShapeIntersection;
			reference3 = part.CreateReferenceFromObject(hybridShapeIntersection);
			HybridShapes hybridShapes21 = hybridShapes;
			iIndex = "Intersect.1";
			hybridShapeIntersection2 = (HybridShapeIntersection)CatiaCompat.GetHybridShape(hybridShapes21, ref iIndex);
			reference4 = part.CreateReferenceFromObject(hybridShapeIntersection2);
			Factory instance18 = hybridShapeFactory;
			array3 = new object[2] { reference3, reference4 };
			object[] arguments17 = array3;
			array2 = new bool[2] { true, true };
			object obj15 = NewLateBinding.LateGet(instance18, null, "AddNewNear", arguments17, null, null, array2);
			if (array2[0])
			{
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference4 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeNear hybridShapeNear = (HybridShapeNear)obj15;
			body.InsertHybridShape(hybridShapeNear);
			CatiaCompat.NormalizeFeature(hybridShapeNear, "Near");
			part.InWorkObject = hybridShapeNear;
			HybridShapes hybridShapes22 = hybridShapes;
			iIndex = "Join.1";
			hybridShapeAssemble = (HybridShapeAssemble)CatiaCompat.GetHybridShape(hybridShapes22, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeAssemble);
			HybridShapes hybridShapes23 = hybridShapes;
			iIndex = "Intersect.5";
			hybridShapeIntersection = (HybridShapeIntersection)CatiaCompat.GetHybridShape(hybridShapes23, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapeIntersection);
			hybridShapeFactory = part.HybridShapeFactory;
			Factory instance19 = hybridShapeFactory;
			array3 = new object[4] { reference, reference2, 12.7, true };
			object[] arguments18 = array3;
			array2 = new bool[4] { true, true, false, false };
			object obj16 = NewLateBinding.LateGet(instance19, null, "AddNewPointOnCurveWithReferenceFromDistance", arguments18, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapePointOnCurve hybridShapePointOnCurve = (HybridShapePointOnCurve)obj16;
			hybridShapePointOnCurve.DistanceType = 1;
			body.InsertHybridShape(hybridShapePointOnCurve);
			CatiaCompat.NormalizeFeature(hybridShapePointOnCurve, "Point");
			part.InWorkObject = hybridShapePointOnCurve;
			part.Update();
			HybridShapes hybridShapes24 = hybridShapes;
			iIndex = "Join.1";
			hybridShapeAssemble = (HybridShapeAssemble)CatiaCompat.GetHybridShape(hybridShapes24, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeAssemble);
			HybridShapes hybridShapes25 = hybridShapes;
			iIndex = "Intersect.5";
			hybridShapeIntersection = (HybridShapeIntersection)CatiaCompat.GetHybridShape(hybridShapes25, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapeIntersection);
			hybridShapeFactory = part.HybridShapeFactory;
			Factory instance20 = hybridShapeFactory;
			array3 = new object[4] { reference, reference2, 12.7, false };
			object[] arguments19 = array3;
			array2 = new bool[4] { true, true, false, false };
			object obj17 = NewLateBinding.LateGet(instance20, null, "AddNewPointOnCurveWithReferenceFromDistance", arguments19, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapePointOnCurve = (HybridShapePointOnCurve)obj17;
			hybridShapePointOnCurve.DistanceType = -1;
			body.InsertHybridShape(hybridShapePointOnCurve);
			CatiaCompat.NormalizeFeature(hybridShapePointOnCurve, "Point");
			part.InWorkObject = hybridShapePointOnCurve;
			part.Update();
			reference3 = part.CreateReferenceFromObject(hybridShapePointOnCurve);
			HybridShapes hybridShapes26 = hybridShapes;
			iIndex = "Point.3";
			HybridShape iObject3 = CatiaCompat.GetHybridShape(hybridShapes26, ref iIndex);
			reference4 = part.CreateReferenceFromObject(iObject3);
			Factory instance21 = hybridShapeFactory;
			array3 = new object[2] { reference3, reference4 };
			object[] arguments20 = array3;
			array2 = new bool[2] { true, true };
			object obj18 = NewLateBinding.LateGet(instance21, null, "AddNewNear", arguments20, null, null, array2);
			if (array2[0])
			{
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference4 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeNear = (HybridShapeNear)obj18;
			body.InsertHybridShape(hybridShapeNear);
			CatiaCompat.NormalizeFeature(hybridShapeNear, "Near");
			part.InWorkObject = hybridShapeNear;
			checked
			{
				int num2 = num + 1;
				int num3 = 2;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					HybridShapes hybridShapes27 = hybridShapes;
					iIndex = "Join.1";
					hybridShapeAssemble = (HybridShapeAssemble)CatiaCompat.GetHybridShape(hybridShapes27, ref iIndex);
					reference = part.CreateReferenceFromObject(hybridShapeAssemble);
					HybridShapes hybridShapes28 = hybridShapes;
					iIndex = "Near." + Conversions.ToString(num3);
					hybridShapeNear = (HybridShapeNear)CatiaCompat.GetHybridShape(hybridShapes28, ref iIndex);
					reference2 = part.CreateReferenceFromObject(hybridShapeNear);
					hybridShapeFactory = part.HybridShapeFactory;
					Factory instance22 = hybridShapeFactory;
					array3 = new object[4] { reference, reference2, 12.7, true };
					object[] arguments21 = array3;
					array2 = new bool[4] { true, true, false, false };
					object obj19 = NewLateBinding.LateGet(instance22, null, "AddNewPointOnCurveWithReferenceFromDistance", arguments21, null, null, array2);
					if (array2[0])
					{
						reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
					}
					if (array2[1])
					{
						reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
					}
					hybridShapePointOnCurve = (HybridShapePointOnCurve)obj19;
					hybridShapePointOnCurve.DistanceType = 1;
					body.InsertHybridShape(hybridShapePointOnCurve);
					CatiaCompat.NormalizeFeature(hybridShapePointOnCurve, "Point");
					part.InWorkObject = hybridShapePointOnCurve;
					reference3 = part.CreateReferenceFromObject(hybridShapeAssemble);
					reference4 = part.CreateReferenceFromObject(hybridShapeNear);
					Factory instance23 = hybridShapeFactory;
					array3 = new object[4] { reference3, reference4, 12.7, false };
					object[] arguments22 = array3;
					array2 = new bool[4] { true, true, false, false };
					object obj20 = NewLateBinding.LateGet(instance23, null, "AddNewPointOnCurveWithReferenceFromDistance", arguments22, null, null, array2);
					if (array2[0])
					{
						reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
					}
					if (array2[1])
					{
						reference4 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
					}
					iObject3 = (HybridShape)obj20;
					NewLateBinding.LateSet(iObject3, null, "DistanceType", new object[1] { -1 }, null, null);
					body.InsertHybridShape(iObject3);
					CatiaCompat.NormalizeFeature(iObject3);
					part.InWorkObject = iObject3;
					reference5 = part.CreateReferenceFromObject(iObject3);
					reference6 = part.CreateReferenceFromObject(hybridShapePointOnCurve);
					Factory instance24 = hybridShapeFactory;
					array3 = new object[2] { reference5, reference6 };
					object[] arguments23 = array3;
					array2 = new bool[2] { true, true };
					object obj21 = NewLateBinding.LateGet(instance24, null, "AddNewNear", arguments23, null, null, array2);
					if (array2[0])
					{
						reference5 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
					}
					if (array2[1])
					{
						reference6 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
					}
					HybridShapeNear hybridShapeNear2 = (HybridShapeNear)obj21;
					body.InsertHybridShape(hybridShapeNear2);
					CatiaCompat.NormalizeFeature(hybridShapeNear2, "Near");
					part.InWorkObject = hybridShapeNear2;
					num3++;
				}
				HybridShapes hybridShapes29 = hybridShapes;
				iIndex = "Point.1";
				HybridShape iObject4 = CatiaCompat.GetHybridShape(hybridShapes29, ref iIndex);
				hybridShapeFactory = part.HybridShapeFactory;
				originElements = part.OriginElements;
				planeZX = originElements.PlaneZX;
				reference3 = part.CreateReferenceFromObject(iObject4);
				reference4 = part.CreateReferenceFromObject(planeZX);
				Factory instance25 = hybridShapeFactory;
				array3 = new object[1] { reference4 };
				object[] arguments24 = array3;
				array2 = new bool[1] { true };
				object obj22 = NewLateBinding.LateGet(instance25, null, "AddNewDirection", arguments24, null, null, array2);
				if (array2[0])
				{
					reference4 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
				}
				HybridShapeDirection hybridShapeDirection = (HybridShapeDirection)obj22;
				Factory instance26 = hybridShapeFactory;
				array3 = new object[5] { reference3, hybridShapeDirection, 0.0, 20.0, false };
				object[] arguments25 = array3;
				array2 = new bool[5] { true, true, false, false, false };
				object obj23 = NewLateBinding.LateGet(instance26, null, "AddNewLinePtDir", arguments25, null, null, array2);
				if (array2[0])
				{
					reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
				}
				if (array2[1])
				{
					hybridShapeDirection = (HybridShapeDirection)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(HybridShapeDirection));
				}
				HybridShapeLinePtDir hybridShapeLinePtDir = (HybridShapeLinePtDir)obj23;
				body.InsertHybridShape(hybridShapeLinePtDir);
				CatiaCompat.NormalizeFeature(hybridShapeLinePtDir, "Line");
				part.InWorkObject = hybridShapeLinePtDir;
				HybridShapes hybridShapes30 = hybridShapes;
				iIndex = "Point.2";
				iObject4 = CatiaCompat.GetHybridShape(hybridShapes30, ref iIndex);
				reference3 = part.CreateReferenceFromObject(iObject4);
				reference4 = part.CreateReferenceFromObject(planeZX);
				Factory instance27 = hybridShapeFactory;
				array3 = new object[1] { reference4 };
				object[] arguments26 = array3;
				array2 = new bool[1] { true };
				object obj24 = NewLateBinding.LateGet(instance27, null, "AddNewDirection", arguments26, null, null, array2);
				if (array2[0])
				{
					reference4 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
				}
				hybridShapeDirection = (HybridShapeDirection)obj24;
				Factory instance28 = hybridShapeFactory;
				array3 = new object[5] { reference3, hybridShapeDirection, 0.0, 20.0, false };
				object[] arguments27 = array3;
				array2 = new bool[5] { true, true, false, false, false };
				object obj25 = NewLateBinding.LateGet(instance28, null, "AddNewLinePtDir", arguments27, null, null, array2);
				if (array2[0])
				{
					reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
				}
				if (array2[1])
				{
					hybridShapeDirection = (HybridShapeDirection)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(HybridShapeDirection));
				}
				hybridShapeLinePtDir = (HybridShapeLinePtDir)obj25;
				body.InsertHybridShape(hybridShapeLinePtDir);
				CatiaCompat.NormalizeFeature(hybridShapeLinePtDir, "Line");
				part.InWorkObject = hybridShapeLinePtDir;
			}
		}
	}
}
