using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;
using KnowledgewareTypeLib;
using MECMOD;

namespace HybridShapeTypeLib
{
	[ComImport]
	[Guid("8C87CAC5-D294-0000-0280-020E60000000")]
	[TypeIdentifier]
	[CompilerGenerated]
	public interface HybridShapeRotate : HybridShape
	{
		void _VtblGap1_18();

		[DispId(1611005952)]
		Reference ElemToRotate
		{
			[DispId(1611005952)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
			[DispId(1611005952)]
			[param: In]
			[param: MarshalAs(UnmanagedType.Interface)]
			set;
		}

		[DispId(1611005954)]
		Reference Axis
		{
			[DispId(1611005954)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
			[DispId(1611005954)]
			[param: In]
			[param: MarshalAs(UnmanagedType.Interface)]
			set;
		}

		[DispId(1611005956)]
		Angle Angle
		{
			[DispId(1611005956)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		[DispId(1611005957)]
		double AngleValue
		{
			[DispId(1611005957)]
			get;
			[DispId(1611005957)]
			[param: In]
			set;
		}

		[DispId(1611005959)]
		bool VolumeResult
		{
			[DispId(1611005959)]
			get;
			[DispId(1611005959)]
			[param: In]
			set;
		}

		void _VtblGap2_2();

		[DispId(1611005963)]
		int RotationType
		{
			[DispId(1611005963)]
			get;
			[DispId(1611005963)]
			[param: In]
			set;
		}

		[DispId(1611005965)]
		Reference FirstElement
		{
			[DispId(1611005965)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
			[DispId(1611005965)]
			[param: In]
			[param: MarshalAs(UnmanagedType.Interface)]
			set;
		}

		[DispId(1611005967)]
		Reference SecondElement
		{
			[DispId(1611005967)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
			[DispId(1611005967)]
			[param: In]
			[param: MarshalAs(UnmanagedType.Interface)]
			set;
		}

		void _VtblGap3_6();

		[DispId(1611005975)]
		bool OrientationOfFirstElement
		{
			[DispId(1611005975)]
			get;
			[DispId(1611005975)]
			[param: In]
			set;
		}

		[DispId(1611005977)]
		bool OrientationOfSecondElement
		{
			[DispId(1611005977)]
			get;
			[DispId(1611005977)]
			[param: In]
			set;
		}
	}
}
