using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;
using ProductStructureTypeLib;

namespace KinTypeLib
{
	[ComImport]
	[Guid("D194AC30-475C-11D4-8539-00008634168F")]
	[TypeIdentifier]
	[CompilerGenerated]
	public interface Mechanism : AnyObject
	{
		new void _VtblGap1_12();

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

		void _VtblGap2_2();

		[DispId(1610940417)]
		int NbJoints
		{
			[DispId(1610940417)]
			get;
		}

		void _VtblGap3_4();

		[DispId(1610940422)]
		Product FixedPart
		{
			[DispId(1610940422)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
			[DispId(1610940422)]
			[param: In]
			[param: MarshalAs(UnmanagedType.Interface)]
			set;
		}

		[DispId(1610940424)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Joint AddJoint([In][MarshalAs(UnmanagedType.BStr)] ref string iJointType, [In][Out][MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_VARIANT)] Array iListElem);

		[DispId(1610940425)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MechanismCommand AddCommand([In][MarshalAs(UnmanagedType.BStr)] ref string iCmdType, [In][MarshalAs(UnmanagedType.Interface)] Joint iJoint);
	}
}
