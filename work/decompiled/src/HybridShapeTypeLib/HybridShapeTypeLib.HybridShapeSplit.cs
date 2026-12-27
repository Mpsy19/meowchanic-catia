using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;
using MECMOD;

namespace HybridShapeTypeLib
{
	[ComImport]
	[Guid("8C89B265-4A22-0000-0280-020E60000000")]
	[TypeIdentifier]
	[CompilerGenerated]
	public interface HybridShapeSplit : HybridShape
	{
		void _VtblGap1_11();

		[DispId(1610874881)]
		CATBaseDispatch Parent
		{
			[DispId(1610874881)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}
