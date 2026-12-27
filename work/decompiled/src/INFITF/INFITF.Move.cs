using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace INFITF
{
	[ComImport]
	[Guid("8DB9CA92-9403-11D1-A5E2-00A0C95AF74C")]
	[CompilerGenerated]
	[TypeIdentifier]
	public interface Move : AnyObject
	{
		void _VtblGap1_15();

		[DispId(1610940416)]
		Move MovableObject
		{
			[DispId(1610940416)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		[DispId(1610940417)]
		void Apply([In][MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_VARIANT)] Array iTransformationArray);
	}
}
