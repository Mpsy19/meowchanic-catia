using System;
using System.Drawing;
using System.IO;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class MoldSpringDB
	{
		public static void Moldspringdatabase()
		{
			string path = CatiaCompat.ResolveRuntimePath("C:\\Program Files\\Spadantechnic\\DB\\MoldSpring-shabestari.txt");
			var dgv = MyProject.Forms.SPF1.DataGridViewMoldSpring;
			dgv.Tag = "MeowCatalogMoldSpring";
			MeowCatalogTable.EnsureMoldLoadClassColumn(dgv);
			dgv.Rows.Clear();
			using (StreamReader streamReader = new StreamReader(path))
			{
				string text;
				while ((text = streamReader.ReadLine()) != null)
				{
					if (string.IsNullOrWhiteSpace(text)) continue;
					string text2 = Strings.Mid(text, 1, 20).Trim();
					string text3 = Strings.Mid(text, 21, 10).Trim();
					string text4 = Strings.Mid(text, 31, 10).Trim();
					string text5 = Strings.Mid(text, 41, 10).Trim();
					string text6 = Strings.Mid(text, 51, 10).Trim();
					string text7 = Strings.Mid(text, 61, 10).Trim();
					string text8 = Strings.Mid(text, 71, 10).Trim();
					string code = text2.Split(' ')[0];
					string loadClass = MeowCatalogTable.MoldSpringLoadClassName(code);
					int rowIdx = dgv.Rows.Add(text2, text3, text4, text5, text6, text7, text8, loadClass);
					Color bg = MeowCatalogTable.MoldSpringLoadColor(code);
					Color fg = MeowCatalogTable.TextOn(bg);
					dgv.Rows[rowIdx].DefaultCellStyle.BackColor = bg;
					dgv.Rows[rowIdx].DefaultCellStyle.ForeColor = fg;
					dgv.Rows[rowIdx].DefaultCellStyle.SelectionBackColor = bg;
					dgv.Rows[rowIdx].DefaultCellStyle.SelectionForeColor = fg;
				}
			}
		}
	}
}
