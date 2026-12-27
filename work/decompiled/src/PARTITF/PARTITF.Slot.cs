using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;

namespace PARTITF
{
	[ComImport]
	[CompilerGenerated]
	[Guid("54D29251-5C11-11D1-A275-0000F87546FD")]
	[TypeIdentifier]
	public interface Slot : Sweep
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

		void _VtblGap2_2();

		[DispId(1611005953)]
		void SetProfileElement([In][MarshalAs(UnmanagedType.Interface)] Reference iProfileElement);

		void _VtblGap3_1();

		[DispId(1611071489)]
		Reference CenterCurveElement
		{
			[DispId(1611071489)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
			[DispId(1611071489)]
			[param: In]
			[param: MarshalAs(UnmanagedType.Interface)]
			set;
		}

		void _VtblGap4_2();

		[DispId(1611071493)]
		Reference PullingDirElement
		{
			[DispId(1611071493)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
			[DispId(1611071493)]
			[param: In]
			[param: MarshalAs(UnmanagedType.Interface)]
			set;
		}
	}
}
