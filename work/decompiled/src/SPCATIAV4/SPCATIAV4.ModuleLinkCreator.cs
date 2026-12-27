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

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class ModuleLinkCreator
	{
		public static void LinkCreator()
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
			iPartNumber = "Link";
			product3.set_PartNumber(ref iPartNumber);
			documents = application.Documents;
			Documents documents3 = documents;
			iIndex = "Link.CATPart";
			document = documents3.Item(ref iIndex);
			Part part = (Part)NewLateBinding.LateGet(document, null, "Part", new object[0], null, null, null);
			Factory hybridShapeFactory = part.HybridShapeFactory;
			HybridShapePointCoord hybridShapePointCoord = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 6.35, 0.0, 0.0 }, null, null, null);
			Bodies bodies = part.Bodies;
			Bodies bodies2 = bodies;
			iIndex = "PartBody";
			Body body = CatiaCompat.GetBody(bodies2, ref iIndex);
			body.InsertHybridShape(hybridShapePointCoord);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord, "Point");
			part.InWorkObject = hybridShapePointCoord;
			Reference reference = part.CreateReferenceFromObject(hybridShapePointCoord);
			OriginElements originElements = part.OriginElements;
			AnyObject planeZX = originElements.PlaneZX;
			Reference reference2 = part.CreateReferenceFromObject(planeZX);
			Factory instance = hybridShapeFactory;
			object[] array = new object[4] { reference, reference2, false, 4.255 };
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
			hybridShapePointCoord = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { -6.35, 0.0, 0.0 }, null, null, null);
			bodies = part.Bodies;
			Bodies bodies3 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies3, ref iIndex);
			body.InsertHybridShape(hybridShapePointCoord);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord, "Point");
			part.InWorkObject = hybridShapePointCoord;
			reference = part.CreateReferenceFromObject(hybridShapePointCoord);
			originElements = part.OriginElements;
			planeZX = originElements.PlaneZX;
			reference2 = part.CreateReferenceFromObject(planeZX);
			Factory instance2 = hybridShapeFactory;
			object[] array3 = new object[4] { reference, reference2, false, 4.255 };
			object[] arguments2 = array3;
			array2 = new bool[4] { true, true, false, false };
			object obj2 = NewLateBinding.LateGet(instance2, null, "AddNewCircleCtrRad", arguments2, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			hybridShapeCircleCtrRad = (HybridShapeCircleCtrRad)obj2;
			CatiaCompat.SetLimitation(hybridShapeCircleCtrRad, 1);
			body.InsertHybridShape(hybridShapeCircleCtrRad);
			CatiaCompat.NormalizeFeature(hybridShapeCircleCtrRad, "Circle");
			part.InWorkObject = hybridShapeCircleCtrRad;
			HybridShapes hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes2 = hybridShapes;
			iIndex = "Circle.1";
			hybridShapeCircleCtrRad = (HybridShapeCircleCtrRad)CatiaCompat.GetHybridShape(hybridShapes2, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeCircleCtrRad);
			HybridShapes hybridShapes3 = hybridShapes;
			iIndex = "Circle.2";
			HybridShape iObject = CatiaCompat.GetHybridShape(hybridShapes3, ref iIndex);
			reference2 = part.CreateReferenceFromObject(iObject);
			originElements = part.OriginElements;
			planeZX = originElements.PlaneZX;
			Reference reference3 = part.CreateReferenceFromObject(planeZX);
			Factory instance3 = hybridShapeFactory;
			array3 = new object[6] { reference, reference2, reference3, 20.0, -1, -1 };
			object[] arguments3 = array3;
			array2 = new bool[6] { true, true, true, false, false, false };
			object obj3 = NewLateBinding.LateGet(instance3, null, "AddNewCircleBitangentRadius", arguments3, null, null, array2);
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
			HybridShapeCircleBitangentRadius hybridShapeCircleBitangentRadius = (HybridShapeCircleBitangentRadius)obj3;
			CatiaCompat.SafeLateSet(hybridShapeCircleBitangentRadius, "DiscriminationIndex", 1);
			CatiaCompat.SafeLateSet(hybridShapeCircleBitangentRadius, "BeginOfCircle", 2);
			CatiaCompat.SafeLateSet(hybridShapeCircleBitangentRadius, "TangentOrientation1", -1);
			CatiaCompat.SafeLateSet(hybridShapeCircleBitangentRadius, "TangentOrientation2", -1);
			CatiaCompat.SetLimitation(hybridShapeCircleBitangentRadius, 2);
			CatiaCompat.SafeLateSet(hybridShapeCircleBitangentRadius, "TrimMode", 0);
			body.InsertHybridShape(hybridShapeCircleBitangentRadius);
			CatiaCompat.NormalizeFeature(hybridShapeCircleBitangentRadius, "Circle");
			part.InWorkObject = hybridShapeCircleBitangentRadius;
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes4 = hybridShapes;
			iIndex = "Circle.1";
			hybridShapeCircleCtrRad = (HybridShapeCircleCtrRad)CatiaCompat.GetHybridShape(hybridShapes4, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeCircleCtrRad);
			HybridShapes hybridShapes5 = hybridShapes;
			iIndex = "Circle.2";
			iObject = CatiaCompat.GetHybridShape(hybridShapes5, ref iIndex);
			reference2 = part.CreateReferenceFromObject(iObject);
			originElements = part.OriginElements;
			planeZX = originElements.PlaneZX;
			reference3 = part.CreateReferenceFromObject(planeZX);
			Factory instance4 = hybridShapeFactory;
			array3 = new object[6] { reference, reference2, reference3, 20.0, -1, -1 };
			object[] arguments4 = array3;
			array2 = new bool[6] { true, true, true, false, false, false };
			object obj4 = NewLateBinding.LateGet(instance4, null, "AddNewCircleBitangentRadius", arguments4, null, null, array2);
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
			hybridShapeCircleBitangentRadius = (HybridShapeCircleBitangentRadius)obj4;
			CatiaCompat.SafeLateSet(hybridShapeCircleBitangentRadius, "DiscriminationIndex", 1);
			CatiaCompat.SafeLateSet(hybridShapeCircleBitangentRadius, "BeginOfCircle", 1);
			CatiaCompat.SafeLateSet(hybridShapeCircleBitangentRadius, "TangentOrientation1", -1);
			CatiaCompat.SafeLateSet(hybridShapeCircleBitangentRadius, "TangentOrientation2", -1);
			CatiaCompat.SetLimitation(hybridShapeCircleBitangentRadius, 2);
			CatiaCompat.SafeLateSet(hybridShapeCircleBitangentRadius, "TrimMode", 0);
			body.InsertHybridShape(hybridShapeCircleBitangentRadius);
			CatiaCompat.NormalizeFeature(hybridShapeCircleBitangentRadius, "Circle");
			part.InWorkObject = hybridShapeCircleBitangentRadius;
			HybridShapes hybridShapes6 = hybridShapes;
			iIndex = "Circle.3";
			hybridShapeCircleBitangentRadius = (HybridShapeCircleBitangentRadius)CatiaCompat.GetHybridShape(hybridShapes6, ref iIndex);
			reference = part.CreateReferenceFromObject(hybridShapeCircleBitangentRadius);
			HybridShapes hybridShapes7 = hybridShapes;
			iIndex = "Circle.4";
			HybridShape iObject2 = CatiaCompat.GetHybridShape(hybridShapes7, ref iIndex);
			reference2 = part.CreateReferenceFromObject(iObject2);
			Factory instance5 = hybridShapeFactory;
			array3 = new object[2] { reference, reference2 };
			object[] arguments5 = array3;
			array2 = new bool[2] { true, true };
			object obj5 = NewLateBinding.LateGet(instance5, null, "AddNewJoin", arguments5, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeAssemble hybridShapeAssemble = (HybridShapeAssemble)obj5;
			hybridShapeAssemble.SetConnex(false);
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
			HybridShapes hybridShapes8 = hybridShapes;
			iIndex = "Circle.1";
			hybridShapeCircleCtrRad = (HybridShapeCircleCtrRad)CatiaCompat.GetHybridShape(hybridShapes8, ref iIndex);
			reference3 = part.CreateReferenceFromObject(hybridShapeCircleCtrRad);
			Reference reference4 = part.CreateReferenceFromObject(hybridShapeAssemble);
			Factory instance6 = hybridShapeFactory;
			array3 = new object[3] { reference3, reference4, -1 };
			object[] arguments6 = array3;
			array2 = new bool[3] { true, true, false };
			object obj6 = NewLateBinding.LateGet(instance6, null, "AddNewHybridSplit", arguments6, null, null, array2);
			if (array2[0])
			{
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference4 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeSplit hybridShapeSplit = (HybridShapeSplit)obj6;
			Factory instance7 = hybridShapeFactory;
			array3 = new object[2] { reference3, 0 };
			object[] arguments7 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance7, null, "GSMVisibility", arguments7, null, null, array2, true);
			if (array2[0])
			{
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			body.InsertHybridShape(hybridShapeSplit);
			CatiaCompat.NormalizeFeature(hybridShapeSplit, "Split");
			part.InWorkObject = hybridShapeSplit;
			HybridShapes hybridShapes9 = hybridShapes;
			iIndex = "Circle.2";
			iObject = CatiaCompat.GetHybridShape(hybridShapes9, ref iIndex);
			Reference reference5 = part.CreateReferenceFromObject(iObject);
			Reference reference6 = part.CreateReferenceFromObject(hybridShapeAssemble);
			Factory instance8 = hybridShapeFactory;
			array3 = new object[3] { reference5, reference6, 1 };
			object[] arguments8 = array3;
			array2 = new bool[3] { true, true, false };
			object obj7 = NewLateBinding.LateGet(instance8, null, "AddNewHybridSplit", arguments8, null, null, array2);
			if (array2[0])
			{
				reference5 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference6 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeSplit hybridShapeSplit2 = (HybridShapeSplit)obj7;
			Factory instance9 = hybridShapeFactory;
			array3 = new object[2] { reference5, 0 };
			object[] arguments9 = array3;
			array2 = new bool[2] { true, false };
			NewLateBinding.LateCall(instance9, null, "GSMVisibility", arguments9, null, null, array2, true);
			if (array2[0])
			{
				reference5 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			body.InsertHybridShape(hybridShapeSplit2);
			CatiaCompat.NormalizeFeature(hybridShapeSplit2, "Split");
			part.InWorkObject = hybridShapeSplit2;
			Reference reference7 = part.CreateReferenceFromObject(hybridShapeSplit2);
			Reference reference8 = part.CreateReferenceFromObject(hybridShapeAssemble);
			Factory instance10 = hybridShapeFactory;
			array3 = new object[2] { reference7, reference8 };
			object[] arguments10 = array3;
			array2 = new bool[2] { true, true };
			object obj8 = NewLateBinding.LateGet(instance10, null, "AddNewJoin", arguments10, null, null, array2);
			if (array2[0])
			{
				reference7 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference8 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeAssemble hybridShapeAssemble2 = (HybridShapeAssemble)obj8;
			Reference iElement = part.CreateReferenceFromObject(hybridShapeSplit);
			hybridShapeAssemble2.AddElement(iElement);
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
			Factory shapeFactory = part.ShapeFactory;
			array3 = new object[2] { reference, 20.0 };
			object[] arguments11 = array3;
			array2 = new bool[2] { true, false };
			object obj9 = NewLateBinding.LateGet(shapeFactory, null, "AddNewPadFromRef", arguments11, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			Pad pad = (Pad)obj9;
			CatiaCompat.NormalizeFeature(pad, "Pad");
			bodies = part.Bodies;
			Bodies bodies4 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies4, ref iIndex);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes10 = hybridShapes;
			iIndex = "Join.2";
			hybridShapeAssemble = (HybridShapeAssemble)CatiaCompat.GetHybridShape(hybridShapes10, ref iIndex);
			reference2 = part.CreateReferenceFromObject(hybridShapeAssemble);
			pad.SetProfileElement(reference2);
			reference3 = part.CreateReferenceFromObject(hybridShapeAssemble);
			pad.SetProfileElement(reference3);
			Limit firstLimit = pad.FirstLimit;
			Length dimension = firstLimit.Dimension;
			dimension.Value = 4.875;
			Limit secondLimit = pad.SecondLimit;
			Length dimension2 = secondLimit.Dimension;
			dimension2.Value = -3.875;
			originElements = part.OriginElements;
			planeZX = originElements.PlaneZX;
			reference = part.CreateReferenceFromObject(planeZX);
			array3 = new object[1] { reference };
			object[] arguments12 = array3;
			array2 = new bool[1] { true };
			object obj10 = NewLateBinding.LateGet(shapeFactory, null, "AddNewMirror", arguments12, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			Mirror mirror = (Mirror)obj10;
			CatiaCompat.NormalizeFeature(mirror, "Mirror");
			HybridShapes hybridShapes11 = hybridShapes;
			iIndex = "Point.1";
			HybridShape iObject3 = CatiaCompat.GetHybridShape(hybridShapes11, ref iIndex);
			hybridShapeFactory = part.HybridShapeFactory;
			originElements = part.OriginElements;
			planeZX = originElements.PlaneZX;
			reference3 = part.CreateReferenceFromObject(iObject3);
			reference4 = part.CreateReferenceFromObject(planeZX);
			Factory instance11 = hybridShapeFactory;
			array3 = new object[1] { reference4 };
			object[] arguments13 = array3;
			array2 = new bool[1] { true };
			object obj11 = NewLateBinding.LateGet(instance11, null, "AddNewDirection", arguments13, null, null, array2);
			if (array2[0])
			{
				reference4 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			HybridShapeDirection hybridShapeDirection = (HybridShapeDirection)obj11;
			Factory instance12 = hybridShapeFactory;
			array3 = new object[5] { reference3, hybridShapeDirection, 0.0, 20.0, false };
			object[] arguments14 = array3;
			array2 = new bool[5] { true, true, false, false, false };
			object obj12 = NewLateBinding.LateGet(instance12, null, "AddNewLinePtDir", arguments14, null, null, array2);
			if (array2[0])
			{
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				hybridShapeDirection = (HybridShapeDirection)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(HybridShapeDirection));
			}
			HybridShapeLinePtDir hybridShapeLinePtDir = (HybridShapeLinePtDir)obj12;
			body.InsertHybridShape(hybridShapeLinePtDir);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtDir, "Line");
			part.InWorkObject = hybridShapeLinePtDir;
			HybridShapes hybridShapes12 = hybridShapes;
			iIndex = "Point.2";
			iObject3 = CatiaCompat.GetHybridShape(hybridShapes12, ref iIndex);
			hybridShapeFactory = part.HybridShapeFactory;
			originElements = part.OriginElements;
			planeZX = originElements.PlaneZX;
			reference3 = part.CreateReferenceFromObject(iObject3);
			reference4 = part.CreateReferenceFromObject(planeZX);
			Factory instance13 = hybridShapeFactory;
			array3 = new object[1] { reference4 };
			object[] arguments15 = array3;
			array2 = new bool[1] { true };
			object obj13 = NewLateBinding.LateGet(instance13, null, "AddNewDirection", arguments15, null, null, array2);
			if (array2[0])
			{
				reference4 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			hybridShapeDirection = (HybridShapeDirection)obj13;
			Factory instance14 = hybridShapeFactory;
			array3 = new object[5] { reference3, hybridShapeDirection, 0.0, 20.0, false };
			object[] arguments16 = array3;
			array2 = new bool[5] { true, true, false, false, false };
			object obj14 = NewLateBinding.LateGet(instance14, null, "AddNewLinePtDir", arguments16, null, null, array2);
			if (array2[0])
			{
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				hybridShapeDirection = (HybridShapeDirection)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(HybridShapeDirection));
			}
			hybridShapeLinePtDir = (HybridShapeLinePtDir)obj14;
			body.InsertHybridShape(hybridShapeLinePtDir);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtDir, "Line");
			part.InWorkObject = hybridShapeLinePtDir;
			Selection selection = activeDocument.Selection;
			iPartNumber = "(CATPrtSearch.AxisSystem.Visibility=Visible + (CATPrtSearch.Surface.Visibility=Visible + (CATPrtSearch.Wireframe.Visibility=Visible + CATPrtSearch.Sketch.Visibility=Visible))),all";
			selection.Search(ref iPartNumber);
			VisPropertySet visProperties = selection.VisProperties;
			visProperties.SetShow(CatVisPropertyShow.catVisPropertyNoShowAttr);
			part.Update();
			part.Update();
		}
	}
}
