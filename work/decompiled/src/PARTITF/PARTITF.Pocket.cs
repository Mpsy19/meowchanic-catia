using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;

namespace PARTITF
{
	[ComImport]
	[Guid("7D7061FC-6107-11D1-A27D-0000F87546FD")]
	[TypeIdentifier]
	[CompilerGenerated]
	public interface Pocket : Prism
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

		void _VtblGap3_2();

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

		[DispId(1611071494)]
		bool IsThin
		{
			[DispId(1611071494)]
			get;
			[DispId(1611071494)]
			[param: In]
			set;
		}

		void _VtblGap4_4();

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

		void _VtblGap5_1();

		[DispId(1611071503)]
		void SetDirection([In][MarshalAs(UnmanagedType.Interface)] Reference iLine);
	}
}
