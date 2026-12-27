using Microsoft.VisualBasic.CompilerServices;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class InternalGear
	{
		public static void @internal()
		{
			decimal num = Conversions.ToDecimal(MyProject.Forms.SPF1.TextBoxInternalm.Text);
			long num2 = Conversions.ToLong(MyProject.Forms.SPF1.TextBoxInternalZ.Text);
			decimal num3 = Conversions.ToDecimal(MyProject.Forms.SPF1.TextBoxInternalThick.Text);
			decimal num4 = Conversions.ToDecimal(MyProject.Forms.SPF1.outerInternalTextBox.Text);
		}
	}
}
