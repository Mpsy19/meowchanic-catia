using System;
using System.IO;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class compresssionSpringDB
	{
		public static void CompressionSpringdatabase()
		{
			string path = CatiaCompat.ResolveRuntimePath("C:\\Program Files\\Spadantechnic\\DB\\compression Spring.txt");
			Array array = File.ReadAllLines(path);
			int num = 0;
			using (StreamReader streamReader = new StreamReader(path))
			{
				string text = streamReader.ReadLine();
				while (text != null)
				{
					num = checked(num + 1);
					text = streamReader.ReadLine();
					string text2 = Strings.Mid(text, 1, 10);
					string text3 = Strings.Mid(text, 11, 10);
					string text4 = Strings.Mid(text, 21, 10);
					string text5 = Strings.Mid(text, 31, 10);
					MyProject.Forms.SPF1.DataGridViewcompressionspring.Rows.Add(text2, text4, text3, text5);
				}
			}
		}
	}
}
