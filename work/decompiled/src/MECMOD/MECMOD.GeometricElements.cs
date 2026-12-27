using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;

namespace MECMOD
{
	[ComImport]
	[Guid("6ECEC8A4-6A86-11D1-A280-0000F87546FD")]
	[CompilerGenerated]
	[TypeIdentifier]
	public interface GeometricElements : Collection
	{
		void _VtblGap1_16();

		[DispId(1610940416)]
		[return: MarshalAs(UnmanagedType.Interface)]
		GeometricElement Item([In][MarshalAs(UnmanagedType.Struct)] ref object iIndex);
	}
}
