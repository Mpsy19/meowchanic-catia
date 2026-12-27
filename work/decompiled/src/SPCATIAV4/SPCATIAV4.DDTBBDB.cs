using System;
using System.IO;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class DDTBBDB
	{
		public static void DDTBBdatabase()
		{
			string path = CatiaCompat.ResolveRuntimePath("C:\\Program Files\\Spadantechnic\\DB\\DDTBB.txt");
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
						string text7 = Strings.Mid(text, 66, 10);
						string text8 = Strings.Mid(text, 76, 10);
						string text9 = Strings.Mid(text, 86, 10);
						string text10 = Conversions.ToString(num);
						MyProject.Forms.SPF1.DataGridViewDDTBB.Rows.Add(text2, text3, text4, text5, text7, text8, text6, text9);
					}
				}
				MyProject.Forms.SPF1.DataGridViewDDTBB.Rows.RemoveAt(MyProject.Forms.SPF1.DataGridViewDDTBB.Rows.Count - 2);
			}
		}
	}
}
