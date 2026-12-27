using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;

namespace PARTITF
{
	[ComImport]
	[CompilerGenerated]
	[TypeIdentifier]
	[Guid("261D550A-3A50-11D1-A26C-0000F87546FD")]
	public interface Pad : Prism
	{
		void _VtblGap1_16();

		[DispId(1611005953)]
		void SetProfileElement([In][MarshalAs(UnmanagedType.Interface)] Reference iProfileElement);

		void _VtblGap2_2();

		[DispId(1611071490)]
		CatPrismOrientation DirectionOrientation
		{
			[DispId(1611071490)]
			get;
			[DispId(1611071490)]
			[param: In]
			set;
		}

		[DispId(1611071492)]
		bool IsSymmetric
		{
			[DispId(1611071492)]
			get;
			[DispId(1611071492)]
			[param: In]
			set;
		}

		void _VtblGap3_6();

		[DispId(1611071500)]
		Limit FirstLimit
		{
			[DispId(1611071500)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		[DispId(1611071501)]
		Limit SecondLimit
		{
			[DispId(1611071501)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}
