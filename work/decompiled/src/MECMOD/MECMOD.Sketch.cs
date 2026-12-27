using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;

namespace MECMOD
{
	[ComImport]
	[TypeIdentifier]
	[Guid("EE3021B2-3B09-11D1-A26C-0000F87546FD")]
	[CompilerGenerated]
	public interface Sketch : AnyObject
	{
		new void _VtblGap1_12();

		[DispId(1610874882)]
		[return: MarshalAs(UnmanagedType.BStr)]
		new string get_Name();

		[DispId(1610874882)]
		new void set_Name([In][MarshalAs(UnmanagedType.BStr)] ref string oNameBSTR);

		void _VtblGap2_1();

		[DispId(1610940416)]
		GeometricElements GeometricElements
		{
			[DispId(1610940416)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		[DispId(1610940417)]
		Constraints Constraints
		{
			[DispId(1610940417)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		void _VtblGap3_1();

		[DispId(1610940419)]
		Line2D CenterLine
		{
			[DispId(1610940419)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
			[DispId(1610940419)]
			[param: In]
			[param: MarshalAs(UnmanagedType.Interface)]
			set;
		}

		[DispId(1610940421)]
		Axis2D AbsoluteAxis
		{
			[DispId(1610940421)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		void _VtblGap4_1();

		[DispId(1610940423)]
		void SetAbsoluteAxisData([In][MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_VARIANT)] Array iAxisData);

		[DispId(1610940424)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Factory2D OpenEdition();

		[DispId(1610940425)]
		void CloseEdition();
	}
}
