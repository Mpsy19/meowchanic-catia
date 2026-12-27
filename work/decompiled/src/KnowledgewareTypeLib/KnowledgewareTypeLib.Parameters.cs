using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;

namespace KnowledgewareTypeLib
{
	[ComImport]
	[Guid("60CE5A40-5478-11D1-A272-0000F87546FD")]
	[CompilerGenerated]
	[TypeIdentifier]
	public interface Parameters : Collection
	{
		void _VtblGap1_17();

		[DispId(1610940417)]
		[return: MarshalAs(UnmanagedType.Interface)]
		RealParam CreateReal([In][MarshalAs(UnmanagedType.BStr)] ref string iName, [In] double iValue);

		[DispId(1610940418)]
		[return: MarshalAs(UnmanagedType.Interface)]
		IntParam CreateInteger([In][MarshalAs(UnmanagedType.BStr)] ref string iName, [In] int iValue);

		void _VtblGap2_1();

		[DispId(1610940420)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Dimension CreateDimension([In][MarshalAs(UnmanagedType.BStr)] ref string iName, [In][MarshalAs(UnmanagedType.BStr)] ref string iMagnitude, [In] double iValue);

		void _VtblGap3_1();

		[DispId(1610940422)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Parameter Item([In][MarshalAs(UnmanagedType.Struct)] ref object iIndex);
	}
}
