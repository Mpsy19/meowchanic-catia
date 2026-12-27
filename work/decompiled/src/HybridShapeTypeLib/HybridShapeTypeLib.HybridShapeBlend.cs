using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;
using MECMOD;

namespace HybridShapeTypeLib
{
	[ComImport]
	[TypeIdentifier]
	[Guid("D54BCEB0-0561-11D4-8510-0000863E1BCE")]
	[CompilerGenerated]
	public interface HybridShapeBlend : HybridShape
	{
		void _VtblGap1_18();

		[DispId(1611005952)]
		void SetCurve([In] int iBlendLimit, [In][MarshalAs(UnmanagedType.Interface)] Reference iCurve);

		void _VtblGap2_1();

		[DispId(1611005954)]
		void SetClosingPoint([In] int iBlendLimit, [In][MarshalAs(UnmanagedType.Interface)] Reference iClosingPoint);

		void _VtblGap3_2();

		[DispId(1611005957)]
		void SetOrientation([In] int iBlendLimit, [In] int iOrientation);

		void _VtblGap4_18();

		[DispId(1611005976)]
		int Coupling
		{
			[DispId(1611005976)]
			get;
			[DispId(1611005976)]
			[param: In]
			set;
		}

		void _VtblGap5_2();

		[DispId(1611005980)]
		bool SmoothAngleThresholdActivity
		{
			[DispId(1611005980)]
			get;
			[DispId(1611005980)]
			[param: In]
			set;
		}

		void _VtblGap6_1();

		[DispId(1611005983)]
		bool SmoothDeviationActivity
		{
			[DispId(1611005983)]
			get;
			[DispId(1611005983)]
			[param: In]
			set;
		}

		void _VtblGap7_1();

		[DispId(1611005986)]
		bool RuledDevelopableSurface
		{
			[DispId(1611005986)]
			get;
			[DispId(1611005986)]
			[param: In]
			set;
		}
	}
}
