using System;
using System.IO;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class ThBBDB
	{
		public static void ThBBdatabase()
		{
			string path = CatiaCompat.ResolveRuntimePath("C:\\Program Files\\Spadantechnic\\DB\\ThBB.txt");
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
						string text2 = Strings.Mid(text, 11, 20);
						string text3 = Strings.Mid(text, 1, 10);
						string text4 = Strings.Mid(text, 31, 10);
						string text5 = Strings.Mid(text, 41, 10);
						string text6 = Strings.Mid(text, 51, 10);
						string text7 = Strings.Mid(text, 61, 10);
						string text8 = Strings.Mid(text, 81, 10);
						string text9 = Conversions.ToString(num);
						MyProject.Forms.SPF1.DataGridViewThBB.Rows.Add(text2, text3, text4, text7, text6, text5, text8);
					}
				}
				MyProject.Forms.SPF1.DataGridViewThBB.Rows.RemoveAt(MyProject.Forms.SPF1.DataGridViewThBB.Rows.Count - 2);
			}
		}
	}
}
