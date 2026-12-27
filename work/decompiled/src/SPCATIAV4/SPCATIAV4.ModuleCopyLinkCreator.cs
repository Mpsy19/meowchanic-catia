using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;
using MECMOD;
using Microsoft.VisualBasic.CompilerServices;
using ProductStructureTypeLib;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class ModuleCopyLinkCreator
	{
		public static void CopyLinkCreator()
		{
			int num = Conversions.ToInteger(MyProject.Forms.SPF1.TextBoxCLN.Text);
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
			Document activeDocument = application.ActiveDocument;
			Product product = (Product)NewLateBinding.LateGet(activeDocument, null, "Product", new object[0], null, null, null);
			checked
			{
				int num2 = (int)Math.Round((double)num / 2.0 - 1.0);
				int num3 = 1;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					activeDocument = application.ActiveDocument;
					Selection selection = activeDocument.Selection;
					selection.Clear();
					Products products = product.Products;
					object iIndex = "Part1." + Conversions.ToString((double)num / 2.0 + 4.0);
					Product iObject = products.Item(ref iIndex);
					selection.Add(iObject);
					selection.Copy();
					activeDocument = application.ActiveDocument;
					Selection selection2 = activeDocument.Selection;
					selection2.Clear();
					selection2.Add(product);
					selection2.Paste();
					num3++;
				}
				string iConnectionsType = "CATIAConstraints";
				Collection instance = product.Connections(ref iConnectionsType);
				int num6 = 6;
				int num7 = 3;
				int num8 = (int)Math.Round((double)num / 2.0 + 4.0);
				int num9 = num + 3;
				num3 = num8;
				while (true)
				{
					int num10 = num3;
					int num5 = num9;
					if (num10 <= num5)
					{
						iConnectionsType = "Chain/Part1." + Conversions.ToString(num3) + "/!Point.1";
						Reference reference = product.CreateReferenceFromName(ref iConnectionsType);
						iConnectionsType = "Chain/Part1.1/!Selection_BorderFVertex:(BEdge:(Brp:(GSMPoint." + Conversions.ToString(num6) + ");None:(Limits1:();Limits2:();+1);Cf11:());GSMNear." + Conversions.ToString(num7) + ";InSameTool;Z0;G4074)";
						Reference reference2 = product.CreateReferenceFromName(ref iConnectionsType);
						object[] array = new object[3] { 2, reference, reference2 };
						object[] arguments = array;
						bool[] array2 = new bool[3] { false, true, true };
						object obj = NewLateBinding.LateGet(instance, null, "AddBiEltCst", arguments, null, null, array2);
						if (array2[1])
						{
							reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(Reference));
						}
						if (array2[2])
						{
							reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[2]), typeof(Reference));
						}
						Constraint constraint = (Constraint)obj;
						num6 += 2;
						num7++;
						iConnectionsType = "Chain/Part1." + Conversions.ToString(num3) + "/!Point.2";
						reference = product.CreateReferenceFromName(ref iConnectionsType);
						iConnectionsType = "Chain/Part1.1/!Selection_BorderFVertex:(BEdge:(Brp:(GSMPoint." + Conversions.ToString(num6) + ");None:(Limits1:();Limits2:();+1);Cf11:());GSMNear." + Conversions.ToString(num7) + ";InSameTool;Z0;G4074)";
						reference2 = product.CreateReferenceFromName(ref iConnectionsType);
						object[] array3 = new object[3] { 2, reference, reference2 };
						object[] arguments2 = array3;
						array2 = new bool[3] { false, true, true };
						object obj2 = NewLateBinding.LateGet(instance, null, "AddBiEltCst", arguments2, null, null, array2);
						if (array2[1])
						{
							reference = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(Reference));
						}
						if (array2[2])
						{
							reference2 = (Reference)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[2]), typeof(Reference));
						}
						constraint = (Constraint)obj2;
						num6 += 2;
						num7++;
						product.Update();
						num3++;
						continue;
					}
					break;
				}
			}
		}
	}
}
