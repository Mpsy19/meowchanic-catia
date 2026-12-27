using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;

namespace MECMOD
{
	[ComImport]
	[Guid("EB50B19A-3B2D-11D1-A26C-0000F87546FD")]
	[TypeIdentifier]
	[CompilerGenerated]
	public interface Bodies : Collection
	{
		void _VtblGap1_17();

		[DispId(1610940417)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Body Item([In][MarshalAs(UnmanagedType.Struct)] ref object iIndex);
	}
}
