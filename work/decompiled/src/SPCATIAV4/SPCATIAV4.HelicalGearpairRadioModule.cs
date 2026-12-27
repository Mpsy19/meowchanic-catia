using Microsoft.VisualBasic.CompilerServices;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class HelicalGearpairRadioModule
	{
		public static void HelicalGearpairRadio()
		{
			MyProject.Forms.SPF1.LabelHelicalGearZ2.Visible = true;
			MyProject.Forms.SPF1.TextBoxHelicalGearZ2.Visible = true;
			MyProject.Forms.SPF1.LabelHelicalGearRatio.Visible = true;
			MyProject.Forms.SPF1.TextBoxHelicalGearRatio.Visible = true;
			MyProject.Forms.SPF1.LabelHelicalCenterDistance.Visible = true;
			MyProject.Forms.SPF1.TextBoxHelicalCenterDistance.Visible = true;
			MyProject.Forms.SPF1.ButtonHelicalRefresh.Visible = true;
			MyProject.Forms.SPF1.PictureBoxHelicalPair.Visible = true;
			MyProject.Forms.SPF1.ButtonHelicalPairCreation.Visible = true;
			int num;
			int num2;
			double m;
			if (!MeowFoundations.TryParseInt(MyProject.Forms.SPF1.TextBoxHelicalZ.Text, out num)
				|| !MeowFoundations.TryParseInt(MyProject.Forms.SPF1.TextBoxHelicalGearZ2.Text, out num2)
				|| !MeowFoundations.TryParseNumber(MyProject.Forms.SPF1.TextBoxHelicalModule.Text, out m)
				|| num2 <= 0)
			{
				MyProject.Forms.SPF1.TextBoxHelicalGearRatio.Text = "";
				MyProject.Forms.SPF1.TextBoxHelicalCenterDistance.Text = "";
				return;
			}
			double num3 = (double)num / (double)num2;
			// ModuleHelicalGearPair uses transverse module m (rp = m * Z / 2).
			double num4 = MechanicalMath.SpurCenterDistance(m, num, num2);
			MyProject.Forms.SPF1.TextBoxHelicalGearRatio.Text = num3.ToString(System.Globalization.CultureInfo.CurrentCulture);
			MyProject.Forms.SPF1.TextBoxHelicalCenterDistance.Text = num4.ToString(System.Globalization.CultureInfo.CurrentCulture);
		}
	}
}
