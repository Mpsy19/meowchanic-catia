using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;

namespace KnowledgewareTypeLib
{
	[ComImport]
	[TypeIdentifier]
	[CompilerGenerated]
	[Guid("BFB06FF8-5478-11D1-A272-0000F87546FD")]
	public interface Relations : Collection
	{
		void _VtblGap1_16();

		[DispId(1610940416)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Formula CreateFormula([In][MarshalAs(UnmanagedType.BStr)] ref string iName, [In][MarshalAs(UnmanagedType.BStr)] ref string iComment, [In][MarshalAs(UnmanagedType.Interface)] Parameter iOutputParameter, [In][MarshalAs(UnmanagedType.BStr)] ref string iFormulaBody);

		void _VtblGap2_4();

		[DispId(1610940421)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Law CreateLaw([In][MarshalAs(UnmanagedType.BStr)] ref string iName, [In][MarshalAs(UnmanagedType.BStr)] ref string iComment, [In][MarshalAs(UnmanagedType.BStr)] ref string iLawBody);
	}
}
