using System;
using Microsoft.VisualBasic.CompilerServices;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class HelicalGearPairCreationModule
	{
		public static void HelicalGearPairCreation()
		{
			decimal value = Conversions.ToDecimal(MyProject.Forms.SPF1.TextBoxHelicalModule.Text);
			long num = Conversions.ToLong(MyProject.Forms.SPF1.TextBoxHelicalZ.Text);
			long num2 = Conversions.ToLong(MyProject.Forms.SPF1.TextBoxHelicalGearZ2.Text);
			decimal num3 = Conversions.ToDecimal(MyProject.Forms.SPF1.TextBoxHelicalPressureAngle.Text);
			decimal num4 = Conversions.ToDecimal(MyProject.Forms.SPF1.psiHelicalTextBox.Text);
			decimal num5 = decimal.Negate(num4);
			decimal num6 = Conversions.ToDecimal(MyProject.Forms.SPF1.TextBoxHelicalTick.Text);
			decimal num7 = Conversions.ToDecimal(MyProject.Forms.SPF1.TextBoxHelicalBoreDia.Text);
			decimal num8 = Conversions.ToDecimal(MyProject.Forms.SPF1.TextBoxHelicalCenterDistance.Text);
			decimal num9 = Conversions.ToDecimal(MyProject.Forms.SPF1.TextBoxHelicalGearRatio.Text);
			decimal num10 = new decimal(Convert.ToDouble(value) / Math.Cos(Convert.ToDouble(num4) * Math.PI / 180.0));
		}
	}
}
