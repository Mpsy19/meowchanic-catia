using System;
using System.IO;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class SprocketDB
	{
		public static void sprocketdatabase()
		{
			string path = CatiaCompat.ResolveRuntimePath("C:\\Program Files\\Spadantechnic\\DB\\Sprocket TypeA.txt");
			Array array = File.ReadAllLines(path);
			int num = 0;
			checked
			{
				using (StreamReader streamReader = new StreamReader(path))
				{
					string text = streamReader.ReadLine();
					while (text != null)
					{
						num++;
						text = streamReader.ReadLine();
						string text2 = Strings.Mid(text, 6, 10);
						string text3 = Strings.Mid(text, 16, 10);
						string text4 = Strings.Mid(text, 26, 10);
						if ((object)text4 != "")
						{
							text4 = Conversions.ToString(Conversions.ToDecimal(text4));
						}
						string text5 = Strings.Mid(text, 36, 10);
						if ((object)text5 != "")
						{
							text5 = Conversions.ToString(Conversions.ToDecimal(text5));
						}
						string text6 = Strings.Mid(text, 46, 10);
						if ((object)text6 != "")
						{
							text6 = Conversions.ToString(Conversions.ToDecimal(text6));
						}
						string text7 = Strings.Mid(text, 56, 10);
						if ((object)text7 != "")
						{
							text7 = Conversions.ToString(Conversions.ToDecimal(text7));
						}
						MyProject.Forms.SPF1.DataGridViewSprocketTypeA.Rows.Add(text2, text4, text6, text7, text3, text5);
						MyProject.Forms.FormChainSelection.DataGridViewSprocketTypeA.Rows.Add(text2, text4, text6, text7, text3, text5);
					}
				}
				MyProject.Forms.SPF1.DataGridViewSprocketTypeA.Rows.RemoveAt(MyProject.Forms.SPF1.DataGridViewSprocketTypeA.Rows.Count - 2);
			}
		}
	}
}
