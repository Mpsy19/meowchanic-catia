using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;

namespace MECMOD
{
	[ComImport]
	[CompilerGenerated]
	[TypeIdentifier]
	[Guid("89734E01-834A-0000-0280-020C70000000")]
	public interface HybridShapes : Collection
	{
		void _VtblGap1_16();

		[DispId(1610940416)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HybridShape Item([In][MarshalAs(UnmanagedType.Struct)] ref object iIndex);
	}
}
