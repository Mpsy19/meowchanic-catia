using System;
using System.IO;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class DRACBBDB
	{
		public static void DRACBBdatabase()
		{
			string path = CatiaCompat.ResolveRuntimePath("C:\\Program Files\\Spadantechnic\\DB\\DRACBB.txt");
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
						string text2 = Strings.Mid(text, 6, 20);
						string text3 = Strings.Mid(text, 26, 10);
						string text4 = Strings.Mid(text, 36, 10);
						string text5 = Strings.Mid(text, 46, 10);
						string text6 = Strings.Mid(text, 56, 10);
						string text7 = Conversions.ToString(num);
						MyProject.Forms.SPF1.DataGridViewDRACBB.Rows.Add(text2, text3, text5, text6, text4);
					}
				}
				MyProject.Forms.SPF1.DataGridViewDRACBB.Rows.RemoveAt(MyProject.Forms.SPF1.DataGridViewDRACBB.Rows.Count - 2);
			}
		}
	}
}
