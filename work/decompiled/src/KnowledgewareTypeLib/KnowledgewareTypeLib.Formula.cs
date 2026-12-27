using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace KnowledgewareTypeLib
{
	[ComImport]
	[CompilerGenerated]
	[TypeIdentifier]
	[Guid("13A1A882-5467-11D1-A272-0000F87546FD")]
	public interface Formula : Relation
	{
		void _VtblGap1_25();

		[DispId(1611071491)]
		void Rename([In][MarshalAs(UnmanagedType.BStr)] ref string iName);

		[DispId(1611071492)]
		void Modify([In][MarshalAs(UnmanagedType.BStr)] ref string iValue);
	}
}
