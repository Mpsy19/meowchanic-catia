using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;
using KinTypeLib;
using KnowledgewareTypeLib;
using Microsoft.VisualBasic.CompilerServices;
using ProductStructureTypeLib;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class ModuleDMURoller
	{
		public static void DMURollerCreator()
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
			int num = Conversions.ToInteger(MyProject.Forms.SPF1.TextBoxCLN.Text);
			Document activeDocument = application.ActiveDocument;
			Product product = (Product)NewLateBinding.LateGet(activeDocument, null, "Product", new object[0], null, null, null);
			Products products = product.Products;
			AnyObject instance = (AnyObject)NewLateBinding.LateGet(application.ActiveDocument, null, "Product", new object[0], null, null, null);
			Product fixedPart = (Product)NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "Products", new object[0], null, null, null), null, "Item", new object[1] { 1 }, null, null, null);
			CatWorkModeType catWorkModeType = default(CatWorkModeType);
			object[] array = new object[1] { catWorkModeType };
			object[] arguments = array;
			bool[] array2 = new bool[1] { true };
			NewLateBinding.LateCall(instance, null, "ApplyWorkMode", arguments, null, null, array2, true);
			if (array2[0])
			{
				catWorkModeType = (CatWorkModeType)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(CatWorkModeType));
			}
			string text = "Chain/Part1.1/!Join.1";
			object[] array3 = new object[1] { text };
			object[] arguments2 = array3;
			array2 = new bool[1] { true };
			object obj = CatiaCompat.CreateReferenceFromName(instance, ref text);
			if (array2[0])
			{
				text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(string));
			}
			Reference reference = (Reference)obj;
			text = "Chain/Part1.4/!Point.1";
			array3 = new object[1] { text };
			object[] arguments3 = array3;
			array2 = new bool[1] { true };
			object obj2 = CatiaCompat.CreateReferenceFromName(instance, ref text);
			if (array2[0])
			{
				text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(string));
			}
			Reference reference2 = (Reference)obj2;
			text = "Chain/Part1.4/!Point.2";
			array3 = new object[1] { text };
			object[] arguments4 = array3;
			array2 = new bool[1] { true };
			object obj3 = CatiaCompat.CreateReferenceFromName(instance, ref text);
			if (array2[0])
			{
				text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(string));
			}
			Reference reference3 = (Reference)obj3;
			text = "Chain/Part1.1/!zx plane";
			array3 = new object[1] { text };
			object[] arguments5 = array3;
			array2 = new bool[1] { true };
			object obj4 = CatiaCompat.CreateReferenceFromName(instance, ref text);
			if (array2[0])
			{
				text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(string));
			}
			Reference reference4 = (Reference)obj4;
			text = "Chain/Part1.4/!zx plane";
			array3 = new object[1] { text };
			object[] arguments6 = array3;
			array2 = new bool[1] { true };
			object obj5 = CatiaCompat.CreateReferenceFromName(instance, ref text);
			if (array2[0])
			{
				text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(string));
			}
			Reference reference5 = (Reference)obj5;
			CATBaseDispatch instance2 = (CATBaseDispatch)NewLateBinding.LateGet(instance, null, "GetTechnologicalObject", new object[1] { "Mechanisms" }, null, null, null);
			Mechanism mechanism = (Mechanism)NewLateBinding.LateGet(instance2, null, "Add", new object[0], null, null, null);
			int num2 = Conversions.ToInteger(NewLateBinding.LateGet(instance2, null, "Count", new object[0], null, null, null));
			string name = mechanism.Name;
			mechanism.FixedPart = fixedPart;
			object[] iListElem = new object[2] { reference2, reference };
			object[] iListElem2 = new object[2] { reference3, reference };
			object[] iListElem3 = new object[2] { reference4, reference5 };
			string iJointType = "CATKinPointCurveJoint";
			Joint iJoint = mechanism.AddJoint(ref iJointType, iListElem);
			iJointType = "CATKinPointCurveJoint";
			Joint joint = mechanism.AddJoint(ref iJointType, iListElem2);
			iJointType = "CATKinPlanarSurfaceJoint";
			Joint joint2 = mechanism.AddJoint(ref iJointType, iListElem3);
			int num3 = 4;
			int num4 = 5;
			checked
			{
				int num5 = (int)Math.Round((double)num / 2.0 + 4.0);
				int num6 = num + 2;
				int num7 = num5;
				while (true)
				{
					int num8 = num7;
					int num9 = num6;
					if (num8 > num9)
					{
						break;
					}
					text = "Chain/Part1.1/!Join.1";
					array3 = new object[1] { text };
					object[] arguments7 = array3;
					array2 = new bool[1] { true };
					object obj6 = CatiaCompat.CreateReferenceFromName(instance, ref text);
					if (array2[0])
					{
						text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(string));
					}
					Reference reference6 = (Reference)obj6;
					text = "Chain/Part1." + Conversions.ToString(num7) + "/!Point.2";
					array3 = new object[1] { text };
					object[] arguments8 = array3;
					array2 = new bool[1] { true };
					object obj7 = CatiaCompat.CreateReferenceFromName(instance, ref text);
					if (array2[0])
					{
						text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(string));
					}
					Reference reference7 = (Reference)obj7;
					object[] iListElem4 = new object[2] { reference7, reference6 };
					iJointType = "CATKinPointCurveJoint";
					Joint joint3 = mechanism.AddJoint(ref iJointType, iListElem4);
					text = "Chain/Part1." + Conversions.ToString(num3) + "/!Line.1";
					array3 = new object[1] { text };
					object[] arguments9 = array3;
					array2 = new bool[1] { true };
					object obj8 = CatiaCompat.CreateReferenceFromName(instance, ref text);
					if (array2[0])
					{
						text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(string));
					}
					Reference reference8 = (Reference)obj8;
					text = "Chain/Part1." + Conversions.ToString(num7) + "/!Line.1";
					array3 = new object[1] { text };
					object[] arguments10 = array3;
					array2 = new bool[1] { true };
					object obj9 = CatiaCompat.CreateReferenceFromName(instance, ref text);
					if (array2[0])
					{
						text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(string));
					}
					Reference reference9 = (Reference)obj9;
					object[] iListElem5 = new object[2] { reference9, reference8 };
					iJointType = "CATKinCylindricalJoint";
					Joint joint4 = mechanism.AddJoint(ref iJointType, iListElem5);
					text = "Chain/Part1." + Conversions.ToString(num4) + "/!Point.1";
					array3 = new object[1] { text };
					object[] arguments11 = array3;
					array2 = new bool[1] { true };
					object obj10 = CatiaCompat.CreateReferenceFromName(instance, ref text);
					if (array2[0])
					{
						text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(string));
					}
					Reference reference10 = (Reference)obj10;
					object[] iListElem6 = new object[2] { reference10, reference6 };
					iJointType = "CATKinPointCurveJoint";
					Joint joint5 = mechanism.AddJoint(ref iJointType, iListElem6);
					text = "Chain/Part1." + Conversions.ToString(num4) + "/!Point.2";
					array3 = new object[1] { text };
					object[] arguments12 = array3;
					array2 = new bool[1] { true };
					object obj11 = CatiaCompat.CreateReferenceFromName(instance, ref text);
					if (array2[0])
					{
						text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(string));
					}
					Reference reference11 = (Reference)obj11;
					object[] iListElem7 = new object[2] { reference11, reference6 };
					iJointType = "CATKinPointCurveJoint";
					Joint joint6 = mechanism.AddJoint(ref iJointType, iListElem7);
					text = "Chain/Part1." + Conversions.ToString(num4) + "/!Line.2";
					array3 = new object[1] { text };
					object[] arguments13 = array3;
					array2 = new bool[1] { true };
					object obj12 = CatiaCompat.CreateReferenceFromName(instance, ref text);
					if (array2[0])
					{
						text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(string));
					}
					Reference reference12 = (Reference)obj12;
					text = "Chain/Part1." + Conversions.ToString(num7) + "/!Line.2";
					array3 = new object[1] { text };
					object[] arguments14 = array3;
					array2 = new bool[1] { true };
					object obj13 = CatiaCompat.CreateReferenceFromName(instance, ref text);
					if (array2[0])
					{
						text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(string));
					}
					Reference reference13 = (Reference)obj13;
					object[] iListElem8 = new object[2] { reference12, reference13 };
					iJointType = "CATKinCylindricalJoint";
					Joint joint7 = mechanism.AddJoint(ref iJointType, iListElem8);
					num3++;
					num4++;
					num7++;
				}
				num4--;
				text = "Chain/Part1." + Conversions.ToString(num4) + "/!Line.1";
				array3 = new object[1] { text };
				object[] arguments15 = array3;
				array2 = new bool[1] { true };
				object obj14 = CatiaCompat.CreateReferenceFromName(instance, ref text);
				if (array2[0])
				{
					text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(string));
				}
				Reference reference14 = (Reference)obj14;
				text = "Chain/Part1." + Conversions.ToString(num7) + "/!Line.1";
				array3 = new object[1] { text };
				object[] arguments16 = array3;
				array2 = new bool[1] { true };
				object obj15 = CatiaCompat.CreateReferenceFromName(instance, ref text);
				if (array2[0])
				{
					text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(string));
				}
				Reference reference15 = (Reference)obj15;
				object[] iListElem9 = new object[2] { reference14, reference15 };
				iJointType = "CATKinCylindricalJoint";
				Joint joint8 = mechanism.AddJoint(ref iJointType, iListElem9);
				text = "Chain/Part1.1/!Join.1";
				array3 = new object[1] { text };
				object[] arguments17 = array3;
				array2 = new bool[1] { true };
				object obj16 = CatiaCompat.CreateReferenceFromName(instance, ref text);
				if (array2[0])
				{
					text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(string));
				}
				Reference reference16 = (Reference)obj16;
				text = "Chain/Part1." + Conversions.ToString(num7) + "/!Point.2";
				array3 = new object[1] { text };
				object[] arguments18 = array3;
				array2 = new bool[1] { true };
				object obj17 = CatiaCompat.CreateReferenceFromName(instance, ref text);
				if (array2[0])
				{
					text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(string));
				}
				Reference reference17 = (Reference)obj17;
				object[] iListElem10 = new object[2] { reference17, reference16 };
				iJointType = "CATKinPointCurveJoint";
				Joint joint9 = mechanism.AddJoint(ref iJointType, iListElem10);
				text = "Chain/Part1.1/!Line.5";
				array3 = new object[1] { text };
				object[] arguments19 = array3;
				array2 = new bool[1] { true };
				object obj18 = CatiaCompat.CreateReferenceFromName(instance, ref text);
				if (array2[0])
				{
					text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(string));
				}
				Reference reference18 = (Reference)obj18;
				text = "Chain/Part1.2/!Line.1";
				array3 = new object[1] { text };
				object[] arguments20 = array3;
				array2 = new bool[1] { true };
				object obj19 = CatiaCompat.CreateReferenceFromName(instance, ref text);
				if (array2[0])
				{
					text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(string));
				}
				Reference reference19 = (Reference)obj19;
				text = "Chain/Part1.1/!zx plane";
				array3 = new object[1] { text };
				object[] arguments21 = array3;
				array2 = new bool[1] { true };
				object obj20 = CatiaCompat.CreateReferenceFromName(instance, ref text);
				if (array2[0])
				{
					text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(string));
				}
				Reference reference20 = (Reference)obj20;
				text = "Chain/Part1.2/!xy plane";
				array3 = new object[1] { text };
				object[] arguments22 = array3;
				array2 = new bool[1] { true };
				object obj21 = CatiaCompat.CreateReferenceFromName(instance, ref text);
				if (array2[0])
				{
					text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(string));
				}
				Reference reference21 = (Reference)obj21;
				text = "Chain/Part1.1/!Line.6";
				array3 = new object[1] { text };
				object[] arguments23 = array3;
				array2 = new bool[1] { true };
				object obj22 = CatiaCompat.CreateReferenceFromName(instance, ref text);
				if (array2[0])
				{
					text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(string));
				}
				Reference reference22 = (Reference)obj22;
				text = "Chain/Part1.3/!Line.1";
				array3 = new object[1] { text };
				object[] arguments24 = array3;
				array2 = new bool[1] { true };
				object obj23 = CatiaCompat.CreateReferenceFromName(instance, ref text);
				if (array2[0])
				{
					text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(string));
				}
				Reference reference23 = (Reference)obj23;
				text = "Chain/Part1.1/!zx plane";
				array3 = new object[1] { text };
				object[] arguments25 = array3;
				array2 = new bool[1] { true };
				object obj24 = CatiaCompat.CreateReferenceFromName(instance, ref text);
				if (array2[0])
				{
					text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(string));
				}
				Reference reference24 = (Reference)obj24;
				text = "Chain/Part1.3/!xy plane";
				array3 = new object[1] { text };
				object[] arguments26 = array3;
				array2 = new bool[1] { true };
				object obj25 = CatiaCompat.CreateReferenceFromName(instance, ref text);
				if (array2[0])
				{
					text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(string));
				}
				Reference reference25 = (Reference)obj25;
				object[] iListElem11 = new object[4] { reference18, reference19, reference20, reference21 };
				object[] iListElem12 = new object[4] { reference22, reference23, reference24, reference25 };
				iJointType = "CATKinRevoluteJoint";
				Joint iJoint2 = mechanism.AddJoint(ref iJointType, iListElem11);
				iJointType = "CATKinRevoluteJoint";
				Joint iJoint3 = mechanism.AddJoint(ref iJointType, iListElem12);
				int nbJoints = mechanism.NbJoints;
				iJointType = "CATKinLengthCmd";
				MechanismCommand mechanismCommand = mechanism.AddCommand(ref iJointType, iJoint);
				iJointType = "CATKinAngleCmd";
				MechanismCommand mechanismCommand2 = mechanism.AddCommand(ref iJointType, iJoint2);
				iJointType = "CATKinAngleCmd";
				MechanismCommand mechanismCommand3 = mechanism.AddCommand(ref iJointType, iJoint3);
				Publications publications = (Publications)NewLateBinding.LateGet(instance, null, "Publications", new object[0], null, null, null);
				Parameters parameters = (Parameters)NewLateBinding.LateGet(instance, null, "Parameters", new object[0], null, null, null);
				object iIndex = "Mechanism.1\\KINTime";
				Dimension dimension = (Dimension)CatiaCompat.GetParameter(parameters, ref iIndex);
				dimension.Value = 10.0;
				int num10 = Conversions.ToInteger(MyProject.Forms.SPF1.TextBoxSprocket1teethNo.Text);
				int num11 = Conversions.ToInteger(MyProject.Forms.SPF1.TextBoxSproket2teethNo.Text);
				decimal num12 = Conversions.ToDecimal(MyProject.Forms.SPF1.TextBoxSprocketMechanismPitch.Text);
				decimal num13 = new decimal((double)num10 / (double)num11);
				decimal num14 = decimal.Divide(decimal.Multiply(new decimal(num10), num12), 5m);
				decimal num15 = new decimal((((double)num - (double)num10 / 2.0 - (double)num11 / 2.0) / 2.0 - 1.0 + (double)num11 / 2.0) * Convert.ToDouble(num12) - 1.73);
				Relations relations = (Relations)NewLateBinding.LateGet(instance, null, "Relations", new object[0], null, null, null);
				Parameters parameters2 = (Parameters)NewLateBinding.LateGet(instance, null, "Parameters", new object[0], null, null, null);
				iIndex = "Mechanism.1\\Commands\\Command.1\\Length";
				Length iOutputParameter = (Length)CatiaCompat.GetParameter(parameters2, ref iIndex);
				iJointType = "Formula.1";
				string iComment = "";
				string iFormulaBody = "Mechanism.1\\KINTime *" + Conversions.ToString(num14) + "*-1mm-" + Conversions.ToString(num15) + "*1mm";
				Formula formula = CatiaCompat.CreateFormula(relations, ref iJointType, ref iComment, iOutputParameter, ref iFormulaBody);
				iFormulaBody = "Formula.1";
				formula.Rename(ref iFormulaBody);
				Relations relations2 = (Relations)NewLateBinding.LateGet(instance, null, "Relations", new object[0], null, null, null);
				Parameters parameters3 = (Parameters)NewLateBinding.LateGet(instance, null, "Parameters", new object[0], null, null, null);
				iIndex = "Mechanism.1\\Commands\\Command.2\\Angle";
				Angle iOutputParameter2 = (Angle)CatiaCompat.GetParameter(parameters3, ref iIndex);
				iFormulaBody = "Formula.1";
				iComment = "";
				iJointType = "Mechanism.1\\KINTime *72deg/1s";
				Formula formula2 = CatiaCompat.CreateFormula(relations2, ref iFormulaBody, ref iComment, iOutputParameter2, ref iJointType);
				iFormulaBody = "Formula.2";
				formula2.Rename(ref iFormulaBody);
				Relations relations3 = (Relations)NewLateBinding.LateGet(instance, null, "Relations", new object[0], null, null, null);
				Parameters parameters4 = (Parameters)NewLateBinding.LateGet(instance, null, "Parameters", new object[0], null, null, null);
				iIndex = "Mechanism.1\\Commands\\Command.3\\Angle";
				Angle iOutputParameter3 = (Angle)CatiaCompat.GetParameter(parameters4, ref iIndex);
				iFormulaBody = "Formula.2";
				iComment = "";
				iJointType = "Mechanism.1\\Commands\\Command.2\\Angle *" + Conversions.ToString(num13);
				Formula formula3 = CatiaCompat.CreateFormula(relations3, ref iFormulaBody, ref iComment, iOutputParameter3, ref iJointType);
				iFormulaBody = "Formula.3";
				formula3.Rename(ref iFormulaBody);
			}
		}
	}
}
