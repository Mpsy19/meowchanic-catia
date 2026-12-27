using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace INFITF
{
	[ComImport]
	[TypeIdentifier]
	[CompilerGenerated]
	[Guid("69274990-9DBE-11D4-A74B-0004AC37AE57")]
	public interface VisPropertySet : AnyObject
	{
		void _VtblGap1_11();

		[DispId(1610874881)]
		CATBaseDispatch Parent
		{
			[DispId(1610874881)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		[DispId(1610874882)]
		new string Name
		{
			[DispId(1610874882)]
			[return: MarshalAs(UnmanagedType.BStr)]
			get;
			[DispId(1610874882)]
			[param: In]
			[param: MarshalAs(UnmanagedType.BStr)]
			set;
		}

		void _VtblGap2_12();

		[DispId(1610940427)]
		void SetVisibleColor([In] int iRed, [In] int iGreen, [In] int iBlue, [In] int iInheritance);

		void _VtblGap3_8();

		[DispId(1610940436)]
		void SetShow([In] CatVisPropertyShow iShow);
	}
}
