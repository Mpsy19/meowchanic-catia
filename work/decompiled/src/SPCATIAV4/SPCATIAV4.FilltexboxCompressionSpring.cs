using Microsoft.VisualBasic.CompilerServices;
using SPCATIAV4.My;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class FilltexboxCompressionSpring
	{
		public static void FilltextboxCompressionSpring()
		{
			if (MyProject.Forms.SPF1.DataGridViewcompressionspring.CurrentRow == null) return;
			int index = MyProject.Forms.SPF1.DataGridViewcompressionspring.CurrentRow.Index;
			if (index < 0 || index >= MyProject.Forms.SPF1.DataGridViewcompressionspring.Rows.Count) return;
			string text = Conversions.ToString(MyProject.Forms.SPF1.DataGridViewcompressionspring[0, index].Value);
			string text2 = Conversions.ToString(MyProject.Forms.SPF1.DataGridViewcompressionspring[1, index].Value);
			string text3 = Conversions.ToString(MyProject.Forms.SPF1.DataGridViewcompressionspring[2, index].Value);
			string text4 = Conversions.ToString(MyProject.Forms.SPF1.DataGridViewcompressionspring[3, index].Value);
			MyProject.Forms.SPF1.TextBoxCompspringd.Text = text;
			MyProject.Forms.SPF1.TextBoxCompspringDh.Text = text2;
			MyProject.Forms.SPF1.TextBoxCompspringDd.Text = text3;
			MyProject.Forms.SPF1.TextBoxCompspringL0.Text = text4;
		}
	}
}
