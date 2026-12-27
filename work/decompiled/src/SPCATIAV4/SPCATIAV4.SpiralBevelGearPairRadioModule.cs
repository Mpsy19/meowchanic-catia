using Microsoft.VisualBasic.CompilerServices;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class SpiralBevelGearPairRadioModule
	{
		public static void SpiralBevelGearPairRadio()
		{
			MyProject.Forms.SPF1.ButtonSpiralBevelGearPair.Visible = true;
			MyProject.Forms.SPF1.PictureBoxSpiralBevelGearPair.Visible = true;
			MyProject.Forms.SPF1.LabelDirection.Visible = false;
			MyProject.Forms.SPF1.ComboBoxSpiralBevelDirection.Visible = false;
		}
	}
}
