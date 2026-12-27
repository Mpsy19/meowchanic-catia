using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;

namespace HybridShapeTypeLib
{
	[ComImport]
	[CompilerGenerated]
	[Guid("89D76644-25B0-0000-0280-020E60000000")]
	[TypeIdentifier]
	public interface HybridShapePointOnCurve : Point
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

		void _VtblGap2_15();

		[DispId(1611071497)]
		int DistanceType
		{
			[DispId(1611071497)]
			get;
			[DispId(1611071497)]
			[param: In]
			set;
		}
	}
}
