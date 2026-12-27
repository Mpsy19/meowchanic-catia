using System;
using System.Runtime.InteropServices;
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
	internal sealed class ModuleThreadOnPart
	{
		public static void ThreadOnPart()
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
			object[] array = new object[1];
			Documents documents = application.Documents;
			Document activeDocument;
			try
			{
				activeDocument = application.ActiveDocument;
			}
			catch (Exception)
			{
				throw new InvalidOperationException("No document is open in CATIA. Please open a CATPart document first.");
			}
			if (activeDocument == null)
			{
				throw new InvalidOperationException("No document is open in CATIA. Please open a CATPart document first.");
			}
			Part part;
			try
			{
				part = (Part)NewLateBinding.LateGet(activeDocument, null, "part", new object[0], null, null, null);
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				ProjectData.ClearProjectError();
				throw new InvalidOperationException(
					"This operation is not possible in Product view. Fresh CATIA starts in Product1 (an assembly).\r\n\r\n" +
					"To thread a shaft or hole:\r\n" +
					"1. Click File -> New -> Part (or open an existing .CATPart in its own window).\r\n" +
					"2. Model a cylinder or hole with a circular edge.\r\n" +
					"3. Click Preview and select that circular edge.\r\n\r\n" +
					"Tip: To create a brand-new bolt & nut from scratch, use the Bolt & Nut tab.");
			}
			double pitchVal;
			double depthVal;
			if (!MeowFoundations.TryParseNumber(MyProject.Forms.SPF1.TextBoxPitch.Text, out pitchVal) || pitchVal <= 0.0
				|| !MeowFoundations.TryParseNumber(MyProject.Forms.SPF1.TextBoxThreadDepth.Text, out depthVal) || depthVal <= 0.0)
			{
				throw new InvalidOperationException("Thread pitch and thread depth must be positive numbers.");
			}
			Selection selection = activeDocument.Selection;
			selection.Clear();
			array[0] = "AnyObject";
			string iMessage = "Select a circular edge or circle curve (Esc to cancel)...";
			Interaction.MsgBox("Click OK, then select a circular edge or curve in CATIA (press Esc to cancel).");
			string text = Conversions.ToString(NewLateBinding.LateGet(selection, null, "SelectElement2", new object[3] { array, iMessage, false }, null, null, null));
			if (string.IsNullOrEmpty(text) || !string.Equals(text, "Normal", StringComparison.OrdinalIgnoreCase))
			{
				selection.Clear();
				return;
			}
			Selection selection2 = application.ActiveDocument.Selection;
			if (selection2 == null || Conversions.ToInteger(CatiaCompat.SafeLateGet(selection2, "Count")) < 1)
			{
				return;
			}
			HybridShapeFactory hybridShapeFactory = (HybridShapeFactory)part.HybridShapeFactory;
			Bodies bodies = part.Bodies;
			Bodies bodies2 = bodies;
			object iIndex = "PartBody";
			Body body = CatiaCompat.GetBody(bodies2, ref iIndex);
			Shapes shapes = body.Shapes;
			Reference iCurve = (Reference)selection2.Item2(1).Value;
			HybridShapePointCenter hybridShapePointCenter;
			try
			{
				hybridShapePointCenter = hybridShapeFactory.AddNewPointCenter(iCurve);
				body.InsertHybridShape(hybridShapePointCenter);
				CatiaCompat.NormalizeFeature(hybridShapePointCenter, "Point");
				part.InWorkObject = hybridShapePointCenter;
				NewLateBinding.LateCall(part, null, "UpdateObject", new object[1] { hybridShapePointCenter }, null, null, null, true);
			}
			catch (Exception)
			{
				throw new InvalidOperationException("The selected element is not a valid circular edge or circle curve. Please select a circular edge.");
			}
			string name = part.InWorkObject.Name;
			HybridShapeDirection iDir = hybridShapeFactory.AddNewDirectionByCoord(1.0, 2.0, 3.0);
			bodies = part.Bodies;
			Bodies bodies3 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies3, ref iIndex);
			shapes = body.Shapes;
			iCurve = (Reference)selection2.Item2(1).Value;
			HybridShapeExtremum hybridShapeExtremum = hybridShapeFactory.AddNewExtremum(iCurve, iDir, 1);
			body.InsertHybridShape(hybridShapeExtremum);
			CatiaCompat.NormalizeFeature(hybridShapeExtremum, "Extremum");
			part.InWorkObject = hybridShapeExtremum;
			string name2 = part.InWorkObject.Name;
			Reference iPt = part.CreateReferenceFromObject(hybridShapeExtremum);
			Reference iCrv = (Reference)selection2.Item2(1).Value;
			HybridShapePointOnCurve hybridShapePointOnCurve = hybridShapeFactory.AddNewPointOnCurveWithReferenceFromDistance(iCrv, iPt, 0.0, false);
			hybridShapePointOnCurve.DistanceType = 1;
			body.InsertHybridShape(hybridShapePointOnCurve);
			CatiaCompat.NormalizeFeature(hybridShapePointOnCurve, "Point");
			part.InWorkObject = hybridShapePointOnCurve;
			string name3 = part.InWorkObject.Name;
			hybridShapeFactory = (HybridShapeFactory)part.HybridShapeFactory;
			bodies = part.Bodies;
			Bodies bodies4 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies4, ref iIndex);
			shapes = body.Shapes;
			iCurve = (Reference)selection2.Item2(1).Value;
			HybridShapePlane1Curve hybridShapePlane1Curve = hybridShapeFactory.AddNewPlane1Curve(iCurve);
			body.InsertHybridShape(hybridShapePlane1Curve);
			CatiaCompat.NormalizeFeature(hybridShapePlane1Curve, "Plane");
			part.InWorkObject = hybridShapePlane1Curve;
			string name4 = part.InWorkObject.Name;
			HybridShapes hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes2 = hybridShapes;
			string text2 = default(string);
			iIndex = text2 + name + text2;
			hybridShapePointCenter = (HybridShapePointCenter)CatiaCompat.GetHybridShape(hybridShapes2, ref iIndex);
			iCurve = part.CreateReferenceFromObject(hybridShapePointCenter);
			hybridShapeFactory = (HybridShapeFactory)part.HybridShapeFactory;
			HybridShapes hybridShapes3 = hybridShapes;
			iIndex = text2 + name4 + text2;
			hybridShapePlane1Curve = (HybridShapePlane1Curve)CatiaCompat.GetHybridShape(hybridShapes3, ref iIndex);
			iPt = part.CreateReferenceFromObject(hybridShapePlane1Curve);
			iDir = hybridShapeFactory.AddNewDirection(iPt);
			HybridShapeLinePtDir hybridShapeLinePtDir = hybridShapeFactory.AddNewLinePtDir(iCurve, iDir, 0.0, 20.0, false);
			body.InsertHybridShape(hybridShapeLinePtDir);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtDir, "Line");
			part.InWorkObject = hybridShapeLinePtDir;
			string name5 = part.InWorkObject.Name;
			string text3 = MyProject.Forms.SPF1.TextBoxPitch.Text;
			string text4 = MyProject.Forms.SPF1.TextBoxThreadDepth.Text;
			string value = default(string);
			if (MyProject.Forms.SPF1.RadioButtonRightThreaded.Checked)
			{
				value = "False";
			}
			if (MyProject.Forms.SPF1.RadioButtonLeftThreaded.Checked)
			{
				value = "True";
			}
			HybridShapes hybridShapes4 = hybridShapes;
			iIndex = text2 + name5 + text2;
			hybridShapeLinePtDir = (HybridShapeLinePtDir)CatiaCompat.GetHybridShape(hybridShapes4, ref iIndex);
			iCurve = part.CreateReferenceFromObject(hybridShapeLinePtDir);
			HybridShapes hybridShapes5 = hybridShapes;
			iIndex = text2 + name3 + text2;
			hybridShapePointOnCurve = (HybridShapePointOnCurve)CatiaCompat.GetHybridShape(hybridShapes5, ref iIndex);
			iPt = part.CreateReferenceFromObject(hybridShapePointOnCurve);
			hybridShapeFactory = (HybridShapeFactory)part.HybridShapeFactory;
			HybridShapeHelix hybridShapeHelix = hybridShapeFactory.AddNewHelix(iCurve, false, iPt, pitchVal, 25.0, Conversions.ToBoolean(value), 0.0, 0.0, false);
			hybridShapeHelix.PitchLawType = 0;
			hybridShapeHelix.SetStartingAngle(0.0);
			hybridShapeHelix.SetHeight(depthVal);
			body.InsertHybridShape(hybridShapeHelix);
			CatiaCompat.NormalizeFeature(hybridShapeHelix, "Helix");
			part.InWorkObject = hybridShapeHelix;
			string name6 = part.InWorkObject.Name;
			HybridShapes hybridShapes6 = hybridShapes;
			iIndex = text2 + name + text2;
			hybridShapePointCenter = (HybridShapePointCenter)CatiaCompat.GetHybridShape(hybridShapes6, ref iIndex);
			iCurve = part.CreateReferenceFromObject(hybridShapePointCenter);
			HybridShapes hybridShapes7 = hybridShapes;
			iIndex = text2 + name3 + text2;
			hybridShapePointOnCurve = (HybridShapePointOnCurve)CatiaCompat.GetHybridShape(hybridShapes7, ref iIndex);
			iPt = part.CreateReferenceFromObject(hybridShapePointOnCurve);
			HybridShapeLinePtPt hybridShapeLinePtPt = hybridShapeFactory.AddNewLinePtPt(iCurve, iPt);
			body.InsertHybridShape(hybridShapeLinePtPt);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtPt, "Line");
			part.InWorkObject = hybridShapeLinePtPt;
			string name7 = part.InWorkObject.Name;
			HybridShapeRotate hybridShapeRotate = hybridShapeFactory.AddNewEmptyRotate();
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes8 = hybridShapes;
			iIndex = text2 + name6 + text2;
			hybridShapeHelix = (HybridShapeHelix)CatiaCompat.GetHybridShape(hybridShapes8, ref iIndex);
			iCurve = part.CreateReferenceFromObject(hybridShapeHelix);
			hybridShapeRotate.ElemToRotate = iCurve;
			hybridShapeRotate.VolumeResult = false;
			hybridShapeRotate.RotationType = 0;
			HybridShapes hybridShapes9 = hybridShapes;
			iIndex = text2 + name7 + text2;
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes9, ref iIndex);
			iPt = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			hybridShapeRotate.Axis = iPt;
			hybridShapeRotate.AngleValue = 0.0;
			body.InsertHybridShape(hybridShapeRotate);
			CatiaCompat.NormalizeFeature(hybridShapeRotate, "Rotate");
			part.InWorkObject = hybridShapeRotate;
			string name8 = part.InWorkObject.Name;
			MyProject.Forms.SPF1.TextBoxRo1.Text = name8;
			decimal num = new decimal((pitchVal - 0.125 * pitchVal) / 2.0);
			HybridShapes hybridShapes10 = hybridShapes;
			iIndex = text2 + name3 + text2;
			hybridShapePointOnCurve = (HybridShapePointOnCurve)CatiaCompat.GetHybridShape(hybridShapes10, ref iIndex);
			iCurve = part.CreateReferenceFromObject(hybridShapePointOnCurve);
			hybridShapeFactory = (HybridShapeFactory)part.HybridShapeFactory;
			HybridShapes hybridShapes11 = hybridShapes;
			iIndex = text2 + name5 + text2;
			hybridShapeLinePtDir = (HybridShapeLinePtDir)CatiaCompat.GetHybridShape(hybridShapes11, ref iIndex);
			iPt = part.CreateReferenceFromObject(hybridShapeLinePtDir);
			iDir = hybridShapeFactory.AddNewDirection(iPt);
			HybridShapeLinePtDir hybridShapeLinePtDir2 = hybridShapeFactory.AddNewLinePtDir(iCurve, iDir, Convert.ToDouble(decimal.Negate(num)), Convert.ToDouble(num), false);
			body.InsertHybridShape(hybridShapeLinePtDir2);
			CatiaCompat.NormalizeFeature(hybridShapeLinePtDir2, "Line");
			part.InWorkObject = hybridShapeLinePtDir2;
			string name9 = part.InWorkObject.Name;
			HybridShapes hybridShapes12 = hybridShapes;
			iIndex = text2 + name9 + text2;
			hybridShapeLinePtDir = (HybridShapeLinePtDir)CatiaCompat.GetHybridShape(hybridShapes12, ref iIndex);
			iCurve = part.CreateReferenceFromObject(hybridShapeLinePtDir);
			hybridShapeFactory = (HybridShapeFactory)part.HybridShapeFactory;
			hybridShapePointOnCurve = hybridShapeFactory.AddNewPointOnCurveFromPercent(iCurve, 0.0, false);
			body.InsertHybridShape(hybridShapePointOnCurve);
			CatiaCompat.NormalizeFeature(hybridShapePointOnCurve, "Point");
			part.InWorkObject = hybridShapePointOnCurve;
			string name10 = part.InWorkObject.Name;
			HybridShapes hybridShapes13 = hybridShapes;
			iIndex = text2 + name9 + text2;
			hybridShapeLinePtDir = (HybridShapeLinePtDir)CatiaCompat.GetHybridShape(hybridShapes13, ref iIndex);
			iCurve = part.CreateReferenceFromObject(hybridShapeLinePtDir);
			hybridShapeFactory = (HybridShapeFactory)part.HybridShapeFactory;
			hybridShapePointOnCurve = hybridShapeFactory.AddNewPointOnCurveFromPercent(iCurve, 1.0, false);
			body.InsertHybridShape(hybridShapePointOnCurve);
			CatiaCompat.NormalizeFeature(hybridShapePointOnCurve, "Point");
			part.InWorkObject = hybridShapePointOnCurve;
			string name11 = part.InWorkObject.Name;
			HybridShapes hybridShapes14 = hybridShapes;
			iIndex = text2 + name9 + text2;
			hybridShapeLinePtDir = (HybridShapeLinePtDir)CatiaCompat.GetHybridShape(hybridShapes14, ref iIndex);
			iCurve = part.CreateReferenceFromObject(hybridShapeLinePtDir);
			HybridShapes hybridShapes15 = hybridShapes;
			iIndex = text2 + name7 + text2;
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes15, ref iIndex);
			iPt = part.CreateReferenceFromObject(hybridShapeLinePtPt);
			HybridShapePlane2Lines hybridShapePlane2Lines = hybridShapeFactory.AddNewPlane2Lines(iCurve, iPt);
			body.InsertHybridShape(hybridShapePlane2Lines);
			CatiaCompat.NormalizeFeature(hybridShapePlane2Lines, "Plane");
			part.InWorkObject = hybridShapePlane2Lines;
			string name12 = part.InWorkObject.Name;
			string value2 = default(string);
			if (MyProject.Forms.SPF1.RadioButtonThread.Checked)
			{
				value2 = "-60";
			}
			if (MyProject.Forms.SPF1.RadioButtonTap.Checked)
			{
				value2 = "60";
			}
			HybridShapes hybridShapes16 = hybridShapes;
			iIndex = text2 + name9 + text2;
			hybridShapeLinePtDir = (HybridShapeLinePtDir)CatiaCompat.GetHybridShape(hybridShapes16, ref iIndex);
			iCurve = part.CreateReferenceFromObject(hybridShapeLinePtDir);
			HybridShapes hybridShapes17 = hybridShapes;
			iIndex = text2 + name12 + text2;
			hybridShapePlane2Lines = (HybridShapePlane2Lines)CatiaCompat.GetHybridShape(hybridShapes17, ref iIndex);
			iPt = part.CreateReferenceFromObject(hybridShapePlane2Lines);
			HybridShapes hybridShapes18 = hybridShapes;
			iIndex = text2 + name10 + text2;
			hybridShapePointOnCurve = (HybridShapePointOnCurve)CatiaCompat.GetHybridShape(hybridShapes18, ref iIndex);
			iCrv = part.CreateReferenceFromObject(hybridShapePointOnCurve);
			HybridShapeLineAngle hybridShapeLineAngle = hybridShapeFactory.AddNewLineAngle(iCurve, iPt, iCrv, false, 0.0, 20.0, Conversions.ToDouble(value2), false);
			body.InsertHybridShape(hybridShapeLineAngle);
			CatiaCompat.NormalizeFeature(hybridShapeLineAngle, "Line");
			part.InWorkObject = hybridShapeLineAngle;
			string name13 = part.InWorkObject.Name;
			string value3 = default(string);
			if (MyProject.Forms.SPF1.RadioButtonThread.Checked)
			{
				value3 = "-120";
			}
			if (MyProject.Forms.SPF1.RadioButtonTap.Checked)
			{
				value3 = "120";
			}
			Reference iCurve2 = part.CreateReferenceFromObject(hybridShapeLinePtDir);
			Reference iSurface = part.CreateReferenceFromObject(hybridShapePlane2Lines);
			HybridShapes hybridShapes19 = hybridShapes;
			iIndex = text2 + name11 + text2;
			HybridShapePointOnCurve iObject = (HybridShapePointOnCurve)CatiaCompat.GetHybridShape(hybridShapes19, ref iIndex);
			Reference iPoint = part.CreateReferenceFromObject(iObject);
			HybridShapeLineAngle hybridShapeLineAngle2 = hybridShapeFactory.AddNewLineAngle(iCurve2, iSurface, iPoint, false, 0.0, 20.0, Conversions.ToDouble(value3), false);
			body.InsertHybridShape(hybridShapeLineAngle2);
			CatiaCompat.NormalizeFeature(hybridShapeLineAngle2, "Line");
			part.InWorkObject = hybridShapeLineAngle2;
			string name14 = part.InWorkObject.Name;
			HybridShapes hybridShapes20 = hybridShapes;
			iIndex = text2 + name13 + text2;
			hybridShapeLineAngle = (HybridShapeLineAngle)CatiaCompat.GetHybridShape(hybridShapes20, ref iIndex);
			iCurve = part.CreateReferenceFromObject(hybridShapeLineAngle);
			HybridShapes hybridShapes21 = hybridShapes;
			iIndex = text2 + name14 + text2;
			hybridShapeLineAngle2 = (HybridShapeLineAngle)CatiaCompat.GetHybridShape(hybridShapes21, ref iIndex);
			iPt = part.CreateReferenceFromObject(hybridShapeLineAngle2);
			HybridShapeTrim hybridShapeTrim = hybridShapeFactory.AddNewHybridTrim(iCurve, 1, iPt, 1);
			hybridShapeTrim.Mode = 1;
			CatiaCompat.GSMVisibility(hybridShapeFactory, iCurve, 0);
			CatiaCompat.GSMVisibility(hybridShapeFactory, iPt, 0);
			body.InsertHybridShape(hybridShapeTrim);
			CatiaCompat.NormalizeFeature(hybridShapeTrim, "Trim");
			part.InWorkObject = hybridShapeTrim;
			CatiaCompat.GSMVisibility(hybridShapeFactory, (Reference)hybridShapeTrim, 1);
			string name15 = part.InWorkObject.Name;
			iCrv = part.CreateReferenceFromObject(hybridShapeTrim);
			HybridShapes hybridShapes22 = hybridShapes;
			iIndex = text2 + name9 + text2;
			hybridShapeLinePtDir = (HybridShapeLinePtDir)CatiaCompat.GetHybridShape(hybridShapes22, ref iIndex);
			iCurve2 = part.CreateReferenceFromObject(hybridShapeLinePtDir);
			HybridShapeAssemble hybridShapeAssemble = hybridShapeFactory.AddNewJoin(iCrv, iCurve2);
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
			string name16 = part.InWorkObject.Name;
			ShapeFactory shapeFactory = (ShapeFactory)part.ShapeFactory;
			Slot slot = shapeFactory.AddNewSlotFromRef(null, null);
			CatiaCompat.NormalizeFeature(slot, "Slot");
			bodies = part.Bodies;
			Bodies bodies5 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies5, ref iIndex);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes23 = hybridShapes;
			iIndex = text2 + name16 + text2;
			hybridShapeAssemble = (HybridShapeAssemble)CatiaCompat.GetHybridShape(hybridShapes23, ref iIndex);
			iCurve = part.CreateReferenceFromObject(hybridShapeAssemble);
			slot.SetProfileElement(iCurve);
			HybridShapes hybridShapes24 = hybridShapes;
			iIndex = name8;
			HybridShape hybridShape = CatiaCompat.GetHybridShape(hybridShapes24, ref iIndex);
			name8 = Conversions.ToString(iIndex);
			hybridShapeRotate = (HybridShapeRotate)hybridShape;
			iPt = part.CreateReferenceFromObject(hybridShapeRotate);
			slot.CenterCurveElement = iPt;
			HybridShapes hybridShapes25 = hybridShapes;
			iIndex = text2 + name4 + text2;
			hybridShapePlane1Curve = (HybridShapePlane1Curve)CatiaCompat.GetHybridShape(hybridShapes25, ref iIndex);
			iCrv = part.CreateReferenceFromObject(hybridShapePlane1Curve);
			slot.PullingDirElement = iCrv;
			part.Update();
			activeDocument = application.ActiveDocument;
			Selection selection3 = activeDocument.Selection;
			selection3.Clear();
			VisPropertySet visProperties = selection3.VisProperties;
			Bodies bodies6 = bodies;
			iIndex = "PartBody";
			body = CatiaCompat.GetBody(bodies6, ref iIndex);
			hybridShapes = body.HybridShapes;
			HybridShapes hybridShapes26 = hybridShapes;
			iIndex = text2 + name + text2;
			hybridShapePointCenter = (HybridShapePointCenter)CatiaCompat.GetHybridShape(hybridShapes26, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapePointCenter.Parent;
			string name17 = hybridShapePointCenter.Name;
			selection3.Add(hybridShapePointCenter);
			HybridShapes hybridShapes27 = hybridShapes;
			iIndex = text2 + name3 + text2;
			hybridShapePointOnCurve = (HybridShapePointOnCurve)CatiaCompat.GetHybridShape(hybridShapes27, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapePointOnCurve.Parent;
			string name18 = hybridShapePointOnCurve.Name;
			selection3.Add(hybridShapePointOnCurve);
			HybridShapes hybridShapes28 = hybridShapes;
			iIndex = text2 + name4 + text2;
			hybridShapePlane1Curve = (HybridShapePlane1Curve)CatiaCompat.GetHybridShape(hybridShapes28, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapePlane1Curve.Parent;
			string name19 = hybridShapePlane1Curve.Name;
			selection3.Add(hybridShapePlane1Curve);
			HybridShapes hybridShapes29 = hybridShapes;
			iIndex = text2 + name5 + text2;
			hybridShapeLinePtDir = (HybridShapeLinePtDir)CatiaCompat.GetHybridShape(hybridShapes29, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapeLinePtDir.Parent;
			string name20 = hybridShapeLinePtDir.Name;
			selection3.Add(hybridShapeLinePtDir);
			HybridShapes hybridShapes30 = hybridShapes;
			iIndex = text2 + name7 + text2;
			hybridShapeLinePtPt = (HybridShapeLinePtPt)CatiaCompat.GetHybridShape(hybridShapes30, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapeLinePtPt.Parent;
			string name21 = hybridShapeLinePtPt.Name;
			selection3.Add(hybridShapeLinePtPt);
			HybridShapes hybridShapes31 = hybridShapes;
			iIndex = text2 + name9 + text2;
			hybridShapeLinePtDir2 = (HybridShapeLinePtDir)CatiaCompat.GetHybridShape(hybridShapes31, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapeLinePtDir2.Parent;
			string name22 = hybridShapeLinePtDir2.Name;
			selection3.Add(hybridShapeLinePtDir2);
			HybridShapes hybridShapes32 = hybridShapes;
			iIndex = text2 + name10 + text2;
			iObject = (HybridShapePointOnCurve)CatiaCompat.GetHybridShape(hybridShapes32, ref iIndex);
			hybridShapes = (HybridShapes)iObject.Parent;
			string name23 = iObject.Name;
			selection3.Add(iObject);
			HybridShapes hybridShapes33 = hybridShapes;
			iIndex = text2 + name11 + text2;
			HybridShapePointOnCurve hybridShapePointOnCurve2 = (HybridShapePointOnCurve)CatiaCompat.GetHybridShape(hybridShapes33, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapePointOnCurve2.Parent;
			string name24 = hybridShapePointOnCurve2.Name;
			selection3.Add(hybridShapePointOnCurve2);
			HybridShapes hybridShapes34 = hybridShapes;
			iIndex = text2 + name12 + text2;
			hybridShapePlane2Lines = (HybridShapePlane2Lines)CatiaCompat.GetHybridShape(hybridShapes34, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapePlane2Lines.Parent;
			string name25 = hybridShapePlane2Lines.Name;
			selection3.Add(hybridShapePlane2Lines);
			visProperties = (VisPropertySet)visProperties.Parent;
			HybridShapes hybridShapes35 = hybridShapes;
			iIndex = text2 + name2 + text2;
			hybridShapeExtremum = (HybridShapeExtremum)CatiaCompat.GetHybridShape(hybridShapes35, ref iIndex);
			hybridShapes = (HybridShapes)hybridShapeExtremum.Parent;
			string name26 = hybridShapeExtremum.Name;
			selection3.Add(hybridShapeExtremum);
			visProperties = (VisPropertySet)visProperties.Parent;
			HybridShapes hybridShapes36 = hybridShapes;
			iIndex = name6;
			HybridShape hybridShape2 = CatiaCompat.GetHybridShape(hybridShapes36, ref iIndex);
			name6 = Conversions.ToString(iIndex);
			hybridShapeHelix = (HybridShapeHelix)hybridShape2;
			hybridShapes = (HybridShapes)hybridShapeHelix.Parent;
			string name27 = hybridShapeHelix.Name;
			selection3.Add(hybridShapeHelix);
			visProperties = (VisPropertySet)visProperties.Parent;
			string name28 = visProperties.Name;
			string name29 = visProperties.Name;
			visProperties.SetShow(CatVisPropertyShow.catVisPropertyNoShowAttr);
			selection3.Clear();
			part.Update();
			MyProject.Forms.SPF1.ButtonOk.Enabled = true;
			MyProject.Forms.SPF1.ButtonPreveiw.Enabled = false;
			MyProject.Forms.SPF1.ButtonReverse.Enabled = true;
		}

		public static void ThreadOnPartReverse()
		{
			MyProject.Forms.SPF1.ButtonOk.Enabled = false;
			MyProject.Forms.SPF1.ButtonPreveiw.Enabled = true;
			MyProject.Forms.SPF1.ButtonReverse.Enabled = false;
			Application application;
			try
			{
				application = (Application)Marshal.GetActiveObject("CATIA.Application");
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				application = (Application)Marshal.GetActiveObject("CNEXT");
				ProjectData.ClearProjectError();
			}
			Document activeDocument;
			try
			{
				activeDocument = application.ActiveDocument;
			}
			catch (Exception)
			{
				throw new InvalidOperationException("No document is open in CATIA.");
			}
			if (activeDocument == null)
			{
				throw new InvalidOperationException("No document is open in CATIA.");
			}
			string text = MyProject.Forms.SPF1.TextBoxRo1.Text;
			if (string.IsNullOrWhiteSpace(text))
			{
				throw new InvalidOperationException("Please run Preview first before reversing the thread direction.");
			}
			Part part = (Part)NewLateBinding.LateGet(activeDocument, null, "Part", new object[0], null, null, null);
			Bodies bodies = part.Bodies;
			object iIndex = "PartBody";
			Body body = CatiaCompat.GetBody(bodies, ref iIndex);
			HybridShapes hybridShapes = body.HybridShapes;
			iIndex = text;
			HybridShape hybridShape = CatiaCompat.GetHybridShape(hybridShapes, ref iIndex);
			text = Conversions.ToString(iIndex);
			HybridShapeRotate hybridShapeRotate = (HybridShapeRotate)hybridShape;
			Angle angle = hybridShapeRotate.Angle;
			angle.Value = 180.0;
			part.Update();
		}
	}
}
