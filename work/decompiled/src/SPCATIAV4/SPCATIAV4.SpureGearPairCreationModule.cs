using Microsoft.VisualBasic.CompilerServices;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class SpureGearPairCreationModule
	{
		public static void SpureGearPairCreation()
		{
			decimal num = Conversions.ToDecimal(MyProject.Forms.SPF1.moduleSpureTextBox.Text);
			long num2 = Conversions.ToLong(MyProject.Forms.SPF1.ZSpureTextBox.Text);
			long num3 = Conversions.ToLong(MyProject.Forms.SPF1.TextBoxZ2SpureGear.Text);
			decimal num4 = Conversions.ToDecimal(MyProject.Forms.SPF1.aSpureTextBox.Text);
			decimal num5 = Conversions.ToDecimal(MyProject.Forms.SPF1.thickSpureTextBox.Text);
			decimal num6 = Conversions.ToDecimal(MyProject.Forms.SPF1.borediameterSpureTextBox.Text);
			decimal num7 = Conversions.ToDecimal(MyProject.Forms.SPF1.TextBoxCenterDistanceSpureGear.Text);
			decimal num8 = Conversions.ToDecimal(MyProject.Forms.SPF1.TextBoxRatioSpureGear.Text);
		}
	}
}
