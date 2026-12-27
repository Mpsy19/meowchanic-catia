using Microsoft.VisualBasic.CompilerServices;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class RackAndPinionModule
	{
		public static void RackAndPinion()
		{
			decimal num = Conversions.ToDecimal(MyProject.Forms.SPF1.TextBoxRackm.Text);
			long num2 = Conversions.ToLong(MyProject.Forms.SPF1.TextBoxRackZ1.Text);
			long num3 = Conversions.ToLong(MyProject.Forms.SPF1.TextBoxRackN.Text);
			decimal num4 = Conversions.ToDecimal(MyProject.Forms.SPF1.TextBoxRackThick.Text);
		}
	}
}
