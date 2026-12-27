using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;

namespace MECMOD
{
	[ComImport]
	[TypeIdentifier]
	[CompilerGenerated]
	[Guid("81E35DCD-0FA5-0000-0280-030D3B000000")]
	public interface Axis2D : Geometry2D
	{
		void _VtblGap1_14();

		[DispId(1610874884)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CATBaseDispatch GetItem([In][MarshalAs(UnmanagedType.BStr)] ref string IDName);

		void _VtblGap2_5();

		[DispId(1611071488)]
		Line2D HorizontalReference
		{
			[DispId(1611071488)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		[DispId(1611071489)]
		Line2D VerticalReference
		{
			[DispId(1611071489)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}
