using Microsoft.VisualBasic.CompilerServices;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class InternalGearPairRadioModule
	{
		public static void InternalGearPairRadio()
		{
			MyProject.Forms.SPF1.LabelInternalGearPairZ2.Visible = true;
			MyProject.Forms.SPF1.TextBoxInternalGearPairZ2.Visible = true;
			MyProject.Forms.SPF1.LabelInternalGearPairRatio.Visible = true;
			MyProject.Forms.SPF1.TextBoxInternalGearPairRatio.Visible = true;
			MyProject.Forms.SPF1.LabelInternalGearPairCD.Visible = true;
			MyProject.Forms.SPF1.TextBoxInternalGearPairCD.Visible = true;
			MyProject.Forms.SPF1.ButtonInternalGearPairRefresh.Visible = true;
			MyProject.Forms.SPF1.PictureBoxInternalGearPair.Visible = true;
			MyProject.Forms.SPF1.ButtonInternalGearPair.Visible = true;
			int num;
			int num2;
			double m;
			if (!MeowFoundations.TryParseInt(MyProject.Forms.SPF1.TextBoxInternalZ.Text, out num)
				|| !MeowFoundations.TryParseInt(MyProject.Forms.SPF1.TextBoxInternalGearPairZ2.Text, out num2)
				|| !MeowFoundations.TryParseNumber(MyProject.Forms.SPF1.TextBoxInternalm.Text, out m)
				|| num2 <= 0)
			{
				MyProject.Forms.SPF1.TextBoxInternalGearPairRatio.Text = "";
				MyProject.Forms.SPF1.TextBoxInternalGearPairCD.Text = "";
				return;
			}
			double num3 = (double)num / (double)num2;
			double num4 = m * (num - num2) / 2.0;
			MyProject.Forms.SPF1.TextBoxInternalGearPairRatio.Text = num3.ToString(System.Globalization.CultureInfo.CurrentCulture);
			MyProject.Forms.SPF1.TextBoxInternalGearPairCD.Text = num4.ToString(System.Globalization.CultureInfo.CurrentCulture);
		}
	}
}
