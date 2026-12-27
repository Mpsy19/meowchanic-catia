using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;

namespace MECMOD
{
	[ComImport]
	[CompilerGenerated]
	[Guid("E567225A-E83D-11D2-9265-006094B9A462")]
	[TypeIdentifier]
	public interface HybridBodies : Collection
	{
		void _VtblGap1_16();

		[DispId(1610940416)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridBody Add();

		[DispId(1610940417)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridBody Item([In][MarshalAs(UnmanagedType.Struct)] ref object iIndex);
	}
}
