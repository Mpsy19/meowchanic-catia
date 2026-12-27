using System;
using System.IO;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class CylindricalRollerThrustBearingDB
	{
		public static void CylindricalRollerThrustBearingDataBase()
		{
			string path = CatiaCompat.ResolveRuntimePath("C:\\Program Files\\Spadantechnic\\DB\\Cylindrical Roller Thrust Bearing.txt");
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
						string text9 = Conversions.ToString(num);
						MyProject.Forms.SPF1.DataGridViewCRTB.Rows.Add(text2, text3, text4, text5, text6, text7, text8);
					}
				}
				MyProject.Forms.SPF1.DataGridViewCRTB.Rows.RemoveAt(MyProject.Forms.SPF1.DataGridViewCRTB.Rows.Count - 2);
			}
		}
	}
}
