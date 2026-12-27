using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;

namespace PARTITF
{
	[ComImport]
	[CompilerGenerated]
	[Guid("20D0ECB9-65AD-11D1-A27F-0000F87546FD")]
	[TypeIdentifier]
	public interface Split : SurfaceBasedShape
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
