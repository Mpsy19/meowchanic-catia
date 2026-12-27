using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;

namespace HybridShapeTypeLib
{
	[ComImport]
	[TypeIdentifier]
	[CompilerGenerated]
	[Guid("89D765EC-F7B5-0000-0280-020E60000000")]
	public interface HybridShapeLineAngle : Line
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

		void _VtblGap2_7();

		[DispId(1611005955)]
		Reference FirstUptoElem
		{
			[DispId(1611005955)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
			[DispId(1611005955)]
			[param: In]
			[param: MarshalAs(UnmanagedType.Interface)]
			set;
		}

		[DispId(1611005957)]
		Reference SecondUptoElem
		{
			[DispId(1611005957)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
			[DispId(1611005957)]
			[param: In]
			[param: MarshalAs(UnmanagedType.Interface)]
			set;
		}
	}
}
