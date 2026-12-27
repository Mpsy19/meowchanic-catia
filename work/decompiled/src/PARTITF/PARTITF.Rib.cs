using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;

namespace PARTITF
{
	[ComImport]
	[CompilerGenerated]
	[Guid("FD82D46B-5C10-11D1-A275-0000F87546FD")]
	[TypeIdentifier]
	public interface Rib : Sweep
	{
		void _VtblGap1_16();

		[DispId(1611005953)]
		void SetProfileElement([In][MarshalAs(UnmanagedType.Interface)] Reference iProfileElement);

		void _VtblGap2_1();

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

		void _VtblGap3_2();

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
