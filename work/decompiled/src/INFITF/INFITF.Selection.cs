using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace INFITF
{
	[ComImport]
	[TypeIdentifier]
	[Guid("816AAD14-C5E5-0000-0280-030D3B000000")]
	[CompilerGenerated]
	public interface Selection : AnyObject
	{
		void _VtblGap1_15();

		[DispId(1610940416)]
		void Add([In][MarshalAs(UnmanagedType.Interface)] AnyObject iObject);

		[DispId(1610940417)]
		void Clear();

		void _VtblGap2_1();

		[DispId(1610940419)]
		void Copy();

		[DispId(1610940420)]
		void Paste();

		void _VtblGap3_6();

		[DispId(1610940427)]
		void Search([In][MarshalAs(UnmanagedType.BStr)] ref string iStringBSTR);

		void _VtblGap4_1();

		[DispId(1610940429)]
		VisPropertySet VisProperties
		{
			[DispId(1610940429)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		void _VtblGap5_3();

		[DispId(1610940433)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SelectedElement Item2([In] int iIndex);

		void _VtblGap6_1();

		[DispId(1610940435)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string SelectElement2([In][MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_VARIANT)] Array iFilterType, [In][MarshalAs(UnmanagedType.BStr)] ref string iMessage, [In] bool iObjectSelectionBeforeCommandUsePossibility);
	}
}
