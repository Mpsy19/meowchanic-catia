using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;

namespace DRAFTINGITF
{
	[ComImport]
	[CompilerGenerated]
	[Guid("1101E0C8-6A7E-11D2-AD4B-00609419AF4F")]
	[TypeIdentifier]
	public interface DrawingText : AnyObject
	{
		void _VtblGap1_34();

		[DispId(1610940435)]
		void SetFontSize([In] int iFirst, [In] int inbCharacter, [In] double iFontSize);

		void _VtblGap2_1();

		[DispId(1610940437)]
		void SetFontName([In] int iFirst, [In] int inbCharacter, [In][MarshalAs(UnmanagedType.BStr)] ref string iFontName);
	}
}
