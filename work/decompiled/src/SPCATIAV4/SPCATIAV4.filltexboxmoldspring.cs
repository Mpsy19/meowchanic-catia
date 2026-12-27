using Microsoft.VisualBasic.CompilerServices;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class filltexboxmoldspring
	{
		public static void filltextboxmoldspring()
		{
			if (MyProject.Forms.SPF1.DataGridViewMoldSpring.CurrentRow == null) return;
			int index = MyProject.Forms.SPF1.DataGridViewMoldSpring.CurrentRow.Index;
			if (index < 0 || index >= MyProject.Forms.SPF1.DataGridViewMoldSpring.Rows.Count) return;
			string text = Conversions.ToString(MyProject.Forms.SPF1.DataGridViewMoldSpring[0, index].Value);
			string text2 = Conversions.ToString(MyProject.Forms.SPF1.DataGridViewMoldSpring[1, index].Value);
			string text3 = Conversions.ToString(MyProject.Forms.SPF1.DataGridViewMoldSpring[2, index].Value);
			string text4 = Conversions.ToString(MyProject.Forms.SPF1.DataGridViewMoldSpring[3, index].Value);
			string text5 = Conversions.ToString(MyProject.Forms.SPF1.DataGridViewMoldSpring[4, index].Value);
			string text6 = Conversions.ToString(MyProject.Forms.SPF1.DataGridViewMoldSpring[5, index].Value);
			MyProject.Forms.SPF1.TextBoxPartNumber.Text = text;
			MyProject.Forms.SPF1.TextBoxDh.Text = text2;
			MyProject.Forms.SPF1.TextBoxDd.Text = text3;
			MyProject.Forms.SPF1.TextBoxL0.Text = text4;
			MyProject.Forms.SPF1.TextBoxb.Text = text5;
			MyProject.Forms.SPF1.TextBoxh.Text = text6;
		}
	}
}
