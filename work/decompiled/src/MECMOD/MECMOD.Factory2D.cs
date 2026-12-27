using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;

namespace MECMOD
{
	[ComImport]
	[TypeIdentifier]
	[Guid("80EC75FA-AE47-0000-0280-030BA6000000")]
	[CompilerGenerated]
	public interface Factory2D : AnyObject
	{
		void _VtblGap1_15();

		[DispId(1610940416)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Point2D CreatePoint([In] double iX, [In] double iY);

		void _VtblGap2_1();

		[DispId(1610940418)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Line2D CreateLine([In] double iX1, [In] double iY1, [In] double iX2, [In] double iY2);
	}
}
