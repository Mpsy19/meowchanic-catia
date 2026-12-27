using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;
using MECMOD;

namespace HybridShapeTypeLib
{
	[ComImport]
	[Guid("281BCFF0-EAD9-11D3-84EF-0000863E1BCE")]
	[TypeIdentifier]
	[CompilerGenerated]
	public interface HybridShapeHelix : HybridShape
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

		void _VtblGap2_20();

		[DispId(1611005968)]
		void SetStartingAngle([In] double iStartingAngle);

		[DispId(1611005969)]
		void SetHeight([In] double iHeight);

		void _VtblGap3_1();

		[DispId(1611005971)]
		Reference Profile
		{
			[DispId(1611005971)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
			[DispId(1611005971)]
			[param: In]
			[param: MarshalAs(UnmanagedType.Interface)]
			set;
		}

		[DispId(1611005973)]
		int PitchLawType
		{
			[DispId(1611005973)]
			get;
			[DispId(1611005973)]
			[param: In]
			set;
		}
	}
}
