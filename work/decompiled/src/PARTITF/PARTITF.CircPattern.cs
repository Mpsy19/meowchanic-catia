using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;

namespace PARTITF
{
	[ComImport]
	[TypeIdentifier]
	[Guid("5F2E8A03-669C-11D1-A27F-0000F87546FD")]
	[CompilerGenerated]
	public interface CircPattern : Pattern
	{
		void _VtblGap1_15();

		[DispId(1611071488)]
		AnyObject ItemToCopy
		{
			[DispId(1611071488)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
			[DispId(1611071488)]
			[param: In]
			[param: MarshalAs(UnmanagedType.Interface)]
			set;
		}

		void _VtblGap2_10();

		[DispId(1611137031)]
		AngularRepartition AngularRepartition
		{
			[DispId(1611137031)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		[DispId(1611137032)]
		CatCircularPatternParameters CircularPatternParameters
		{
			[DispId(1611137032)]
			get;
			[DispId(1611137032)]
			[param: In]
			set;
		}

		void _VtblGap3_3();

		[DispId(1611137037)]
		void SetRotationAxis([In][MarshalAs(UnmanagedType.Interface)] Reference iRotationAxis);
	}
}
