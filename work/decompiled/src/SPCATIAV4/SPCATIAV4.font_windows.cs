using System.Drawing;
using System.Drawing.Text;
using Microsoft.VisualBasic.CompilerServices;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class font_windows
	{
		public static void fonttype()
		{
			InstalledFontCollection installedFontCollection = new InstalledFontCollection();
			FontFamily[] families = installedFontCollection.Families;
			foreach (FontFamily fontFamily in families)
			{
				MyProject.Forms.SPF1.ComboBoxFont.Items.Add(fontFamily.Name);
			}
		}
	}
}
