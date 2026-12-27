using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;

namespace HybridShapeTypeLib
{
	[ComImport]
	[CompilerGenerated]
	[Guid("8D7E9C5A-6FE2-0000-0280-020E60000000")]
	[TypeIdentifier]
	public interface HybridShapeCircleBitangentRadius : HybridShapeCircle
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
		void SetLimitation([In] int iLimitation);

		void _VtblGap3_23();

		[DispId(1611071502)]
		int DiscriminationIndex
		{
			[DispId(1611071502)]
			get;
			[DispId(1611071502)]
			[param: In]
			set;
		}

		[DispId(1611071504)]
		int BeginOfCircle
		{
			[DispId(1611071504)]
			get;
			[DispId(1611071504)]
			[param: In]
			set;
		}

		[DispId(1611071506)]
		int TangentOrientation1
		{
			[DispId(1611071506)]
			get;
			[DispId(1611071506)]
			[param: In]
			set;
		}

		[DispId(1611071508)]
		int TangentOrientation2
		{
			[DispId(1611071508)]
			get;
			[DispId(1611071508)]
			[param: In]
			set;
		}

		[DispId(1611071510)]
		int TrimMode
		{
			[DispId(1611071510)]
			get;
			[DispId(1611071510)]
			[param: In]
			set;
		}
	}
}
