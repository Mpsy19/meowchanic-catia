using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;

namespace MECMOD
{
	[ComImport]
	[Guid("680371C6-3B2B-11D1-A26C-0000F87546FD")]
	[TypeIdentifier]
	[CompilerGenerated]
	public interface Sketches : Collection
	{
		void _VtblGap1_16();

		[DispId(1610940416)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Sketch Add([In][MarshalAs(UnmanagedType.Interface)] Reference iPlane);

		[DispId(1610940417)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Sketch Item([In][MarshalAs(UnmanagedType.Struct)] ref object iIndex);
	}
}
