using System;
using Microsoft.VisualBasic.CompilerServices;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class HelicalGear
	{
		public static void helical()
		{
			decimal value = Conversions.ToDecimal(MyProject.Forms.SPF1.TextBoxHelicalModule.Text);
			long num = Conversions.ToLong(MyProject.Forms.SPF1.TextBoxHelicalZ.Text);
			decimal num2 = Conversions.ToDecimal(MyProject.Forms.SPF1.TextBoxHelicalPressureAngle.Text);
			decimal num3 = Conversions.ToDecimal(MyProject.Forms.SPF1.psiHelicalTextBox.Text);
			decimal num4 = decimal.Negate(num3);
			decimal num5 = Conversions.ToDecimal(MyProject.Forms.SPF1.TextBoxHelicalTick.Text);
			decimal num6 = Conversions.ToDecimal(MyProject.Forms.SPF1.TextBoxHelicalBoreDia.Text);
			decimal num7 = new decimal(Convert.ToDouble(value) / Math.Cos(Convert.ToDouble(num3) * Math.PI / 180.0));
		}
	}
}
