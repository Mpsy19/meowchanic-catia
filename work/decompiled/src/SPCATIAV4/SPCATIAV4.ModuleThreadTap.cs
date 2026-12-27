using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using CATAssemblyTypeLib;
using HybridShapeTypeLib;
using INFITF;
using MECMOD;
using Microsoft.VisualBasic.CompilerServices;
using PARTITF;
using ProductStructureTypeLib;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class ModuleThreadTap
	{
		public static void BoltNutCreation()
		{
			INFITF.Application application;
			try
			{
				application = (INFITF.Application)Marshal.GetActiveObject("CATIA.Application");
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				application = (INFITF.Application)Marshal.GetActiveObject("CNEXT");
				ProjectData.ClearProjectError();
			}
			Documents documents = application.Documents;
			Documents documents2 = documents;
			string docType = "Product";
			Document instance = CatiaCompat.AddDocument(documents2, ref docType);
			Product product = (Product)NewLateBinding.LateGet(instance, null, "Product", new object[0], null, null, null);
			string text = "Bolt";
			if (MyProject.Forms.SPF1.ComboBoxBultNutNoStandard.Visible)
			{
				text = MyProject.Forms.SPF1.ComboBoxBultNutNoStandard.Text;
			}
			if (MyProject.Forms.SPF1.ComboBoxBultNutThick.Visible)
			{
				text = MyProject.Forms.SPF1.ComboBoxBultNutThick.Text;
			}
			if (MyProject.Forms.SPF1.ComboBoxBultNutThin.Visible)
			{
				text = MyProject.Forms.SPF1.ComboBoxBultNutThin.Text;
			}
			text = MeowFoundations.SanitizeName(text);
			double boltDia;
			double boltPitch;
			double taperAngle;
			double boltHeight;
			double nutDia;
			double nutHeight;
			if (!MeowFoundations.TryParseNumber(MyProject.Forms.SPF1.TextBoxBoltDiameter.Text, out boltDia)
				|| !MeowFoundations.TryParseNumber(MyProject.Forms.SPF1.TextBoxBoltPitch.Text, out boltPitch)
				|| !MeowFoundations.TryParseNumber(MyProject.Forms.SPF1.TextBoxAngle.Text, out taperAngle)
				|| !MeowFoundations.TryParseNumber(MyProject.Forms.SPF1.TextBoxBoltHeight.Text, out boltHeight)
				|| !MeowFoundations.TryParseNumber(MyProject.Forms.SPF1.TextBoxNutDiameter.Text, out nutDia)
				|| !MeowFoundations.TryParseNumber(MyProject.Forms.SPF1.TextBoxNutHeight.Text, out nutHeight))
			{
				throw new InvalidOperationException("Bolt & Nut inputs contain invalid numeric values.");
			}
			Product product2 = product;
			docType = "Bolt & Nut -" + text;
			product2.set_PartNumber(ref docType);
			Products products = product.Products;
			Products products2 = products;
			docType = "Part";
			string iPartNumber = "";
			Product product3 = products2.AddNewComponent(ref docType, ref iPartNumber);
			Documents documents3 = documents;
			object iIndex = "Part1.CATPart";
			Document document = documents3.Item(ref iIndex);
			Document document2 = document;
			iPartNumber = "Part1";
			CATBaseDispatch item = document2.GetItem(ref iPartNumber);
			NewLateBinding.LateSet(item, null, "PartNumber", new object[1] { "Bolt-" + text }, null, null);
			Products products3 = products;
			iPartNumber = "Part";
			docType = "";
			Product product4 = products3.AddNewComponent(ref iPartNumber, ref docType);
			Documents documents4 = documents;
			iIndex = "Part1.CATPart";
			Document document3 = documents4.Item(ref iIndex);
			Document document4 = document3;
			iPartNumber = "Part1";
			CATBaseDispatch item2 = document4.GetItem(ref iPartNumber);
			NewLateBinding.LateSet(item2, null, "PartNumber", new object[1] { "Nut-" + text }, null, null);
			documents = application.Documents;
			Documents documents5 = documents;
			iIndex = "Bolt-" + text + ".CATPart";
			document = documents5.Item(ref iIndex);
			Part part = (Part)NewLateBinding.LateGet(document, null, "Part", new object[0], null, null, null);
			Factory hybridShapeFactory = part.HybridShapeFactory;
			HybridShapePointCoord hybridShapePointCoord = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 0.0, 0.0, 0.0 }, null, null, null);
			Bodies bodies = part.Bodies;
			Bodies bodies2 = bodies;
			iIndex = "PartBody";
			Body body = CatiaCompat.GetBody(bodies2, ref iIndex);
			body.InsertHybridShape(hybridShapePointCoord);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord, "Point");
			part.InWorkObject = hybridShapePointCoord;
			part.Update();
			HybridShapePointCoord hybridShapePointCoord2 = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3]
			{
				0.0,
				MeowFoundations.ParseDouble(MyProject.Forms.SPF1.TextBoxBoltDiameter.Text) / 2.0,
				0.0
			}, null, null, null);
			body.InsertHybridShape(hybridShapePointCoord2);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord2, "Point");
			part.InWorkObject = hybridShapePointCoord2;
			part.Update();
			Reference reference = part.CreateReferenceFromObject(hybridShapePointCoord2);
			OriginElements originElements = part.OriginElements;
			AnyObject planeXY = originElements.PlaneXY;
			Reference reference2 = part.CreateReferenceFromObject(planeXY);
			Factory instance2 = hybridShapeFactory;
			object[] array = new object[1] { reference2 };
			object[] arguments = array;
			bool[] array2 = new bool[1] { true };
			object obj = NewLateBinding.LateGet(instance2, null, "AddNewDirection", arguments, null, null, array2);
			if (array2[0])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(Reference));
			}
			HybridShapeDirection hybridShapeDirection = (HybridShapeDirection)obj;
			Factory instance3 = hybridShapeFactory;
			object[] array3 = new object[5] { reference, hybridShapeDirection, 0.0, 20.0, false };
			object[] arguments2 = array3;
			array2 = new bool[5] { true, true, false, false, false };
			object obj2 = NewLateBinding.LateGet(instance3, null, "AddNewLinePtDir", arguments2, null, null, array2);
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
			Reference reference3 = part.CreateReferenceFromObject(hybridShapeLinePtDir);
			AnyObject planeYZ = originElements.PlaneYZ;
			Reference reference4 = part.CreateReferenceFromObject(planeYZ);
			Reference reference5 = part.CreateReferenceFromObject(hybridShapePointCoord2);
			Factory instance4 = hybridShapeFactory;
			array = new object[8] { reference3, reference4, reference5, false, 0.0, boltHeight, taperAngle, false };
			array3 = array;
			object[] arguments3 = array3;
			array2 = new bool[8] { true, true, true, false, false, false, false, false };
			object obj3 = NewLateBinding.LateGet(instance4, null, "AddNewLineAngle", arguments3, null, null, array2);
			if (array2[0])
			{
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference4 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			if (array2[2])
			{
				reference5 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
			}
			HybridShapeLineAngle hybridShapeLineAngle = (HybridShapeLineAngle)obj3;
			body.InsertHybridShape(hybridShapeLineAngle);
			CatiaCompat.NormalizeFeature(hybridShapeLineAngle, "Line");
			part.InWorkObject = hybridShapeLineAngle;
			part.Update();
			Reference reference6 = part.CreateReferenceFromObject(hybridShapePointCoord);
			Reference reference7 = part.CreateReferenceFromObject(planeXY);
			Factory instance5 = hybridShapeFactory;
			array3 = new object[1] { reference7 };
			object[] arguments4 = array3;
			array2 = new bool[1] { true };
			object obj4 = NewLateBinding.LateGet(instance5, null, "AddNewDirection", arguments4, null, null, array2);
			if (array2[0])
			{
				reference7 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			HybridShapeDirection hybridShapeDirection2 = (HybridShapeDirection)obj4;
			Factory instance6 = hybridShapeFactory;
			array3 = new object[5] { reference6, hybridShapeDirection2, 0.0, 20.0, false };
			object[] arguments5 = array3;
			array2 = new bool[5] { true, true, false, false, false };
			object obj5 = NewLateBinding.LateGet(instance6, null, "AddNewLinePtDir", arguments5, null, null, array2);
			if (array2[0])
			{
				reference6 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				hybridShapeDirection2 = (HybridShapeDirection)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(HybridShapeDirection));
			}
			HybridShapeLinePtDir hybridShapeLinePtDir2 = (HybridShapeLinePtDir)obj5;
			body.InsertHybridShape(hybridShapeLinePtDir2);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtDir2, "Line");
			part.InWorkObject = hybridShapeLinePtDir2;
			part.Update();
			Reference reference8 = part.CreateReferenceFromObject(hybridShapeLineAngle);
			Reference reference9 = part.CreateReferenceFromObject(hybridShapeLinePtDir2);
			Factory instance7 = hybridShapeFactory;
			array3 = new object[4] { reference8, 360.0, 0.0, reference9 };
			object[] arguments6 = array3;
			array2 = new bool[4] { true, false, false, true };
			object obj6 = NewLateBinding.LateGet(instance7, null, "AddNewRevol", arguments6, null, null, array2);
			if (array2[0])
			{
				reference8 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[3])
			{
				reference9 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[3]), typeof(Reference));
			}
			HybridShapeRevol hybridShapeRevol = (HybridShapeRevol)obj6;
			body.InsertHybridShape(hybridShapeRevol);
			CatiaCompat.NormalizeFeature(hybridShapeRevol, "Revol");
			part.InWorkObject = hybridShapeRevol;
			part.Update();
			part.Update();
			Reference reference10 = part.CreateReferenceFromObject(hybridShapeLinePtDir2);
			Reference reference11 = part.CreateReferenceFromObject(hybridShapePointCoord2);
			Reference profile = part.CreateReferenceFromObject(hybridShapeLineAngle);
			Factory instance8 = hybridShapeFactory;
			array = new object[9] { reference10, false, reference11, boltPitch, boltHeight, false, 0.0, 0.0, false };
			array3 = array;
			object[] arguments7 = array3;
			array2 = new bool[9] { true, false, true, false, false, false, false, false, false };
			object obj7 = NewLateBinding.LateGet(instance8, null, "AddNewHelix", arguments7, null, null, array2);
			if (array2[0])
			{
				reference10 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[2])
			{
				reference11 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
			}
			HybridShapeHelix hybridShapeHelix = (HybridShapeHelix)obj7;
			hybridShapeHelix.Profile = profile;
			hybridShapeHelix.PitchLawType = 0;
			hybridShapeHelix.SetStartingAngle(0.0);
			hybridShapeHelix.SetHeight(MeowFoundations.ParseDouble(MyProject.Forms.SPF1.TextBoxBoltHeight.Text));
			body.InsertHybridShape(hybridShapeHelix);
			CatiaCompat.NormalizeFeature(hybridShapeHelix, "Helix");
			part.InWorkObject = hybridShapeHelix;
			part.Update();
			Factory shapeFactory = part.ShapeFactory;
			Part part2 = part;
			iPartNumber = "";
			Reference reference12 = part2.CreateReferenceFromName(ref iPartNumber);
			Factory instance9 = shapeFactory;
			array3 = new object[1] { reference12 };
			object[] arguments8 = array3;
			array2 = new bool[1] { true };
			object obj8 = NewLateBinding.LateGet(instance9, null, "AddNewCloseSurface", arguments8, null, null, array2);
			if (array2[0])
			{
				reference12 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			CloseSurface closeSurface = (CloseSurface)obj8;
			CatiaCompat.NormalizeFeature(closeSurface, "CloseSurface");
			Reference surface = part.CreateReferenceFromObject(hybridShapeRevol);
			closeSurface.Surface = surface;
			part.Update();
			Part part3 = part;
			iPartNumber = "BorderFVertex:(BEdge:(Brp:(GSMLine.1;1);None:(Limits1:();Limits2:();+1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			Reference reference13 = part3.CreateReferenceFromBRepName(ref iPartNumber, hybridShapeLinePtDir);
			Reference reference14 = part.CreateReferenceFromObject(hybridShapeHelix);
			Factory instance10 = hybridShapeFactory;
			array3 = new object[3] { reference13, reference14, 10.0 };
			object[] arguments9 = array3;
			array2 = new bool[3] { true, true, false };
			object obj9 = NewLateBinding.LateGet(instance10, null, "AddNewExtrapolLength", arguments9, null, null, array2);
			if (array2[0])
			{
				reference13 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference14 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeExtrapol hybridShapeExtrapol = (HybridShapeExtrapol)obj9;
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
			part.Update();
			part.Update();
			Reference reference15 = part.CreateReferenceFromObject(hybridShapeExtrapol);
			Part part4 = part;
			iPartNumber = "BorderFVertex:(BEdge:(Brp:(GSMHelix.1;1);None:(Limits1:();Limits2:();+1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			Reference reference16 = part4.CreateReferenceFromBRepName(ref iPartNumber, hybridShapeExtrapol);
			Factory instance11 = hybridShapeFactory;
			array3 = new object[2] { reference15, reference16 };
			object[] arguments10 = array3;
			array2 = new bool[2] { true, true };
			object obj10 = NewLateBinding.LateGet(instance11, null, "AddNewPlaneNormal", arguments10, null, null, array2);
			if (array2[0])
			{
				reference15 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference16 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapePlaneNormal hybridShapePlaneNormal = (HybridShapePlaneNormal)obj10;
			body.InsertHybridShape(hybridShapePlaneNormal);
			CatiaCompat.NormalizeFeature(hybridShapePlaneNormal, "Plane");
			part.InWorkObject = hybridShapePlaneNormal;
			part.Update();
			decimal num = new decimal(Math.Sqrt(3.0) / 2.0 * boltPitch);
			decimal d = new decimal((boltDia - nutDia) / 2.0 + Convert.ToDouble(decimal.Divide(num, 4m)));
			HybridShapePointCoord hybridShapePointCoord3 = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3]
			{
				0.0,
				decimal.Multiply(-1m, d),
				0.0
			}, null, null, null);
			Part part5 = part;
			iPartNumber = "BorderFVertex:(BEdge:(Brp:(GSMHelix.1;1);None:(Limits1:();Limits2:();+1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			Reference ptRef = part5.CreateReferenceFromBRepName(ref iPartNumber, hybridShapeExtrapol);
			hybridShapePointCoord3.PtRef = ptRef;
			body.InsertHybridShape(hybridShapePointCoord3);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord3, "Point");
			part.InWorkObject = hybridShapePointCoord3;
			part.Update();
			// ISO metric 60 deg thread groove: leave a P/8 crest flat so adjacent helical turns
			// never self-intersect (base width = 0.875*P < P), with slight radial clearance outside the cylinder.
			double halfGrooveWidth = (boltPitch - 0.125 * boltPitch) / 2.0;
			double radialClearance = 0.01 * boltPitch;
			HybridShapePointCoord hybridShapePointCoord4 = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3]
			{
				0.0,
				radialClearance,
				halfGrooveWidth
			}, null, null, null);
			Part part6 = part;
			iPartNumber = "BorderFVertex:(BEdge:(Brp:(GSMHelix.1;1);None:(Limits1:();Limits2:();+1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			Reference ptRef2 = part6.CreateReferenceFromBRepName(ref iPartNumber, hybridShapeExtrapol);
			hybridShapePointCoord4.PtRef = ptRef2;
			body.InsertHybridShape(hybridShapePointCoord4);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord4, "Point");
			part.InWorkObject = hybridShapePointCoord4;
			part.Update();
			HybridShapePointCoord hybridShapePointCoord5 = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3]
			{
				0.0,
				radialClearance,
				-halfGrooveWidth
			}, null, null, null);
			Part part7 = part;
			iPartNumber = "BorderFVertex:(BEdge:(Brp:(GSMHelix.1;1);None:(Limits1:();Limits2:();+1);Cf11:());WithPermanentBody;WithoutBuildError;WithSelectingFeatureSupport;MFBRepVersion_CXR15)";
			Reference ptRef3 = part7.CreateReferenceFromBRepName(ref iPartNumber, hybridShapeExtrapol);
			hybridShapePointCoord5.PtRef = ptRef3;
			body.InsertHybridShape(hybridShapePointCoord5);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord5, "Point");
			part.InWorkObject = hybridShapePointCoord5;
			part.Update();
			Reference reference17 = part.CreateReferenceFromObject(hybridShapePointCoord3);
			Reference reference18 = part.CreateReferenceFromObject(hybridShapePointCoord4);
			Factory instance12 = hybridShapeFactory;
			array3 = new object[2] { reference17, reference18 };
			object[] arguments11 = array3;
			array2 = new bool[2] { true, true };
			object obj11 = NewLateBinding.LateGet(instance12, null, "AddNewLinePtPt", arguments11, null, null, array2);
			if (array2[0])
			{
				reference17 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference18 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeLinePtPt hybridShapeLinePtPt = (HybridShapeLinePtPt)obj11;
			body.InsertHybridShape(hybridShapeLinePtPt);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt, "Line");
			part.InWorkObject = hybridShapeLinePtPt;
			part.Update();
			Reference reference19 = part.CreateReferenceFromObject(hybridShapePointCoord4);
			Reference reference20 = part.CreateReferenceFromObject(hybridShapePointCoord5);
			Factory instance13 = hybridShapeFactory;
			array3 = new object[2] { reference19, reference20 };
			object[] arguments12 = array3;
			array2 = new bool[2] { true, true };
			object obj12 = NewLateBinding.LateGet(instance13, null, "AddNewLinePtPt", arguments12, null, null, array2);
			if (array2[0])
			{
				reference19 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference20 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeLinePtPt hybridShapeLinePtPt2 = (HybridShapeLinePtPt)obj12;
			body.InsertHybridShape(hybridShapeLinePtPt2);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt2, "Line");
			part.InWorkObject = hybridShapeLinePtPt2;
			part.Update();
			Reference reference21 = part.CreateReferenceFromObject(hybridShapePointCoord5);
			Reference reference22 = part.CreateReferenceFromObject(hybridShapePointCoord3);
			Factory instance14 = hybridShapeFactory;
			array3 = new object[2] { reference21, reference22 };
			object[] arguments13 = array3;
			array2 = new bool[2] { true, true };
			object obj13 = NewLateBinding.LateGet(instance14, null, "AddNewLinePtPt", arguments13, null, null, array2);
			if (array2[0])
			{
				reference21 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference22 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeLinePtPt hybridShapeLinePtPt3 = (HybridShapeLinePtPt)obj13;
			body.InsertHybridShape(hybridShapeLinePtPt3);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt3, "Line");
			part.InWorkObject = hybridShapeLinePtPt3;
			part.Update();
			Reference reference23 = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			Reference reference24 = part.CreateReferenceFromObject(hybridShapeLinePtPt2);
			Factory instance15 = hybridShapeFactory;
			array3 = new object[2] { reference23, reference24 };
			object[] arguments14 = array3;
			array2 = new bool[2] { true, true };
			object obj14 = NewLateBinding.LateGet(instance15, null, "AddNewJoin", arguments14, null, null, array2);
			if (array2[0])
			{
				reference23 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference24 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeAssemble hybridShapeAssemble = (HybridShapeAssemble)obj14;
			Reference reference25 = part.CreateReferenceFromObject(hybridShapeLinePtPt3);
			hybridShapeAssemble.AddElement(reference25);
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
			Factory instance16 = shapeFactory;
			array3 = new object[2] { reference24, reference25 };
			object[] arguments15 = array3;
			array2 = new bool[2] { true, true };
			object obj15 = NewLateBinding.LateGet(instance16, null, "AddNewSlotFromRef", arguments15, null, null, array2);
			if (array2[0])
			{
				reference24 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference25 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			Slot slot = (Slot)obj15;
			CatiaCompat.NormalizeFeature(slot, "Slot");
			Reference profileElement = part.CreateReferenceFromObject(hybridShapeAssemble);
			slot.SetProfileElement(profileElement);
			Reference centerCurveElement = part.CreateReferenceFromObject(hybridShapeExtrapol);
			slot.CenterCurveElement = centerCurveElement;
			Reference pullingDirElement = part.CreateReferenceFromObject(planeXY);
			slot.PullingDirElement = pullingDirElement;
			part.Update();
			Selection selection = document.Selection;
			VisPropertySet visProperties = selection.VisProperties;
			part = (Part)NewLateBinding.LateGet(document, null, "Part", new object[0], null, null, null);
			originElements = part.OriginElements;
			planeXY = originElements.PlaneXY;
			selection.Add(planeXY);
			planeYZ = originElements.PlaneYZ;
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
			iIndex = "Point.2";
			hybridShapePointCoord2 = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes3, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapePointCoord2.Parent;
			string name2 = hybridShapePointCoord2.Name;
			selection.Add(hybridShapePointCoord2);
			HybridShapes hybridShapes4 = hybridShapes;
			iIndex = "Line.1";
			hybridShapeLinePtDir = (HybridShapeLinePtDir)CatiaCompat.GetHybridShape(hybridShapes4, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapeLinePtDir.Parent;
			string name3 = hybridShapeLinePtDir.Name;
			selection.Add(hybridShapeLinePtDir);
			HybridShapes hybridShapes5 = hybridShapes;
			iIndex = "Line.2";
			hybridShapeLineAngle = (HybridShapeLineAngle)CatiaCompat.GetHybridShape(hybridShapes5, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapeLineAngle.Parent;
			string name4 = hybridShapeLineAngle.Name;
			selection.Add(hybridShapeLineAngle);
			HybridShapes hybridShapes6 = hybridShapes;
			iIndex = "Line.3";
			hybridShapeLinePtDir2 = (HybridShapeLinePtDir)CatiaCompat.GetHybridShape(hybridShapes6, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapeLinePtDir2.Parent;
			string name5 = hybridShapeLinePtDir2.Name;
			selection.Add(hybridShapeLinePtDir2);
			HybridShapes hybridShapes7 = hybridShapes;
			iIndex = "Revolute.1";
			hybridShapeRevol = (HybridShapeRevol)CatiaCompat.GetHybridShape(hybridShapes7, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapeRevol.Parent;
			string name6 = hybridShapeRevol.Name;
			selection.Add(hybridShapeRevol);
			HybridShapes hybridShapes8 = hybridShapes;
			iIndex = "Helix.1";
			hybridShapeHelix = (HybridShapeHelix)CatiaCompat.GetHybridShape(hybridShapes8, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapeHelix.Parent;
			string name7 = hybridShapeHelix.Name;
			selection.Add(hybridShapeHelix);
			HybridShapes hybridShapes9 = hybridShapes;
			iIndex = "Plane.1";
			hybridShapePlaneNormal = (HybridShapePlaneNormal)CatiaCompat.GetHybridShape(hybridShapes9, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapePlaneNormal.Parent;
			string name8 = hybridShapePlaneNormal.Name;
			selection.Add(hybridShapePlaneNormal);
			HybridShapes hybridShapes10 = hybridShapes;
			iIndex = "Point.3";
			hybridShapePointCoord3 = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes10, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapePointCoord3.Parent;
			string name9 = hybridShapePointCoord3.Name;
			selection.Add(hybridShapePointCoord3);
			HybridShapes hybridShapes11 = hybridShapes;
			iIndex = "Point.4";
			hybridShapePointCoord4 = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes11, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapePointCoord4.Parent;
			string name10 = hybridShapePointCoord4.Name;
			selection.Add(hybridShapePointCoord4);
			HybridShapes hybridShapes12 = hybridShapes;
			iIndex = "Point.5";
			hybridShapePointCoord5 = (HybridShapePointCoord)CatiaCompat.GetHybridShape(hybridShapes12, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapePointCoord5.Parent;
			string name11 = hybridShapePointCoord5.Name;
			selection.Add(hybridShapePointCoord5);
			Shapes shapes = body.Shapes;
			Shapes shapes2 = shapes;
			iIndex = "Slot.1";
			slot = (Slot)CatiaCompat.GetShape(shapes2, ref iIndex);
			shapes = (Shapes)slot.Parent;
			string name12 = slot.Name;
			selection.Add(slot);
			visProperties = (VisPropertySet)visProperties.Parent;
			string name13 = visProperties.Name;
			string name14 = visProperties.Name;
			visProperties.SetShow(CatVisPropertyShow.catVisPropertyNoShowAttr);
			selection.Clear();
			Selection selection2 = document.Selection;
			VisPropertySet visProperties2 = selection2.VisProperties;
			shapes = (Shapes)slot.Parent;
			string name15 = slot.Name;
			selection2.Add(slot);
			visProperties2 = (VisPropertySet)visProperties2.Parent;
			string name16 = visProperties2.Name;
			string name17 = visProperties2.Name;
			visProperties2.SetShow(CatVisPropertyShow.catVisPropertyShowAttr);
			selection2.Clear();
			documents = application.Documents;
			Documents documents6 = documents;
			iIndex = "Nut-" + text + ".CATPart";
			document = documents6.Item(ref iIndex);
			part = (Part)NewLateBinding.LateGet(document, null, "Part", new object[0], null, null, null);
			hybridShapeFactory = part.HybridShapeFactory;
			hybridShapePointCoord = (HybridShapePointCoord)NewLateBinding.LateGet(hybridShapeFactory, null, "AddNewPointCoord", new object[3] { 0.0, 0.0, 0.0 }, null, null, null);
			bodies = part.Bodies;
			Bodies bodies4 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies4, ref iIndex);
			body.InsertHybridShape(hybridShapePointCoord);
			CatiaCompat.NormalizeFeature(hybridShapePointCoord, "Point");
			part.InWorkObject = hybridShapePointCoord;
			part.Update();
			reference = part.CreateReferenceFromObject(hybridShapePointCoord);
			originElements = part.OriginElements;
			planeXY = originElements.PlaneXY;
			reference2 = part.CreateReferenceFromObject(planeXY);
			Factory instance17 = hybridShapeFactory;
			array3 = new object[4]
			{
				reference,
				reference2,
				false,
				MeowFoundations.ParseDouble(MyProject.Forms.SPF1.TextBoxBoltDiameter.Text) / 2.0 + 10.0
			};
			object[] arguments16 = array3;
			array2 = new bool[4] { true, true, false, false };
			object obj16 = NewLateBinding.LateGet(instance17, null, "AddNewCircleCtrRad", arguments16, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeCircleCtrRad hybridShapeCircleCtrRad = (HybridShapeCircleCtrRad)obj16;
			CatiaCompat.SetLimitation(hybridShapeCircleCtrRad, 1);
			body.InsertHybridShape(hybridShapeCircleCtrRad);
			CatiaCompat.NormalizeFeature(hybridShapeCircleCtrRad, "Circle");
			part.InWorkObject = hybridShapeCircleCtrRad;
			reference = part.CreateReferenceFromObject(hybridShapePointCoord);
			originElements = part.OriginElements;
			planeXY = originElements.PlaneXY;
			reference2 = part.CreateReferenceFromObject(planeXY);
			Factory instance18 = hybridShapeFactory;
			array3 = new object[4]
			{
				reference,
				reference2,
				false,
				MeowFoundations.ParseDouble(MyProject.Forms.SPF1.TextBoxNutDiameter.Text) / 2.0
			};
			object[] arguments17 = array3;
			array2 = new bool[4] { true, true, false, false };
			object obj17 = NewLateBinding.LateGet(instance18, null, "AddNewCircleCtrRad", arguments17, null, null, array2);
			if (array2[0])
			{
				reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			if (array2[1])
			{
				reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
			}
			HybridShapeCircleCtrRad hybridShapeCircleCtrRad2 = (HybridShapeCircleCtrRad)obj17;
			CatiaCompat.SetLimitation(hybridShapeCircleCtrRad2, 1);
			body.InsertHybridShape(hybridShapeCircleCtrRad2);
			CatiaCompat.NormalizeFeature(hybridShapeCircleCtrRad2, "Circle");
			part.InWorkObject = hybridShapeCircleCtrRad2;
			bodies = part.Bodies;
			shapeFactory = part.ShapeFactory;
			Part part8 = part;
			iPartNumber = "";
			reference3 = part8.CreateReferenceFromName(ref iPartNumber);
			Factory instance19 = shapeFactory;
			array = new object[2] { reference3, nutHeight };
			array3 = array;
			object[] arguments18 = array3;
			array2 = new bool[2] { true, false };
			object obj18 = NewLateBinding.LateGet(instance19, null, "AddNewPadFromRef", arguments18, null, null, array2);
			if (array2[0])
			{
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			Pad pad = (Pad)obj18;
			CatiaCompat.NormalizeFeature(pad, "Pad");
			reference4 = part.CreateReferenceFromObject(hybridShapeCircleCtrRad);
			pad.SetProfileElement(reference4);
			reference5 = part.CreateReferenceFromObject(hybridShapeCircleCtrRad);
			pad.SetProfileElement(reference5);
			pad.DirectionOrientation = CatPrismOrientation.catInverseOrientation;
			part.Update();
			shapeFactory = part.ShapeFactory;
			Part part9 = part;
			iPartNumber = "";
			reference3 = part9.CreateReferenceFromName(ref iPartNumber);
			Factory instance20 = shapeFactory;
			array = new object[2] { reference3, nutHeight };
			array3 = array;
			object[] arguments19 = array3;
			array2 = new bool[2] { true, false };
			object obj19 = NewLateBinding.LateGet(instance20, null, "AddNewPocketFromRef", arguments19, null, null, array2);
			if (array2[0])
			{
				reference3 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Reference));
			}
			Pocket pocket = (Pocket)obj19;
			CatiaCompat.NormalizeFeature(pocket, "Pocket");
			reference4 = part.CreateReferenceFromObject(hybridShapeCircleCtrRad2);
			pocket.SetProfileElement(reference4);
			reference5 = part.CreateReferenceFromObject(hybridShapeCircleCtrRad2);
			pocket.SetProfileElement(reference5);
			part.Update();
			instance = application.ActiveDocument;
			product = (Product)NewLateBinding.LateGet(instance, null, "Product", new object[0], null, null, null);
			Product product5 = product;
			iPartNumber = "AssemblyFeatures";
			CATBaseDispatch technologicalObject = product5.GetTechnologicalObject(ref iPartNumber);
			Documents documents7 = documents;
			iIndex = "Bolt-" + text + ".CATPart";
			document3 = documents7.Item(ref iIndex);
			Part part10 = (Part)NewLateBinding.LateGet(document3, null, "Part", new object[0], null, null, null);
			Bodies bodies5 = part10.Bodies;
			iIndex = "PartBody";
			Body body2 = CatiaCompat.GetBody(bodies5, ref iIndex);
			products = product.Products;
			Products products4 = products;
			iIndex = "Part1.1";
			product3 = products4.Item(ref iIndex);
			Products products5 = products;
			iIndex = "Part1.2";
			item = products5.Item(ref iIndex);
			array3 = new object[3] { body2, product3, item };
			object[] arguments20 = array3;
			array2 = new bool[3] { true, true, true };
			object obj20 = NewLateBinding.LateGet(technologicalObject, null, "AddAssemblyRemove", arguments20, null, null, array2);
			if (array2[0])
			{
				body2 = (Body)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(Body));
			}
			if (array2[1])
			{
				product3 = (Product)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Product));
			}
			if (array2[2])
			{
				item = (CATBaseDispatch)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(CATBaseDispatch));
			}
			AssemblyFeature assemblyFeature = (AssemblyFeature)obj20;
			assemblyFeature.AddAffectedComponent((Product)item);
			product.Update();
		}
	}
}
