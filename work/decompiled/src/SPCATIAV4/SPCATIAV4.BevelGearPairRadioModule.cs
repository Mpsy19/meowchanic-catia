using Microsoft.VisualBasic.CompilerServices;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class BevelGearPairRadioModule
	{
		public static void BevelGearPairRadio()
		{
			MyProject.Forms.SPF1.PictureBoxBevelGearPair.Visible = true;
			MyProject.Forms.SPF1.ButtonBevelGearPair.Visible = true;
		}
	}
}
