using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace INFITF
{
	[ComImport]
	[TypeIdentifier]
	[CompilerGenerated]
	[Guid("7FBD9BE6-3CBE-0000-0280-030BA6000000")]
	public interface Documents : Collection
	{
		void _VtblGap1_16();

		[DispId(1610940416)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Document Add([In][MarshalAs(UnmanagedType.BStr)] ref string docType);

		[DispId(1610940417)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Document Item([In][MarshalAs(UnmanagedType.Struct)] ref object iIndex);

		[DispId(1610940418)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Document Open([In][MarshalAs(UnmanagedType.BStr)] ref string iFileName);
	}
}
