using System;
using Microsoft.VisualBasic.CompilerServices;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class ModuleSprocketMechanismCalculate
	{
		public static void SprocketMechanismCalculate()
		{
			decimal value = Conversions.ToDecimal(MyProject.Forms.SPF1.TextBoxSprocketMechanismPitch.Text);
			int num = Conversions.ToInteger(MyProject.Forms.SPF1.TextBoxSprocket1teethNo.Text);
			int num2 = Conversions.ToInteger(MyProject.Forms.SPF1.TextBoxSproket2teethNo.Text);
			int num3 = Conversions.ToInteger(MyProject.Forms.SPF1.TextBoxCLN.Text);
			decimal num4 = new decimal(Convert.ToDouble(value) / Math.Sin(Math.PI / (double)num));
			decimal num5 = new decimal(Convert.ToDouble(value) / Math.Sin(Math.PI / (double)num2));
			MyProject.Forms.SPF1.TextBoxSproket1PitchDia.Text = Conversions.ToString(num4);
			MyProject.Forms.SPF1.TextBoxSproket2PitchDia.Text = Conversions.ToString(num5);
			MyProject.Forms.SPF1.TextBoxCenterDistance.Text = Conversions.ToString(Math.Sqrt(Math.Pow(((double)num3 - (double)num / 2.0 - (double)num2 / 2.0) / 2.0 * Convert.ToDouble(value), 2.0) - Math.Pow(Convert.ToDouble(decimal.Subtract(decimal.Divide(num4, 2m), decimal.Divide(num5, 2m))), 2.0)));
		}
	}
}
