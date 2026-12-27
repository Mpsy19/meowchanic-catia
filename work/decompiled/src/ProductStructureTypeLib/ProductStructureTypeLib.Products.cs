using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;

namespace ProductStructureTypeLib
{
	[ComImport]
	[Guid("01B73398-5B43-11D1-A124-080009DCA4AE")]
	[CompilerGenerated]
	[TypeIdentifier]
	public interface Products : Collection
	{
		void _VtblGap1_19();

		[DispId(1610940419)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Product AddNewComponent([In][MarshalAs(UnmanagedType.BStr)] ref string iDocumenType, [In][MarshalAs(UnmanagedType.BStr)] ref string iPartNumber);

		void _VtblGap2_1();

		[DispId(1610940421)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Product Item([In][MarshalAs(UnmanagedType.Struct)] ref object iIndex);
	}
}
