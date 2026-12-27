using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using KnowledgewareTypeLib;
using MECMOD;

namespace HybridShapeTypeLib
{
	[ComImport]
	[TypeIdentifier]
	[CompilerGenerated]
	[Guid("89640425-AE4A-0000-0280-020E60000000")]
	public interface HybridShapeExtrude : HybridShape
	{
		void _VtblGap1_18();

		[DispId(1611005952)]
		Length BeginOffset
		{
			[DispId(1611005952)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}
