using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace MECMOD
{
	[ComImport]
	[Guid("A014ABDE-6B19-11D1-A280-0000F87546FD")]
	[TypeIdentifier]
	[CompilerGenerated]
	public interface Line2D : Curve2D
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

		void _VtblGap2_2();

		[DispId(1611071488)]
		Point2D StartPoint
		{
			[DispId(1611071488)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
			[DispId(1611071488)]
			[param: In]
			[param: MarshalAs(UnmanagedType.Interface)]
			set;
		}

		[DispId(1611071490)]
		Point2D EndPoint
		{
			[DispId(1611071490)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
			[DispId(1611071490)]
			[param: In]
			[param: MarshalAs(UnmanagedType.Interface)]
			set;
		}
	}
}
