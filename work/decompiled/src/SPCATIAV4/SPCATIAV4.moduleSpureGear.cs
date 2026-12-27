using Microsoft.VisualBasic.CompilerServices;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class moduleSpureGear
	{
		public static void SpureGear()
		{
			decimal num = MeowFoundations.ParseDecimal(MyProject.Forms.SPF1.moduleSpureTextBox.Text);
			long num2 = MeowFoundations.ParseLong(MyProject.Forms.SPF1.ZSpureTextBox.Text);
			decimal num3 = MeowFoundations.ParseDecimal(MyProject.Forms.SPF1.aSpureTextBox.Text);
			decimal num4 = MeowFoundations.ParseDecimal(MyProject.Forms.SPF1.thickSpureTextBox.Text);
			decimal num5 = MeowFoundations.ParseDecimal(MyProject.Forms.SPF1.borediameterSpureTextBox.Text);
		}
	}
}
