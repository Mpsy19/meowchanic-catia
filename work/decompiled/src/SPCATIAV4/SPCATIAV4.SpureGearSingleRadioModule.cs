using Microsoft.VisualBasic.CompilerServices;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class SpureGearSingleRadioModule
	{
		public static void SpureGearSingleRadio()
		{
			MyProject.Forms.SPF1.Z2SpureGear.Visible = false;
			MyProject.Forms.SPF1.TextBoxZ2SpureGear.Visible = false;
			MyProject.Forms.SPF1.LableRatioSpureGear.Visible = false;
			MyProject.Forms.SPF1.TextBoxRatioSpureGear.Visible = false;
			MyProject.Forms.SPF1.LableCenterDistanceSpureGear.Visible = false;
			MyProject.Forms.SPF1.TextBoxCenterDistanceSpureGear.Visible = false;
		}
	}
}
