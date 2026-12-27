using Microsoft.VisualBasic.CompilerServices;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class InternalGearPairModule
	{
		public static void InternalGearPairold()
		{
			decimal num = Conversions.ToDecimal(MyProject.Forms.SPF1.TextBoxInternalm.Text);
			long num2 = Conversions.ToLong(MyProject.Forms.SPF1.TextBoxInternalZ.Text);
			long num3 = Conversions.ToLong(MyProject.Forms.SPF1.TextBoxInternalGearPairZ2.Text);
			decimal num4 = Conversions.ToDecimal(MyProject.Forms.SPF1.TextBoxInternalThick.Text);
			decimal num5 = Conversions.ToDecimal(MyProject.Forms.SPF1.outerInternalTextBox.Text);
			decimal num6 = Conversions.ToDecimal(MyProject.Forms.SPF1.TextBoxInternalGearPairCD.Text);
			decimal num7 = Conversions.ToDecimal(MyProject.Forms.SPF1.TextBoxInternalGearPairRatio.Text);
		}
	}
}
