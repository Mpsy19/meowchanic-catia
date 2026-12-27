using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;
using KnowledgewareTypeLib;

namespace PARTITF
{
	[ComImport]
	[TypeIdentifier]
	[Guid("EBF80473-64F8-11D1-A27F-0000F87546FD")]
	[CompilerGenerated]
	public interface Shaft : Revolution
	{
		void _VtblGap1_16();

		[DispId(1611005953)]
		void SetProfileElement([In][MarshalAs(UnmanagedType.Interface)] Reference iProfileElement);

		[DispId(1611071488)]
		Angle FirstAngle
		{
			[DispId(1611071488)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		void _VtblGap2_1();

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
