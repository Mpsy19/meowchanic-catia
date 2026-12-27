using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace KnowledgewareTypeLib
{
	[ComImport]
	[TypeIdentifier]
	[Guid("0F5CFC52-FB7B-11D4-9F02-00508B6408C7")]
	[CompilerGenerated]
	public interface Law : Relation
	{
		void _VtblGap1_25();

		[DispId(1611071491)]
		void Rename([In][MarshalAs(UnmanagedType.BStr)] ref string iName);

		[DispId(1611071492)]
		void Modify([In][MarshalAs(UnmanagedType.BStr)] ref string iValue);

		void _VtblGap2_5();

		[DispId(1611137024)]
		void AddFormalParameter([In][MarshalAs(UnmanagedType.BStr)] ref string iName, [In][MarshalAs(UnmanagedType.BStr)] ref string iMagnitude);
	}
}
