using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;

namespace PARTITF
{
	[ComImport]
	[CompilerGenerated]
	[Guid("5F06E422-B21C-11D2-A628-00A0C95AF7F0")]
	[TypeIdentifier]
	public interface CloseSurface : SurfaceBasedShape
	{
		void _VtblGap1_15();

		[DispId(1611005952)]
		Reference Surface
		{
			[DispId(1611005952)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
			[DispId(1611005952)]
			[param: In]
			[param: MarshalAs(UnmanagedType.Interface)]
			set;
		}
	}
}
