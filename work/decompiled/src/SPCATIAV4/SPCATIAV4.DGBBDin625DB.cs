using System;
using System.IO;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class DGBBDin625DB
	{
		public static void DGBBDin625DataBase()
		{
			string path = CatiaCompat.ResolveRuntimePath("C:\\Program Files\\Spadantechnic\\DB\\DGBB-Din 625.txt");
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
						string text2 = Strings.Mid(text, 51, 10);
						string text3 = Strings.Mid(text, 1, 10);
						string text4 = Strings.Mid(text, 11, 10);
						string text5 = Strings.Mid(text, 21, 10);
						string text6 = Strings.Mid(text, 31, 10);
						string text7 = Conversions.ToString(num);
						MyProject.Forms.SPF1.DataGridViewDeepGrooveBallBearing.Rows.Add(text2, text3, text4, text6, text5);
					}
				}
				MyProject.Forms.SPF1.DataGridViewDeepGrooveBallBearing.Rows.RemoveAt(MyProject.Forms.SPF1.DataGridViewDeepGrooveBallBearing.Rows.Count - 2);
			}
		}
	}
}
