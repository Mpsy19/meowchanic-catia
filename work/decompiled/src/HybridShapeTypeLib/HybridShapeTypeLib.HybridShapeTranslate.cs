using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;
using KnowledgewareTypeLib;
using MECMOD;

namespace HybridShapeTypeLib
{
	[ComImport]
	[Guid("8C89B278-662C-0000-0280-020E60000000")]
	[CompilerGenerated]
	[TypeIdentifier]
	public interface HybridShapeTranslate : HybridShape
	{
		void _VtblGap1_18();

		[DispId(1611005952)]
		int VectorType
		{
			[DispId(1611005952)]
			get;
			[DispId(1611005952)]
			[param: In]
			set;
		}

		[DispId(1611005954)]
		Reference ElemToTranslate
		{
			[DispId(1611005954)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
			[DispId(1611005954)]
			[param: In]
			[param: MarshalAs(UnmanagedType.Interface)]
			set;
		}

		void _VtblGap2_4();

		[DispId(1611005960)]
		HybridShapeDirection Direction
		{
			[DispId(1611005960)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
			[DispId(1611005960)]
			[param: In]
			[param: MarshalAs(UnmanagedType.Interface)]
			set;
		}

		[DispId(1611005962)]
		Length Distance
		{
			[DispId(1611005962)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		[DispId(1611005963)]
		double DistanceValue
		{
			[DispId(1611005963)]
			get;
			[DispId(1611005963)]
			[param: In]
			set;
		}

		[DispId(1611005965)]
		double CoordXValue
		{
			[DispId(1611005965)]
			get;
			[DispId(1611005965)]
			[param: In]
			set;
		}

		[DispId(1611005967)]
		double CoordYValue
		{
			[DispId(1611005967)]
			get;
			[DispId(1611005967)]
			[param: In]
			set;
		}

		[DispId(1611005969)]
		double CoordZValue
		{
			[DispId(1611005969)]
			get;
			[DispId(1611005969)]
			[param: In]
			set;
		}

		[DispId(1611005971)]
		bool VolumeResult
		{
			[DispId(1611005971)]
			get;
			[DispId(1611005971)]
			[param: In]
			set;
		}
	}
}
