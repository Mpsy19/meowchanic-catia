using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;

namespace PARTITF
{
	[ComImport]
	[CompilerGenerated]
	[TypeIdentifier]
	[Guid("28A29A87-64F9-11D1-A27F-0000F87546FD")]
	public interface Groove : Revolution
	{
		void _VtblGap1_16();

		[DispId(1611005953)]
		void SetProfileElement([In][MarshalAs(UnmanagedType.Interface)] Reference iProfileElement);

		void _VtblGap2_2();

		[DispId(1611071490)]
		Reference RevoluteAxis
		{
			[DispId(1611071490)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
			[DispId(1611071490)]
			[param: In]
			[param: MarshalAs(UnmanagedType.Interface)]
			set;
		}
	}
}
