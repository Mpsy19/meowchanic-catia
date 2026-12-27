using Microsoft.VisualBasic.CompilerServices;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class SpureGearPairRadioModule
	{
		public static void spuregearpairRadio()
		{
			MyProject.Forms.SPF1.Z2SpureGear.Visible = true;
			MyProject.Forms.SPF1.TextBoxZ2SpureGear.Visible = true;
			MyProject.Forms.SPF1.LableRatioSpureGear.Visible = true;
			MyProject.Forms.SPF1.TextBoxRatioSpureGear.Visible = true;
			MyProject.Forms.SPF1.LableCenterDistanceSpureGear.Visible = true;
			MyProject.Forms.SPF1.TextBoxCenterDistanceSpureGear.Visible = true;
			MyProject.Forms.SPF1.PictureBoxSpureGearPair.Visible = true;
			MyProject.Forms.SPF1.ButtonSpureGearPairCreation.Visible = true;
			int num;
			int num2;
			double m;
			if (!MeowFoundations.TryParseInt(MyProject.Forms.SPF1.ZSpureTextBox.Text, out num)
				|| !MeowFoundations.TryParseInt(MyProject.Forms.SPF1.TextBoxZ2SpureGear.Text, out num2)
				|| !MeowFoundations.TryParseNumber(MyProject.Forms.SPF1.moduleSpureTextBox.Text, out m)
				|| num2 <= 0)
			{
				MyProject.Forms.SPF1.TextBoxRatioSpureGear.Text = "";
				MyProject.Forms.SPF1.TextBoxCenterDistanceSpureGear.Text = "";
				return;
			}
			double num3 = (double)num / (double)num2;
			double num4 = MechanicalMath.SpurCenterDistance(m, num, num2);
			MyProject.Forms.SPF1.TextBoxRatioSpureGear.Text = num3.ToString(System.Globalization.CultureInfo.CurrentCulture);
			MyProject.Forms.SPF1.TextBoxCenterDistanceSpureGear.Text = num4.ToString(System.Globalization.CultureInfo.CurrentCulture);
		}
	}
}
