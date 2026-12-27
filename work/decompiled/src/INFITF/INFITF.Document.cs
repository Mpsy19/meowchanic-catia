using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace INFITF
{
	[ComImport]
	[CompilerGenerated]
	[TypeIdentifier]
	[Guid("7FBD9D5A-CFBA-0000-0280-030BA6000000")]
	public interface Document : AnyObject
	{
		void _VtblGap1_14();

		[DispId(1610874884)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CATBaseDispatch GetItem([In][MarshalAs(UnmanagedType.BStr)] ref string IDName);

		void _VtblGap2_7();

		[DispId(1610940423)]
		Selection Selection
		{
			[DispId(1610940423)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		void _VtblGap3_12();

		[DispId(1610940436)]
		void SaveAs([In][MarshalAs(UnmanagedType.BStr)] ref string fileName);

		[DispId(1610940437)]
		void ExportData([In][MarshalAs(UnmanagedType.BStr)] ref string fileName, [In][MarshalAs(UnmanagedType.BStr)] ref string format);

		[DispId(1610940438)]
		void Close();

		[DispId(1610940439)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Workbench GetWorkbench([In][MarshalAs(UnmanagedType.BStr)] ref string workbenchName);
	}
}
