using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using INFITF;
using MECMOD;

namespace HybridShapeTypeLib
{
	[ComImport]
	[Guid("8CD8DAC4-103D-0000-0280-020E60000000")]
	[TypeIdentifier]
	[CompilerGenerated]
	public interface HybridShapeLoft : HybridShape
	{
		void _VtblGap1_23();

		[DispId(1611005957)]
		void AddGuide([In][MarshalAs(UnmanagedType.Interface)] Reference iGuide);

		void _VtblGap2_1();

		[DispId(1611005959)]
		void AddSectionToLoft([In][MarshalAs(UnmanagedType.Interface)] Reference iCrv, [In] int iOri, [In][MarshalAs(UnmanagedType.Interface)] Reference iPoint);

		void _VtblGap3_5();

		[DispId(1611005965)]
		int SectionCoupling
		{
			[DispId(1611005965)]
			get;
			[DispId(1611005965)]
			[param: In]
			set;
		}

		[DispId(1611005967)]
		int Relimitation
		{
			[DispId(1611005967)]
			get;
			[DispId(1611005967)]
			[param: In]
			set;
		}

		[DispId(1611005969)]
		int CanonicalDetection
		{
			[DispId(1611005969)]
			get;
			[DispId(1611005969)]
			[param: In]
			set;
		}
	}
}
