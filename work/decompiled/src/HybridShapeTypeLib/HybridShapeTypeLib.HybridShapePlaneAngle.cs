using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace HybridShapeTypeLib
{
	[ComImport]
	[TypeIdentifier]
	[CompilerGenerated]
	[Guid("89D7661A-9109-0000-0280-020E60000000")]
	public interface HybridShapePlaneAngle : Plane
	{
		void _VtblGap1_35();

		[DispId(1611071495)]
		bool ProjectionMode
		{
			[DispId(1611071495)]
			get;
			[DispId(1611071495)]
			[param: In]
			set;
		}
	}
}
