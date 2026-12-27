using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using MECMOD;

namespace HybridShapeTypeLib
{
	[ComImport]
	[CompilerGenerated]
	[TypeIdentifier]
	[Guid("8C0F416A-4B7B-0000-0280-020E60000000")]
	public interface HybridShapeIntersection : HybridShape
	{
		void _VtblGap1_26();

		[DispId(1611005960)]
		int PointType
		{
			[DispId(1611005960)]
			get;
			[DispId(1611005960)]
			[param: In]
			set;
		}
	}
}
