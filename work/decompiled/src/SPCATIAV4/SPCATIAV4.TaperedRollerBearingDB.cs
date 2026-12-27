using System;
using System.IO;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class TaperedRollerBearingDB
	{
		public static void TaperedRollerBearingDatabase()
		{
			string path = CatiaCompat.ResolveRuntimePath("C:\\Program Files\\Spadantechnic\\DB\\Tapered Roller Bearing.txt");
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
						string text5 = Strings.Mid(text, 36, 10);
						string text6 = Strings.Mid(text, 46, 10);
						string text7 = Strings.Mid(text, 56, 10);
						string text8 = Strings.Mid(text, 66, 10);
						string text9 = Strings.Mid(text, 76, 10);
						string text10 = Strings.Mid(text, 86, 10);
						string text11 = Strings.Mid(text, 96, 10);
						string text12 = Strings.Mid(text, 106, 10);
						string text13 = Strings.Mid(text, 121, 15);
						string text14 = Strings.Mid(text, 136, 15);
						string text15 = Strings.Mid(text, 151, 15);
						string text16 = Strings.Mid(text, 166, 15);
						string text17 = Strings.Mid(text, 181, 10);
						string text18 = Conversions.ToString(num);
						MyProject.Forms.SPF1.DataGridViewTRB.Rows.Add(text2, text3, text4, text5, text6, text7, text8, text9, text10, text11, text12, text13, text14, text15, text16, text17);
					}
				}
				MyProject.Forms.SPF1.DataGridViewTRB.Rows.RemoveAt(MyProject.Forms.SPF1.DataGridViewTRB.Rows.Count - 2);
			}
		}
	}
}
