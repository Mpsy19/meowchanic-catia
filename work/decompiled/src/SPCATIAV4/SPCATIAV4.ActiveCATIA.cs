using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace SPCATIAV4
{
	[StandardModule]
	internal sealed class ActiveCATIA
	{
		public static void active()
		{
			Interaction.AppActivate("CATIA V5");
			int processId = default(int);
			Interaction.AppActivate(processId);
		}
	}
}
