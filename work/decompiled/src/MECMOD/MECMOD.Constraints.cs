using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;

namespace MECMOD
{
	[ComImport]
	[Guid("6B70F3B3-6BCF-11D1-A280-0000F87546FD")]
	[CompilerGenerated]
	[TypeIdentifier]
	public interface Constraints : Collection
	{
		void _VtblGap1_19();

		[DispId(1610940419)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Constraint AddBiEltCst([In] CatConstraintType iCstType, [In][MarshalAs(UnmanagedType.Interface)] Reference iFirstElem, [In][MarshalAs(UnmanagedType.Interface)] Reference iSecondElem);
	}
}
