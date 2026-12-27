using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace MECMOD
{
	[ComImport]
	[Guid("6ED8AC55-6B19-11D1-A280-0000F87546FD")]
	[TypeIdentifier]
	[CompilerGenerated]
	public interface Point2D : Geometry2D
	{
		void _VtblGap1_16();

		[DispId(1611005952)]
		int ReportName
		{
			[DispId(1611005952)]
			get;
			[DispId(1611005952)]
			[param: In]
			set;
		}
	}
}
