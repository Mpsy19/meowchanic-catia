using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;

namespace MECMOD
{
	[ComImport]
	[Guid("4865577D-3FF7-11D1-A26C-0000F87546FD")]
	[TypeIdentifier]
	[CompilerGenerated]
	public interface Shapes : Collection
	{
		void _VtblGap1_16();

		[DispId(1610940416)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape Item([In][MarshalAs(UnmanagedType.Struct)] ref object iIndex);
	}
}
