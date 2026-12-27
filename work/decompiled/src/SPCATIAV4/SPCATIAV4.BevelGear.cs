using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class BevelGear
	{
		public static void bevel()
		{
			decimal num = Conversions.ToDecimal(MyProject.Forms.SPF1.TextBoxBevelm.Text);
			long num2 = Conversions.ToLong(MyProject.Forms.SPF1.Z1BevelTextBox.Text);
			long num3 = Conversions.ToLong(MyProject.Forms.SPF1.Z2BevelTextBox.Text);
			decimal num4 = Conversions.ToDecimal(MyProject.Forms.SPF1.idTextBox.Text);
			decimal num5 = Conversions.ToDecimal(MyProject.Forms.SPF1.dzTextBox.Text);
			decimal num6 = Conversions.ToDecimal(MyProject.Forms.SPF1.TextBoxBevelBoreDia.Text);
			decimal num7 = Conversions.ToDecimal(MyProject.Forms.SPF1.TextBoxBevelPressureAngle.Text);
			string text = MyProject.Forms.SPF1.TextBoxBevelGearScript.Text.Replace("m.Value", Conversions.ToString(num)).Replace("Z1.Value", Conversions.ToString(num2)).Replace("Z2.Value", Conversions.ToString(num3))
				.Replace("id.Value", Conversions.ToString(num4))
				.Replace("dz.Value", Conversions.ToString(num5))
				.Replace("borediameter.Value", Conversions.ToString(num6))
				.Replace("PAval", Conversions.ToString(num7))
				.Replace("BvelGear-", "BevelGear-" + Conversions.ToString(num) + "-" + Conversions.ToString(num2) + "-" + Conversions.ToString(num3) + "-" + Conversions.ToString(num7));
			MyProject.Computer.FileSystem.WriteAllText(CatiaCompat.ResolveRuntimePath("C:\\Program Files\\spadantechnic\\temp\\BevelGear.catvbs"), text, false);
			Process.Start(CatiaCompat.ResolveRuntimePath("C:\\Program Files\\spadantechnic\\temp\\BevelGear.catvbs"));
		}
	}
}
