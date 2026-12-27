using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;

namespace HybridShapeTypeLib
{
	[ComImport]
	[TypeIdentifier]
	[Guid("89D7663F-57C8-0000-0280-020E60000000")]
	[CompilerGenerated]
	public interface HybridShapePointCoord : Point
	{
		void _VtblGap1_11();

		[DispId(1610874881)]
		CATBaseDispatch Parent
		{
			[DispId(1610874881)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		[DispId(1610874882)]
		new string Name
		{
			[DispId(1610874882)]
			[return: MarshalAs(UnmanagedType.BStr)]
			get;
			[DispId(1610874882)]
			[param: In]
			[param: MarshalAs(UnmanagedType.BStr)]
			set;
		}

		void _VtblGap2_9();

		[DispId(1611071491)]
		Reference PtRef
		{
			[DispId(1611071491)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
			[DispId(1611071491)]
			[param: In]
			[param: MarshalAs(UnmanagedType.Interface)]
			set;
		}
	}
}
